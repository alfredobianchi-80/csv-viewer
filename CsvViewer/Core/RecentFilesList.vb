Option Strict On
Option Explicit On

Namespace Core

    ''' <summary>
    ''' Elenco dei file aperti di recente, dal più recente al meno recente.
    ''' Non contiene duplicati (il confronto ignora maiuscole/minuscole, come i percorsi di Windows)
    ''' e non supera il numero massimo indicato.
    ''' </summary>
    Public Class RecentFilesList

        Public Const DefaultMaxCount As Integer = 10
        Public Const MinMaxCount As Integer = 1
        Public Const MaxMaxCount As Integer = 50

        Private ReadOnly _items As New List(Of String)()
        Private _maxCount As Integer = DefaultMaxCount

        Public Sub New(Optional items As IEnumerable(Of String) = Nothing, Optional maxCount As Integer = DefaultMaxCount)
            Me.MaxCount = maxCount
            If items IsNot Nothing Then
                ' Gli elementi arrivano già in ordine (dal più recente): si aggiungono in coda.
                For Each item In items
                    If Not String.IsNullOrWhiteSpace(item) AndAlso IndexOf(item) < 0 Then _items.Add(item.Trim())
                Next
                Trim()
            End If
        End Sub

        ''' <summary>Numero massimo di file ricordati (limitato tra MinMaxCount e MaxMaxCount).</summary>
        Public Property MaxCount As Integer
            Get
                Return _maxCount
            End Get
            Set(value As Integer)
                _maxCount = Math.Max(MinMaxCount, Math.Min(MaxMaxCount, value))
                Trim()
            End Set
        End Property

        Public ReadOnly Property Items As IReadOnlyList(Of String)
            Get
                Return _items.AsReadOnly()
            End Get
        End Property

        ''' <summary>Porta il file in cima all'elenco (aggiungendolo se manca).</summary>
        Public Sub Add(filePath As String)
            If String.IsNullOrWhiteSpace(filePath) Then Return
            Remove(filePath)
            _items.Insert(0, filePath.Trim())
            Trim()
        End Sub

        Public Function Remove(filePath As String) As Boolean
            Dim index = IndexOf(filePath)
            If index < 0 Then Return False
            _items.RemoveAt(index)
            Return True
        End Function

        Public Sub Clear()
            _items.Clear()
        End Sub

        Private Function IndexOf(filePath As String) As Integer
            If filePath Is Nothing Then Return -1
            Dim trimmed = filePath.Trim()
            Return _items.FindIndex(Function(p) String.Equals(p, trimmed, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Sub Trim()
            If _items.Count > _maxCount Then _items.RemoveRange(_maxCount, _items.Count - _maxCount)
        End Sub

        ''' <summary>
        ''' Testo per il menu: "&amp;1 nome.csv - C:\cartella", con la cartella accorciata al centro se troppo lunga.
        ''' </summary>
        Public Shared Function GetMenuText(index As Integer, filePath As String, Optional maxFolderLength As Integer = 50) As String
            Dim number = index + 1
            Dim prefix = If(number < 10, "&" & number.ToString(), number.ToString())
            Dim name = IO.Path.GetFileName(filePath)
            Dim folder = If(IO.Path.GetDirectoryName(filePath), String.Empty)
            If folder.Length > maxFolderLength Then
                Dim half = (maxFolderLength - 3) \ 2
                folder = folder.Substring(0, half) & "..." & folder.Substring(folder.Length - half)
            End If
            ' "&" nei nomi va raddoppiato, altrimenti il menu lo interpreta come tasto di scelta rapida.
            Return prefix & "  " & name.Replace("&", "&&") & If(folder.Length > 0, "   (" & folder.Replace("&", "&&") & ")", String.Empty)
        End Function

    End Class

End Namespace
