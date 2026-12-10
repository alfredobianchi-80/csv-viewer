Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.Text

Namespace Core

    ''' <summary>Esporta le righe di una DataView (già filtrata e ordinata) in un file CSV.</summary>
    Public NotInheritable Class CsvFileWriter

        Private Const CarriageReturn As Char = ChrW(13)
        Private Const LineFeed As Char = ChrW(10)

        Private Sub New()
        End Sub

        ''' <param name="view">Righe da esportare, nell'ordine della vista.</param>
        ''' <param name="columns">Colonne da esportare, nell'ordine desiderato.</param>
        ''' <param name="filePath">File di destinazione (UTF-8 con BOM, leggibile da Excel).</param>
        ''' <param name="delimiter">Separatore di campo.</param>
        Public Shared Sub Write(view As DataView, columns As IList(Of DataColumn), filePath As String, delimiter As Char)
            Write(view, columns, filePath, delimiter, New UTF8Encoding(True), True)
        End Sub

        ''' <param name="view">Righe da scrivere, nell'ordine della vista.</param>
        ''' <param name="columns">Colonne da scrivere, nell'ordine desiderato.</param>
        ''' <param name="filePath">File di destinazione.</param>
        ''' <param name="delimiter">Separatore di campo.</param>
        ''' <param name="encoding">Codifica (per UTF-8 il BOM viene scritto solo se previsto dall'oggetto Encoding).</param>
        ''' <param name="writeHeader">Se True scrive la riga di intestazione con i nomi delle colonne.</param>
        Public Shared Sub Write(view As DataView, columns As IList(Of DataColumn), filePath As String, delimiter As Char,
                                encoding As Encoding, writeHeader As Boolean)
            ' Si scrive prima su un file temporaneo e poi lo si sostituisce: in caso di errore l'originale resta intatto.
            Dim tempPath = filePath & ".tmp"
            Using writer As New StreamWriter(tempPath, False, encoding)
                writer.NewLine = CarriageReturn & LineFeed   ' CRLF, standard per i CSV
                If writeHeader Then
                    writer.WriteLine(String.Join(delimiter, columns.Select(Function(c) Quote(c.Caption, delimiter))))
                End If
                Dim formats = columns.Select(Function(c) CreateFormatter(c, delimiter)).ToArray()
                For Each rowView As DataRowView In view
                    Dim fields(columns.Count - 1) As String
                    For i = 0 To columns.Count - 1
                        fields(i) = Quote(formats(i)(rowView(columns(i).ColumnName)), delimiter)
                    Next
                    writer.WriteLine(String.Join(delimiter, fields))
                Next
            End Using
            Try
                If Not File.Exists(filePath) Then
                    File.Move(tempPath, filePath)
                Else
                    Try
                        File.Replace(tempPath, filePath, Nothing)
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is PlatformNotSupportedException
                        ' Alcuni percorsi (es. certe unità di rete) non supportano File.Replace.
                        File.Copy(tempPath, filePath, True)
                    End Try
                End If
            Finally
                If File.Exists(tempPath) Then File.Delete(tempPath)
            End Try
        End Sub

        ''' <summary>Codifica da usare per riscrivere un file letto con la codifica indicata.</summary>
        Public Shared Function GetEncodingForSave(original As Encoding, hasBom As Boolean) As Encoding
            If original Is Nothing Then Return New UTF8Encoding(True)
            If TypeOf original Is UTF8Encoding Then Return New UTF8Encoding(hasBom)
            Return original
        End Function

        Private Shared Function CreateFormatter(column As DataColumn, delimiter As Char) As Func(Of Object, String)
            Dim kind = ColumnMetadata.GetKind(column)
            Select Case kind
                Case ColumnKind.Decimal, ColumnKind.Integer
                    Dim style = ColumnMetadata.GetNumberStyle(column)
                    Dim decimalSeparator = If(style IsNot Nothing, style.DecimalSeparator, If(delimiter = ";"c, ","c, "."c))
                    Dim nfi = DirectCast(CultureInfo.InvariantCulture.NumberFormat.Clone(), NumberFormatInfo)
                    nfi.NumberDecimalSeparator = decimalSeparator.ToString()
                    If ColumnMetadata.UsesGrouping(column) AndAlso style IsNot Nothing Then
                        ' Mantiene il separatore delle migliaia come nel file originale (es. 1.234,50).
                        nfi.NumberGroupSeparator = style.GroupSeparator.ToString()
                        Return Function(v) If(IsNothingOrNull(v), String.Empty, FormatGrouped(v, nfi))
                    End If
                    Return Function(v) If(IsNothingOrNull(v), String.Empty, DirectCast(v, IFormattable).ToString(Nothing, nfi))
                Case ColumnKind.Date
                    ' Stesso formato del file originale; se manca (o non prevede l'ora ma ce n'è bisogno) si usa quello italiano.
                    Dim format = ColumnMetadata.GetDateFormat(column)
                    If format Is Nothing OrElse (ColumnMetadata.HasTime(column) AndAlso format.IndexOf("H"c) < 0) Then
                        format = If(ColumnMetadata.HasTime(column), "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy")
                    End If
                    Return Function(v) If(IsNothingOrNull(v), String.Empty, FormatDate(DirectCast(v, DateTime), format))
                Case Else
                    Return Function(v) If(IsNothingOrNull(v), String.Empty, Convert.ToString(v, CultureInfo.CurrentCulture))
            End Select
        End Function

        ''' <summary>Numero con separatore delle migliaia e lo stesso numero di decimali del valore (scala del Decimal).</summary>
        Private Shared Function FormatGrouped(value As Object, nfi As NumberFormatInfo) As String
            If TypeOf value Is Decimal Then
                Dim d = DirectCast(value, Decimal)
                Dim scale = (Decimal.GetBits(d)(3) >> 16) And &HFF
                Return d.ToString("N" & scale.ToString(CultureInfo.InvariantCulture), nfi)
            End If
            Return Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString("N0", nfi)
        End Function

        ''' <summary>Data nel formato della colonna; se il valore ha un'ora e il formato no, l'ora viene aggiunta.</summary>
        Private Shared Function FormatDate(value As DateTime, format As String) As String
            If value.TimeOfDay <> TimeSpan.Zero AndAlso format.IndexOf("H"c) < 0 Then format &= " HH:mm:ss"
            Return value.ToString(format, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function IsNothingOrNull(value As Object) As Boolean
            Return value Is Nothing OrElse TypeOf value Is DBNull
        End Function

        ''' <summary>Racchiude il campo tra virgolette solo se necessario.</summary>
        Public Shared Function Quote(value As String, delimiter As Char) As String
            If value Is Nothing Then Return String.Empty
            Dim needsQuotes = value.IndexOf(delimiter) >= 0 OrElse value.IndexOf(""""c) >= 0 OrElse
                              value.IndexOf(CarriageReturn) >= 0 OrElse value.IndexOf(LineFeed) >= 0 OrElse
                              (value.Length > 0 AndAlso (Char.IsWhiteSpace(value(0)) OrElse Char.IsWhiteSpace(value(value.Length - 1))))
            If Not needsQuotes Then Return value
            Return """" & value.Replace("""", """""") & """"
        End Function

    End Class

End Namespace
