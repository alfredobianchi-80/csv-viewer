Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.Text.RegularExpressions

Namespace Core

    ''' <summary>
    ''' Descrive come sono scritti i numeri in una colonna (separatore decimale e delle migliaia)
    ''' e li converte in Decimal. Il separatore delle migliaia è accettato solo se usato
    ''' correttamente (gruppi di 3 cifre), così "1.5" non viene mai letto come 15.
    ''' </summary>
    Public NotInheritable Class NumberFormatStyle

        ''' <summary>Stile italiano/europeo: 1.234,56</summary>
        Public Shared ReadOnly CommaDecimal As New NumberFormatStyle(","c, "."c)
        ''' <summary>Stile anglosassone: 1,234.56</summary>
        Public Shared ReadOnly DotDecimal As New NumberFormatStyle("."c, ","c)

        Private ReadOnly _pattern As Regex

        Public ReadOnly Property DecimalSeparator As Char
        Public ReadOnly Property GroupSeparator As Char

        Public Sub New(decimalSeparator As Char, groupSeparator As Char)
            Me.DecimalSeparator = decimalSeparator
            Me.GroupSeparator = groupSeparator
            Dim d = Regex.Escape(decimalSeparator.ToString())
            Dim g = Regex.Escape(groupSeparator.ToString())
            _pattern = New Regex("^[+-]?(?:(?:\d+|\d{1,3}(?:" & g & "\d{3})+)(?:" & d & "\d*)?|" & d & "\d+)$",
                                 RegexOptions.Compiled Or RegexOptions.CultureInvariant)
        End Sub

        ''' <summary>
        ''' Prova a interpretare il testo come numero.
        ''' </summary>
        ''' <param name="text">Testo da convertire (spazi e simboli di valuta vengono ignorati).</param>
        ''' <param name="value">Valore convertito.</param>
        ''' <param name="hasDecimalPart">True se il testo contiene il separatore decimale.</param>
        Public Function TryParse(text As String, ByRef value As Decimal, ByRef hasDecimalPart As Boolean) As Boolean
            value = 0D
            hasDecimalPart = False
            If String.IsNullOrWhiteSpace(text) Then Return False

            Dim s = text.Trim().Trim("€"c, "$"c, "£"c).Trim()
            If s.Length = 0 OrElse Not _pattern.IsMatch(s) Then Return False

            ' Valori con zeri iniziali (codici, CAP, matricole...) restano testo.
            Dim digitsStart = If(s(0) = "+"c OrElse s(0) = "-"c, 1, 0)
            If s.Length > digitsStart + 1 AndAlso s(digitsStart) = "0"c AndAlso Char.IsDigit(s(digitsStart + 1)) Then Return False

            hasDecimalPart = s.IndexOf(DecimalSeparator) >= 0
            Dim normalized = s.Replace(GroupSeparator.ToString(), String.Empty).Replace(DecimalSeparator, "."c)
            If normalized.EndsWith(".", StringComparison.Ordinal) Then normalized &= "0"
            Return Decimal.TryParse(normalized, NumberStyles.AllowLeadingSign Or NumberStyles.AllowDecimalPoint,
                                    CultureInfo.InvariantCulture, value)
        End Function

        Public Overrides Function ToString() As String
            Return "decimali '" & DecimalSeparator & "', migliaia '" & GroupSeparator & "'"
        End Function

    End Class

End Namespace
