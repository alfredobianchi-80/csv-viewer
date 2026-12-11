<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.mnuMain = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileOpen = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileReload = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuFileSave = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSaveAs = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileExport = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileExportExcel = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSep2 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuFileRecent = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSep3 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuFileExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEdit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditEnable = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuEditRenameColumn = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditUndo = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditSep2 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuEditFind = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditFindFirst = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEditFindNext = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuView = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuViewFilters = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTools = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuToolsOptions = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHelpAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEsci = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsMain = New System.Windows.Forms.ToolStrip()
        Me.tsbOpen = New System.Windows.Forms.ToolStripButton()
        Me.tsbReload = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbSave = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbExportExcel = New System.Windows.Forms.ToolStripButton()
        Me.tsSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslDelimiter = New System.Windows.Forms.ToolStripLabel()
        Me.tscboDelimiter = New System.Windows.Forms.ToolStripComboBox()
        Me.tslEncoding = New System.Windows.Forms.ToolStripLabel()
        Me.tscboEncoding = New System.Windows.Forms.ToolStripComboBox()
        Me.tsSep2 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbHeader = New System.Windows.Forms.ToolStripButton()
        Me.tsbInferTypes = New System.Windows.Forms.ToolStripButton()
        Me.tsSep3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbToggleFilters = New System.Windows.Forms.ToolStripButton()
        Me.tsbEdit = New System.Windows.Forms.ToolStripButton()
        Me.tsSep4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbClearSort = New System.Windows.Forms.ToolStripButton()
        Me.tsbExport = New System.Windows.Forms.ToolStripButton()
        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.tabData = New System.Windows.Forms.TabPage()
        Me.dgvData = New System.Windows.Forms.DataGridView()
        Me.cmsGrid = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.tsmiFilterEqual = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiFilterNotEqual = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiGridSep = New System.Windows.Forms.ToolStripSeparator()
        Me.tsmiCopy = New System.Windows.Forms.ToolStripMenuItem()
        Me.tabChart = New System.Windows.Forms.TabPage()
        Me.splitChart = New System.Windows.Forms.SplitContainer()
        Me.flpChartOptions = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblChartType = New System.Windows.Forms.Label()
        Me.cboChartType = New System.Windows.Forms.ComboBox()
        Me.lblChartX = New System.Windows.Forms.Label()
        Me.cboChartX = New System.Windows.Forms.ComboBox()
        Me.lblChartY = New System.Windows.Forms.Label()
        Me.clbChartY = New System.Windows.Forms.CheckedListBox()
        Me.lblAggregation = New System.Windows.Forms.Label()
        Me.cboAggregation = New System.Windows.Forms.ComboBox()
        Me.lblMaxPoints = New System.Windows.Forms.Label()
        Me.nudMaxPoints = New System.Windows.Forms.NumericUpDown()
        Me.chkSortByValue = New System.Windows.Forms.CheckBox()
        Me.chkShowLabels = New System.Windows.Forms.CheckBox()
        Me.chkAutoRefresh = New System.Windows.Forms.CheckBox()
        Me.btnChartRefresh = New System.Windows.Forms.Button()
        Me.btnChartSave = New System.Windows.Forms.Button()
        Me.lblChartInfo = New System.Windows.Forms.Label()
        Me.chartMain = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.cmsHeader = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.tsmiRenameColumn = New System.Windows.Forms.ToolStripMenuItem()
        Me.ssMain = New System.Windows.Forms.StatusStrip()
        Me.tsslFile = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsslRows = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsslSort = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsslFormat = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ofdOpen = New System.Windows.Forms.OpenFileDialog()
        Me.sfdExport = New System.Windows.Forms.SaveFileDialog()
        Me.sfdChart = New System.Windows.Forms.SaveFileDialog()
        Me.sfdSave = New System.Windows.Forms.SaveFileDialog()
        Me.tmrSearch = New System.Windows.Forms.Timer(Me.components)
        Me.tmrFind = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblFilterColumn = New System.Windows.Forms.Label()
        Me.cboFilterColumn = New System.Windows.Forms.ComboBox()
        Me.cboFilterOperator = New System.Windows.Forms.ComboBox()
        Me.txtFilterValue = New System.Windows.Forms.TextBox()
        Me.btnAddFilter = New System.Windows.Forms.Button()
        Me.cboCombine = New System.Windows.Forms.ComboBox()
        Me.btnRemoveFilter = New System.Windows.Forms.Button()
        Me.btnClearFilters = New System.Windows.Forms.Button()
        Me.lstFilters = New System.Windows.Forms.ListBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.grpFilters = New System.Windows.Forms.GroupBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.tslFindResult = New System.Windows.Forms.Label()
        Me.tsbFindNext = New System.Windows.Forms.Button()
        Me.tsbFindFirst = New System.Windows.Forms.Button()
        Me.tstxtFind = New System.Windows.Forms.TextBox()
        Me.tslFind = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.mnuMain.SuspendLayout()
        Me.tsMain.SuspendLayout()
        Me.tabMain.SuspendLayout()
        Me.tabData.SuspendLayout()
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.cmsGrid.SuspendLayout()
        Me.tabChart.SuspendLayout()
        CType(Me.splitChart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitChart.Panel1.SuspendLayout()
        Me.splitChart.Panel2.SuspendLayout()
        Me.splitChart.SuspendLayout()
        Me.flpChartOptions.SuspendLayout()
        CType(Me.nudMaxPoints, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.cmsHeader.SuspendLayout()
        Me.ssMain.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.grpFilters.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'mnuMain
        '
        Me.mnuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuEdit, Me.mnuView, Me.mnuTools, Me.mnuHelp, Me.mnuEsci})
        Me.mnuMain.Location = New System.Drawing.Point(0, 0)
        Me.mnuMain.Name = "mnuMain"
        Me.mnuMain.Size = New System.Drawing.Size(1084, 24)
        Me.mnuMain.TabIndex = 0
        '
        'mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFileOpen, Me.mnuFileReload, Me.mnuFileSep1, Me.mnuFileSave, Me.mnuFileSaveAs, Me.mnuFileExport, Me.mnuFileExportExcel, Me.mnuFileSep2, Me.mnuFileRecent, Me.mnuFileSep3, Me.mnuFileExit})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New System.Drawing.Size(37, 20)
        Me.mnuFile.Text = "&File"
        '
        'mnuFileOpen
        '
        Me.mnuFileOpen.Name = "mnuFileOpen"
        Me.mnuFileOpen.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.mnuFileOpen.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileOpen.Text = "&Apri..."
        '
        'mnuFileReload
        '
        Me.mnuFileReload.Name = "mnuFileReload"
        Me.mnuFileReload.ShortcutKeys = System.Windows.Forms.Keys.F5
        Me.mnuFileReload.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileReload.Text = "&Ricarica"
        '
        'mnuFileSep1
        '
        Me.mnuFileSep1.Name = "mnuFileSep1"
        Me.mnuFileSep1.Size = New System.Drawing.Size(276, 6)
        '
        'mnuFileSave
        '
        Me.mnuFileSave.Name = "mnuFileSave"
        Me.mnuFileSave.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnuFileSave.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileSave.Text = "&Salva"
        '
        'mnuFileSaveAs
        '
        Me.mnuFileSaveAs.Name = "mnuFileSaveAs"
        Me.mnuFileSaveAs.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Shift) _
            Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnuFileSaveAs.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileSaveAs.Text = "Salva &con nome..."
        '
        'mnuFileExport
        '
        Me.mnuFileExport.Name = "mnuFileExport"
        Me.mnuFileExport.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileExport.Text = "&Esporta righe visibili in CSV..."
        '
        'mnuFileExportExcel
        '
        Me.mnuFileExportExcel.Name = "mnuFileExportExcel"
        Me.mnuFileExportExcel.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.L), System.Windows.Forms.Keys)
        Me.mnuFileExportExcel.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileExportExcel.Text = "Esporta righe visibili in E&xcel..."
        '
        'mnuFileSep2
        '
        Me.mnuFileSep2.Name = "mnuFileSep2"
        Me.mnuFileSep2.Size = New System.Drawing.Size(276, 6)
        '
        'mnuFileRecent
        '
        Me.mnuFileRecent.Name = "mnuFileRecent"
        Me.mnuFileRecent.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileRecent.Text = "File &recenti"
        '
        'mnuFileSep3
        '
        Me.mnuFileSep3.Name = "mnuFileSep3"
        Me.mnuFileSep3.Size = New System.Drawing.Size(276, 6)
        '
        'mnuFileExit
        '
        Me.mnuFileExit.Name = "mnuFileExit"
        Me.mnuFileExit.Size = New System.Drawing.Size(279, 22)
        Me.mnuFileExit.Text = "E&sci"
        '
        'mnuEdit
        '
        Me.mnuEdit.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuEditEnable, Me.mnuEditSep1, Me.mnuEditRenameColumn, Me.mnuEditUndo, Me.mnuEditSep2, Me.mnuEditFind, Me.mnuEditFindFirst, Me.mnuEditFindNext})
        Me.mnuEdit.Name = "mnuEdit"
        Me.mnuEdit.Size = New System.Drawing.Size(66, 20)
        Me.mnuEdit.Text = "&Modifica"
        '
        'mnuEditEnable
        '
        Me.mnuEditEnable.CheckOnClick = True
        Me.mnuEditEnable.Name = "mnuEditEnable"
        Me.mnuEditEnable.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.mnuEditEnable.Size = New System.Drawing.Size(290, 22)
        Me.mnuEditEnable.Text = "&Abilita modifica dei dati"
        '
        'mnuEditSep1
        '
        Me.mnuEditSep1.Name = "mnuEditSep1"
        Me.mnuEditSep1.Size = New System.Drawing.Size(287, 6)
        '
        'mnuEditRenameColumn
        '
        Me.mnuEditRenameColumn.Name = "mnuEditRenameColumn"
        Me.mnuEditRenameColumn.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.mnuEditRenameColumn.Size = New System.Drawing.Size(290, 22)
        Me.mnuEditRenameColumn.Text = "&Rinomina colonna selezionata..."
        '
        'mnuEditUndo
        '
        Me.mnuEditUndo.Name = "mnuEditUndo"
        Me.mnuEditUndo.Size = New System.Drawing.Size(290, 22)
        Me.mnuEditUndo.Text = "A&nnulla tutte le modifiche non salvate"
        '
        'mnuEditSep2
        '
        Me.mnuEditSep2.Name = "mnuEditSep2"
        Me.mnuEditSep2.Size = New System.Drawing.Size(287, 6)
        '
        'mnuEditFind
        '
        Me.mnuEditFind.Name = "mnuEditFind"
        Me.mnuEditFind.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Shift) _
            Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.mnuEditFind.Size = New System.Drawing.Size(290, 22)
        Me.mnuEditFind.Text = "&Trova nella tabella..."
        '
        'mnuEditFindFirst
        '
        Me.mnuEditFindFirst.Name = "mnuEditFindFirst"
        Me.mnuEditFindFirst.ShortcutKeyDisplayString = "Maiusc+F3"
        Me.mnuEditFindFirst.ShortcutKeys = CType((System.Windows.Forms.Keys.Shift Or System.Windows.Forms.Keys.F3), System.Windows.Forms.Keys)
        Me.mnuEditFindFirst.Size = New System.Drawing.Size(290, 22)
        Me.mnuEditFindFirst.Text = "&Primo risultato"
        '
        'mnuEditFindNext
        '
        Me.mnuEditFindNext.Name = "mnuEditFindNext"
        Me.mnuEditFindNext.ShortcutKeys = System.Windows.Forms.Keys.F3
        Me.mnuEditFindNext.Size = New System.Drawing.Size(290, 22)
        Me.mnuEditFindNext.Text = "Risultato &successivo"
        '
        'mnuView
        '
        Me.mnuView.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuViewFilters})
        Me.mnuView.Name = "mnuView"
        Me.mnuView.Size = New System.Drawing.Size(69, 20)
        Me.mnuView.Text = "&Visualizza"
        '
        'mnuViewFilters
        '
        Me.mnuViewFilters.Checked = True
        Me.mnuViewFilters.CheckOnClick = True
        Me.mnuViewFilters.CheckState = System.Windows.Forms.CheckState.Checked
        Me.mnuViewFilters.Name = "mnuViewFilters"
        Me.mnuViewFilters.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.mnuViewFilters.Size = New System.Drawing.Size(193, 22)
        Me.mnuViewFilters.Text = "&Ricerca e filtri"
        '
        'mnuTools
        '
        Me.mnuTools.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuToolsOptions})
        Me.mnuTools.Name = "mnuTools"
        Me.mnuTools.Size = New System.Drawing.Size(71, 20)
        Me.mnuTools.Text = "S&trumenti"
        '
        'mnuToolsOptions
        '
        Me.mnuToolsOptions.Name = "mnuToolsOptions"
        Me.mnuToolsOptions.Size = New System.Drawing.Size(124, 22)
        Me.mnuToolsOptions.Text = "&Opzioni..."
        '
        'mnuHelp
        '
        Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuHelpAbout})
        Me.mnuHelp.Name = "mnuHelp"
        Me.mnuHelp.Size = New System.Drawing.Size(24, 20)
        Me.mnuHelp.Text = "&?"
        '
        'mnuHelpAbout
        '
        Me.mnuHelpAbout.Name = "mnuHelpAbout"
        Me.mnuHelpAbout.Size = New System.Drawing.Size(150, 22)
        Me.mnuHelpAbout.Text = "&Guida rapida..."
        '
        'mnuEsci
        '
        Me.mnuEsci.Name = "mnuEsci"
        Me.mnuEsci.Size = New System.Drawing.Size(39, 20)
        Me.mnuEsci.Text = "&Esci"
        '
        'tsMain
        '
        Me.tsMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.tsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbOpen, Me.tsbReload, Me.ToolStripSeparator1, Me.tsbSave, Me.ToolStripSeparator2, Me.tsbExportExcel, Me.tsSep1, Me.tslDelimiter, Me.tscboDelimiter, Me.tslEncoding, Me.tscboEncoding, Me.tsSep2, Me.tsbHeader, Me.tsbInferTypes, Me.tsSep3, Me.tsbToggleFilters, Me.tsbEdit, Me.tsSep4, Me.tsbClearSort, Me.tsbExport})
        Me.tsMain.Location = New System.Drawing.Point(0, 24)
        Me.tsMain.Name = "tsMain"
        Me.tsMain.Padding = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.tsMain.Size = New System.Drawing.Size(1084, 27)
        Me.tsMain.TabIndex = 1
        '
        'tsbOpen
        '
        Me.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbOpen.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tsbOpen.Name = "tsbOpen"
        Me.tsbOpen.Size = New System.Drawing.Size(67, 20)
        Me.tsbOpen.Text = "Apri CSV..."
        Me.tsbOpen.ToolTipText = "Apri un file CSV (Ctrl+O). Puoi anche trascinare il file nella finestra."
        '
        'tsbReload
        '
        Me.tsbReload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbReload.Name = "tsbReload"
        Me.tsbReload.Size = New System.Drawing.Size(52, 20)
        Me.tsbReload.Text = "Ricarica"
        Me.tsbReload.ToolTipText = "Rilegge il file da disco (F5)"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 23)
        '
        'tsbSave
        '
        Me.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbSave.Name = "tsbSave"
        Me.tsbSave.Size = New System.Drawing.Size(38, 20)
        Me.tsbSave.Text = "Salva"
        Me.tsbSave.ToolTipText = "Salva le modifiche nel file (Ctrl+S)"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 23)
        '
        'tsbExportExcel
        '
        Me.tsbExportExcel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbExportExcel.Name = "tsbExportExcel"
        Me.tsbExportExcel.Size = New System.Drawing.Size(61, 20)
        Me.tsbExportExcel.Text = "to Excel..."
        Me.tsbExportExcel.ToolTipText = "Salva le righe visibili (filtrate e ordinate) in un file Excel, formattate come t" &
    "abella (Ctrl+L)"
        '
        'tsSep1
        '
        Me.tsSep1.Name = "tsSep1"
        Me.tsSep1.Size = New System.Drawing.Size(6, 23)
        '
        'tslDelimiter
        '
        Me.tslDelimiter.Name = "tslDelimiter"
        Me.tslDelimiter.Size = New System.Drawing.Size(66, 20)
        Me.tslDelimiter.Text = "Separatore:"
        '
        'tscboDelimiter
        '
        Me.tscboDelimiter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.tscboDelimiter.Items.AddRange(New Object() {"Automatico", "Punto e virgola ( ; )", "Virgola ( , )"})
        Me.tscboDelimiter.Name = "tscboDelimiter"
        Me.tscboDelimiter.Size = New System.Drawing.Size(130, 23)
        Me.tscboDelimiter.ToolTipText = "Separatore di campo del file"
        '
        'tslEncoding
        '
        Me.tslEncoding.Name = "tslEncoding"
        Me.tslEncoding.Size = New System.Drawing.Size(54, 20)
        Me.tslEncoding.Text = "Codifica:"
        '
        'tscboEncoding
        '
        Me.tscboEncoding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.tscboEncoding.Items.AddRange(New Object() {"Automatica", "UTF-8", "ANSI (Windows-1252)"})
        Me.tscboEncoding.Name = "tscboEncoding"
        Me.tscboEncoding.Size = New System.Drawing.Size(120, 23)
        Me.tscboEncoding.ToolTipText = "Codifica dei caratteri del file"
        '
        'tsSep2
        '
        Me.tsSep2.Name = "tsSep2"
        Me.tsSep2.Size = New System.Drawing.Size(6, 23)
        '
        'tsbHeader
        '
        Me.tsbHeader.Checked = True
        Me.tsbHeader.CheckOnClick = True
        Me.tsbHeader.CheckState = System.Windows.Forms.CheckState.Checked
        Me.tsbHeader.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbHeader.Name = "tsbHeader"
        Me.tsbHeader.Size = New System.Drawing.Size(142, 20)
        Me.tsbHeader.Text = "Prima riga = intestazione"
        Me.tsbHeader.ToolTipText = "Se attivo, la prima riga del file contiene i nomi delle colonne"
        '
        'tsbInferTypes
        '
        Me.tsbInferTypes.Checked = True
        Me.tsbInferTypes.CheckOnClick = True
        Me.tsbInferTypes.CheckState = System.Windows.Forms.CheckState.Checked
        Me.tsbInferTypes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbInferTypes.Name = "tsbInferTypes"
        Me.tsbInferTypes.Size = New System.Drawing.Size(138, 20)
        Me.tsbInferTypes.Text = "Riconosci numeri e date"
        Me.tsbInferTypes.ToolTipText = "Se attivo, le colonne numeriche e di data vengono ordinate e filtrate come tali (" &
    "necessario per i grafici)"
        '
        'tsSep3
        '
        Me.tsSep3.Name = "tsSep3"
        Me.tsSep3.Size = New System.Drawing.Size(6, 23)
        '
        'tsbToggleFilters
        '
        Me.tsbToggleFilters.Checked = True
        Me.tsbToggleFilters.CheckOnClick = True
        Me.tsbToggleFilters.CheckState = System.Windows.Forms.CheckState.Checked
        Me.tsbToggleFilters.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbToggleFilters.Name = "tsbToggleFilters"
        Me.tsbToggleFilters.Size = New System.Drawing.Size(82, 20)
        Me.tsbToggleFilters.Text = "Ricerca e filtri"
        Me.tsbToggleFilters.ToolTipText = "Mostra o nasconde il pannello di ricerca e filtri (Ctrl+F). I filtri attivi resta" &
    "no applicati."
        '
        'tsbEdit
        '
        Me.tsbEdit.CheckOnClick = True
        Me.tsbEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbEdit.Name = "tsbEdit"
        Me.tsbEdit.Size = New System.Drawing.Size(81, 19)
        Me.tsbEdit.Text = "Modifica dati"
        Me.tsbEdit.ToolTipText = "Abilita la modifica delle celle, l'aggiunta e l'eliminazione di righe (Ctrl+E)"
        '
        'tsSep4
        '
        Me.tsSep4.Name = "tsSep4"
        Me.tsSep4.Size = New System.Drawing.Size(6, 23)
        '
        'tsbClearSort
        '
        Me.tsbClearSort.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbClearSort.Name = "tsbClearSort"
        Me.tsbClearSort.Size = New System.Drawing.Size(127, 19)
        Me.tsbClearSort.Text = "Rimuovi ordinamento"
        Me.tsbClearSort.ToolTipText = "Ripristina l'ordine originale delle righe"
        '
        'tsbExport
        '
        Me.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsbExport.Name = "tsbExport"
        Me.tsbExport.Size = New System.Drawing.Size(83, 19)
        Me.tsbExport.Text = "Esporta CSV..."
        Me.tsbExport.ToolTipText = "Salva in un nuovo CSV le righe visibili (filtrate e ordinate)"
        '
        'tabMain
        '
        Me.tabMain.Controls.Add(Me.tabData)
        Me.tabMain.Controls.Add(Me.tabChart)
        Me.tabMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabMain.Location = New System.Drawing.Point(0, 0)
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.Size = New System.Drawing.Size(1075, 454)
        Me.tabMain.TabIndex = 3
        '
        'tabData
        '
        Me.tabData.Controls.Add(Me.dgvData)
        Me.tabData.Location = New System.Drawing.Point(4, 22)
        Me.tabData.Name = "tabData"
        Me.tabData.Padding = New System.Windows.Forms.Padding(3)
        Me.tabData.Size = New System.Drawing.Size(1067, 428)
        Me.tabData.TabIndex = 0
        Me.tabData.Text = "Tabella dati"
        Me.tabData.UseVisualStyleBackColor = True
        '
        'dgvData
        '
        Me.dgvData.AllowDrop = True
        Me.dgvData.AllowUserToAddRows = False
        Me.dgvData.AllowUserToDeleteRows = False
        Me.dgvData.AllowUserToOrderColumns = True
        Me.dgvData.AllowUserToResizeRows = False
        Me.dgvData.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvData.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvData.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvData.ContextMenuStrip = Me.cmsGrid
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvData.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvData.Location = New System.Drawing.Point(3, 3)
        Me.dgvData.Name = "dgvData"
        Me.dgvData.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvData.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvData.RowHeadersVisible = False
        Me.dgvData.Size = New System.Drawing.Size(1061, 422)
        Me.dgvData.TabIndex = 0
        '
        'cmsGrid
        '
        Me.cmsGrid.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsmiFilterEqual, Me.tsmiFilterNotEqual, Me.tsmiGridSep, Me.tsmiCopy})
        Me.cmsGrid.Name = "cmsGrid"
        Me.cmsGrid.Size = New System.Drawing.Size(236, 76)
        '
        'tsmiFilterEqual
        '
        Me.tsmiFilterEqual.Name = "tsmiFilterEqual"
        Me.tsmiFilterEqual.Size = New System.Drawing.Size(235, 22)
        Me.tsmiFilterEqual.Text = "Mostra solo questo valore"
        '
        'tsmiFilterNotEqual
        '
        Me.tsmiFilterNotEqual.Name = "tsmiFilterNotEqual"
        Me.tsmiFilterNotEqual.Size = New System.Drawing.Size(235, 22)
        Me.tsmiFilterNotEqual.Text = "Escludi questo valore"
        '
        'tsmiGridSep
        '
        Me.tsmiGridSep.Name = "tsmiGridSep"
        Me.tsmiGridSep.Size = New System.Drawing.Size(232, 6)
        '
        'tsmiCopy
        '
        Me.tsmiCopy.Name = "tsmiCopy"
        Me.tsmiCopy.ShortcutKeyDisplayString = "Ctrl+C"
        Me.tsmiCopy.Size = New System.Drawing.Size(235, 22)
        Me.tsmiCopy.Text = "Copia celle selezionate"
        '
        'tabChart
        '
        Me.tabChart.Controls.Add(Me.splitChart)
        Me.tabChart.Location = New System.Drawing.Point(4, 22)
        Me.tabChart.Name = "tabChart"
        Me.tabChart.Padding = New System.Windows.Forms.Padding(3)
        Me.tabChart.Size = New System.Drawing.Size(1067, 428)
        Me.tabChart.TabIndex = 1
        Me.tabChart.Text = "Grafico"
        Me.tabChart.UseVisualStyleBackColor = True
        '
        'splitChart
        '
        Me.splitChart.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitChart.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.splitChart.Location = New System.Drawing.Point(3, 3)
        Me.splitChart.Name = "splitChart"
        '
        'splitChart.Panel1
        '
        Me.splitChart.Panel1.Controls.Add(Me.flpChartOptions)
        Me.splitChart.Panel1MinSize = 200
        '
        'splitChart.Panel2
        '
        Me.splitChart.Panel2.Controls.Add(Me.chartMain)
        Me.splitChart.Size = New System.Drawing.Size(1061, 422)
        Me.splitChart.SplitterDistance = 250
        Me.splitChart.TabIndex = 0
        '
        'flpChartOptions
        '
        Me.flpChartOptions.AutoScroll = True
        Me.flpChartOptions.Controls.Add(Me.lblChartType)
        Me.flpChartOptions.Controls.Add(Me.cboChartType)
        Me.flpChartOptions.Controls.Add(Me.lblChartX)
        Me.flpChartOptions.Controls.Add(Me.cboChartX)
        Me.flpChartOptions.Controls.Add(Me.lblChartY)
        Me.flpChartOptions.Controls.Add(Me.clbChartY)
        Me.flpChartOptions.Controls.Add(Me.lblAggregation)
        Me.flpChartOptions.Controls.Add(Me.cboAggregation)
        Me.flpChartOptions.Controls.Add(Me.lblMaxPoints)
        Me.flpChartOptions.Controls.Add(Me.nudMaxPoints)
        Me.flpChartOptions.Controls.Add(Me.chkSortByValue)
        Me.flpChartOptions.Controls.Add(Me.chkShowLabels)
        Me.flpChartOptions.Controls.Add(Me.chkAutoRefresh)
        Me.flpChartOptions.Controls.Add(Me.btnChartRefresh)
        Me.flpChartOptions.Controls.Add(Me.btnChartSave)
        Me.flpChartOptions.Controls.Add(Me.lblChartInfo)
        Me.flpChartOptions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpChartOptions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpChartOptions.Location = New System.Drawing.Point(0, 0)
        Me.flpChartOptions.Name = "flpChartOptions"
        Me.flpChartOptions.Padding = New System.Windows.Forms.Padding(4)
        Me.flpChartOptions.Size = New System.Drawing.Size(250, 422)
        Me.flpChartOptions.TabIndex = 0
        Me.flpChartOptions.WrapContents = False
        '
        'lblChartType
        '
        Me.lblChartType.AutoSize = True
        Me.lblChartType.Location = New System.Drawing.Point(7, 7)
        Me.lblChartType.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.lblChartType.Name = "lblChartType"
        Me.lblChartType.Size = New System.Drawing.Size(77, 13)
        Me.lblChartType.TabIndex = 0
        Me.lblChartType.Text = "Tipo di grafico:"
        '
        'cboChartType
        '
        Me.cboChartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboChartType.FormattingEnabled = True
        Me.cboChartType.Items.AddRange(New Object() {"Istogramma (colonne)", "Barre orizzontali", "Linee", "Linee smussate", "Area", "Torta", "Ciambella", "Dispersione (punti)"})
        Me.cboChartType.Location = New System.Drawing.Point(7, 23)
        Me.cboChartType.Name = "cboChartType"
        Me.cboChartType.Size = New System.Drawing.Size(220, 21)
        Me.cboChartType.TabIndex = 1
        '
        'lblChartX
        '
        Me.lblChartX.AutoSize = True
        Me.lblChartX.Location = New System.Drawing.Point(7, 50)
        Me.lblChartX.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.lblChartX.Name = "lblChartX"
        Me.lblChartX.Size = New System.Drawing.Size(98, 13)
        Me.lblChartX.TabIndex = 2
        Me.lblChartX.Text = "Asse X / categorie:"
        '
        'cboChartX
        '
        Me.cboChartX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboChartX.FormattingEnabled = True
        Me.cboChartX.Location = New System.Drawing.Point(7, 66)
        Me.cboChartX.MaxDropDownItems = 20
        Me.cboChartX.Name = "cboChartX"
        Me.cboChartX.Size = New System.Drawing.Size(220, 21)
        Me.cboChartX.TabIndex = 3
        '
        'lblChartY
        '
        Me.lblChartY.AutoSize = True
        Me.lblChartY.Location = New System.Drawing.Point(7, 93)
        Me.lblChartY.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.lblChartY.Name = "lblChartY"
        Me.lblChartY.Size = New System.Drawing.Size(170, 13)
        Me.lblChartY.TabIndex = 4
        Me.lblChartY.Text = "Valori asse Y (colonne numeriche):"
        '
        'clbChartY
        '
        Me.clbChartY.CheckOnClick = True
        Me.clbChartY.FormattingEnabled = True
        Me.clbChartY.IntegralHeight = False
        Me.clbChartY.Location = New System.Drawing.Point(7, 109)
        Me.clbChartY.Name = "clbChartY"
        Me.clbChartY.Size = New System.Drawing.Size(220, 110)
        Me.clbChartY.TabIndex = 5
        '
        'lblAggregation
        '
        Me.lblAggregation.AutoSize = True
        Me.lblAggregation.Location = New System.Drawing.Point(7, 225)
        Me.lblAggregation.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.lblAggregation.Name = "lblAggregation"
        Me.lblAggregation.Size = New System.Drawing.Size(140, 13)
        Me.lblAggregation.TabIndex = 6
        Me.lblAggregation.Text = "Aggregazione per categoria:"
        '
        'cboAggregation
        '
        Me.cboAggregation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAggregation.FormattingEnabled = True
        Me.cboAggregation.Items.AddRange(New Object() {"Nessuna (un punto per riga)", "Somma", "Media", "Conteggio", "Minimo", "Massimo"})
        Me.cboAggregation.Location = New System.Drawing.Point(7, 241)
        Me.cboAggregation.Name = "cboAggregation"
        Me.cboAggregation.Size = New System.Drawing.Size(220, 21)
        Me.cboAggregation.TabIndex = 7
        '
        'lblMaxPoints
        '
        Me.lblMaxPoints.AutoSize = True
        Me.lblMaxPoints.Location = New System.Drawing.Point(7, 268)
        Me.lblMaxPoints.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.lblMaxPoints.Name = "lblMaxPoints"
        Me.lblMaxPoints.Size = New System.Drawing.Size(182, 13)
        Me.lblMaxPoints.TabIndex = 8
        Me.lblMaxPoints.Text = "Numero massimo di punti / categorie:"
        '
        'nudMaxPoints
        '
        Me.nudMaxPoints.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.nudMaxPoints.Location = New System.Drawing.Point(7, 284)
        Me.nudMaxPoints.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudMaxPoints.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudMaxPoints.Name = "nudMaxPoints"
        Me.nudMaxPoints.Size = New System.Drawing.Size(100, 20)
        Me.nudMaxPoints.TabIndex = 9
        Me.nudMaxPoints.ThousandsSeparator = True
        Me.nudMaxPoints.Value = New Decimal(New Integer() {50, 0, 0, 0})
        '
        'chkSortByValue
        '
        Me.chkSortByValue.AutoSize = True
        Me.chkSortByValue.Location = New System.Drawing.Point(7, 310)
        Me.chkSortByValue.Name = "chkSortByValue"
        Me.chkSortByValue.Size = New System.Drawing.Size(183, 17)
        Me.chkSortByValue.TabIndex = 10
        Me.chkSortByValue.Text = "Categorie per valore decrescente"
        Me.chkSortByValue.UseVisualStyleBackColor = True
        '
        'chkShowLabels
        '
        Me.chkShowLabels.AutoSize = True
        Me.chkShowLabels.Location = New System.Drawing.Point(7, 333)
        Me.chkShowLabels.Name = "chkShowLabels"
        Me.chkShowLabels.Size = New System.Drawing.Size(142, 17)
        Me.chkShowLabels.TabIndex = 11
        Me.chkShowLabels.Text = "Mostra i valori sul grafico"
        Me.chkShowLabels.UseVisualStyleBackColor = True
        '
        'chkAutoRefresh
        '
        Me.chkAutoRefresh.AutoSize = True
        Me.chkAutoRefresh.Checked = True
        Me.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAutoRefresh.Location = New System.Drawing.Point(7, 356)
        Me.chkAutoRefresh.Name = "chkAutoRefresh"
        Me.chkAutoRefresh.Size = New System.Drawing.Size(152, 17)
        Me.chkAutoRefresh.TabIndex = 12
        Me.chkAutoRefresh.Text = "Aggiorna automaticamente"
        Me.chkAutoRefresh.UseVisualStyleBackColor = True
        '
        'btnChartRefresh
        '
        Me.btnChartRefresh.Location = New System.Drawing.Point(7, 379)
        Me.btnChartRefresh.Name = "btnChartRefresh"
        Me.btnChartRefresh.Size = New System.Drawing.Size(220, 25)
        Me.btnChartRefresh.TabIndex = 13
        Me.btnChartRefresh.Text = "Aggiorna grafico"
        Me.btnChartRefresh.UseVisualStyleBackColor = True
        '
        'btnChartSave
        '
        Me.btnChartSave.Location = New System.Drawing.Point(7, 410)
        Me.btnChartSave.Name = "btnChartSave"
        Me.btnChartSave.Size = New System.Drawing.Size(220, 25)
        Me.btnChartSave.TabIndex = 14
        Me.btnChartSave.Text = "Salva immagine (PNG)..."
        Me.btnChartSave.UseVisualStyleBackColor = True
        '
        'lblChartInfo
        '
        Me.lblChartInfo.ForeColor = System.Drawing.Color.DarkRed
        Me.lblChartInfo.Location = New System.Drawing.Point(7, 438)
        Me.lblChartInfo.Name = "lblChartInfo"
        Me.lblChartInfo.Size = New System.Drawing.Size(220, 80)
        Me.lblChartInfo.TabIndex = 15
        '
        'chartMain
        '
        ChartArea1.Name = "Main"
        Me.chartMain.ChartAreas.Add(ChartArea1)
        Me.chartMain.Dock = System.Windows.Forms.DockStyle.Fill
        Legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        Legend1.Name = "Legend"
        Me.chartMain.Legends.Add(Legend1)
        Me.chartMain.Location = New System.Drawing.Point(0, 0)
        Me.chartMain.Name = "chartMain"
        Me.chartMain.Size = New System.Drawing.Size(807, 422)
        Me.chartMain.TabIndex = 0
        '
        'cmsHeader
        '
        Me.cmsHeader.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsmiRenameColumn})
        Me.cmsHeader.Name = "cmsHeader"
        Me.cmsHeader.Size = New System.Drawing.Size(181, 26)
        '
        'tsmiRenameColumn
        '
        Me.tsmiRenameColumn.Name = "tsmiRenameColumn"
        Me.tsmiRenameColumn.Size = New System.Drawing.Size(180, 22)
        Me.tsmiRenameColumn.Text = "Rinomina colonna..."
        '
        'ssMain
        '
        Me.ssMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsslFile, Me.tsslRows, Me.tsslSort, Me.tsslFormat})
        Me.ssMain.Location = New System.Drawing.Point(0, 708)
        Me.ssMain.Name = "ssMain"
        Me.ssMain.ShowItemToolTips = True
        Me.ssMain.Size = New System.Drawing.Size(1084, 22)
        Me.ssMain.TabIndex = 4
        '
        'tsslFile
        '
        Me.tsslFile.Name = "tsslFile"
        Me.tsslFile.Size = New System.Drawing.Size(1057, 17)
        Me.tsslFile.Spring = True
        Me.tsslFile.Text = "Nessun file aperto"
        Me.tsslFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tsslRows
        '
        Me.tsslRows.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.tsslRows.Name = "tsslRows"
        Me.tsslRows.Size = New System.Drawing.Size(4, 17)
        '
        'tsslSort
        '
        Me.tsslSort.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.tsslSort.Name = "tsslSort"
        Me.tsslSort.Size = New System.Drawing.Size(4, 17)
        '
        'tsslFormat
        '
        Me.tsslFormat.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.tsslFormat.Name = "tsslFormat"
        Me.tsslFormat.Size = New System.Drawing.Size(4, 17)
        '
        'ofdOpen
        '
        Me.ofdOpen.Filter = "File CSV (*.csv;*.txt)|*.csv;*.txt|Tutti i file (*.*)|*.*"
        Me.ofdOpen.Title = "Apri file CSV"
        '
        'sfdExport
        '
        Me.sfdExport.DefaultExt = "csv"
        Me.sfdExport.Filter = "File CSV (*.csv)|*.csv|Cartella di lavoro Excel (*.xlsx)|*.xlsx"
        Me.sfdExport.Title = "Esporta righe visibili"
        '
        'sfdChart
        '
        Me.sfdChart.DefaultExt = "png"
        Me.sfdChart.Filter = "Immagine PNG (*.png)|*.png"
        Me.sfdChart.Title = "Salva grafico"
        '
        'sfdSave
        '
        Me.sfdSave.DefaultExt = "csv"
        Me.sfdSave.Filter = "File CSV (*.csv)|*.csv|File di testo (*.txt)|*.txt|Tutti i file (*.*)|*.*"
        Me.sfdSave.Title = "Salva con nome"
        '
        'tmrSearch
        '
        Me.tmrSearch.Interval = 400
        '
        'tmrFind
        '
        Me.tmrFind.Interval = 300
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.lblFilterColumn)
        Me.Panel1.Controls.Add(Me.cboFilterColumn)
        Me.Panel1.Controls.Add(Me.cboFilterOperator)
        Me.Panel1.Controls.Add(Me.txtFilterValue)
        Me.Panel1.Controls.Add(Me.btnAddFilter)
        Me.Panel1.Controls.Add(Me.cboCombine)
        Me.Panel1.Controls.Add(Me.btnRemoveFilter)
        Me.Panel1.Controls.Add(Me.btnClearFilters)
        Me.Panel1.Controls.Add(Me.lstFilters)
        Me.Panel1.Location = New System.Drawing.Point(10, 19)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1061, 138)
        Me.Panel1.TabIndex = 8
        '
        'lblFilterColumn
        '
        Me.lblFilterColumn.AutoSize = True
        Me.lblFilterColumn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFilterColumn.ForeColor = System.Drawing.Color.Maroon
        Me.lblFilterColumn.Location = New System.Drawing.Point(6, 8)
        Me.lblFilterColumn.Margin = New System.Windows.Forms.Padding(3, 8, 3, 0)
        Me.lblFilterColumn.Name = "lblFilterColumn"
        Me.lblFilterColumn.Size = New System.Drawing.Size(124, 15)
        Me.lblFilterColumn.TabIndex = 7
        Me.lblFilterColumn.Text = "Filtro per colonna:"
        '
        'cboFilterColumn
        '
        Me.cboFilterColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterColumn.FormattingEnabled = True
        Me.cboFilterColumn.Location = New System.Drawing.Point(136, 4)
        Me.cboFilterColumn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 3)
        Me.cboFilterColumn.MaxDropDownItems = 20
        Me.cboFilterColumn.Name = "cboFilterColumn"
        Me.cboFilterColumn.Size = New System.Drawing.Size(180, 21)
        Me.cboFilterColumn.TabIndex = 8
        '
        'cboFilterOperator
        '
        Me.cboFilterOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterOperator.FormattingEnabled = True
        Me.cboFilterOperator.Items.AddRange(New Object() {"contiene", "non contiene", "uguale a (=)", "diverso da (<>)", "inizia con", "finisce con", "maggiore di (>)", "maggiore o uguale (>=)", "minore di (<)", "minore o uguale (<=)", "è vuoto", "non è vuoto"})
        Me.cboFilterOperator.Location = New System.Drawing.Point(322, 3)
        Me.cboFilterOperator.Margin = New System.Windows.Forms.Padding(3, 4, 3, 3)
        Me.cboFilterOperator.MaxDropDownItems = 15
        Me.cboFilterOperator.Name = "cboFilterOperator"
        Me.cboFilterOperator.Size = New System.Drawing.Size(150, 21)
        Me.cboFilterOperator.TabIndex = 9
        '
        'txtFilterValue
        '
        Me.txtFilterValue.Location = New System.Drawing.Point(479, 4)
        Me.txtFilterValue.Margin = New System.Windows.Forms.Padding(3, 4, 3, 3)
        Me.txtFilterValue.Name = "txtFilterValue"
        Me.txtFilterValue.Size = New System.Drawing.Size(180, 20)
        Me.txtFilterValue.TabIndex = 10
        '
        'btnAddFilter
        '
        Me.btnAddFilter.AutoSize = True
        Me.btnAddFilter.Location = New System.Drawing.Point(667, 3)
        Me.btnAddFilter.Name = "btnAddFilter"
        Me.btnAddFilter.Size = New System.Drawing.Size(100, 23)
        Me.btnAddFilter.TabIndex = 11
        Me.btnAddFilter.Text = "Aggiungi filtro"
        Me.btnAddFilter.UseVisualStyleBackColor = True
        '
        'cboCombine
        '
        Me.cboCombine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboCombine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCombine.FormattingEnabled = True
        Me.cboCombine.Items.AddRange(New Object() {"Righe che soddisfano TUTTI i filtri", "Righe che soddisfano ALMENO UN filtro"})
        Me.cboCombine.Location = New System.Drawing.Point(782, 5)
        Me.cboCombine.Name = "cboCombine"
        Me.cboCombine.Size = New System.Drawing.Size(274, 21)
        Me.cboCombine.TabIndex = 3
        '
        'btnRemoveFilter
        '
        Me.btnRemoveFilter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRemoveFilter.Location = New System.Drawing.Point(974, 32)
        Me.btnRemoveFilter.Name = "btnRemoveFilter"
        Me.btnRemoveFilter.Size = New System.Drawing.Size(82, 29)
        Me.btnRemoveFilter.TabIndex = 4
        Me.btnRemoveFilter.Text = "Elimina sel."
        Me.btnRemoveFilter.UseVisualStyleBackColor = True
        '
        'btnClearFilters
        '
        Me.btnClearFilters.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClearFilters.Location = New System.Drawing.Point(974, 66)
        Me.btnClearFilters.Name = "btnClearFilters"
        Me.btnClearFilters.Size = New System.Drawing.Size(82, 29)
        Me.btnClearFilters.TabIndex = 5
        Me.btnClearFilters.Text = "Svuota"
        Me.btnClearFilters.UseVisualStyleBackColor = True
        '
        'lstFilters
        '
        Me.lstFilters.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstFilters.FormattingEnabled = True
        Me.lstFilters.IntegralHeight = False
        Me.lstFilters.Location = New System.Drawing.Point(3, 32)
        Me.lstFilters.Name = "lstFilters"
        Me.lstFilters.Size = New System.Drawing.Size(965, 103)
        Me.lstFilters.TabIndex = 1
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(176, 8)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(3, 4, 20, 3)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(200, 20)
        Me.txtSearch.TabIndex = 9
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearch.ForeColor = System.Drawing.Color.Maroon
        Me.lblSearch.Location = New System.Drawing.Point(7, 9)
        Me.lblSearch.Margin = New System.Windows.Forms.Padding(3, 8, 3, 0)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(163, 15)
        Me.lblSearch.TabIndex = 10
        Me.lblSearch.Text = "Filtra in tutte le colonne:"
        Me.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'grpFilters
        '
        Me.grpFilters.Controls.Add(Me.Panel3)
        Me.grpFilters.Controls.Add(Me.Panel2)
        Me.grpFilters.Controls.Add(Me.Panel1)
        Me.grpFilters.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpFilters.Location = New System.Drawing.Point(0, 0)
        Me.grpFilters.MinimumSize = New System.Drawing.Size(0, 150)
        Me.grpFilters.Name = "grpFilters"
        Me.grpFilters.Padding = New System.Windows.Forms.Padding(6, 3, 6, 6)
        Me.grpFilters.Size = New System.Drawing.Size(1075, 192)
        Me.grpFilters.TabIndex = 2
        Me.grpFilters.TabStop = False
        Me.grpFilters.Text = "Ricerca e filtri"
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.Transparent
        Me.Panel3.Controls.Add(Me.tslFindResult)
        Me.Panel3.Controls.Add(Me.tsbFindNext)
        Me.Panel3.Controls.Add(Me.tsbFindFirst)
        Me.Panel3.Controls.Add(Me.tstxtFind)
        Me.Panel3.Controls.Add(Me.tslFind)
        Me.Panel3.Location = New System.Drawing.Point(423, 159)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(648, 33)
        Me.Panel3.TabIndex = 13
        '
        'tslFindResult
        '
        Me.tslFindResult.AutoSize = True
        Me.tslFindResult.Location = New System.Drawing.Point(509, 10)
        Me.tslFindResult.Name = "tslFindResult"
        Me.tslFindResult.Size = New System.Drawing.Size(10, 13)
        Me.tslFindResult.TabIndex = 14
        Me.tslFindResult.Text = "."
        '
        'tsbFindNext
        '
        Me.tsbFindNext.AutoSize = True
        Me.tsbFindNext.Location = New System.Drawing.Point(424, 4)
        Me.tsbFindNext.Name = "tsbFindNext"
        Me.tsbFindNext.Size = New System.Drawing.Size(79, 23)
        Me.tsbFindNext.TabIndex = 13
        Me.tsbFindNext.Text = "Successivo"
        Me.tsbFindNext.UseVisualStyleBackColor = True
        '
        'tsbFindFirst
        '
        Me.tsbFindFirst.AutoSize = True
        Me.tsbFindFirst.Location = New System.Drawing.Point(348, 4)
        Me.tsbFindFirst.Name = "tsbFindFirst"
        Me.tsbFindFirst.Size = New System.Drawing.Size(70, 23)
        Me.tsbFindFirst.TabIndex = 12
        Me.tsbFindFirst.Text = "Primo"
        Me.tsbFindFirst.UseVisualStyleBackColor = True
        '
        'tstxtFind
        '
        Me.tstxtFind.Location = New System.Drawing.Point(143, 8)
        Me.tstxtFind.Margin = New System.Windows.Forms.Padding(3, 4, 20, 3)
        Me.tstxtFind.Name = "tstxtFind"
        Me.tstxtFind.Size = New System.Drawing.Size(200, 20)
        Me.tstxtFind.TabIndex = 9
        '
        'tslFind
        '
        Me.tslFind.AutoSize = True
        Me.tslFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslFind.ForeColor = System.Drawing.Color.Maroon
        Me.tslFind.Location = New System.Drawing.Point(7, 9)
        Me.tslFind.Margin = New System.Windows.Forms.Padding(3, 8, 3, 0)
        Me.tslFind.Name = "tslFind"
        Me.tslFind.Size = New System.Drawing.Size(130, 15)
        Me.tslFind.TabIndex = 10
        Me.tslFind.Text = "Trova nella tabella:"
        Me.tslFind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Controls.Add(Me.txtSearch)
        Me.Panel2.Controls.Add(Me.lblSearch)
        Me.Panel2.Location = New System.Drawing.Point(10, 159)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(407, 33)
        Me.Panel2.TabIndex = 12
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer1.Location = New System.Drawing.Point(3, 55)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.grpFilters)
        Me.SplitContainer1.Panel1MinSize = 175
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.tabMain)
        Me.SplitContainer1.Size = New System.Drawing.Size(1075, 650)
        Me.SplitContainer1.SplitterDistance = 192
        Me.SplitContainer1.TabIndex = 8
        '
        'MainForm
        '
        Me.AllowDrop = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1084, 730)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Controls.Add(Me.ssMain)
        Me.Controls.Add(Me.tsMain)
        Me.Controls.Add(Me.mnuMain)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.mnuMain
        Me.MinimumSize = New System.Drawing.Size(1100, 550)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Visualizzatore CSV"
        Me.mnuMain.ResumeLayout(False)
        Me.mnuMain.PerformLayout()
        Me.tsMain.ResumeLayout(False)
        Me.tsMain.PerformLayout()
        Me.tabMain.ResumeLayout(False)
        Me.tabData.ResumeLayout(False)
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.cmsGrid.ResumeLayout(False)
        Me.tabChart.ResumeLayout(False)
        Me.splitChart.Panel1.ResumeLayout(False)
        Me.splitChart.Panel2.ResumeLayout(False)
        CType(Me.splitChart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitChart.ResumeLayout(False)
        Me.flpChartOptions.ResumeLayout(False)
        Me.flpChartOptions.PerformLayout()
        CType(Me.nudMaxPoints, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.cmsHeader.ResumeLayout(False)
        Me.ssMain.ResumeLayout(False)
        Me.ssMain.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.grpFilters.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents mnuMain As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileOpen As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileReload As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileSave As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileSaveAs As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuFileExport As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileExportExcel As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileSep2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuFileRecent As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFileSep3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuFileExit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEdit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditEnable As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuEditRenameColumn As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditUndo As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditSep2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuEditFind As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditFindFirst As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEditFindNext As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuView As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuViewFilters As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTools As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuToolsOptions As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuHelp As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuHelpAbout As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsMain As System.Windows.Forms.ToolStrip
    Friend WithEvents tsbOpen As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbReload As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslDelimiter As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tscboDelimiter As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents tslEncoding As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tscboEncoding As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents tsSep2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsbHeader As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbInferTypes As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsSep3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsbToggleFilters As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbEdit As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsSep4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsbClearSort As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbExport As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbExportExcel As System.Windows.Forms.ToolStripButton
    Friend WithEvents tabMain As System.Windows.Forms.TabControl
    Friend WithEvents tabData As System.Windows.Forms.TabPage
    Friend WithEvents dgvData As System.Windows.Forms.DataGridView
    Friend WithEvents cmsGrid As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents tsmiFilterEqual As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiFilterNotEqual As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiGridSep As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsmiCopy As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cmsHeader As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents tsmiRenameColumn As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tabChart As System.Windows.Forms.TabPage
    Friend WithEvents splitChart As System.Windows.Forms.SplitContainer
    Friend WithEvents flpChartOptions As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblChartType As System.Windows.Forms.Label
    Friend WithEvents cboChartType As System.Windows.Forms.ComboBox
    Friend WithEvents lblChartX As System.Windows.Forms.Label
    Friend WithEvents cboChartX As System.Windows.Forms.ComboBox
    Friend WithEvents lblChartY As System.Windows.Forms.Label
    Friend WithEvents clbChartY As System.Windows.Forms.CheckedListBox
    Friend WithEvents lblAggregation As System.Windows.Forms.Label
    Friend WithEvents cboAggregation As System.Windows.Forms.ComboBox
    Friend WithEvents lblMaxPoints As System.Windows.Forms.Label
    Friend WithEvents nudMaxPoints As System.Windows.Forms.NumericUpDown
    Friend WithEvents chkSortByValue As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowLabels As System.Windows.Forms.CheckBox
    Friend WithEvents chkAutoRefresh As System.Windows.Forms.CheckBox
    Friend WithEvents btnChartRefresh As System.Windows.Forms.Button
    Friend WithEvents btnChartSave As System.Windows.Forms.Button
    Friend WithEvents lblChartInfo As System.Windows.Forms.Label
    Friend WithEvents chartMain As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents ssMain As System.Windows.Forms.StatusStrip
    Friend WithEvents tsslFile As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsslRows As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsslSort As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsslFormat As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ofdOpen As System.Windows.Forms.OpenFileDialog
    Friend WithEvents sfdExport As System.Windows.Forms.SaveFileDialog
    Friend WithEvents sfdChart As System.Windows.Forms.SaveFileDialog
    Friend WithEvents sfdSave As System.Windows.Forms.SaveFileDialog
    Friend WithEvents tmrSearch As System.Windows.Forms.Timer
    Friend WithEvents tmrFind As System.Windows.Forms.Timer
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboCombine As ComboBox
    Friend WithEvents btnRemoveFilter As Button
    Friend WithEvents btnClearFilters As Button
    Friend WithEvents lstFilters As ListBox
    Friend WithEvents lblFilterColumn As Label
    Friend WithEvents cboFilterColumn As ComboBox
    Friend WithEvents cboFilterOperator As ComboBox
    Friend WithEvents txtFilterValue As TextBox
    Friend WithEvents btnAddFilter As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents grpFilters As GroupBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents Panel3 As Panel
    Friend WithEvents tstxtFind As TextBox
    Friend WithEvents tslFind As Label
    Friend WithEvents tsbFindNext As Button
    Friend WithEvents tsbFindFirst As Button
    Friend WithEvents tslFindResult As Label
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents mnuEsci As ToolStripMenuItem
End Class
