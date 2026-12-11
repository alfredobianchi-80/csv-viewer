Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.Reflection
Imports System.Windows.Forms.DataVisualization.Charting
Imports CsvViewer.Core

''' <summary>
''' Finestra principale: carica un CSV, lo mostra in tabella (con ordinamenti e filtri)
''' e in forma di grafico. La logica di lettura/filtro/aggregazione è nelle classi
''' della cartella Core; qui c'è solo la gestione dell'interfaccia.
''' </summary>
Public Class MainForm

#Region "Stato"

    ''' <summary>Colonna di ordinamento (l'ordine nella lista è la priorità).</summary>
    Private NotInheritable Class SortItem
        Public Property ColumnName As String
        Public Property Descending As Boolean
    End Class

    Private _table As DataTable
    Private _view As DataView
    Private _lastResult As CsvLoadResult
    ''' <summary>Opzioni usate per l'ultimo caricamento riuscito.</summary>
    Private _loadedOptions As CsvOptions
    Private _currentFile As String
    Private ReadOnly _filters As New BindingList(Of FilterCondition)()
    Private ReadOnly _sortItems As New List(Of SortItem)()
    Private _isLoading As Boolean
    ''' <summary>
    ''' Ignora gli eventi dei controlli mentre vengono valorizzati da codice.
    ''' Vale True fino alla fine di MainForm_Load, perché InitializeComponent
    ''' fa già scattare alcuni eventi (es. CheckedChanged) prima che il form sia pronto.
    ''' </summary>
    Private _suppressEvents As Boolean = True
    Private _chartDirty As Boolean = True

#End Region

#Region "Avvio e inizializzazione"

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InitComboSelections()
        Finally
            _suppressEvents = False
        End Try

        EnableDoubleBuffering(dgvData)
        lstFilters.DataSource = _filters
        LoadRecentFiles()
        UpdateUiState()
        UpdateStatus()
    End Sub

    Private Sub MainForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' Apertura da riga di comando / "Apri con..." / trascinamento sull'eseguibile.
        Dim args = Environment.GetCommandLineArgs()
        If args.Length > 1 AndAlso File.Exists(args(1)) Then LoadFile(args(1))
    End Sub

    ' Le voci delle ComboBox "fisse" sono definite nella finestra di progettazione
    ' (proprietà Items). La voce in posizione N corrisponde al valore N dell'enum
    ' indicato qui sotto, oppure all'elemento N di ChartTypeValues: se si aggiungono
    ' o riordinano voci nel designer, aggiornare l'enum o l'array nello stesso ordine.
    '   tscboDelimiter    -> DelimiterMode
    '   tscboEncoding     -> EncodingMode
    '   cboFilterOperator -> FilterOperator
    '   cboAggregation    -> AggregationKind
    '   cboChartType      -> ChartTypeValues
    '   cboCombine        -> 0 = tutti i filtri (AND), 1 = almeno un filtro (OR)
    Private Shared ReadOnly ChartTypeValues As SeriesChartType() = {
        SeriesChartType.Column, SeriesChartType.Bar, SeriesChartType.Line, SeriesChartType.Spline,
        SeriesChartType.Area, SeriesChartType.Pie, SeriesChartType.Doughnut, SeriesChartType.Point}

    Private Sub InitComboSelections()
        CheckItemCount(tscboDelimiter.ComboBox, [Enum].GetValues(GetType(DelimiterMode)).Length)
        CheckItemCount(tscboEncoding.ComboBox, [Enum].GetValues(GetType(EncodingMode)).Length)
        CheckItemCount(cboFilterOperator, [Enum].GetValues(GetType(FilterOperator)).Length)
        CheckItemCount(cboAggregation, [Enum].GetValues(GetType(AggregationKind)).Length)
        CheckItemCount(cboChartType, ChartTypeValues.Length)
        CheckItemCount(cboCombine, 2)

        tscboDelimiter.SelectedIndex = 0
        tscboEncoding.SelectedIndex = 0
        cboFilterOperator.SelectedIndex = 0
        cboCombine.SelectedIndex = 0
        cboChartType.SelectedIndex = 0
        cboAggregation.SelectedIndex = 0
    End Sub

    ''' <summary>Segnala in debug se le voci impostate nel designer non corrispondono ai valori attesi.</summary>
    <Conditional("DEBUG")>
    Private Shared Sub CheckItemCount(combo As ComboBox, expected As Integer)
        Debug.Assert(combo.Items.Count = expected,
                     "La ComboBox " & combo.Name & " ha " & combo.Items.Count & " voci, ne sono attese " & expected &
                     ". Allineare le voci (proprietà Items nel designer) con i valori in MainForm.vb.")
    End Sub

    ''' <summary>Valore enum corrispondente alla voce selezionata (posizione N = valore N).</summary>
    Private Shared Function SelectedEnum(Of T As Structure)(combo As ComboBox, defaultValue As T) As T
        If combo.SelectedIndex < 0 OrElse Not [Enum].IsDefined(GetType(T), combo.SelectedIndex) Then Return defaultValue
        Return DirectCast([Enum].ToObject(GetType(T), combo.SelectedIndex), T)
    End Function

    Private Function SelectedChartType() As SeriesChartType
        Dim index = cboChartType.SelectedIndex
        Return If(index >= 0 AndAlso index < ChartTypeValues.Length, ChartTypeValues(index), SeriesChartType.Column)
    End Function

    ''' <summary>Riduce lo sfarfallio della griglia con molte righe (proprietà protetta, impostata via reflection).</summary>
    Private Shared Sub EnableDoubleBuffering(control As Control)
        Dim prop = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
        prop?.SetValue(control, True, Nothing)
    End Sub

#End Region

#Region "Caricamento file"

    Private Function GetCsvOptions() As CsvOptions
        Return New CsvOptions With {
            .Delimiter = SelectedEnum(tscboDelimiter.ComboBox, DelimiterMode.Automatic),
            .Encoding = SelectedEnum(tscboEncoding.ComboBox, EncodingMode.Automatic),
            .HasHeader = tsbHeader.Checked,
            .InferTypes = tsbInferTypes.Checked
        }
    End Function

    ''' <summary>Carica il file in background mantenendo l'interfaccia reattiva.</summary>
    Private Async Sub LoadFile(filePath As String)
        If _isLoading OrElse String.IsNullOrEmpty(filePath) Then Return
        _isLoading = True
        Dim options = GetCsvOptions()
        SetBusy(True)
        tsslFile.Text = "Caricamento di " & Path.GetFileName(filePath) & " in corso..."
        Try
            Dim result = Await Task.Run(Function() CsvFileReader.Load(filePath, options))
            _loadedOptions = options
            BindResult(result)
            AddRecentFile(filePath)
        Catch ex As Exception
            MessageBox.Show(Me, "Impossibile leggere il file:" & Environment.NewLine & Environment.NewLine & ex.Message,
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            If Not File.Exists(filePath) AndAlso _recentFiles.Remove(filePath) Then
                SaveRecentFiles()
                BuildRecentFilesMenu()
            End If
        Finally
            SetBusy(False)
            _isLoading = False
            UpdateUiState()
            UpdateStatus()
        End Try
    End Sub

    Private Sub BindResult(result As CsvLoadResult)
        Dim sameFile = _currentFile IsNot Nothing AndAlso
                       String.Equals(_currentFile, result.FilePath, StringComparison.OrdinalIgnoreCase)
        _lastResult = result
        _currentFile = result.FilePath
        DetachTableEvents(_table)
        _table = result.Table
        AttachTableEvents(_table)
        _isDirty = False
        _addHeaderOnSave = False
        RememberCaptions()
        _view = New DataView(_table)

        ' Ricaricando lo stesso file si mantengono filtri e ordinamenti ancora validi.
        If sameFile Then
            RemoveInvalidFiltersAndSort()
        Else
            _filters.Clear()
            _sortItems.Clear()
            _suppressEvents = True
            txtSearch.Clear()
            _suppressEvents = False
        End If

        dgvData.DataSource = Nothing
        dgvData.Columns.Clear()
        dgvData.DataSource = _view
        ConfigureGridColumns()
        _findMatches = Nothing
        PopulateColumnLists(sameFile)

        ApplyFilter(showErrors:=False)
        ApplySort()
        UpdateTitle()
        _chartDirty = True
        If tabMain.SelectedTab Is tabChart Then RefreshChartIfNeeded(force:=True)
    End Sub

    Private Sub RemoveInvalidFiltersAndSort()
        For i = _filters.Count - 1 To 0 Step -1
            Dim f = _filters(i)
            Dim col = _table.Columns(f.ColumnName)
            If col Is Nothing OrElse col.Caption <> f.ColumnCaption Then _filters.RemoveAt(i)
        Next
        _sortItems.RemoveAll(Function(s) Not _table.Columns.Contains(s.ColumnName))
    End Sub

    Private Sub ConfigureGridColumns()
        For Each gridColumn As DataGridViewColumn In dgvData.Columns
            Dim column = _table.Columns(gridColumn.DataPropertyName)
            If column Is Nothing Then Continue For
            gridColumn.HeaderText = column.Caption
            gridColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            gridColumn.ToolTipText = column.Caption & " (" & ColumnMetadata.GetKindLabel(column) & ")" & Environment.NewLine &
                                     "Clic: ordina  -  Ctrl+clic: aggiunge all'ordinamento su più colonne  -  Tasto destro: rinomina"
            Select Case ColumnMetadata.GetKind(column)
                Case ColumnKind.Integer
                    gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                Case ColumnKind.Decimal
                    gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                    gridColumn.DefaultCellStyle.Format = "N" & GetMaxDecimalPlaces(column).ToString(CultureInfo.InvariantCulture)
                Case ColumnKind.Date
                    gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    gridColumn.DefaultCellStyle.Format = If(ColumnMetadata.HasTime(column), "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy")
            End Select
        Next

        dgvData.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)
        For Each gridColumn As DataGridViewColumn In dgvData.Columns
            If gridColumn.Width > 350 Then gridColumn.Width = 350
            If gridColumn.Width < 60 Then gridColumn.Width = 60
        Next
    End Sub

    ''' <summary>Numero massimo di decimali scritti nel file per la colonna (es. "129,00" → 2), al massimo 10.</summary>
    Private Function GetMaxDecimalPlaces(column As DataColumn) As Integer
        Dim maxScale = 0
        For Each row As DataRow In _table.Rows
            Dim value = row(column)
            If TypeOf value Is Decimal Then
                Dim scale = (Decimal.GetBits(DirectCast(value, Decimal))(3) >> 16) And &HFF
                If scale > maxScale Then maxScale = scale
            End If
        Next
        Return Math.Min(maxScale, 10)
    End Function

    Private Sub PopulateColumnLists(keepSelection As Boolean)
        Dim previousFilterColumn = TryCast(cboFilterColumn.SelectedItem, ColumnItem)?.Name
        Dim previousX = TryCast(cboChartX.SelectedItem, ColumnItem)?.Name
        Dim previousY = clbChartY.CheckedItems.Cast(Of ColumnItem)().Select(Function(c) c.Name).ToList()

        _suppressEvents = True
        Try
            cboFilterColumn.Items.Clear()
            cboChartX.Items.Clear()
            clbChartY.Items.Clear()

            For Each column As DataColumn In _table.Columns
                Dim item As New ColumnItem(column.ColumnName, column.Caption)
                cboFilterColumn.Items.Add(item)
                cboChartX.Items.Add(item)
                If ColumnMetadata.IsNumeric(column) Then clbChartY.Items.Add(item)
            Next

            If keepSelection Then
                SelectColumnItem(cboFilterColumn, previousFilterColumn)
                SelectColumnItem(cboChartX, previousX)
                For i = 0 To clbChartY.Items.Count - 1
                    If previousY.Contains(DirectCast(clbChartY.Items(i), ColumnItem).Name) Then clbChartY.SetItemChecked(i, True)
                Next
            End If
            If cboFilterColumn.SelectedIndex < 0 AndAlso cboFilterColumn.Items.Count > 0 Then cboFilterColumn.SelectedIndex = 0
            If cboChartX.SelectedIndex < 0 Then SelectDefaultChartColumns()
        Finally
            _suppressEvents = False
        End Try
    End Sub

    Private Shared Sub SelectColumnItem(combo As ComboBox, columnName As String)
        If columnName Is Nothing Then Return
        For i = 0 To combo.Items.Count - 1
            If DirectCast(combo.Items(i), ColumnItem).Name = columnName Then
                combo.SelectedIndex = i
                Return
            End If
        Next
    End Sub

    ''' <summary>Proposta iniziale: categorie = prima colonna di testo, valori = prima colonna numerica.</summary>
    Private Sub SelectDefaultChartColumns()
        If cboChartX.Items.Count = 0 Then Return
        Dim xIndex = 0
        For i = 0 To _table.Columns.Count - 1
            If ColumnMetadata.GetKind(_table.Columns(i)) = ColumnKind.Text Then
                xIndex = i
                Exit For
            End If
        Next
        cboChartX.SelectedIndex = xIndex

        Dim xIsText = ColumnMetadata.GetKind(_table.Columns(xIndex)) = ColumnKind.Text
        Dim firstNumeric = -1
        For i = 0 To clbChartY.Items.Count - 1
            If DirectCast(clbChartY.Items(i), ColumnItem).Name <> _table.Columns(xIndex).ColumnName Then
                firstNumeric = i
                Exit For
            End If
        Next
        If firstNumeric >= 0 Then clbChartY.SetItemChecked(firstNumeric, True)

        Dim aggregation As AggregationKind
        If firstNumeric < 0 Then
            aggregation = AggregationKind.Count
        ElseIf xIsText Then
            aggregation = AggregationKind.Sum
        Else
            aggregation = AggregationKind.None
        End If
        cboAggregation.SelectedIndex = CInt(aggregation)
    End Sub

#End Region

#Region "Filtri"

    Private Sub ApplyFilter(showErrors As Boolean)
        If _view Is Nothing Then Return
        Try
            _view.RowFilter = FilterBuilder.BuildExpression(_table, _filters, cboCombine.SelectedIndex <> 1, txtSearch.Text)
            txtSearch.BackColor = SystemColors.Window
        Catch ex As Exception When TypeOf ex Is FormatException OrElse TypeOf ex Is EvaluateException OrElse
                                   TypeOf ex Is SyntaxErrorException
            If showErrors Then
                MessageBox.Show(Me, ex.Message, "Filtro non valido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Try
        UpdateSortGlyphs()
        UpdateStatus()
        MarkChartDirty()
        InvalidateFindResults()
    End Sub

    Private Sub AddFilter(condition As FilterCondition)
        Try
            ' Verifica preventiva: il valore deve essere compatibile con il tipo di colonna.
            FilterBuilder.BuildCondition(_table, condition)
        Catch ex As FormatException
            MessageBox.Show(Me, ex.Message, "Filtro non valido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        _filters.Add(condition)
        ApplyFilter(showErrors:=True)
    End Sub

    Private Sub AddFilterFromInput()
        If _table Is Nothing Then Return
        Dim columnItem = TryCast(cboFilterColumn.SelectedItem, ColumnItem)
        If columnItem Is Nothing OrElse cboFilterOperator.SelectedIndex < 0 Then
            MessageBox.Show(Me, "Selezionare la colonna e l'operatore.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim value = txtFilterValue.Text.Trim()
        Dim op = SelectedEnum(cboFilterOperator, FilterOperator.Contains)
        If FilterOperators.RequiresValue(op) AndAlso value.Length = 0 Then
            MessageBox.Show(Me, "Inserire il valore da cercare.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtFilterValue.Focus()
            Return
        End If
        AddFilter(New FilterCondition(columnItem.Name, columnItem.Caption, op, value))
        txtFilterValue.Clear()
    End Sub

    Private Sub FilterByCurrentCell(op As FilterOperator)
        Dim cell = dgvData.CurrentCell
        If cell Is Nothing OrElse _table Is Nothing Then Return
        Dim column = _table.Columns(dgvData.Columns(cell.ColumnIndex).DataPropertyName)
        If column Is Nothing Then Return

        Dim value = cell.Value
        Dim isEmpty = value Is Nothing OrElse TypeOf value Is DBNull OrElse (TypeOf value Is String AndAlso CStr(value).Length = 0)
        Dim condition As FilterCondition
        If isEmpty Then
            condition = New FilterCondition(column.ColumnName, column.Caption,
                                            If(op = FilterOperator.Equal, FilterOperator.IsEmpty, FilterOperator.IsNotEmpty), String.Empty)
        Else
            Dim display = If(cell.FormattedValue IsNot Nothing, cell.FormattedValue.ToString(), value.ToString())
            condition = New FilterCondition(column.ColumnName, column.Caption, op, display) With {.TypedValue = value}
        End If
        AddFilter(condition)
    End Sub

    Private Sub btnAddFilter_Click(sender As Object, e As EventArgs) Handles btnAddFilter.Click
        AddFilterFromInput()
    End Sub

    Private Sub txtFilterValue_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFilterValue.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            AddFilterFromInput()
        End If
    End Sub

    Private Sub cboFilterOperator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterOperator.SelectedIndexChanged
        txtFilterValue.Enabled = cboFilterOperator.SelectedIndex < 0 OrElse
                                 FilterOperators.RequiresValue(SelectedEnum(cboFilterOperator, FilterOperator.Contains))
    End Sub

    Private Sub btnRemoveFilter_Click(sender As Object, e As EventArgs) Handles btnRemoveFilter.Click
        RemoveSelectedFilter()
    End Sub

    Private Sub lstFilters_KeyDown(sender As Object, e As KeyEventArgs) Handles lstFilters.KeyDown
        If e.KeyCode = Keys.Delete Then RemoveSelectedFilter()
    End Sub

    Private Sub RemoveSelectedFilter()
        Dim selected = TryCast(lstFilters.SelectedItem, FilterCondition)
        If selected Is Nothing Then Return
        _filters.Remove(selected)
        ApplyFilter(showErrors:=False)
    End Sub

    Private Sub btnClearFilters_Click(sender As Object, e As EventArgs) Handles btnClearFilters.Click
        _filters.Clear()
        _suppressEvents = True
        txtSearch.Clear()
        _suppressEvents = False
        ApplyFilter(showErrors:=False)
    End Sub

    Private Sub cboCombine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCombine.SelectedIndexChanged
        If Not _suppressEvents Then ApplyFilter(showErrors:=False)
    End Sub

    ' Ricerca libera: applicata con un breve ritardo per non rifiltrare a ogni tasto.
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If _suppressEvents Then Return
        tmrSearch.Stop()
        tmrSearch.Start()
    End Sub

    Private Sub tmrSearch_Tick(sender As Object, e As EventArgs) Handles tmrSearch.Tick
        tmrSearch.Stop()
        ApplyFilter(showErrors:=False)
    End Sub

#End Region

#Region "Ordinamento"

    Private Sub dgvData_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.ColumnHeaderMouseClick
        If _view Is Nothing Then Return
        If e.Button = MouseButtons.Right Then
            ' Tasto destro sull'intestazione: menu per rinominare la colonna.
            _headerMenuColumnIndex = e.ColumnIndex
            cmsHeader.Show(dgvData, dgvData.PointToClient(Control.MousePosition))
            Return
        End If
        If e.Button <> MouseButtons.Left Then Return
        Dim columnName = dgvData.Columns(e.ColumnIndex).DataPropertyName
        Dim existing = _sortItems.FirstOrDefault(Function(s) s.ColumnName = columnName)
        Dim multiColumn = (ModifierKeys And Keys.Control) = Keys.Control

        If multiColumn Then
            ' Ctrl+clic: crescente -> decrescente -> rimosso, mantenendo le altre colonne.
            If existing Is Nothing Then
                _sortItems.Add(New SortItem With {.ColumnName = columnName})
            ElseIf Not existing.Descending Then
                existing.Descending = True
            Else
                _sortItems.Remove(existing)
            End If
        Else
            ' Clic semplice: ordina solo per questa colonna, alternando crescente/decrescente.
            Dim descending = existing IsNot Nothing AndAlso _sortItems.Count = 1 AndAlso Not existing.Descending
            _sortItems.Clear()
            _sortItems.Add(New SortItem With {.ColumnName = columnName, .Descending = descending})
        End If
        ApplySort()
    End Sub

    Private Sub ApplySort()
        If _view Is Nothing Then Return
        _view.Sort = String.Join(", ", _sortItems.Select(Function(s) FilterBuilder.ColumnReference(s.ColumnName) &
                                                                      If(s.Descending, " DESC", " ASC")))
        UpdateSortGlyphs()
        UpdateStatus()
        MarkChartDirty()
        InvalidateFindResults()
    End Sub

    Private Sub UpdateSortGlyphs()
        If _table Is Nothing Then Return
        For Each gridColumn As DataGridViewColumn In dgvData.Columns
            Dim column = _table.Columns(gridColumn.DataPropertyName)
            If column Is Nothing Then Continue For
            Dim name = gridColumn.DataPropertyName
            Dim index = _sortItems.FindIndex(Function(s) s.ColumnName = name)
            If index < 0 Then
                gridColumn.HeaderCell.SortGlyphDirection = SortOrder.None
                gridColumn.HeaderText = column.Caption
            Else
                gridColumn.HeaderCell.SortGlyphDirection = If(_sortItems(index).Descending, SortOrder.Descending, SortOrder.Ascending)
                gridColumn.HeaderText = If(_sortItems.Count > 1, column.Caption & " [" & (index + 1).ToString(CultureInfo.CurrentCulture) & "]", column.Caption)
            End If
        Next
    End Sub

    Private Sub tsbClearSort_Click(sender As Object, e As EventArgs) Handles tsbClearSort.Click
        _sortItems.Clear()
        ApplySort()
    End Sub

#End Region

#Region "Griglia: menu contestuale e trascinamento file"

    Private Sub dgvData_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.CellMouseDown
        If e.Button = MouseButtons.Right AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim cell = dgvData(e.ColumnIndex, e.RowIndex)
            If Not cell.Selected Then dgvData.CurrentCell = cell
        End If
    End Sub

    Private Sub cmsGrid_Opening(sender As Object, e As CancelEventArgs) Handles cmsGrid.Opening
        ' Sull'intestazione si usa il menu cmsHeader (aperto da ColumnHeaderMouseClick).
        Dim mouse = dgvData.PointToClient(Control.MousePosition)
        Dim hit = dgvData.HitTest(mouse.X, mouse.Y)
        e.Cancel = hit.Type = DataGridViewHitTestType.ColumnHeader OrElse hit.Type = DataGridViewHitTestType.TopLeftHeader OrElse
                   dgvData.CurrentCell Is Nothing OrElse dgvData.CurrentCell.OwningRow.IsNewRow
    End Sub

    Private Sub tsmiFilterEqual_Click(sender As Object, e As EventArgs) Handles tsmiFilterEqual.Click
        FilterByCurrentCell(FilterOperator.Equal)
    End Sub

    Private Sub tsmiFilterNotEqual_Click(sender As Object, e As EventArgs) Handles tsmiFilterNotEqual.Click
        FilterByCurrentCell(FilterOperator.NotEqual)
    End Sub

    Private Sub tsmiCopy_Click(sender As Object, e As EventArgs) Handles tsmiCopy.Click
        Dim content = dgvData.GetClipboardContent()
        If content IsNot Nothing Then Clipboard.SetDataObject(content)
    End Sub

    Private Sub Form_DragEnter(sender As Object, e As DragEventArgs) Handles MyBase.DragEnter, dgvData.DragEnter
        e.Effect = If(e.Data.GetDataPresent(DataFormats.FileDrop), DragDropEffects.Copy, DragDropEffects.None)
    End Sub

    Private Sub Form_DragDrop(sender As Object, e As DragEventArgs) Handles MyBase.DragDrop, dgvData.DragDrop
        Dim files = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If files IsNot Nothing AndAlso files.Length > 0 AndAlso ConfirmDiscardChanges() Then LoadFile(files(0))
    End Sub

#End Region

#Region "Grafico"

    Private Sub MarkChartDirty()
        _chartDirty = True
        If tabMain.SelectedTab Is tabChart Then RefreshChartIfNeeded(force:=False)
    End Sub

    Private Sub RefreshChartIfNeeded(force As Boolean)
        If force OrElse (chkAutoRefresh.Checked AndAlso _chartDirty) Then RefreshChart()
    End Sub

    Private Sub RefreshChart()
        _chartDirty = False
        chartMain.Series.Clear()
        chartMain.Titles.Clear()
        lblChartInfo.Text = String.Empty
        If _view Is Nothing Then
            lblChartInfo.Text = "Aprire un file CSV per creare il grafico."
            Return
        End If

        Dim xItem = TryCast(cboChartX.SelectedItem, ColumnItem)
        If xItem Is Nothing Then Return

        Dim request As New ChartDataRequest With {
            .View = _view,
            .XColumn = xItem.Name,
            .Aggregation = SelectedEnum(cboAggregation, AggregationKind.None),
            .MaxPoints = CInt(nudMaxPoints.Value),
            .SortByValueDescending = chkSortByValue.Checked
        }
        For Each item As ColumnItem In clbChartY.CheckedItems
            request.YColumns.Add(item.Name)
        Next

        Dim data As ChartDataResult
        Try
            data = ChartDataBuilder.Build(request)
        Catch ex As InvalidOperationException
            lblChartInfo.Text = ex.Message
            Return
        End Try

        Dim chartType = SelectedChartType()
        Dim isPie = chartType = SeriesChartType.Pie OrElse chartType = SeriesChartType.Doughnut
        Dim xKind = ColumnMetadata.GetKind(_table.Columns(xItem.Name))
        ' Per linee/aree/punti con X numerica o data si usa un asse a valori reali (scala proporzionale).
        Dim useValueAxis = Not isPie AndAlso Not request.SortByValueDescending AndAlso xKind <> ColumnKind.Text AndAlso
                           (chartType = SeriesChartType.Line OrElse chartType = SeriesChartType.Spline OrElse
                            chartType = SeriesChartType.Area OrElse chartType = SeriesChartType.Point)

        ConfigureChartArea(useValueAxis, xKind, data, chartType)
        chartMain.Titles.Add(data.Title)

        Dim seriesToDraw = If(isPie, data.Series.Take(1), data.Series)
        For Each seriesData In seriesToDraw
            chartMain.Series.Add(CreateSeries(seriesData, chartType, isPie, useValueAxis, xKind))
        Next

        Dim messages As New List(Of String)()
        If data.Truncated Then
            messages.Add(String.Format(CultureInfo.CurrentCulture,
                         "Mostrati {0:N0} di {1:N0} punti/categorie: aumentare il limite o applicare dei filtri.",
                         data.Series(0).Points.Count, data.TotalPoints))
        End If
        If isPie AndAlso data.Series.Count > 1 Then messages.Add("Il grafico a torta mostra solo la prima serie.")
        lblChartInfo.Text = String.Join(Environment.NewLine, messages)
    End Sub

    Private Sub ConfigureChartArea(useValueAxis As Boolean, xKind As ColumnKind, data As ChartDataResult, chartType As SeriesChartType)
        Dim area = chartMain.ChartAreas(0)
        Dim pointCount = If(data.Series.Count > 0, data.Series(0).Points.Count, 0)
        area.AxisX.MajorGrid.LineColor = Color.Gainsboro
        area.AxisY.MajorGrid.LineColor = Color.Gainsboro
        area.AxisY.LabelStyle.Format = "#,##0.##"
        area.AxisX.IsMarginVisible = True
        area.AxisX.LabelStyle.Angle = 0

        If useValueAxis Then
            area.AxisX.Interval = 0
            area.AxisX.LabelStyle.Format = If(xKind = ColumnKind.Date, "dd/MM/yyyy", "#,##0.##")
            area.AxisX.IsStartedFromZero = False
        Else
            area.AxisX.LabelStyle.Format = String.Empty
            area.AxisX.IsStartedFromZero = True
            ' Con poche categorie mostra tutte le etichette.
            area.AxisX.Interval = If(pointCount <= 60, 1, 0)
            ' Etichette inclinate solo se l'asse delle categorie è orizzontale.
            If pointCount > 12 AndAlso chartType <> SeriesChartType.Bar Then area.AxisX.LabelStyle.Angle = -45
        End If
    End Sub

    Private Function CreateSeries(seriesData As ChartSeriesData, chartType As SeriesChartType, isPie As Boolean,
                                  useValueAxis As Boolean, xKind As ColumnKind) As Series
        Dim s As New Series(seriesData.Name) With {
            .ChartType = chartType,
            .ChartArea = chartMain.ChartAreas(0).Name,
            .IsValueShownAsLabel = chkShowLabels.Checked AndAlso Not isPie,
            .LabelFormat = "#,##0.##"
        }
        If chartType = SeriesChartType.Line OrElse chartType = SeriesChartType.Spline Then
            s.BorderWidth = 2
            s.MarkerStyle = MarkerStyle.Circle
            s.MarkerSize = 5
        ElseIf chartType = SeriesChartType.Point Then
            s.MarkerStyle = MarkerStyle.Circle
            s.MarkerSize = 7
        End If

        If isPie Then
            s.Legend = chartMain.Legends(0).Name
            s.LegendText = "#AXISLABEL"
            s.Label = If(chkShowLabels.Checked, "#AXISLABEL: #VALY{#,##0.##} (#PERCENT{P1})", "#PERCENT{P1}")
            s.ToolTip = "#AXISLABEL: #VALY{#,##0.##} (#PERCENT{P1})"
        ElseIf useValueAxis Then
            s.XValueType = If(xKind = ColumnKind.Date, ChartValueType.DateTime, ChartValueType.Double)
            s.ToolTip = "#SERIESNAME" & Environment.NewLine & If(xKind = ColumnKind.Date, "#VALX{dd/MM/yyyy}", "#VALX{#,##0.##}") & ": #VALY{#,##0.##}"
        Else
            s.ToolTip = "#SERIESNAME" & Environment.NewLine & "#AXISLABEL: #VALY{#,##0.##}"
        End If

        If useValueAxis Then
            ' Su asse a valori i punti vanno in ordine di X, altrimenti la linea "torna indietro".
            Dim ordered = seriesData.Points.Where(Function(p) p.XValue IsNot Nothing).
                                            OrderBy(Function(p) ToAxisValue(p.XValue))
            For Each p In ordered
                Dim index = s.Points.AddXY(If(xKind = ColumnKind.Date, p.XValue, CObj(ToAxisValue(p.XValue))), If(p.IsEmpty, 0, p.Y))
                s.Points(index).IsEmpty = p.IsEmpty
            Next
        Else
            For Each p In seriesData.Points
                Dim index = s.Points.AddXY(p.Label, If(p.IsEmpty, 0, p.Y))
                s.Points(index).IsEmpty = p.IsEmpty
            Next
        End If
        Return s
    End Function

    Private Shared Function ToAxisValue(value As Object) As Double
        If TypeOf value Is DateTime Then Return DirectCast(value, DateTime).ToOADate()
        Return Convert.ToDouble(value, CultureInfo.InvariantCulture)
    End Function

    Private Sub btnChartRefresh_Click(sender As Object, e As EventArgs) Handles btnChartRefresh.Click
        RefreshChart()
    End Sub

    Private Sub ChartOption_Changed(sender As Object, e As EventArgs) Handles cboChartType.SelectedIndexChanged, cboChartX.SelectedIndexChanged,
                                                                             cboAggregation.SelectedIndexChanged, nudMaxPoints.ValueChanged,
                                                                             chkSortByValue.CheckedChanged, chkShowLabels.CheckedChanged
        If _suppressEvents Then Return
        MarkChartDirty()
    End Sub

    Private Sub clbChartY_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles clbChartY.ItemCheck
        If _suppressEvents Then Return
        ' ItemCheck scatta prima che lo stato cambi: si aggiorna dopo.
        BeginInvoke(New Action(AddressOf MarkChartDirty))
    End Sub

    Private Sub chkAutoRefresh_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoRefresh.CheckedChanged
        If _suppressEvents Then Return
        If chkAutoRefresh.Checked Then RefreshChartIfNeeded(force:=False)
    End Sub

    Private Sub tabMain_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabMain.SelectedIndexChanged
        If _suppressEvents Then Return
        If tabMain.SelectedTab Is tabChart Then RefreshChartIfNeeded(force:=False)
    End Sub

    Private Sub btnChartSave_Click(sender As Object, e As EventArgs) Handles btnChartSave.Click
        If chartMain.Series.Count = 0 Then
            MessageBox.Show(Me, "Il grafico è vuoto.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        sfdChart.FileName = If(_table IsNot Nothing, _table.TableName, "grafico") & "_grafico.png"
        If sfdChart.ShowDialog(Me) = DialogResult.OK Then
            chartMain.SaveImage(sfdChart.FileName, ChartImageFormat.Png)
        End If
    End Sub

#End Region

#Region "Visualizzazione del pannello Ricerca e filtri"

    ''' <summary>Mostra o nasconde il pannello. I filtri attivi restano applicati anche se il pannello è nascosto.</summary>
    Private Sub SetFiltersPanelVisible(visible As Boolean)

        Me.SplitContainer1.Panel1Collapsed = Not (visible)
        'grpFilters.Visible = visible
        If mnuViewFilters.Checked <> visible Then mnuViewFilters.Checked = visible
        If tsbToggleFilters.Checked <> visible Then tsbToggleFilters.Checked = visible
        If visible AndAlso grpFilters.Enabled Then txtSearch.Focus()
        UpdateStatus()
    End Sub

    Private Sub mnuViewFilters_CheckedChanged(sender As Object, e As EventArgs) Handles mnuViewFilters.CheckedChanged
        If _suppressEvents Then Return
        SetFiltersPanelVisible(mnuViewFilters.Checked)
    End Sub

    Private Sub tsbToggleFilters_CheckedChanged(sender As Object, e As EventArgs) Handles tsbToggleFilters.CheckedChanged
        If _suppressEvents Then Return
        SetFiltersPanelVisible(tsbToggleFilters.Checked)
    End Sub

#End Region

#Region "Modifica dei dati"

    ''' <summary>True quando ci sono modifiche non ancora salvate su file.</summary>
    Private _isDirty As Boolean

    Private ReadOnly Property IsEditMode As Boolean
        Get
            Return Not dgvData.ReadOnly
        End Get
    End Property

    ''' <summary>Abilita o disabilita la modifica di celle e l'aggiunta/eliminazione di righe.</summary>
    Private Sub SetEditMode(enabled As Boolean)
        If Not enabled Then CommitGridEdit()
        dgvData.ReadOnly = Not enabled
        dgvData.AllowUserToAddRows = enabled
        dgvData.AllowUserToDeleteRows = enabled
        ' Le intestazioni di riga servono per selezionare righe intere da eliminare (tasto Canc).
        dgvData.RowHeadersVisible = enabled
        dgvData.DefaultCellStyle.BackColor = If(enabled, Color.FromArgb(255, 255, 238), SystemColors.Window)
        If mnuEditEnable.Checked <> enabled Then mnuEditEnable.Checked = enabled
        If tsbEdit.Checked <> enabled Then tsbEdit.Checked = enabled
        UpdateUiState()
        UpdateStatus()
    End Sub

    Private Sub mnuEditEnable_CheckedChanged(sender As Object, e As EventArgs) Handles mnuEditEnable.CheckedChanged
        If _suppressEvents Then Return
        SetEditMode(mnuEditEnable.Checked)
    End Sub

    Private Sub tsbEdit_CheckedChanged(sender As Object, e As EventArgs) Handles tsbEdit.CheckedChanged
        If _suppressEvents Then Return
        SetEditMode(tsbEdit.Checked)
    End Sub

    ''' <summary>Conferma la cella in modifica e l'eventuale nuova riga, così finiscono nella tabella.</summary>
    Private Function CommitGridEdit() As Boolean
        If _view Is Nothing Then Return True
        If dgvData.IsCurrentCellInEditMode AndAlso Not dgvData.EndEdit() Then Return False
        Dim manager = TryCast(BindingContext(_view), CurrencyManager)
        Try
            manager?.EndCurrentEdit()
        Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is FormatException OrElse
                                   TypeOf ex Is ConstraintException OrElse TypeOf ex Is NoNullAllowedException
            MessageBox.Show(Me, "La riga in modifica non può essere confermata:" & Environment.NewLine & ex.Message,
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
        Return True
    End Function

    Private Sub AttachTableEvents(table As DataTable)
        AddHandler table.RowChanged, AddressOf Table_RowChanged
        AddHandler table.RowDeleted, AddressOf Table_RowChanged
    End Sub

    Private Sub DetachTableEvents(table As DataTable)
        If table Is Nothing Then Return
        RemoveHandler table.RowChanged, AddressOf Table_RowChanged
        RemoveHandler table.RowDeleted, AddressOf Table_RowChanged
    End Sub

    Private Sub Table_RowChanged(sender As Object, e As DataRowChangeEventArgs)
        If e.Action = DataRowAction.Add OrElse e.Action = DataRowAction.Change OrElse e.Action = DataRowAction.Delete Then
            SetDirty(True)
            If e.Action <> DataRowAction.Change Then BeginInvoke(New Action(AddressOf UpdateStatus))
            MarkChartDirty()
            If _findText.Length > 0 Then BeginInvoke(New Action(AddressOf InvalidateFindResults))
        End If
    End Sub

    Private Sub SetDirty(dirty As Boolean)
        If _isDirty = dirty Then Return
        _isDirty = dirty
        UpdateTitle()
        UpdateUiState()
        UpdateStatus()
    End Sub

    Private Sub UpdateTitle()
        If _currentFile Is Nothing Then
            Text = "Visualizzatore CSV"
        Else
            Text = "Visualizzatore CSV - " & Path.GetFileName(_currentFile) & If(_isDirty, " *", String.Empty)
        End If
    End Sub

    ''' <summary>
    ''' Da chiamare prima di sostituire i dati (apertura, ricarica, chiusura).
    ''' Restituisce False se l'utente annulla l'operazione.
    ''' </summary>
    Private Function ConfirmDiscardChanges() As Boolean
        If Not CommitGridEdit() Then Return False
        If Not _isDirty Then Return True
        Dim answer = MessageBox.Show(Me, "Ci sono modifiche non salvate in " & Path.GetFileName(_currentFile) & "." & Environment.NewLine &
                                     "Salvarle prima di continuare?", Text,
                                     MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
        Select Case answer
            Case DialogResult.Yes : Return SaveToFile(_currentFile)
            Case DialogResult.No : Return True
            Case Else : Return False
        End Select
    End Function

    ''' <summary>
    ''' Salva tutte le righe (non solo quelle filtrate), nell'ordine originale e con le colonne del file,
    ''' mantenendo separatore, codifica e presenza dell'intestazione del file letto.
    ''' </summary>
    Private Function SaveToFile(filePath As String) As Boolean
        If _table Is Nothing OrElse String.IsNullOrEmpty(filePath) Then Return False
        If Not CommitGridEdit() Then Return False
        Try
            Dim allRows As New DataView(_table)
            Dim columns = _table.Columns.Cast(Of DataColumn)().ToList()
            Dim delimiter = If(_lastResult IsNot Nothing, _lastResult.Delimiter, ";"c)
            Dim encoding = CsvFileWriter.GetEncodingForSave(_lastResult?.Encoding, _lastResult IsNot Nothing AndAlso _lastResult.HasBom)
            Dim writeHeader = _loadedOptions Is Nothing OrElse _loadedOptions.HasHeader OrElse _addHeaderOnSave
            UseWaitCursor = True
            CsvFileWriter.Write(allRows, columns, filePath, delimiter, encoding, writeHeader)
        Catch ex As Exception
            MessageBox.Show(Me, "Impossibile salvare il file:" & Environment.NewLine & Environment.NewLine & ex.Message,
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            UseWaitCursor = False
        End Try

        _table.AcceptChanges()
        RememberCaptions()
        If _addHeaderOnSave AndAlso _loadedOptions IsNot Nothing Then
            ' Il file ora ha l'intestazione: ricaricandolo la prima riga va letta come nomi di colonna.
            _loadedOptions.HasHeader = True
            _addHeaderOnSave = False
            _suppressEvents = True
            tsbHeader.Checked = True
            _suppressEvents = False
        End If
        If Not String.Equals(filePath, _currentFile, StringComparison.OrdinalIgnoreCase) Then
            _currentFile = filePath
            If _lastResult IsNot Nothing Then _lastResult.FilePath = filePath
            _table.TableName = Path.GetFileNameWithoutExtension(filePath)
        End If
        _isDirty = False
        UpdateTitle()
        UpdateUiState()
        UpdateStatus()
        Return True
    End Function

    Private Function SaveAs() As Boolean
        If _table Is Nothing Then Return False
        sfdSave.InitialDirectory = Path.GetDirectoryName(_currentFile)
        sfdSave.FileName = Path.GetFileName(_currentFile)
        If sfdSave.ShowDialog(Me) <> DialogResult.OK Then Return False
        If Not SaveToFile(sfdSave.FileName) Then Return False
        AddRecentFile(sfdSave.FileName)
        Return True
    End Function

    Private Sub Save_Click(sender As Object, e As EventArgs) Handles mnuFileSave.Click, tsbSave.Click
        SaveToFile(_currentFile)
    End Sub

    Private Sub mnuFileSaveAs_Click(sender As Object, e As EventArgs) Handles mnuFileSaveAs.Click
        SaveAs()
    End Sub

    Private Sub mnuEditUndo_Click(sender As Object, e As EventArgs) Handles mnuEditUndo.Click
        If _table Is Nothing Then Return
        dgvData.CancelEdit()
        TryCast(BindingContext(_view), CurrencyManager)?.CancelCurrentEdit()
        If Not _isDirty Then Return
        If MessageBox.Show(Me, "Annullare tutte le modifiche non salvate e tornare ai dati dell'ultimo salvataggio?", Text,
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        _table.RejectChanges()
        If CaptionsChanged() Then
            For Each column As DataColumn In _table.Columns
                Dim saved As String = Nothing
                If _savedCaptions.TryGetValue(column.ColumnName, saved) Then column.Caption = saved
            Next
            OnCaptionsChanged()
        End If
        _addHeaderOnSave = False
        SetDirty(False)
        UpdateStatus()
        MarkChartDirty()
    End Sub

    ''' <summary>Valore non valido per il tipo della colonna (es. testo in una colonna numerica).</summary>
    Private Sub dgvData_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvData.DataError
        e.ThrowException = False
        If e.ColumnIndex < 0 OrElse _table Is Nothing Then Return
        Dim column = _table.Columns(dgvData.Columns(e.ColumnIndex).DataPropertyName)
        Dim hint As String
        Select Case ColumnMetadata.GetKind(column)
            Case ColumnKind.Integer : hint = "un numero intero (es. 125)"
            Case ColumnKind.Decimal : hint = "un numero (es. 1234,50)"
            Case ColumnKind.Date : hint = If(ColumnMetadata.HasTime(column), "una data e ora (es. 31/12/2024 18:30)", "una data (es. 31/12/2024)")
            Case Else : hint = "un valore valido"
        End Select
        MessageBox.Show(Me, "Valore non valido per la colonna """ & column?.Caption & """: inserire " & hint & "," & Environment.NewLine &
                        "oppure premere Esc per annullare la modifica della cella.", "Valore non valido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
        e.Cancel = True
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not ConfirmDiscardChanges() Then e.Cancel = True
    End Sub

#End Region

#Region "Rinomina colonne"

    ''' <summary>Intestazioni all'ultimo caricamento/salvataggio, per poter annullare le rinomine.</summary>
    Private ReadOnly _savedCaptions As New Dictionary(Of String, String)()
    ''' <summary>True se il file non aveva intestazione ma una colonna è stata rinominata: al salvataggio va aggiunta.</summary>
    Private _addHeaderOnSave As Boolean
    ''' <summary>Colonna su cui è stato aperto il menu contestuale dell'intestazione.</summary>
    Private _headerMenuColumnIndex As Integer = -1

    Private Sub RememberCaptions()
        _savedCaptions.Clear()
        If _table Is Nothing Then Return
        For Each column As DataColumn In _table.Columns
            _savedCaptions(column.ColumnName) = column.Caption
        Next
    End Sub

    Private Function CaptionsChanged() As Boolean
        If _table Is Nothing Then Return False
        For Each column As DataColumn In _table.Columns
            Dim saved As String = Nothing
            If Not _savedCaptions.TryGetValue(column.ColumnName, saved) OrElse saved <> column.Caption Then Return True
        Next
        Return False
    End Function

    ''' <summary>Se la modifica non è abilitata chiede se abilitarla. Restituisce True se è (ora) abilitata.</summary>
    Private Function EnsureEditMode() As Boolean
        If IsEditMode Then Return True
        If MessageBox.Show(Me, "Per rinominare le colonne occorre abilitare la modifica dei dati. Abilitarla ora?", Text,
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return False
        SetEditMode(True)
        Return True
    End Function

    ''' <summary>Chiede il nuovo nome e rinomina la colonna (visualizzata in posizione gridColumnIndex).</summary>
    Private Sub RenameColumn(gridColumnIndex As Integer)
        If _table Is Nothing OrElse gridColumnIndex < 0 OrElse gridColumnIndex >= dgvData.Columns.Count Then Return
        Dim column = _table.Columns(dgvData.Columns(gridColumnIndex).DataPropertyName)
        If column Is Nothing OrElse Not EnsureEditMode() OrElse Not CommitGridEdit() Then Return

        Dim otherNames = _table.Columns.Cast(Of DataColumn)().Where(Function(c) c IsNot column).Select(Function(c) c.Caption)
        Dim newName As String
        Using dialog As New RenameColumnForm(column.Caption, otherNames)
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            newName = dialog.NewName
        End Using
        If newName = column.Caption Then Return   ' invariato

        If _loadedOptions IsNot Nothing AndAlso Not _loadedOptions.HasHeader AndAlso Not _addHeaderOnSave Then
            MessageBox.Show(Me, "Il file non ha una riga di intestazione: salvando verrà aggiunta come prima riga, " &
                            "con i nomi delle colonne.", "Rinomina colonna", MessageBoxButtons.OK, MessageBoxIcon.Information)
            _addHeaderOnSave = True
        End If

        column.Caption = newName
        OnCaptionsChanged()
        SetDirty(True)
    End Sub

    ''' <summary>Aggiorna intestazioni della griglia, elenchi di colonne, filtri e grafico dopo una rinomina.</summary>
    Private Sub OnCaptionsChanged()
        For Each f In _filters
            Dim column = _table.Columns(f.ColumnName)
            If column IsNot Nothing Then f.ColumnCaption = column.Caption
        Next
        _filters.ResetBindings()
        For Each gridColumn As DataGridViewColumn In dgvData.Columns
            Dim column = _table.Columns(gridColumn.DataPropertyName)
            If column Is Nothing Then Continue For
            gridColumn.ToolTipText = column.Caption & " (" & ColumnMetadata.GetKindLabel(column) & ")" & Environment.NewLine &
                                     "Clic: ordina  -  Ctrl+clic: aggiunge all'ordinamento su più colonne  -  Tasto destro: rinomina"
        Next
        UpdateSortGlyphs()   ' reimposta anche HeaderText
        PopulateColumnLists(keepSelection:=True)
        UpdateStatus()
        MarkChartDirty()
    End Sub

    Private Sub tsmiRenameColumn_Click(sender As Object, e As EventArgs) Handles tsmiRenameColumn.Click
        RenameColumn(_headerMenuColumnIndex)
    End Sub

    Private Sub mnuEditRenameColumn_Click(sender As Object, e As EventArgs) Handles mnuEditRenameColumn.Click
        If dgvData.CurrentCell Is Nothing Then
            MessageBox.Show(Me, "Selezionare una cella della colonna da rinominare (oppure tasto destro sull'intestazione).",
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        RenameColumn(dgvData.CurrentCell.ColumnIndex)
    End Sub

#End Region

#Region "File recenti"

    ''' <summary>Elenco dei file recenti; viene salvato nelle impostazioni utente (My.Settings).</summary>
    Private _recentFiles As New RecentFilesList()

    ''' <summary>Legge elenco e numero massimo dalle impostazioni utente.</summary>
    Private Sub LoadRecentFiles()
        Try
            Dim saved = My.Settings.RecentFiles
            Dim items = If(saved Is Nothing, Enumerable.Empty(Of String)(), saved.Cast(Of String)())
            _recentFiles = New RecentFilesList(items, My.Settings.MaxRecentFiles)
        Catch ex As Exception When TypeOf ex Is Configuration.ConfigurationException OrElse TypeOf ex Is InvalidCastException
            ' Impostazioni illeggibili (es. file user.config danneggiato): si riparte da un elenco vuoto.
            _recentFiles = New RecentFilesList()
        End Try
        BuildRecentFilesMenu()
    End Sub

    Private Sub SaveRecentFiles()
        Try
            Dim collection As New Specialized.StringCollection()
            collection.AddRange(_recentFiles.Items.ToArray())
            My.Settings.RecentFiles = collection
            My.Settings.MaxRecentFiles = _recentFiles.MaxCount
            My.Settings.Save()
        Catch ex As Exception When TypeOf ex Is Configuration.ConfigurationException OrElse TypeOf ex Is IOException OrElse
                                   TypeOf ex Is UnauthorizedAccessException
            ' Il salvataggio delle preferenze non deve mai bloccare il lavoro.
            Debug.WriteLine("Impossibile salvare i file recenti: " & ex.Message)
        End Try
    End Sub

    Private Sub AddRecentFile(filePath As String)
        _recentFiles.Add(filePath)
        SaveRecentFiles()
        BuildRecentFilesMenu()
    End Sub

    ''' <summary>Ricostruisce il sottomenu File > File recenti.</summary>
    Private Sub BuildRecentFilesMenu()
        mnuFileRecent.DropDownItems.Clear()
        If _recentFiles.Items.Count = 0 Then
            mnuFileRecent.DropDownItems.Add(New ToolStripMenuItem("(nessun file recente)") With {.Enabled = False})
            Return
        End If
        For i = 0 To _recentFiles.Items.Count - 1
            Dim filePath = _recentFiles.Items(i)
            Dim item As New ToolStripMenuItem(RecentFilesList.GetMenuText(i, filePath)) With {
                .Tag = filePath,
                .ToolTipText = filePath
            }
            AddHandler item.Click, AddressOf RecentFileItem_Click
            mnuFileRecent.DropDownItems.Add(item)
        Next
        mnuFileRecent.DropDownItems.Add(New ToolStripSeparator())
        Dim clearItem As New ToolStripMenuItem("&Svuota elenco")
        AddHandler clearItem.Click, AddressOf ClearRecentFiles_Click
        mnuFileRecent.DropDownItems.Add(clearItem)
    End Sub

    Private Sub RecentFileItem_Click(sender As Object, e As EventArgs) ''Handles RecentFileItem.Click
        Dim filePath = TryCast(DirectCast(sender, ToolStripItem).Tag, String)
        If String.IsNullOrEmpty(filePath) Then Return
        If Not File.Exists(filePath) Then
            If MessageBox.Show(Me, "Il file non esiste più:" & Environment.NewLine & filePath & Environment.NewLine & Environment.NewLine &
                               "Toglierlo dall'elenco dei file recenti?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                _recentFiles.Remove(filePath)
                SaveRecentFiles()
                BuildRecentFilesMenu()
            End If
            Return
        End If
        If Not ConfirmDiscardChanges() Then Return
        LoadFile(filePath)
    End Sub

    Private Sub ClearRecentFiles_Click(sender As Object, e As EventArgs)
        If MessageBox.Show(Me, "Svuotare l'elenco dei file recenti?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        _recentFiles.Clear()
        SaveRecentFiles()
        BuildRecentFilesMenu()
    End Sub

    Private Sub mnuToolsOptions_Click(sender As Object, e As EventArgs) Handles mnuToolsOptions.Click
        Using dialog As New OptionsForm()
            dialog.MaxRecentFiles = _recentFiles.MaxCount
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            _recentFiles.MaxCount = dialog.MaxRecentFiles
        End Using
        SaveRecentFiles()
        BuildRecentFilesMenu()
    End Sub

#End Region

#Region "Trova nella tabella (evidenzia senza filtrare)"

    ''' <summary>Testo cercato (vuoto = nessuna evidenziazione).</summary>
    Private _findText As String = String.Empty
    ''' <summary>
    ''' Posizioni delle celle trovate, in ordine di lettura (riga per riga, colonne nell'ordine mostrato):
    ''' posizione = riga * numero colonne visibili + posizione colonna. Nothing = da ricalcolare.
    ''' </summary>
    Private _findMatches As List(Of Integer)
    Private _findColumns As List(Of DataGridViewColumn)
    Private ReadOnly _findHighlight As Color = Color.FromArgb(255, 230, 90)          ' giallo
    Private ReadOnly _findCurrentHighlight As Color = Color.FromArgb(255, 150, 50)   ' arancione: cella corrente
    Private ReadOnly _findSelectedBack As Color = Color.FromArgb(204, 228, 247)      ' cella selezionata con risultato

    Private Sub tstxtFind_TextChanged(sender As Object, e As EventArgs) Handles tstxtFind.TextChanged
        tmrFind.Stop()
        tmrFind.Start()
    End Sub

    Private Sub tmrFind_Tick(sender As Object, e As EventArgs) Handles tmrFind.Tick
        tmrFind.Stop()
        ApplyFindText()
    End Sub

    Private Sub tstxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles tstxtFind.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                e.SuppressKeyPress = True
                FindNext()
            Case Keys.Escape
                e.SuppressKeyPress = True
                tstxtFind.Clear()
                ApplyFindText()
                dgvData.Focus()
        End Select
    End Sub

    ''' <summary>Applica subito il testo digitato (senza attendere il timer) e ridisegna la griglia.</summary>
    Private Sub ApplyFindText()
        tmrFind.Stop()
        Dim text = If(String.IsNullOrWhiteSpace(tstxtFind.Text), String.Empty, tstxtFind.Text)
        If text = _findText AndAlso _findMatches IsNot Nothing Then Return
        _findText = text
        InvalidateFindResults()
    End Sub

    ''' <summary>Da chiamare quando cambiano dati, filtri, ordinamento o colonne.</summary>
    Private Sub InvalidateFindResults()
        _findMatches = Nothing
        If _findText.Length > 0 Then UpdateFindStatus(Nothing, False)
        dgvData.Invalidate()
    End Sub

    Private Function FindTextIn(text As String, startIndex As Integer) As Integer
        If _findText.Length = 0 OrElse String.IsNullOrEmpty(text) OrElse startIndex >= text.Length Then Return -1
        Return CultureInfo.CurrentCulture.CompareInfo.IndexOf(text, _findText, startIndex, CompareOptions.IgnoreCase)
    End Function

    ''' <summary>Testo della cella come lo mostra la griglia (stesso formato della colonna).</summary>
    Private Function GetDisplayText(viewRow As Integer, gridColumn As DataGridViewColumn) As String
        Dim value = _view(viewRow)(gridColumn.DataPropertyName)
        If value Is Nothing OrElse TypeOf value Is DBNull Then Return String.Empty
        Dim format = gridColumn.DefaultCellStyle.Format
        Dim formattable = TryCast(value, IFormattable)
        If Not String.IsNullOrEmpty(format) AndAlso formattable IsNot Nothing Then
            Return formattable.ToString(format, CultureInfo.CurrentCulture)
        End If
        Return Convert.ToString(value, CultureInfo.CurrentCulture)
    End Function

    ''' <summary>Calcola (se serve) le posizioni di tutte le celle che contengono il testo.</summary>
    Private Function EnsureFindMatches() As List(Of Integer)
        If _findMatches IsNot Nothing Then Return _findMatches
        _findMatches = New List(Of Integer)()
        _findColumns = dgvData.Columns.Cast(Of DataGridViewColumn)().
                       Where(Function(c) c.Visible AndAlso Not String.IsNullOrEmpty(c.DataPropertyName)).
                       OrderBy(Function(c) c.DisplayIndex).ToList()
        If _view Is Nothing OrElse _findText.Length = 0 OrElse _findColumns.Count = 0 Then Return _findMatches
        Dim columnCount = _findColumns.Count
        For r = 0 To _view.Count - 1
            For c = 0 To columnCount - 1
                If FindTextIn(GetDisplayText(r, _findColumns(c)), 0) >= 0 Then _findMatches.Add(r * columnCount + c)
            Next
        Next
        Return _findMatches
    End Function

    Private Sub mnuEditFind_Click(sender As Object, e As EventArgs) Handles mnuEditFind.Click
        ' La casella Trova è nel pannello "Ricerca e filtri": se è nascosto lo si riapre.
        If SplitContainer1.Panel1Collapsed Then SetFiltersPanelVisible(True)
        tstxtFind.Focus()
        tstxtFind.SelectAll()
    End Sub

    Private Sub FindFirst_Click(sender As Object, e As EventArgs) Handles mnuEditFindFirst.Click, tsbFindFirst.Click
        FindFirst()
    End Sub

    Private Sub FindNext_Click(sender As Object, e As EventArgs) Handles mnuEditFindNext.Click, tsbFindNext.Click
        FindNext()
    End Sub

    ''' <summary>Seleziona il primo risultato dall'alto.</summary>
    Private Sub FindFirst()
        If Not PrepareFind() Then Return
        Dim matches = EnsureFindMatches()
        If matches.Count = 0 Then
            UpdateFindStatus(Nothing, False)
            Return
        End If
        SelectFindMatch(0, False)
    End Sub

    ''' <summary>Seleziona il risultato successivo alla cella corrente; dopo l'ultimo riparte dall'inizio.</summary>
    Private Sub FindNext()
        If Not PrepareFind() Then Return
        Dim matches = EnsureFindMatches()
        If matches.Count = 0 Then
            UpdateFindStatus(Nothing, False)
            Return
        End If

        Dim current = CurrentLinearPosition()
        If current < 0 Then
            SelectFindMatch(0, False)
            Return
        End If
        ' Primo risultato con posizione maggiore della cella corrente (ricerca binaria sull'elenco ordinato).
        Dim index = matches.BinarySearch(current + 1)
        If index < 0 Then index = Not index
        Dim wrapped = index >= matches.Count
        SelectFindMatch(If(wrapped, 0, index), wrapped)
    End Sub

    ''' <summary>Applica il testo digitato e conferma eventuali modifiche in corso. False se non c'è nulla da cercare.</summary>
    Private Function PrepareFind() As Boolean
        If _view Is Nothing Then Return False
        ApplyFindText()
        If _findText.Length = 0 Then
            tstxtFind.Focus()
            tslFindResult.Text = "Scrivere il testo da cercare."
            tslFindResult.ForeColor = SystemColors.ControlText
            Return False
        End If
        Return CommitGridEdit()
    End Function

    ''' <summary>Posizione (nello stesso ordine dei risultati) della cella corrente, oppure -1.</summary>
    Private Function CurrentLinearPosition() As Integer
        Dim cell = dgvData.CurrentCell
        If cell Is Nothing OrElse cell.RowIndex < 0 OrElse cell.RowIndex >= _view.Count OrElse _findColumns Is Nothing Then Return -1
        Dim columnPosition = _findColumns.IndexOf(dgvData.Columns(cell.ColumnIndex))
        If columnPosition < 0 Then Return -1
        Return cell.RowIndex * _findColumns.Count + columnPosition
    End Function

    Private Sub SelectFindMatch(matchIndex As Integer, wrapped As Boolean)
        Dim position = _findMatches(matchIndex)
        Dim row = position \ _findColumns.Count
        Dim column = _findColumns(position Mod _findColumns.Count)
        dgvData.CurrentCell = dgvData(column.Index, row)   ' porta anche la cella in vista
        UpdateFindStatus(matchIndex, wrapped)
        dgvData.Invalidate()
    End Sub

    ''' <summary>Aggiorna il conteggio accanto alla casella di ricerca.</summary>
    Private Sub UpdateFindStatus(currentMatch As Integer?, wrapped As Boolean)
        If _findText.Length = 0 OrElse _view Is Nothing Then
            tslFindResult.Text = String.Empty
            Return
        End If
        Dim count = EnsureFindMatches().Count
        If count = 0 Then
            tslFindResult.Text = "Nessun risultato"
            tslFindResult.ForeColor = Color.DarkRed
            Return
        End If
        tslFindResult.ForeColor = SystemColors.ControlText
        If currentMatch.HasValue Then
            tslFindResult.Text = String.Format(CultureInfo.CurrentCulture, "Risultato {0:N0} di {1:N0}", currentMatch.Value + 1, count) &
                                 If(wrapped, "  (ricominciato dall'inizio)", String.Empty)
        Else
            tslFindResult.Text = String.Format(CultureInfo.CurrentCulture, "{0:N0} {1}", count, If(count = 1, "cella trovata", "celle trovate"))
        End If
    End Sub

    Private Sub dgvData_ColumnDisplayIndexChanged(sender As Object, e As DataGridViewColumnEventArgs) Handles dgvData.ColumnDisplayIndexChanged
        If _findText.Length > 0 Then InvalidateFindResults()
    End Sub

    ''' <summary>
    ''' Disegna le celle che contengono il testo cercato, evidenziando ogni occorrenza.
    ''' Le altre celle sono disegnate normalmente dalla griglia.
    ''' </summary>
    Private Sub dgvData_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvData.CellPainting
        If _findText.Length = 0 OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvData.IsCurrentCellInEditMode AndAlso dgvData.CurrentCell IsNot Nothing AndAlso
           dgvData.CurrentCell.RowIndex = e.RowIndex AndAlso dgvData.CurrentCell.ColumnIndex = e.ColumnIndex Then Return
        Dim text = If(e.FormattedValue Is Nothing, String.Empty, e.FormattedValue.ToString())
        Dim first = FindTextIn(text, 0)
        If first < 0 Then Return

        Dim g = e.Graphics
        Dim font = e.CellStyle.Font
        Dim isSelected = (e.State And DataGridViewElementStates.Selected) <> 0
        Dim isCurrent = dgvData.CurrentCell IsNot Nothing AndAlso dgvData.CurrentCell.RowIndex = e.RowIndex AndAlso
                        dgvData.CurrentCell.ColumnIndex = e.ColumnIndex

        ' Sfondo e bordi (per le celle selezionate uno sfondo chiaro, così l'evidenziazione resta leggibile).
        e.PaintBackground(e.CellBounds, False)
        If isSelected Then
            Using back As New SolidBrush(_findSelectedBack)
                g.FillRectangle(back, e.CellBounds.X, e.CellBounds.Y, e.CellBounds.Width - 1, e.CellBounds.Height - 1)
            End Using
        End If

        Dim padding = e.CellStyle.Padding
        Dim textBounds = New Rectangle(e.CellBounds.X + padding.Left + 2, e.CellBounds.Y + padding.Top,
                                       e.CellBounds.Width - padding.Horizontal - 5, e.CellBounds.Height - padding.Vertical - 1)
        Dim measureFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding
        Dim drawFlags = measureFlags Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or HorizontalFlags(e.CellStyle.Alignment)
        Dim fullWidth = TextRenderer.MeasureText(g, text, font, New Size(Integer.MaxValue, Integer.MaxValue), measureFlags).Width
        Dim startX As Integer
        Select Case HorizontalFlags(e.CellStyle.Alignment)
            Case TextFormatFlags.Right : startX = textBounds.Right - fullWidth
            Case TextFormatFlags.HorizontalCenter : startX = textBounds.X + (textBounds.Width - fullWidth) \ 2
            Case Else : startX = textBounds.X
        End Select
        Dim highlightHeight = Math.Min(font.Height + 2, textBounds.Height)
        Dim highlightTop = textBounds.Y + (textBounds.Height - highlightHeight) \ 2

        Dim previousClip = g.Clip
        g.SetClip(textBounds)
        Using highlight As New SolidBrush(If(isCurrent, _findCurrentHighlight, _findHighlight))
            Dim index = first
            While index >= 0
                Dim prefixWidth = If(index = 0, 0, TextRenderer.MeasureText(g, text.Substring(0, index), font, New Size(Integer.MaxValue, Integer.MaxValue), measureFlags).Width)
                Dim matchWidth = TextRenderer.MeasureText(g, text.Substring(index, _findText.Length), font, New Size(Integer.MaxValue, Integer.MaxValue), measureFlags).Width
                g.FillRectangle(highlight, startX + prefixWidth, highlightTop, matchWidth, highlightHeight)
                index = FindTextIn(text, index + Math.Max(1, _findText.Length))
            End While
        End Using
        g.Clip = previousClip

        TextRenderer.DrawText(g, text, font, textBounds, e.CellStyle.ForeColor, drawFlags)
        e.Paint(e.CellBounds, DataGridViewPaintParts.Border Or DataGridViewPaintParts.Focus)
        e.Handled = True
    End Sub

    Private Shared Function HorizontalFlags(alignment As DataGridViewContentAlignment) As TextFormatFlags
        Select Case alignment
            Case DataGridViewContentAlignment.TopRight, DataGridViewContentAlignment.MiddleRight, DataGridViewContentAlignment.BottomRight
                Return TextFormatFlags.Right
            Case DataGridViewContentAlignment.TopCenter, DataGridViewContentAlignment.MiddleCenter, DataGridViewContentAlignment.BottomCenter
                Return TextFormatFlags.HorizontalCenter
            Case Else
                Return TextFormatFlags.Left
        End Select
    End Function

#End Region

#Region "Menu e barra strumenti"

    Private Sub Open_Click(sender As Object, e As EventArgs) Handles mnuFileOpen.Click, tsbOpen.Click
        If _currentFile IsNot Nothing Then ofdOpen.InitialDirectory = Path.GetDirectoryName(_currentFile)
        If Not ConfirmDiscardChanges() Then Return
        If ofdOpen.ShowDialog(Me) = DialogResult.OK Then LoadFile(ofdOpen.FileName)
    End Sub

    Private Sub Reload_Click(sender As Object, e As EventArgs) Handles mnuFileReload.Click, tsbReload.Click
        If _currentFile Is Nothing OrElse Not ConfirmDiscardChanges() Then Return
        LoadFile(_currentFile)
    End Sub

    ''' <summary>Cambiando separatore, codifica o opzioni il file viene riletto.</summary>
    Private Sub ReadOption_Changed(sender As Object, e As EventArgs) Handles tscboDelimiter.SelectedIndexChanged, tscboEncoding.SelectedIndexChanged,
                                                                            tsbHeader.CheckedChanged, tsbInferTypes.CheckedChanged
        If _suppressEvents OrElse _currentFile Is Nothing Then Return
        If Not ConfirmDiscardChanges() Then
            RestoreReadOptionControls()
            Return
        End If
        LoadFile(_currentFile)
    End Sub

    ''' <summary>Riporta separatore, codifica e opzioni ai valori dell'ultimo caricamento.</summary>
    Private Sub RestoreReadOptionControls()
        If _loadedOptions Is Nothing Then Return
        _suppressEvents = True
        Try
            tscboDelimiter.SelectedIndex = CInt(_loadedOptions.Delimiter)
            tscboEncoding.SelectedIndex = CInt(_loadedOptions.Encoding)
            tsbHeader.Checked = _loadedOptions.HasHeader
            tsbInferTypes.Checked = _loadedOptions.InferTypes
        Finally
            _suppressEvents = False
        End Try
    End Sub

    Private Sub Export_Click(sender As Object, e As EventArgs) Handles mnuFileExport.Click, tsbExport.Click
        ExportVisibleRows(toExcel:=False)
    End Sub

    Private Sub ExportExcel_Click(sender As Object, e As EventArgs) Handles mnuFileExportExcel.Click, tsbExportExcel.Click
        ExportVisibleRows(toExcel:=True)
    End Sub

    ''' <summary>
    ''' Esporta le righe visibili (filtrate e ordinate) con le colonne nell'ordine mostrato a video.
    ''' Il formato si può comunque cambiare nella finestra di salvataggio (tipo file .csv o .xlsx).
    ''' </summary>
    Private Sub ExportVisibleRows(toExcel As Boolean)
        If _view Is Nothing OrElse Not CommitGridEdit() Then Return
        Dim extension = If(toExcel, ".xlsx", ".csv")
        sfdExport.FilterIndex = If(toExcel, 2, 1)
        sfdExport.DefaultExt = extension.TrimStart("."c)
        sfdExport.FileName = _table.TableName & "_filtrato" & extension
        If _currentFile IsNot Nothing Then sfdExport.InitialDirectory = Path.GetDirectoryName(_currentFile)
        If sfdExport.ShowDialog(Me) <> DialogResult.OK Then Return

        Dim filePath = sfdExport.FileName
        Dim asExcel = String.Equals(Path.GetExtension(filePath), ".xlsx", StringComparison.OrdinalIgnoreCase)

        ' Per il CSV si sceglie il separatore; viene proposto quello del file aperto.
        Dim delimiter = If(_lastResult IsNot Nothing, _lastResult.Delimiter, ";"c)
        If Not asExcel Then
            Using dialog As New ExportCsvForm(delimiter)
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                delimiter = dialog.SelectedDelimiter
            End Using
        End If

        ' Colonne visibili nell'ordine mostrato a video (l'utente può trascinarle).
        Dim columns = dgvData.Columns.Cast(Of DataGridViewColumn)().
                      Where(Function(c) c.Visible).
                      OrderBy(Function(c) c.DisplayIndex).
                      Select(Function(c) _table.Columns(c.DataPropertyName)).
                      Where(Function(c) c IsNot Nothing).
                      ToList()
        Try
            UseWaitCursor = True
            If asExcel Then
                XlsxTableWriter.Write(_view, columns, filePath, _table.TableName, "Tabella_" & _table.TableName)
            Else
                CsvFileWriter.Write(_view, columns, filePath, delimiter)
            End If
        Catch ex As Exception
            UseWaitCursor = False
            MessageBox.Show(Me, "Errore durante l'esportazione:" & Environment.NewLine & ex.Message,
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            UseWaitCursor = False
        End Try

        Dim message = String.Format(CultureInfo.CurrentCulture, "Esportate {0:N0} righe in:{1}{2}{1}{1}Aprire il file?",
                                    _view.Count, Environment.NewLine, filePath)
        If MessageBox.Show(Me, message, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
            Try
                Process.Start(New ProcessStartInfo(filePath) With {.UseShellExecute = True})
            Catch ex As Exception
                MessageBox.Show(Me, "Impossibile aprire il file:" & Environment.NewLine & ex.Message,
                                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    Private Sub mnuFileExit_Click(sender As Object, e As EventArgs) Handles mnuFileExit.Click
        Close()
    End Sub

    Private Sub mnuHelpAbout_Click(sender As Object, e As EventArgs) Handles mnuHelpAbout.Click
        Dim help = String.Join(Environment.NewLine, {
            "Visualizzatore CSV",
            "",
            "• Apri un file con File > Apri, oppure trascinalo nella finestra.",
            "• Separatore (; o ,) e codifica vengono rilevati automaticamente; si possono forzare dalla barra strumenti.",
            "• Ordinamento: clic sull'intestazione di colonna (di nuovo per invertire).",
            "  Ctrl+clic aggiunge altre colonne all'ordinamento.",
            "• Filtri: ricerca libera su tutte le colonne, oppure filtri per colonna combinabili.",
            "  Tasto destro su una cella: mostra solo / escludi quel valore.",
            "• Scheda Grafico: scegli categorie (asse X), valori (asse Y) e aggregazione.",
            "  Il grafico usa sempre le righe filtrate.",
            "• Visualizza > Ricerca e filtri (Ctrl+F) mostra o nasconde il pannello; i filtri restano attivi.",
            "• Modifica > Abilita modifica dei dati (Ctrl+E): doppio clic o F2 su una cella per modificarla,",
            "  ultima riga vuota per aggiungere, selezione della riga a sinistra + Canc per eliminare.",
            "  File > Salva (Ctrl+S) riscrive il file con lo stesso separatore e la stessa codifica.",
            "• Trova nella tabella (Ctrl+Maiusc+F): evidenzia il testo in giallo senza nascondere righe;",
            "  Primo risultato (Maiusc+F3) e Successivo (F3 o Invio) spostano la selezione sulle celle trovate.",
            "• Tasto destro sull'intestazione (o Modifica > Rinomina colonna, Ctrl+R) per rinominare una colonna.",
            "• File > File recenti riapre gli ultimi file; quanti ricordarne si imposta in Strumenti > Opzioni.",
            "• File > Esporta salva le righe visibili in un nuovo CSV (con il separatore scelto) oppure in Excel (Ctrl+L),",
            "  formattate come tabella Excel con numeri e date veri."})
        MessageBox.Show(Me, help, "Guida rapida", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

#End Region

#Region "Stato dell'interfaccia"

    Private Sub SetBusy(busy As Boolean)
        UseWaitCursor = busy
        tsMain.Enabled = Not busy
        mnuMain.Enabled = Not busy
        grpFilters.Enabled = Not busy
        tabMain.Enabled = Not busy
    End Sub

    Private Sub UpdateUiState()
        Dim hasData = _table IsNot Nothing
        mnuFileReload.Enabled = hasData
        tsbReload.Enabled = hasData
        mnuFileExport.Enabled = hasData
        tsbExport.Enabled = hasData
        tsbClearSort.Enabled = hasData
        grpFilters.Enabled = hasData
        btnChartRefresh.Enabled = hasData
        btnChartSave.Enabled = hasData
        mnuFileSave.Enabled = hasData AndAlso _isDirty
        tsbSave.Enabled = hasData AndAlso _isDirty
        mnuFileSaveAs.Enabled = hasData
        mnuEditEnable.Enabled = hasData
        tsbEdit.Enabled = hasData
        mnuEditUndo.Enabled = hasData AndAlso _isDirty
        mnuEditRenameColumn.Enabled = hasData
        tsbFindFirst.Enabled = hasData
        tsbFindNext.Enabled = hasData
        mnuEditFindFirst.Enabled = hasData
        mnuEditFindNext.Enabled = hasData
        mnuFileExportExcel.Enabled = hasData
        tsbExportExcel.Enabled = hasData
    End Sub

    ''' <summary>Righe presenti (escluse quelle eliminate e non ancora salvate).</summary>
    Private Function CountCurrentRows() As Integer
        Dim count = 0
        For Each row As DataRow In _table.Rows
            If row.RowState <> DataRowState.Deleted Then count += 1
        Next
        Return count
    End Function

    Private Sub UpdateStatus()
        If _table Is Nothing Then
            tsslFile.Text = "Nessun file aperto: usa File > Apri oppure trascina un file CSV nella finestra."
            tsslRows.Text = String.Empty
            tsslSort.Text = String.Empty
            tsslFormat.Text = String.Empty
            Return
        End If

        tsslFile.Text = _currentFile
        tsslFile.ToolTipText = _currentFile
        Dim totalRows = CountCurrentRows()
        Dim filtersActive = _filters.Count > 0 OrElse txtSearch.Text.Trim().Length > 0
        Dim rowsText = String.Format(CultureInfo.CurrentCulture, "Righe: {0:N0} di {1:N0}   Colonne: {2:N0}",
                                     _view.Count, totalRows, _table.Columns.Count)
        If filtersActive AndAlso SplitContainer1.Panel1Collapsed Then rowsText &= "   (filtri attivi, pannello nascosto)"
        If IsEditMode Then rowsText &= "   MODIFICA ABILITATA"
        If _isDirty Then rowsText &= "   - modifiche non salvate"
        tsslRows.Text = rowsText
        tsslRows.ForeColor = If(_isDirty OrElse IsEditMode, Color.DarkRed,
                             If(filtersActive, Color.DarkBlue, SystemColors.ControlText))

        If _sortItems.Count = 0 Then
            tsslSort.Text = "Nessun ordinamento"
        Else
            tsslSort.Text = "Ordinamento: " & String.Join(", ", _sortItems.Select(
                Function(s) _table.Columns(s.ColumnName).Caption & If(s.Descending, " ↓", " ↑")))
        End If

        If _lastResult IsNot Nothing Then
            Dim delimiterText = If(_lastResult.Delimiter = ";"c, "punto e virgola", "virgola")
            Dim encodingText = If(_lastResult.Encoding IsNot Nothing, _lastResult.Encoding.WebName.ToUpperInvariant(), "-")
            Dim format = "Separatore: " & delimiterText & "   Codifica: " & encodingText
            If _lastResult.IrregularRows > 0 Then
                format &= String.Format(CultureInfo.CurrentCulture, "   Righe con numero di campi irregolare: {0:N0}", _lastResult.IrregularRows)
            End If
            tsslFormat.Text = format
        End If
    End Sub

    Private Sub mnuEsci_Click(sender As Object, e As EventArgs) Handles mnuEsci.Click
        Call mnuFileExit_Click(Me, Nothing)
    End Sub






#End Region

End Class
