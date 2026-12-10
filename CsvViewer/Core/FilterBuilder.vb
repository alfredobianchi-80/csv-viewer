Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.Text

Namespace Core

    ''' <summary>
    ''' Costruisce le espressioni per DataView.RowFilter a partire dai filtri impostati
    ''' dall'utente, gestendo correttamente i caratteri speciali e i tipi delle colonne.
    ''' </summary>
    Public NotInheritable Class FilterBuilder

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Espressione completa: condizioni per colonna (in AND oppure OR) e ricerca libera su tutte le colonne (sempre in AND).
        ''' </summary>
        ''' <exception cref="FormatException">Se un valore non è compatibile con il tipo della colonna.</exception>
        Public Shared Function BuildExpression(table As DataTable, conditions As IEnumerable(Of FilterCondition),
                                               combineWithAnd As Boolean, searchText As String) As String
            If table Is Nothing Then Return String.Empty
            Dim parts As New List(Of String)()

            If conditions IsNot Nothing Then
                Dim conditionParts = conditions.Select(Function(c) "(" & BuildCondition(table, c) & ")").ToList()
                If conditionParts.Count > 0 Then
                    parts.Add("(" & String.Join(If(combineWithAnd, " AND ", " OR "), conditionParts) & ")")
                End If
            End If

            Dim search = BuildSearch(table, searchText)
            If search.Length > 0 Then parts.Add(search)

            Return String.Join(" AND ", parts)
        End Function

        ''' <summary>Espressione per una singola condizione.</summary>
        Public Shared Function BuildCondition(table As DataTable, condition As FilterCondition) As String
            Dim column = table.Columns(condition.ColumnName)
            If column Is Nothing Then
                Throw New FormatException("La colonna """ & condition.ColumnCaption & """ non esiste più nel file.")
            End If

            Dim name = ColumnReference(column.ColumnName)
            Dim isText = column.DataType Is GetType(String)
            Dim asText = If(isText, name, "Convert(" & name & ", 'System.String')")
            Dim value = condition.Value

            Select Case condition.Operator
                Case FilterOperator.Contains
                    Return asText & " LIKE '%" & EscapeLike(value) & "%'"
                Case FilterOperator.NotContains
                    Return name & " IS NULL OR NOT (" & asText & " LIKE '%" & EscapeLike(value) & "%')"
                Case FilterOperator.StartsWith
                    Return asText & " LIKE '" & EscapeLike(value) & "%'"
                Case FilterOperator.EndsWith
                    Return asText & " LIKE '%" & EscapeLike(value) & "'"
                Case FilterOperator.IsEmpty
                    Return If(isText, name & " IS NULL OR " & name & " = ''", name & " IS NULL")
                Case FilterOperator.IsNotEmpty
                    Return If(isText, name & " IS NOT NULL AND " & name & " <> ''", name & " IS NOT NULL")
                Case FilterOperator.Equal
                    Return name & " = " & FormatLiteral(column, condition)
                Case FilterOperator.NotEqual
                    Return name & " IS NULL OR " & name & " <> " & FormatLiteral(column, condition)
                Case FilterOperator.Greater
                    Return name & " > " & FormatLiteral(column, condition)
                Case FilterOperator.GreaterOrEqual
                    Return name & " >= " & FormatLiteral(column, condition)
                Case FilterOperator.Less
                    Return name & " < " & FormatLiteral(column, condition)
                Case FilterOperator.LessOrEqual
                    Return name & " <= " & FormatLiteral(column, condition)
                Case Else
                    Throw New NotSupportedException(condition.Operator.ToString())
            End Select
        End Function

        ''' <summary>Ricerca libera: la riga è visibile se almeno una colonna contiene il testo.</summary>
        Public Shared Function BuildSearch(table As DataTable, searchText As String) As String
            If String.IsNullOrWhiteSpace(searchText) OrElse table.Columns.Count = 0 Then Return String.Empty
            Dim pattern = "'%" & EscapeLike(searchText.Trim()) & "%'"
            Dim parts As New List(Of String)()
            For Each column As DataColumn In table.Columns
                Dim name = ColumnReference(column.ColumnName)
                Dim asText = If(column.DataType Is GetType(String), name, "Convert(" & name & ", 'System.String')")
                parts.Add(asText & " LIKE " & pattern)
            Next
            Return "(" & String.Join(" OR ", parts) & ")"
        End Function

        ''' <summary>Riferimento a colonna tra parentesi quadre con escape di ']' e '\'.</summary>
        Public Shared Function ColumnReference(columnName As String) As String
            Return "[" & columnName.Replace("\", "\\").Replace("]", "\]") & "]"
        End Function

        ''' <summary>Escape per stringhe usate in LIKE: apici raddoppiati e caratteri jolly tra parentesi.</summary>
        Public Shared Function EscapeLike(value As String) As String
            Dim sb As New StringBuilder(value.Length + 8)
            For Each ch In value
                Select Case ch
                    Case "*"c, "%"c, "["c, "]"c
                        sb.Append("["c).Append(ch).Append("]"c)
                    Case "'"c
                        sb.Append("''")
                    Case Else
                        sb.Append(ch)
                End Select
            Next
            Return sb.ToString()
        End Function

        Private Shared Function EscapeString(value As String) As String
            Return "'" & value.Replace("'", "''") & "'"
        End Function

        ''' <summary>Converte il valore della condizione in un letterale adatto al tipo della colonna.</summary>
        Private Shared Function FormatLiteral(column As DataColumn, condition As FilterCondition) As String
            Dim kind = ColumnMetadata.GetKind(column)
            Dim typed = condition.TypedValue

            Select Case kind
                Case ColumnKind.Integer, ColumnKind.Decimal
                    Dim number As Decimal
                    If typed IsNot Nothing AndAlso Not TypeOf typed Is DBNull Then
                        number = Convert.ToDecimal(typed, CultureInfo.InvariantCulture)
                    ElseIf Not TryParseUserNumber(condition.Value, ColumnMetadata.GetNumberStyle(column), number) Then
                        Throw New FormatException("""" & condition.Value & """ non è un numero valido per la colonna """ &
                                                  condition.ColumnCaption & """.")
                    End If
                    Return number.ToString(CultureInfo.InvariantCulture)

                Case ColumnKind.Date
                    Dim d As DateTime
                    If TypeOf typed Is DateTime Then
                        d = DirectCast(typed, DateTime)
                    ElseIf Not DateParser.TryParseUserInput(condition.Value, d) Then
                        Throw New FormatException("""" & condition.Value & """ non è una data valida per la colonna """ &
                                                  condition.ColumnCaption & """ (usare ad es. 31/12/2024).")
                    End If
                    Return "#" & d.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture) & "#"

                Case Else
                    Dim text = If(typed IsNot Nothing AndAlso Not TypeOf typed Is DBNull,
                                  Convert.ToString(typed, CultureInfo.CurrentCulture), condition.Value)
                    Return EscapeString(text)
            End Select
        End Function

        ''' <summary>Accetta il formato della colonna, quello italiano e quello anglosassone.</summary>
        Private Shared Function TryParseUserNumber(text As String, preferred As NumberFormatStyle, ByRef value As Decimal) As Boolean
            Dim hasDecimal As Boolean
            Dim styles As New List(Of NumberFormatStyle)()
            If preferred IsNot Nothing Then styles.Add(preferred)
            styles.Add(NumberFormatStyle.CommaDecimal)
            styles.Add(NumberFormatStyle.DotDecimal)
            For Each style In styles
                If style.TryParse(text, value, hasDecimal) Then Return True
            Next
            ' Ultima possibilità: numeri con zeri iniziali (es. "007") digitati dall'utente.
            Return Decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, value)
        End Function

    End Class

End Namespace
