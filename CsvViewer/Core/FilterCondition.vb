Option Strict On
Option Explicit On

Namespace Core

    ''' <summary>Operatori disponibili per i filtri per colonna.</summary>
    Public Enum FilterOperator
        Contains = 0
        NotContains = 1
        Equal = 2
        NotEqual = 3
        StartsWith = 4
        EndsWith = 5
        Greater = 6
        GreaterOrEqual = 7
        Less = 8
        LessOrEqual = 9
        IsEmpty = 10
        IsNotEmpty = 11
    End Enum

    ''' <summary>Etichette e caratteristiche degli operatori.</summary>
    Public NotInheritable Class FilterOperators

        Private Sub New()
        End Sub

        Public Shared Function GetLabel(op As FilterOperator) As String
            Select Case op
                Case FilterOperator.Contains : Return "contiene"
                Case FilterOperator.NotContains : Return "non contiene"
                Case FilterOperator.Equal : Return "uguale a (=)"
                Case FilterOperator.NotEqual : Return "diverso da (<>)"
                Case FilterOperator.StartsWith : Return "inizia con"
                Case FilterOperator.EndsWith : Return "finisce con"
                Case FilterOperator.Greater : Return "maggiore di (>)"
                Case FilterOperator.GreaterOrEqual : Return "maggiore o uguale (>=)"
                Case FilterOperator.Less : Return "minore di (<)"
                Case FilterOperator.LessOrEqual : Return "minore o uguale (<=)"
                Case FilterOperator.IsEmpty : Return "è vuoto"
                Case FilterOperator.IsNotEmpty : Return "non è vuoto"
                Case Else : Return op.ToString()
            End Select
        End Function

        Public Shared Function RequiresValue(op As FilterOperator) As Boolean
            Return op <> FilterOperator.IsEmpty AndAlso op <> FilterOperator.IsNotEmpty
        End Function

    End Class

    ''' <summary>Una condizione di filtro su una colonna.</summary>
    Public Class FilterCondition

        Public Sub New(columnName As String, columnCaption As String, op As FilterOperator, value As String)
            Me.ColumnName = columnName
            Me.ColumnCaption = columnCaption
            Me.Operator = op
            Me.Value = If(value, String.Empty)
        End Sub

        ''' <summary>Nome tecnico della DataColumn ("c0", "c1"...).</summary>
        Public ReadOnly Property ColumnName As String
        ''' <summary>Intestazione visualizzata (aggiornata quando la colonna viene rinominata).</summary>
        Public Property ColumnCaption As String
        Public ReadOnly Property [Operator] As FilterOperator
        ''' <summary>Valore come digitato dall'utente.</summary>
        Public ReadOnly Property Value As String
        ''' <summary>
        ''' Valore già tipizzato (Long, Decimal, DateTime...), facoltativo. Se presente viene usato
        ''' al posto di <see cref="Value"/> (es. filtro creato dal menu contestuale di una cella).
        ''' </summary>
        Public Property TypedValue As Object

        Public Overrides Function ToString() As String
            Dim text = "[" & ColumnCaption & "] " & FilterOperators.GetLabel([Operator])
            If FilterOperators.RequiresValue([Operator]) Then text &= " """ & Value & """"
            Return text
        End Function

    End Class

End Namespace
