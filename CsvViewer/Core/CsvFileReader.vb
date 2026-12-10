Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.Text

Namespace Core

    ''' <summary>
    ''' Lettura di file CSV (separatore ";" o ",") secondo RFC 4180:
    ''' campi tra virgolette, virgolette raddoppiate, a capo all'interno dei campi.
    ''' Rileva automaticamente separatore, codifica e tipo delle colonne.
    ''' </summary>
    Public NotInheritable Class CsvFileReader

        Private Const DelimiterSampleLines As Integer = 50
        Private Const CarriageReturn As Char = ChrW(13)
        Private Const LineFeed As Char = ChrW(10)

        Private Sub New()
        End Sub

#Region "API pubblica"

        ''' <summary>Legge un file CSV da disco.</summary>
        Public Shared Function Load(filePath As String, options As CsvOptions) As CsvLoadResult
            If String.IsNullOrEmpty(filePath) Then Throw New ArgumentNullException(NameOf(filePath))

            Dim bytes As Byte()
            ' FileShare.ReadWrite: permette di leggere anche file aperti in Excel.
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Using ms As New MemoryStream()
                    fs.CopyTo(ms)
                    bytes = ms.ToArray()
                End Using
            End Using

            Dim result = LoadFromBytes(bytes, options)
            result.FilePath = filePath
            result.Table.TableName = Path.GetFileNameWithoutExtension(filePath)
            Return result
        End Function

        ''' <summary>Legge un CSV dal contenuto binario (decodifica compresa).</summary>
        Public Shared Function LoadFromBytes(bytes As Byte(), options As CsvOptions) As CsvLoadResult
            If bytes Is Nothing Then bytes = New Byte() {}
            If options Is Nothing Then options = New CsvOptions()
            Dim bomLength As Integer
            Dim enc = ResolveEncoding(bytes, options.Encoding, bomLength)
            Dim text = enc.GetString(bytes, bomLength, bytes.Length - bomLength)
            Dim result = LoadFromText(text, options)
            result.Encoding = enc
            result.HasBom = bomLength > 0
            Return result
        End Function

        ''' <summary>Legge un CSV da una stringa già decodificata.</summary>
        Public Shared Function LoadFromText(text As String, options As CsvOptions) As CsvLoadResult
            If options Is Nothing Then options = New CsvOptions()
            If text Is Nothing Then text = String.Empty
            If text.Length > 0 AndAlso text(0) = ChrW(&HFEFF) Then text = text.Substring(1)

            Dim delimiter = ResolveDelimiter(text, options.Delimiter)
            Dim records = Parse(text, delimiter)
            Dim irregular As Integer
            Dim table = BuildTable(records, options, delimiter, irregular)

            Return New CsvLoadResult With {
                .Table = table,
                .Delimiter = delimiter,
                .IrregularRows = irregular
            }
        End Function

        ''' <summary>
        ''' Rileva il separatore analizzando le prime righe: vince quello presente
        ''' con lo stesso numero di occorrenze nel maggior numero di righe.
        ''' A parità vince il punto e virgola.
        ''' </summary>
        Public Shared Function DetectDelimiter(text As String) As Char
            Dim candidates = New Char() {";"c, ","c}
            Dim lineCounts As New List(Of Integer())()
            Dim current = New Integer(candidates.Length - 1) {}
            Dim inQuotes = False
            Dim lineHasContent = False

            For i = 0 To text.Length - 1
                If lineCounts.Count >= DelimiterSampleLines Then Exit For
                Dim ch = text(i)
                If ch = """"c Then
                    inQuotes = Not inQuotes
                    lineHasContent = True
                ElseIf inQuotes Then
                    Continue For
                ElseIf ch = CarriageReturn OrElse ch = LineFeed Then
                    If lineHasContent Then
                        lineCounts.Add(current)
                        current = New Integer(candidates.Length - 1) {}
                    End If
                    lineHasContent = False
                Else
                    For k = 0 To candidates.Length - 1
                        If ch = candidates(k) Then current(k) += 1
                    Next
                    If Not Char.IsWhiteSpace(ch) Then lineHasContent = True
                End If
            Next
            If lineHasContent Then lineCounts.Add(current)
            If lineCounts.Count = 0 Then Return ";"c

            Dim best = candidates(0)
            Dim bestScore = 0
            For k = 0 To candidates.Length - 1
                Dim index = k
                Dim nonZero = lineCounts.Select(Function(counts) counts(index)).Where(Function(v) v > 0).ToList()
                If nonZero.Count = 0 Then Continue For
                Dim mostFrequent = nonZero.GroupBy(Function(v) v).
                                           OrderByDescending(Function(g) g.Count()).
                                           ThenByDescending(Function(g) g.Key).
                                           First().Key
                Dim score = lineCounts.Where(Function(counts) counts(index) = mostFrequent).Count()
                If score > bestScore Then
                    bestScore = score
                    best = candidates(k)
                End If
            Next
            Return best
        End Function

        ''' <summary>Suddivide il testo in record e campi (RFC 4180). Le righe vuote vengono ignorate.</summary>
        Public Shared Function Parse(text As String, delimiter As Char) As List(Of String())
            Dim records As New List(Of String())()
            Dim fields As New List(Of String)()
            Dim sb As New StringBuilder()
            Dim inQuotes = False
            Dim fieldWasQuoted = False
            Dim i = 0
            Dim n = text.Length

            While i < n
                Dim ch = text(i)
                If inQuotes Then
                    If ch = """"c Then
                        If i + 1 < n AndAlso text(i + 1) = """"c Then
                            sb.Append(""""c)
                            i += 1
                        Else
                            inQuotes = False
                        End If
                    Else
                        sb.Append(ch)
                    End If
                ElseIf ch = """"c AndAlso sb.ToString().Trim().Length = 0 AndAlso Not fieldWasQuoted Then
                    ' Virgolette di apertura (eventuali spazi prima vengono scartati).
                    sb.Clear()
                    inQuotes = True
                    fieldWasQuoted = True
                ElseIf ch = delimiter Then
                    fields.Add(sb.ToString())
                    sb.Clear()
                    fieldWasQuoted = False
                ElseIf ch = CarriageReturn OrElse ch = LineFeed Then
                    fields.Add(sb.ToString())
                    sb.Clear()
                    fieldWasQuoted = False
                    AddRecord(records, fields)
                    If ch = CarriageReturn AndAlso i + 1 < n AndAlso text(i + 1) = LineFeed Then i += 1
                Else
                    sb.Append(ch)
                End If
                i += 1
            End While

            If sb.Length > 0 OrElse fields.Count > 0 OrElse fieldWasQuoted Then
                fields.Add(sb.ToString())
                AddRecord(records, fields)
            End If
            Return records
        End Function

#End Region

#Region "Codifica e separatore"

        Private Shared Function ResolveDelimiter(text As String, mode As DelimiterMode) As Char
            Select Case mode
                Case DelimiterMode.Semicolon : Return ";"c
                Case DelimiterMode.Comma : Return ","c
                Case Else : Return DetectDelimiter(text)
            End Select
        End Function

        Private Shared Function ResolveEncoding(bytes As Byte(), mode As EncodingMode, ByRef bomLength As Integer) As Encoding
            Dim bomEncoding = DetectBom(bytes, bomLength)

            Select Case mode
                Case EncodingMode.Utf8
                    If Not TypeOf bomEncoding Is UTF8Encoding Then bomLength = 0
                    Return New UTF8Encoding(False)
                Case EncodingMode.Windows1252
                    bomLength = 0
                    Return Encoding.GetEncoding(1252)
            End Select

            If bomEncoding IsNot Nothing Then Return bomEncoding
            Try
                Dim strictUtf8 As New UTF8Encoding(False, True)
                strictUtf8.GetCharCount(bytes)
                Return New UTF8Encoding(False)
            Catch ex As DecoderFallbackException
                ' Non è UTF-8 valido: tipico file ANSI salvato da Excel.
                Return Encoding.GetEncoding(1252)
            End Try
        End Function

        Private Shared Function DetectBom(bytes As Byte(), ByRef bomLength As Integer) As Encoding
            bomLength = 0
            If bytes.Length >= 3 AndAlso bytes(0) = &HEF AndAlso bytes(1) = &HBB AndAlso bytes(2) = &HBF Then
                bomLength = 3
                Return New UTF8Encoding(False)
            End If
            If bytes.Length >= 2 AndAlso bytes(0) = &HFF AndAlso bytes(1) = &HFE Then
                bomLength = 2
                Return Encoding.Unicode
            End If
            If bytes.Length >= 2 AndAlso bytes(0) = &HFE AndAlso bytes(1) = &HFF Then
                bomLength = 2
                Return Encoding.BigEndianUnicode
            End If
            Return Nothing
        End Function

#End Region

#Region "Costruzione della tabella"

        Private Shared Sub AddRecord(records As List(Of String()), fields As List(Of String))
            ' Una riga vuota produce un solo campo vuoto: la ignoriamo.
            Dim isBlank = fields.Count = 1 AndAlso fields(0).Trim().Length = 0
            If Not isBlank Then records.Add(fields.ToArray())
            fields.Clear()
        End Sub

        Private Shared Function BuildTable(records As List(Of String()), options As CsvOptions,
                                           delimiter As Char, ByRef irregularRows As Integer) As DataTable
            Dim table As New DataTable() With {.Locale = CultureInfo.CurrentCulture}
            irregularRows = 0
            If records.Count = 0 Then Return table

            Dim headers As String() = Nothing
            Dim dataStart = 0
            If options.HasHeader Then
                headers = records(0)
                dataStart = 1
            End If

            Dim expectedFields = If(headers IsNot Nothing, headers.Length, records(0).Length)
            Dim columnCount = expectedFields
            For r = dataStart To records.Count - 1
                Dim length = records(r).Length
                If length <> expectedFields Then irregularRows += 1
                If length > columnCount Then columnCount = length
            Next

            Dim captions = MakeCaptions(headers, columnCount)
            Dim infos(columnCount - 1) As ColumnTypeInfo

            For c = 0 To columnCount - 1
                infos(c) = If(options.InferTypes, InferColumnType(records, dataStart, c, delimiter), ColumnTypeInfo.TextInfo)
                ' Nome tecnico neutro ("c0", "c1"...) per evitare problemi con caratteri speciali
                ' nelle espressioni di filtro/ordinamento; l'intestazione originale va in Caption.
                Dim column As New DataColumn("c" & c.ToString(CultureInfo.InvariantCulture), infos(c).DataType) With {
                    .Caption = captions(c)
                }
                column.ExtendedProperties(ColumnMetadata.KindKey) = infos(c).Kind
                column.ExtendedProperties(ColumnMetadata.HasTimeKey) = infos(c).HasTime
                column.ExtendedProperties(ColumnMetadata.UsesGroupingKey) = infos(c).UsesGrouping
                If infos(c).DateFormat IsNot Nothing Then column.ExtendedProperties(ColumnMetadata.DateFormatKey) = infos(c).DateFormat
                If infos(c).Style IsNot Nothing Then column.ExtendedProperties(ColumnMetadata.NumberStyleKey) = infos(c).Style
                table.Columns.Add(column)
            Next

            table.BeginLoadData()
            For r = dataStart To records.Count - 1
                Dim record = records(r)
                Dim values(columnCount - 1) As Object
                For c = 0 To columnCount - 1
                    Dim raw = If(c < record.Length, record(c).Trim(), String.Empty)
                    values(c) = ConvertValue(raw, infos(c))
                Next
                table.Rows.Add(values)
            Next
            table.EndLoadData()
            table.AcceptChanges()
            Return table
        End Function

        Private Shared Function MakeCaptions(headers As String(), columnCount As Integer) As String()
            Dim captions(columnCount - 1) As String
            Dim used As New HashSet(Of String)(StringComparer.CurrentCultureIgnoreCase)
            For i = 0 To columnCount - 1
                Dim name = If(headers IsNot Nothing AndAlso i < headers.Length, headers(i).Trim(), String.Empty)
                If name.Length = 0 Then name = "Colonna " & (i + 1).ToString(CultureInfo.InvariantCulture)
                Dim unique = name
                Dim suffix = 2
                While used.Contains(unique)
                    unique = name & " (" & suffix.ToString(CultureInfo.InvariantCulture) & ")"
                    suffix += 1
                End While
                used.Add(unique)
                captions(i) = unique
            Next
            Return captions
        End Function

        Private Shared Function InferColumnType(records As List(Of String()), dataStart As Integer,
                                                columnIndex As Integer, delimiter As Char) As ColumnTypeInfo
            Dim values As New List(Of String)()
            For r = dataStart To records.Count - 1
                Dim record = records(r)
                If columnIndex < record.Length Then
                    Dim v = record(columnIndex).Trim()
                    If v.Length > 0 Then values.Add(v)
                End If
            Next
            If values.Count = 0 Then Return ColumnTypeInfo.TextInfo

            ' Con il punto e virgola i numeri sono quasi sempre in formato italiano (1.234,56).
            Dim styles = If(delimiter = ";"c,
                            {NumberFormatStyle.CommaDecimal, NumberFormatStyle.DotDecimal},
                            {NumberFormatStyle.DotDecimal, NumberFormatStyle.CommaDecimal})

            For Each style In styles
                Dim allNumbers = True
                Dim anyDecimal = False
                Dim anyGrouping = False
                Dim fitsLong = True
                For Each v In values
                    Dim number As Decimal
                    Dim hasDecimal As Boolean
                    If Not style.TryParse(v, number, hasDecimal) Then
                        allNumbers = False
                        Exit For
                    End If
                    If hasDecimal Then anyDecimal = True
                    If v.IndexOf(style.GroupSeparator) >= 0 Then anyGrouping = True
                    If number > Long.MaxValue OrElse number < Long.MinValue Then fitsLong = False
                Next
                If allNumbers Then
                    Dim kind = If(anyDecimal OrElse Not fitsLong, ColumnKind.Decimal, ColumnKind.Integer)
                    Return New ColumnTypeInfo(kind, style, False, anyGrouping)
                End If
            Next

            Dim allDates = True
            Dim anyTime = False
            Dim firstFormat As String = Nothing
            For Each v In values
                Dim d As DateTime
                Dim format As String = Nothing
                If Not DateParser.TryParse(v, d, format) Then
                    allDates = False
                    Exit For
                End If
                If firstFormat Is Nothing Then firstFormat = format
                If d.TimeOfDay <> TimeSpan.Zero Then anyTime = True
            Next
            If allDates Then Return New ColumnTypeInfo(ColumnKind.Date, Nothing, anyTime, False) With {.DateFormat = firstFormat}

            Return ColumnTypeInfo.TextInfo
        End Function

        Private Shared Function ConvertValue(raw As String, info As ColumnTypeInfo) As Object
            If raw.Length = 0 Then
                Return If(info.Kind = ColumnKind.Text, CObj(String.Empty), DBNull.Value)
            End If
            Select Case info.Kind
                Case ColumnKind.Integer, ColumnKind.Decimal
                    Dim number As Decimal
                    Dim hasDecimal As Boolean
                    If Not info.Style.TryParse(raw, number, hasDecimal) Then Return DBNull.Value
                    If info.Kind = ColumnKind.Integer Then Return CLng(number)
                    Return number
                Case ColumnKind.Date
                    Dim d As DateTime
                    If DateParser.TryParse(raw, d) Then Return d
                    Return DBNull.Value
                Case Else
                    Return raw
            End Select
        End Function

        ''' <summary>Tipo rilevato per una colonna.</summary>
        Private NotInheritable Class ColumnTypeInfo
            Public Shared ReadOnly TextInfo As New ColumnTypeInfo(ColumnKind.Text, Nothing, False, False)

            Public ReadOnly Property Kind As ColumnKind
            Public ReadOnly Property Style As NumberFormatStyle
            Public ReadOnly Property HasTime As Boolean
            Public ReadOnly Property UsesGrouping As Boolean
            ''' <summary>Formato del primo valore della colonna (solo per le date).</summary>
            Public Property DateFormat As String

            Public Sub New(kind As ColumnKind, style As NumberFormatStyle, hasTime As Boolean, usesGrouping As Boolean)
                Me.Kind = kind
                Me.Style = style
                Me.HasTime = hasTime
                Me.UsesGrouping = usesGrouping
            End Sub

            Public ReadOnly Property DataType As Type
                Get
                    Select Case Kind
                        Case ColumnKind.Integer : Return GetType(Long)
                        Case ColumnKind.Decimal : Return GetType(Decimal)
                        Case ColumnKind.Date : Return GetType(DateTime)
                        Case Else : Return GetType(String)
                    End Select
                End Get
            End Property
        End Class

#End Region

    End Class

End Namespace
