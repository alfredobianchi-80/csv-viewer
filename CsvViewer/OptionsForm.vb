Option Strict On
Option Explicit On

Imports CsvViewer.Core

''' <summary>Opzioni del programma (salvate nelle impostazioni utente, My.Settings).</summary>
Public Class OptionsForm

    Public Sub New()
        InitializeComponent()
        nudMaxRecentFiles.Minimum = RecentFilesList.MinMaxCount
        nudMaxRecentFiles.Maximum = RecentFilesList.MaxMaxCount
    End Sub

    ''' <summary>Numero di file recenti da ricordare.</summary>
    Public Property MaxRecentFiles As Integer
        Get
            Return CInt(nudMaxRecentFiles.Value)
        End Get
        Set(value As Integer)
            nudMaxRecentFiles.Value = Math.Max(nudMaxRecentFiles.Minimum, Math.Min(nudMaxRecentFiles.Maximum, value))
        End Set
    End Property

End Class
