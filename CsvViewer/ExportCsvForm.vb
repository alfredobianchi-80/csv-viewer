Option Strict On
Option Explicit On

''' <summary>Scelta del separatore di campo per l'esportazione in CSV.</summary>
Public Class ExportCsvForm

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="defaultDelimiter">Separatore proposto (di norma quello del file aperto).</param>
    Public Sub New(defaultDelimiter As Char)
        Me.New()
        Select Case defaultDelimiter
            Case ";"c : rbSemicolon.Checked = True
            Case ","c : rbComma.Checked = True
            Case ChrW(9) : rbTab.Checked = True
            Case "|"c : rbPipe.Checked = True
            Case Else
                rbOther.Checked = True
                txtOther.Text = defaultDelimiter.ToString()
        End Select
        UpdateState()
    End Sub

    ''' <summary>Separatore scelto.</summary>
    Public ReadOnly Property SelectedDelimiter As Char
        Get
            If rbComma.Checked Then Return ","c
            If rbTab.Checked Then Return ChrW(9)
            If rbPipe.Checked Then Return "|"c
            If rbOther.Checked AndAlso txtOther.Text.Length = 1 Then Return txtOther.Text(0)
            Return ";"c
        End Get
    End Property

    Private Sub Option_CheckedChanged(sender As Object, e As EventArgs) Handles rbSemicolon.CheckedChanged, rbComma.CheckedChanged,
                                                                              rbTab.CheckedChanged, rbPipe.CheckedChanged, rbOther.CheckedChanged
        UpdateState()
        If rbOther.Checked AndAlso txtOther.Enabled Then txtOther.Focus()
    End Sub

    Private Sub txtOther_TextChanged(sender As Object, e As EventArgs) Handles txtOther.TextChanged
        UpdateState()
    End Sub

    ''' <summary>"Altro" richiede un solo carattere, diverso da virgolette, spazio e a capo.</summary>
    Private Sub UpdateState()
        txtOther.Enabled = rbOther.Checked
        Dim valid = True
        lblError.Text = String.Empty
        If rbOther.Checked Then
            Dim text = txtOther.Text
            If text.Length <> 1 Then
                valid = False
                lblError.Text = "Inserire un solo carattere."
            ElseIf text = """" OrElse Char.IsWhiteSpace(text(0)) Then
                valid = False
                lblError.Text = "Virgolette, spazi e a capo non sono ammessi come separatore."
            End If
        End If
        btnOk.Enabled = valid
    End Sub

End Class
