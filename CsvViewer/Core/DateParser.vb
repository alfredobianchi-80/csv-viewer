Option Strict On
Option Explicit On

Imports System.Globalization

Namespace Core

    ''' <summary>Riconoscimento delle date nei formati più comuni (italiano e ISO).</summary>
    Public NotInheritable Class DateParser

        ' L'ordine conta: prima i formati "rigidi" (due cifre), così il formato trovato
        ' descrive esattamente il testo e il file si può riscrivere identico.
        Private Shared ReadOnly Formats As String() = {
            "dd/MM/yyyy", "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss",
            "dd-MM-yyyy", "dd-MM-yyyy HH:mm", "dd-MM-yyyy HH:mm:ss",
            "dd.MM.yyyy", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss",
            "yyyy-MM-dd", "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss",
            "yyyy/MM/dd", "yyyy/MM/dd HH:mm", "yyyy/MM/dd HH:mm:ss",
            "d/M/yyyy", "d/M/yyyy H:mm", "d/M/yyyy H:mm:ss",
            "d-M-yyyy", "d-M-yyyy H:mm", "d-M-yyyy H:mm:ss",
            "d.M.yyyy", "d.M.yyyy H:mm", "d.M.yyyy H:mm:ss",
            "yyyy-M-d", "yyyy-M-d H:mm", "yyyy-M-d H:mm:ss",
            "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.FFFFFFF",
            "yyyy-MM-ddTHH:mm:ssK", "yyyy-MM-ddTHH:mm:ss.FFFFFFFK",
            "yyyy/M/d", "yyyy/M/d H:mm", "yyyy/M/d H:mm:ss"
        }

        Private Sub New()
        End Sub

        ''' <summary>Converte il testo in data usando solo i formati noti (nessuna ambiguità con la cultura corrente).</summary>
        Public Shared Function TryParse(text As String, ByRef value As DateTime) As Boolean
            value = DateTime.MinValue
            If String.IsNullOrWhiteSpace(text) Then Return False
            Return DateTime.TryParseExact(text.Trim(), Formats, CultureInfo.InvariantCulture,
                                          DateTimeStyles.AllowWhiteSpaces, value)
        End Function

        ''' <summary>Come <see cref="TryParse"/>, restituendo anche il formato riconosciuto (per riscrivere il valore uguale).</summary>
        Public Shared Function TryParse(text As String, ByRef value As DateTime, ByRef format As String) As Boolean
            value = DateTime.MinValue
            format = Nothing
            If String.IsNullOrWhiteSpace(text) Then Return False
            Dim trimmed = text.Trim()
            For Each candidate In Formats
                If DateTime.TryParseExact(trimmed, candidate, CultureInfo.InvariantCulture, DateTimeStyles.None, value) Then
                    format = candidate
                    Return True
                End If
            Next
            Return False
        End Function

        ''' <summary>Come <see cref="TryParse"/>, ma accetta anche il formato della cultura corrente (per l'input dell'utente).</summary>
        Public Shared Function TryParseUserInput(text As String, ByRef value As DateTime) As Boolean
            If TryParse(text, value) Then Return True
            Return DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, value)
        End Function

    End Class

End Namespace
