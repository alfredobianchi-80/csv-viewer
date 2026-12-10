Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Text

Namespace Core

    ''' <summary>
    ''' Esporta le righe di una DataView in un file Excel (.xlsx) come tabella Excel
    ''' (intestazione, pulsanti di filtro, righe alternate). Numeri e date sono scritti come
    ''' valori veri, quindi in Excel si possono sommare, ordinare e filtrare.
    ''' Il file è generato direttamente nel formato Office Open XML, senza librerie esterne
    ''' né Excel installato.
    ''' </summary>
    Public NotInheritable Class XlsxTableWriter

        ''' <summary>Numero massimo di righe di un foglio Excel (intestazione compresa).</summary>
        Public Const MaxExcelRows As Integer = 1048576
        Private Const MaxCellTextLength As Integer = 32767
        Private Const MainNs As String = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
        Private Const RelNs As String = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
        Private Const PkgRelNs As String = "http://schemas.openxmlformats.org/package/2006/relationships"

        Private Sub New()
        End Sub

        ''' <param name="view">Righe da esportare, nell'ordine della vista.</param>
        ''' <param name="columns">Colonne da esportare, nell'ordine desiderato.</param>
        ''' <param name="filePath">File .xlsx di destinazione.</param>
        ''' <param name="sheetName">Nome del foglio (adattato alle regole di Excel).</param>
        ''' <param name="tableName">Nome della tabella Excel (adattato alle regole di Excel).</param>
        Public Shared Sub Write(view As DataView, columns As IList(Of DataColumn), filePath As String,
                                Optional sheetName As String = "Dati", Optional tableName As String = "Tabella1")
            If columns Is Nothing OrElse columns.Count = 0 Then Throw New InvalidOperationException("Nessuna colonna da esportare.")
            If view.Count + 1 > MaxExcelRows Then
                Throw New InvalidOperationException(String.Format(CultureInfo.CurrentCulture,
                    "Le righe da esportare ({0:N0}) superano il limite di un foglio Excel ({1:N0}). Applicare un filtro.",
                    view.Count, MaxExcelRows - 1))
            End If

            Dim headers = MakeHeaders(columns)
            Dim formats = BuildColumnFormats(view, columns)
            ' Una tabella Excel deve avere almeno una riga dati: se non ci sono righe se ne lascia una vuota.
            Dim lastRow = Math.Max(view.Count, 1) + 1
            Dim reference = "A1:" & ColumnLetter(columns.Count) & lastRow.ToString(CultureInfo.InvariantCulture)

            Dim tempPath = filePath & ".tmp"
            Try
                Using fs As New FileStream(tempPath, FileMode.Create, FileAccess.Write)
                    Using zip As New ZipArchive(fs, ZipArchiveMode.Create)
                        WriteEntry(zip, "[Content_Types].xml", ContentTypesXml())
                        WriteEntry(zip, "_rels/.rels", RootRelsXml())
                        WriteEntry(zip, "docProps/app.xml", AppXml())
                        WriteEntry(zip, "docProps/core.xml", CoreXml())
                        WriteEntry(zip, "xl/workbook.xml", WorkbookXml(CleanSheetName(sheetName)))
                        WriteEntry(zip, "xl/_rels/workbook.xml.rels", WorkbookRelsXml())
                        WriteEntry(zip, "xl/styles.xml", StylesXml(formats))
                        WriteEntry(zip, "xl/worksheets/_rels/sheet1.xml.rels", SheetRelsXml())
                        WriteEntry(zip, "xl/tables/table1.xml", TableXml(CleanTableName(tableName), reference, headers))
                        Dim entry = zip.CreateEntry("xl/worksheets/sheet1.xml", CompressionLevel.Optimal)
                        Using writer As New StreamWriter(entry.Open(), New UTF8Encoding(False))
                            WriteSheet(writer, view, columns, headers, formats, reference)
                        End Using
                    End Using
                End Using
                If File.Exists(filePath) Then File.Delete(filePath)
                File.Move(tempPath, filePath)
            Finally
                If File.Exists(tempPath) Then File.Delete(tempPath)
            End Try
        End Sub

#Region "Formati delle colonne"

        ''' <summary>Come scrivere i valori di una colonna: tipo di cella e indice di stile (in styles.xml).</summary>
        Private NotInheritable Class ColumnFormat
            Public Kind As ColumnKind
            ''' <summary>Indice in cellXfs (0 = Generale).</summary>
            Public StyleIndex As Integer
            ''' <summary>Codice di formato numerico personalizzato, oppure Nothing per un formato predefinito.</summary>
            Public FormatCode As String
            ''' <summary>Id del formato numerico (predefinito o personalizzato >= 164).</summary>
            Public NumFmtId As Integer
            Public Width As Double
        End Class

        Private Shared Function BuildColumnFormats(view As DataView, columns As IList(Of DataColumn)) As ColumnFormat()
            Dim result(columns.Count - 1) As ColumnFormat
            Dim nextCustomId = 164
            Dim nextStyle = 1
            Dim customIds As New Dictionary(Of String, Integer)()

            For i = 0 To columns.Count - 1
                Dim column = columns(i)
                Dim f As New ColumnFormat With {.Kind = ColumnMetadata.GetKind(column)}
                Select Case f.Kind
                    Case ColumnKind.Integer
                        f.NumFmtId = 0
                    Case ColumnKind.Decimal
                        Dim decimals = MaxDecimalPlaces(view, column.ColumnName)
                        f.FormatCode = If(decimals = 0, "#,##0", "#,##0." & New String("0"c, decimals))
                    Case ColumnKind.Date
                        If ColumnMetadata.HasTime(column) Then
                            f.FormatCode = "dd/mm/yyyy hh:mm:ss"
                        Else
                            f.NumFmtId = 14   ' data breve, mostrata secondo le impostazioni internazionali di Excel
                        End If
                End Select

                If f.FormatCode IsNot Nothing Then
                    Dim id As Integer
                    If Not customIds.TryGetValue(f.FormatCode, id) Then
                        id = nextCustomId
                        customIds.Add(f.FormatCode, id)
                        nextCustomId += 1
                    End If
                    f.NumFmtId = id
                End If
                If f.NumFmtId <> 0 Then
                    f.StyleIndex = nextStyle
                    nextStyle += 1
                End If
                f.Width = EstimateWidth(view, column, f.Kind)
                result(i) = f
            Next
            Return result
        End Function

        Private Shared Function MaxDecimalPlaces(view As DataView, columnName As String) As Integer
            Dim maxScale = 0
            For Each row As DataRowView In view
                Dim value = row(columnName)
                If TypeOf value Is Decimal Then
                    Dim scale = (Decimal.GetBits(DirectCast(value, Decimal))(3) >> 16) And &HFF
                    If scale > maxScale Then maxScale = scale
                End If
            Next
            Return Math.Min(maxScale, 10)
        End Function

        ''' <summary>Larghezza approssimativa della colonna, in caratteri (campionando le prime righe).</summary>
        Private Shared Function EstimateWidth(view As DataView, column As DataColumn, kind As ColumnKind) As Double
            Dim maxLength = column.Caption.Length + 3   ' spazio per il pulsante del filtro
            Dim sample = Math.Min(view.Count, 500)
            For i = 0 To sample - 1
                Dim value = view(i)(column.ColumnName)
                If value Is Nothing OrElse TypeOf value Is DBNull Then Continue For
                Dim length As Integer
                Select Case kind
                    Case ColumnKind.Date : length = If(ColumnMetadata.HasTime(column), 19, 10)
                    Case ColumnKind.Decimal, ColumnKind.Integer : length = CType(value, IFormattable).ToString("#,##0.##########", CultureInfo.CurrentCulture).Length
                    Case Else : length = value.ToString().Length
                End Select
                If length > maxLength Then maxLength = length
            Next
            Return Math.Min(Math.Max(maxLength + 1.5, 8), 70)
        End Function

#End Region

#Region "Foglio di lavoro"

        Private Shared Sub WriteSheet(writer As TextWriter, view As DataView, columns As IList(Of DataColumn),
                                      headers As String(), formats As ColumnFormat(), reference As String)
            writer.Write("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
            writer.Write("<worksheet xmlns=""" & MainNs & """ xmlns:r=""" & RelNs & """>")
            writer.Write("<dimension ref=""" & reference & """/>")
            ' Riga di intestazione bloccata durante lo scorrimento.
            writer.Write("<sheetViews><sheetView tabSelected=""1"" workbookViewId=""0"">")
            writer.Write("<pane ySplit=""1"" topLeftCell=""A2"" activePane=""bottomLeft"" state=""frozen""/>")
            writer.Write("<selection pane=""bottomLeft"" activeCell=""A2"" sqref=""A2""/>")
            writer.Write("</sheetView></sheetViews>")
            writer.Write("<sheetFormatPr defaultRowHeight=""15""/>")
            writer.Write("<cols>")
            For i = 0 To columns.Count - 1
                Dim n = (i + 1).ToString(CultureInfo.InvariantCulture)
                writer.Write("<col min=""" & n & """ max=""" & n & """ width=""" &
                             formats(i).Width.ToString("0.##", CultureInfo.InvariantCulture) & """ customWidth=""1""/>")
            Next
            writer.Write("</cols>")
            writer.Write("<sheetData>")

            writer.Write("<row r=""1"">")
            For i = 0 To columns.Count - 1
                WriteTextCell(writer, ColumnLetter(i + 1) & "1", headers(i), 0)
            Next
            writer.Write("</row>")

            Dim letters = Enumerable.Range(1, columns.Count).Select(Function(n) ColumnLetter(n)).ToArray()
            Dim rowNumber = 1
            For Each rowView As DataRowView In view
                rowNumber += 1
                Dim r = rowNumber.ToString(CultureInfo.InvariantCulture)
                writer.Write("<row r=""" & r & """>")
                For i = 0 To columns.Count - 1
                    Dim value = rowView(columns(i).ColumnName)
                    If value Is Nothing OrElse TypeOf value Is DBNull Then Continue For
                    Dim cellRef = letters(i) & r
                    Dim f = formats(i)
                    Select Case f.Kind
                        Case ColumnKind.Integer, ColumnKind.Decimal
                            WriteNumberCell(writer, cellRef, Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture), f.StyleIndex)
                        Case ColumnKind.Date
                            WriteNumberCell(writer, cellRef, DirectCast(value, DateTime).ToOADate().ToString("R", CultureInfo.InvariantCulture), f.StyleIndex)
                        Case Else
                            Dim text = Convert.ToString(value, CultureInfo.CurrentCulture)
                            If text.Length > 0 Then WriteTextCell(writer, cellRef, text, 0)
                    End Select
                Next
                writer.Write("</row>")
            Next

            writer.Write("</sheetData>")
            writer.Write("<pageMargins left=""0.7"" right=""0.7"" top=""0.75"" bottom=""0.75"" header=""0.3"" footer=""0.3""/>")
            writer.Write("<tableParts count=""1""><tablePart r:id=""rId1""/></tableParts>")
            writer.Write("</worksheet>")
        End Sub

        Private Shared Sub WriteTextCell(writer As TextWriter, cellRef As String, text As String, styleIndex As Integer)
            If text.Length > MaxCellTextLength Then text = text.Substring(0, MaxCellTextLength)
            writer.Write("<c r=""" & cellRef & """ t=""inlineStr""" & StyleAttribute(styleIndex) & "><is><t xml:space=""preserve"">")
            writer.Write(EscapeXml(text))
            writer.Write("</t></is></c>")
        End Sub

        Private Shared Sub WriteNumberCell(writer As TextWriter, cellRef As String, invariantNumber As String, styleIndex As Integer)
            writer.Write("<c r=""" & cellRef & """" & StyleAttribute(styleIndex) & "><v>" & invariantNumber & "</v></c>")
        End Sub

        Private Shared Function StyleAttribute(styleIndex As Integer) As String
            Return If(styleIndex = 0, String.Empty, " s=""" & styleIndex.ToString(CultureInfo.InvariantCulture) & """")
        End Function

#End Region

#Region "Altre parti del pacchetto"

        Private Shared Sub WriteEntry(zip As ZipArchive, name As String, content As String)
            Dim entry = zip.CreateEntry(name, CompressionLevel.Optimal)
            Using writer As New StreamWriter(entry.Open(), New UTF8Encoding(False))
                writer.Write(content)
            End Using
        End Sub

        Private Shared Function ContentTypesXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">" &
                "<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>" &
                "<Default Extension=""xml"" ContentType=""application/xml""/>" &
                "<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>" &
                "<Override PartName=""/xl/worksheets/sheet1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>" &
                "<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>" &
                "<Override PartName=""/xl/tables/table1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.table+xml""/>" &
                "<Override PartName=""/docProps/core.xml"" ContentType=""application/vnd.openxmlformats-package.core-properties+xml""/>" &
                "<Override PartName=""/docProps/app.xml"" ContentType=""application/vnd.openxmlformats-officedocument.extended-properties+xml""/>" &
                "</Types>"
        End Function

        Private Shared Function RootRelsXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Relationships xmlns=""" & PkgRelNs & """>" &
                "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>" &
                "<Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties"" Target=""docProps/core.xml""/>" &
                "<Relationship Id=""rId3"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties"" Target=""docProps/app.xml""/>" &
                "</Relationships>"
        End Function

        Private Shared Function AppXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Properties xmlns=""http://schemas.openxmlformats.org/officeDocument/2006/extended-properties"">" &
                "<Application>Visualizzatore CSV</Application></Properties>"
        End Function

        Private Shared Function CoreXml() As String
            Dim now = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<cp:coreProperties xmlns:cp=""http://schemas.openxmlformats.org/package/2006/metadata/core-properties"" " &
                "xmlns:dc=""http://purl.org/dc/elements/1.1/"" xmlns:dcterms=""http://purl.org/dc/terms/"" " &
                "xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"">" &
                "<dc:creator>Visualizzatore CSV</dc:creator>" &
                "<dcterms:created xsi:type=""dcterms:W3CDTF"">" & now & "</dcterms:created>" &
                "<dcterms:modified xsi:type=""dcterms:W3CDTF"">" & now & "</dcterms:modified>" &
                "</cp:coreProperties>"
        End Function

        Private Shared Function WorkbookXml(sheetName As String) As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<workbook xmlns=""" & MainNs & """ xmlns:r=""" & RelNs & """>" &
                "<bookViews><workbookView/></bookViews>" &
                "<sheets><sheet name=""" & EscapeXml(sheetName) & """ sheetId=""1"" r:id=""rId1""/></sheets>" &
                "</workbook>"
        End Function

        Private Shared Function WorkbookRelsXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Relationships xmlns=""" & PkgRelNs & """>" &
                "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet1.xml""/>" &
                "<Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/>" &
                "</Relationships>"
        End Function

        Private Shared Function SheetRelsXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Relationships xmlns=""" & PkgRelNs & """>" &
                "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/table"" Target=""../tables/table1.xml""/>" &
                "</Relationships>"
        End Function

        Private Shared Function StylesXml(formats As ColumnFormat()) As String
            Dim sb As New StringBuilder()
            sb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
            sb.Append("<styleSheet xmlns=""").Append(MainNs).Append(""">")

            Dim custom = formats.Where(Function(f) f.FormatCode IsNot Nothing).
                                 GroupBy(Function(f) f.NumFmtId).Select(Function(g) g.First()).ToList()
            If custom.Count > 0 Then
                sb.Append("<numFmts count=""").Append(custom.Count).Append(""">")
                For Each f In custom
                    sb.Append("<numFmt numFmtId=""").Append(f.NumFmtId).Append(""" formatCode=""").Append(EscapeXml(f.FormatCode)).Append("""/>")
                Next
                sb.Append("</numFmts>")
            End If

            sb.Append("<fonts count=""1""><font><sz val=""11""/><color theme=""1""/><name val=""Calibri""/><family val=""2""/><scheme val=""minor""/></font></fonts>")
            sb.Append("<fills count=""2""><fill><patternFill patternType=""none""/></fill><fill><patternFill patternType=""gray125""/></fill></fills>")
            sb.Append("<borders count=""1""><border><left/><right/><top/><bottom/><diagonal/></border></borders>")
            sb.Append("<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>")

            ' Uno stile per ogni colonna con formato numerico (nell'ordine di StyleIndex).
            Dim styled = formats.Where(Function(f) f.StyleIndex > 0).OrderBy(Function(f) f.StyleIndex).ToList()
            sb.Append("<cellXfs count=""").Append(styled.Count + 1).Append(""">")
            sb.Append("<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>")
            For Each f In styled
                sb.Append("<xf numFmtId=""").Append(f.NumFmtId).Append(""" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1""/>")
            Next
            sb.Append("</cellXfs>")
            sb.Append("<cellStyles count=""1""><cellStyle name=""Normal"" xfId=""0"" builtinId=""0""/></cellStyles>")
            sb.Append("<dxfs count=""0""/>")
            sb.Append("<tableStyles count=""0"" defaultTableStyle=""TableStyleMedium2"" defaultPivotStyle=""PivotStyleLight16""/>")
            sb.Append("</styleSheet>")
            Return sb.ToString()
        End Function

        Private Shared Function TableXml(tableName As String, reference As String, headers As String()) As String
            Dim sb As New StringBuilder()
            sb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
            sb.Append("<table xmlns=""").Append(MainNs).Append(""" id=""1"" name=""").Append(tableName).
               Append(""" displayName=""").Append(tableName).Append(""" ref=""").Append(reference).Append(""" totalsRowShown=""0"">")
            sb.Append("<autoFilter ref=""").Append(reference).Append("""/>")
            sb.Append("<tableColumns count=""").Append(headers.Length).Append(""">")
            For i = 0 To headers.Length - 1
                sb.Append("<tableColumn id=""").Append(i + 1).Append(""" name=""").Append(EscapeXml(headers(i))).Append("""/>")
            Next
            sb.Append("</tableColumns>")
            sb.Append("<tableStyleInfo name=""TableStyleMedium2"" showFirstColumn=""0"" showLastColumn=""0"" showRowStripes=""1"" showColumnStripes=""0""/>")
            sb.Append("</table>")
            Return sb.ToString()
        End Function

#End Region

#Region "Utilità"

        ''' <summary>
        ''' Intestazioni valide per una tabella Excel: testo su una riga, non vuote e uniche
        ''' (Excel non distingue maiuscole e minuscole).
        ''' </summary>
        Private Shared Function MakeHeaders(columns As IList(Of DataColumn)) As String()
            Dim result(columns.Count - 1) As String
            Dim used As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For i = 0 To columns.Count - 1
                Dim name = If(columns(i).Caption, String.Empty).Replace(ChrW(13), " "c).Replace(ChrW(10), " "c).Trim()
                If name.Length = 0 Then name = "Colonna " & (i + 1).ToString(CultureInfo.InvariantCulture)
                If name.Length > 255 Then name = name.Substring(0, 255)
                Dim unique = name
                Dim suffix = 2
                While used.Contains(unique)
                    unique = name & suffix.ToString(CultureInfo.InvariantCulture)
                    suffix += 1
                End While
                used.Add(unique)
                result(i) = unique
            Next
            Return result
        End Function

        ''' <summary>Lettera di colonna Excel: 1 = A, 27 = AA...</summary>
        Public Shared Function ColumnLetter(columnNumber As Integer) As String
            Dim result = String.Empty
            Dim n = columnNumber
            While n > 0
                Dim remainder = (n - 1) Mod 26
                result = ChrW(AscW("A"c) + remainder) & result
                n = (n - 1) \ 26
            End While
            Return result
        End Function

        ''' <summary>Nome del foglio: massimo 31 caratteri, senza \ / ? * [ ] :</summary>
        Private Shared Function CleanSheetName(name As String) As String
            Dim sb As New StringBuilder()
            For Each ch In If(name, String.Empty)
                If "\/?*[]:".IndexOf(ch) < 0 Then sb.Append(ch)
            Next
            Dim result = sb.ToString().Trim().Trim("'"c)
            If result.Length = 0 Then result = "Dati"
            If result.Length > 31 Then result = result.Substring(0, 31)
            Return result
        End Function

        ''' <summary>Nome della tabella: solo lettere, cifre e "_", deve iniziare con una lettera.</summary>
        Private Shared Function CleanTableName(name As String) As String
            Dim sb As New StringBuilder()
            For Each ch In If(name, String.Empty)
                If Char.IsLetterOrDigit(ch) OrElse ch = "_"c Then sb.Append(ch)
            Next
            Dim result = sb.ToString()
            If result.Length = 0 OrElse Not Char.IsLetter(result(0)) Then result = "Tabella" & result
            ' Evita nomi che Excel confonderebbe con riferimenti di cella (es. "A1", "R1C1").
            If System.Text.RegularExpressions.Regex.IsMatch(result, "^([A-Za-z]{1,3}\d+|[RrCc]\d*)$") Then result = "T_" & result
            If result.Length > 255 Then result = result.Substring(0, 255)
            Return result
        End Function

        ''' <summary>Escape XML ed eliminazione dei caratteri di controllo non ammessi in XML.</summary>
        Private Shared Function EscapeXml(text As String) As String
            Dim sb As New StringBuilder(text.Length + 16)
            For Each ch In text
                Select Case ch
                    Case "&"c : sb.Append("&amp;")
                    Case "<"c : sb.Append("&lt;")
                    Case ">"c : sb.Append("&gt;")
                    Case """"c : sb.Append("&quot;")
                    Case Else
                        If ch >= " "c OrElse ch = ChrW(9) OrElse ch = ChrW(10) OrElse ch = ChrW(13) Then sb.Append(ch)
                End Select
            Next
            Return sb.ToString()
        End Function

#End Region

    End Class

End Namespace
