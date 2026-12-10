Option Strict On
Option Explicit On

''' <summary>Finestra per inserire il nuovo nome di una colonna.</summary>
Public Class RenameColumnForm

    ''' <summary>Nomi già usati dalle altre colonne (confronto senza distinzione tra maiuscole e minuscole).</summary>
    Private ReadOnly _otherNames As New HashSet(Of String)(StringComparer.CurrentCultureIgnoreCase)

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="currentName">Nome attuale della colonna.</param>
    ''' <param name="otherNames">Nomi delle altre colonne, per impedire i duplicati.</param>
    Public Sub New(currentName As String, otherNames As IEnumerable(Of String))
        Me.New()
        lblPrompt.Text = "Nuovo nome per la colonna """ & currentName & """:"
        txtName.Text = currentName
        If otherNames IsNot Nothing Then _otherNames.UnionWith(otherNames)
    End Sub

    ''' <summary>Nome inserito, senza spazi iniziali/finali e senza a capo.</summary>
    Public ReadOnly Property NewName As String
        Get
            Return txtName.Text.Replace(ChrW(13), " "c).Replace(ChrW(10), " "c).Trim()
        End Get
    End Property

    Private Sub RenameColumnForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtName.SelectAll()
        txtName.Focus()
    End Sub

    Private Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged
        Dim name = NewName
        If name.Length = 0 Then
            lblError.Text = "Il nome non può essere vuoto."
        ElseIf _otherNames.Contains(name) Then
            lblError.Text = "Esiste già una colonna con questo nome."
        Else
            lblError.Text = String.Empty
        End If
        btnOk.Enabled = lblError.Text.Length = 0
    End Sub

End Class
