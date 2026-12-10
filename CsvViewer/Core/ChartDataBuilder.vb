Option Strict On
Option Explicit On

Imports System.Globalization

Namespace Core

    ''' <summary>Tipo di aggregazione dei valori per categoria.</summary>
    Public Enum AggregationKind
        ''' <summary>Nessuna: un punto per ogni riga della vista.</summary>
        None = 0
        Sum = 1
        Average = 2
        Count = 3
        Min = 4
        Max = 5
    End Enum

    ''' <summary>Parametri per la preparazione dei dati di un grafico.</summary>
    Public Class ChartDataRequest
        ''' <summary>Vista (già filtrata e ordinata) da cui leggere i dati.</summary>
        Public Property View As DataView
        Public Property XColumn As String
        Public ReadOnly Property YColumns As New List(Of String)()
        Public Property Aggregation As AggregationKind = AggregationKind.None
        ''' <summary>Numero massimo di punti (senza aggregazione) o di categorie (con aggregazione).</summary>
        Public Property MaxPoints As Integer = 50
        ''' <summary>Con aggregazione: ordina le categorie per valore decrescente invece che per chiave.</summary>
        Public Property SortByValueDescending As Boolean
    End Class

    Public Class ChartPointData
        ''' <summary>Valore originale dell'asse X (Nothing se vuoto).</summary>
        Public Property XValue As Object
        Public Property Label As String
        Public Property Y As Double
        ''' <summary>True se il valore manca (il punto va disegnato come vuoto per mantenere l'allineamento tra serie).</summary>
        Public Property IsEmpty As Boolean
    End Class

    Public Class ChartSeriesData
        Public Property Name As String
        Public ReadOnly Property Points As New List(Of ChartPointData)()
    End Class

    Public Class ChartDataResult
        Public ReadOnly Property Series As New List(Of ChartSeriesData)()
        ''' <summary>Numero totale di punti o categorie disponibili prima del limite.</summary>
        Public Property TotalPoints As Integer
        Public ReadOnly Property Truncated As Boolean
            Get
                Return Series.Count > 0 AndAlso TotalPoints > Series(0).Points.Count
            End Get
        End Property
        Public Property Title As String
    End Class

    ''' <summary>
    ''' Prepara i dati per i grafici (indipendente dal controllo Chart, quindi testabile).
    ''' </summary>
    Public NotInheritable Class ChartDataBuilder

        Private Shared ReadOnly NullKey As New Object()

        Private Sub New()
        End Sub

        Public Shared Function GetAggregationLabel(kind As AggregationKind) As String
            Select Case kind
                Case AggregationKind.None : Return "Nessuna (un punto per riga)"
                Case AggregationKind.Sum : Return "Somma"
                Case AggregationKind.Average : Return "Media"
                Case AggregationKind.Count : Return "Conteggio"
                Case AggregationKind.Min : Return "Minimo"
                Case AggregationKind.Max : Return "Massimo"
                Case Else : Return kind.ToString()
            End Select
        End Function

        ''' <exception cref="InvalidOperationException">Se i parametri non sono sufficienti (messaggio per l'utente).</exception>
        Public Shared Function Build(request As ChartDataRequest) As ChartDataResult
            If request Is Nothing OrElse request.View Is Nothing Then Throw New InvalidOperationException("Nessun dato da visualizzare.")
            Dim table = request.View.Table
            If String.IsNullOrEmpty(request.XColumn) OrElse Not table.Columns.Contains(request.XColumn) Then
                Throw New InvalidOperationException("Selezionare la colonna per l'asse X / categorie.")
            End If
            If request.MaxPoints < 1 Then request.MaxPoints = 1

            If request.Aggregation = AggregationKind.None Then Return BuildRaw(request)
            Return BuildAggregated(request)
        End Function

        Private Shared Function BuildRaw(request As ChartDataRequest) As ChartDataResult
            If request.YColumns.Count = 0 Then
                Throw New InvalidOperationException("Selezionare almeno una colonna di valori (asse Y), " &
                                                    "oppure scegliere l'aggregazione ""Conteggio"".")
            End If
            Dim table = request.View.Table
            Dim result As New ChartDataResult With {.TotalPoints = request.View.Count}
            For Each y In request.YColumns
                result.Series.Add(New ChartSeriesData With {.Name = table.Columns(y).Caption})
            Next

            Dim limit = Math.Min(request.View.Count, request.MaxPoints)
            For i = 0 To limit - 1
                Dim row = request.View(i)
                Dim x = row(request.XColumn)
                Dim xValue = If(TypeOf x Is DBNull, Nothing, x)
                Dim label = FormatLabel(xValue)
                For k = 0 To request.YColumns.Count - 1
                    Dim v = row(request.YColumns(k))
                    Dim point As New ChartPointData With {.XValue = xValue, .Label = label}
                    If TypeOf v Is DBNull OrElse v Is Nothing Then
                        point.IsEmpty = True
                    Else
                        point.Y = Convert.ToDouble(v, CultureInfo.InvariantCulture)
                    End If
                    result.Series(k).Points.Add(point)
                Next
            Next

            result.Title = String.Join(", ", result.Series.Select(Function(s) s.Name)) & " per " & table.Columns(request.XColumn).Caption
            Return result
        End Function

        Private Shared Function BuildAggregated(request As ChartDataRequest) As ChartDataResult
            Dim table = request.View.Table
            Dim countRowsOnly = request.Aggregation = AggregationKind.Count AndAlso request.YColumns.Count = 0
            If Not countRowsOnly AndAlso request.YColumns.Count = 0 Then
                Throw New InvalidOperationException("Selezionare almeno una colonna di valori (asse Y) per l'aggregazione """ &
                                                    GetAggregationLabel(request.Aggregation) & """.")
            End If
            Dim seriesCount = If(countRowsOnly, 1, request.YColumns.Count)

            Dim keys As New List(Of Object)()
            Dim groups As New Dictionary(Of Object, Accumulator())()

            For Each row As DataRowView In request.View
                Dim key = row(request.XColumn)
                If key Is Nothing OrElse TypeOf key Is DBNull OrElse (TypeOf key Is String AndAlso CStr(key).Length = 0) Then key = NullKey

                Dim accumulators As Accumulator() = Nothing
                If Not groups.TryGetValue(key, accumulators) Then
                    accumulators = Enumerable.Range(0, seriesCount).Select(Function(i) New Accumulator()).ToArray()
                    groups.Add(key, accumulators)
                    keys.Add(key)
                End If

                If countRowsOnly Then
                    accumulators(0).Add(1)
                Else
                    For k = 0 To seriesCount - 1
                        Dim v = row(request.YColumns(k))
                        If v IsNot Nothing AndAlso Not TypeOf v Is DBNull Then
                            accumulators(k).Add(Convert.ToDouble(v, CultureInfo.InvariantCulture))
                        End If
                    Next
                End If
            Next

            Dim aggregation = request.Aggregation
            Dim ordered As IEnumerable(Of Object)
            If request.SortByValueDescending Then
                ordered = keys.OrderByDescending(Function(k) groups(k)(0).Result(aggregation))
            Else
                ordered = keys.OrderBy(Function(k) k, New KeyComparer())
            End If
            Dim selected = ordered.Take(request.MaxPoints).ToList()

            Dim result As New ChartDataResult With {.TotalPoints = keys.Count}
            Dim aggregationLabel = GetAggregationLabel(aggregation)
            If countRowsOnly Then
                result.Series.Add(New ChartSeriesData With {.Name = "Numero di righe"})
            Else
                For Each y In request.YColumns
                    result.Series.Add(New ChartSeriesData With {.Name = aggregationLabel & " di " & table.Columns(y).Caption})
                Next
            End If

            For Each key In selected
                Dim xValue = If(key Is NullKey, Nothing, key)
                Dim label = If(key Is NullKey, "(vuoto)", FormatLabel(key))
                Dim accumulators = groups(key)
                For k = 0 To seriesCount - 1
                    Dim acc = accumulators(k)
                    Dim point As New ChartPointData With {.XValue = xValue, .Label = label}
                    If acc.Count = 0 AndAlso aggregation <> AggregationKind.Count Then
                        point.IsEmpty = True
                    Else
                        point.Y = acc.Result(aggregation)
                    End If
                    result.Series(k).Points.Add(point)
                Next
            Next

            result.Title = String.Join(", ", result.Series.Select(Function(s) s.Name)) & " per " & table.Columns(request.XColumn).Caption
            Return result
        End Function

        ''' <summary>Testo da mostrare sull'asse per un valore.</summary>
        Public Shared Function FormatLabel(value As Object) As String
            If value Is Nothing OrElse TypeOf value Is DBNull Then Return "(vuoto)"
            If TypeOf value Is DateTime Then
                Dim d = DirectCast(value, DateTime)
                Return If(d.TimeOfDay = TimeSpan.Zero, d.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture),
                                                       d.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture))
            End If
            Dim formattable = TryCast(value, IFormattable)
            If formattable IsNot Nothing Then Return formattable.ToString(Nothing, CultureInfo.CurrentCulture)
            Return value.ToString()
        End Function

        ''' <summary>Accumula somma, conteggio, minimo e massimo di una categoria.</summary>
        Private NotInheritable Class Accumulator
            Public Count As Integer
            Public Sum As Double
            Public Min As Double = Double.MaxValue
            Public Max As Double = Double.MinValue

            Public Sub Add(value As Double)
                Count += 1
                Sum += value
                If value < Min Then Min = value
                If value > Max Then Max = value
            End Sub

            Public Function Result(kind As AggregationKind) As Double
                If Count = 0 Then Return 0
                Select Case kind
                    Case AggregationKind.Sum : Return Sum
                    Case AggregationKind.Average : Return Sum / Count
                    Case AggregationKind.Count : Return Count
                    Case AggregationKind.Min : Return Min
                    Case AggregationKind.Max : Return Max
                    Case Else : Return Sum
                End Select
            End Function
        End Class

        ''' <summary>Ordina le chiavi per valore naturale; la categoria "(vuoto)" va in fondo.</summary>
        Private NotInheritable Class KeyComparer
            Implements IComparer(Of Object)

            Public Function Compare(x As Object, y As Object) As Integer Implements IComparer(Of Object).Compare
                If x Is y Then Return 0
                If x Is NullKey Then Return 1
                If y Is NullKey Then Return -1
                If x.GetType() Is y.GetType() AndAlso TypeOf x Is IComparable Then
                    If TypeOf x Is String Then Return String.Compare(CStr(x), CStr(y), StringComparison.CurrentCultureIgnoreCase)
                    Return DirectCast(x, IComparable).CompareTo(y)
                End If
                Return String.Compare(x.ToString(), y.ToString(), StringComparison.CurrentCultureIgnoreCase)
            End Function
        End Class

    End Class

End Namespace
