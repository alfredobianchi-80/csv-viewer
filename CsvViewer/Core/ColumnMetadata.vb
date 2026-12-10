Option Strict On
Option Explicit On

Namespace Core

    ''' <summary>Tipo logico di una colonna.</summary>
    Public Enum ColumnKind
        Text = 0
        [Integer] = 1
        [Decimal] = 2
        [Date] = 3
    End Enum

    ''' <summary>
    ''' Informazioni aggiuntive memorizzate nelle ExtendedProperties di ogni DataColumn
    ''' (tipo logico, formato numerico originale, presenza dell'ora nelle date).
    ''' </summary>
    Public NotInheritable Class ColumnMetadata

        Public Const KindKey As String = "CsvViewer.Kind"
        Public Const NumberStyleKey As String = "CsvViewer.NumberStyle"
        Public Const HasTimeKey As String = "CsvViewer.HasTime"
        Public Const UsesGroupingKey As String = "CsvViewer.UsesGrouping"
        Public Const DateFormatKey As String = "CsvViewer.DateFormat"

        Private Sub New()
        End Sub

        Public Shared Function GetKind(column As DataColumn) As ColumnKind
            If column Is Nothing Then Return ColumnKind.Text
            Dim stored = column.ExtendedProperties(KindKey)
            If TypeOf stored Is ColumnKind Then Return DirectCast(stored, ColumnKind)
            If column.DataType Is GetType(Long) OrElse column.DataType Is GetType(Integer) Then Return ColumnKind.Integer
            If column.DataType Is GetType(Decimal) OrElse column.DataType Is GetType(Double) Then Return ColumnKind.Decimal
            If column.DataType Is GetType(DateTime) Then Return ColumnKind.Date
            Return ColumnKind.Text
        End Function

        Public Shared Function IsNumeric(column As DataColumn) As Boolean
            Dim k = GetKind(column)
            Return k = ColumnKind.Integer OrElse k = ColumnKind.Decimal
        End Function

        Public Shared Function GetNumberStyle(column As DataColumn) As NumberFormatStyle
            Return TryCast(column?.ExtendedProperties(NumberStyleKey), NumberFormatStyle)
        End Function

        Public Shared Function HasTime(column As DataColumn) As Boolean
            Dim stored = column?.ExtendedProperties(HasTimeKey)
            Return TypeOf stored Is Boolean AndAlso DirectCast(stored, Boolean)
        End Function

        ''' <summary>True se nel file i numeri della colonna usano il separatore delle migliaia (es. 1.234,56).</summary>
        Public Shared Function UsesGrouping(column As DataColumn) As Boolean
            Dim stored = column?.ExtendedProperties(UsesGroupingKey)
            Return TypeOf stored Is Boolean AndAlso DirectCast(stored, Boolean)
        End Function

        ''' <summary>Formato delle date come scritto nel file (es. "yyyy-MM-dd"), oppure Nothing.</summary>
        Public Shared Function GetDateFormat(column As DataColumn) As String
            Return TryCast(column?.ExtendedProperties(DateFormatKey), String)
        End Function

        Public Shared Function GetKindLabel(column As DataColumn) As String
            Select Case GetKind(column)
                Case ColumnKind.Integer : Return "numero intero"
                Case ColumnKind.Decimal : Return "numero decimale"
                Case ColumnKind.Date : Return If(HasTime(column), "data e ora", "data")
                Case Else : Return "testo"
            End Select
        End Function

    End Class

End Namespace
