Option Strict On
Option Explicit On

''' <summary>Elemento di ComboBox/ListBox che rappresenta una colonna (nome tecnico + intestazione).</summary>
Public Class ColumnItem

    Public Sub New(name As String, caption As String)
        Me.Name = name
        Me.Caption = caption
    End Sub

    Public ReadOnly Property Name As String
    Public ReadOnly Property Caption As String

    Public Overrides Function ToString() As String
        Return Caption
    End Function

End Class
