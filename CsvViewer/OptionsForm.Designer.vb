<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OptionsForm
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
        Me.grpRecent = New System.Windows.Forms.GroupBox()
        Me.lblMaxRecentFiles = New System.Windows.Forms.Label()
        Me.nudMaxRecentFiles = New System.Windows.Forms.NumericUpDown()
        Me.lblRecentHint = New System.Windows.Forms.Label()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.grpRecent.SuspendLayout()
        CType(Me.nudMaxRecentFiles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpRecent
        '
        Me.grpRecent.Controls.Add(Me.lblMaxRecentFiles)
        Me.grpRecent.Controls.Add(Me.nudMaxRecentFiles)
        Me.grpRecent.Controls.Add(Me.lblRecentHint)
        Me.grpRecent.Location = New System.Drawing.Point(12, 12)
        Me.grpRecent.Name = "grpRecent"
        Me.grpRecent.Size = New System.Drawing.Size(360, 88)
        Me.grpRecent.TabIndex = 0
        Me.grpRecent.TabStop = False
        Me.grpRecent.Text = "File recenti"
        '
        'lblMaxRecentFiles
        '
        Me.lblMaxRecentFiles.AutoSize = True
        Me.lblMaxRecentFiles.Location = New System.Drawing.Point(12, 26)
        Me.lblMaxRecentFiles.Name = "lblMaxRecentFiles"
        Me.lblMaxRecentFiles.Size = New System.Drawing.Size(190, 13)
        Me.lblMaxRecentFiles.TabIndex = 0
        Me.lblMaxRecentFiles.Text = "Numero di file recenti da ricordare:"
        '
        'nudMaxRecentFiles
        '
        Me.nudMaxRecentFiles.Location = New System.Drawing.Point(260, 23)
        Me.nudMaxRecentFiles.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
        Me.nudMaxRecentFiles.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudMaxRecentFiles.Name = "nudMaxRecentFiles"
        Me.nudMaxRecentFiles.Size = New System.Drawing.Size(80, 20)
        Me.nudMaxRecentFiles.TabIndex = 1
        Me.nudMaxRecentFiles.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        'lblRecentHint
        '
        Me.lblRecentHint.ForeColor = System.Drawing.SystemColors.GrayText
        Me.lblRecentHint.Location = New System.Drawing.Point(12, 50)
        Me.lblRecentHint.Name = "lblRecentHint"
        Me.lblRecentHint.Size = New System.Drawing.Size(336, 30)
        Me.lblRecentHint.TabIndex = 2
        Me.lblRecentHint.Text = "Riducendo il numero, i file più vecchi vengono tolti dall'elenco del menu File > File recenti."
        '
        'btnOk
        '
        Me.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnOk.Location = New System.Drawing.Point(216, 112)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(75, 23)
        Me.btnOk.TabIndex = 1
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Location = New System.Drawing.Point(297, 112)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 23)
        Me.btnCancel.TabIndex = 2
        Me.btnCancel.Text = "Annulla"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'OptionsForm
        '
        Me.AcceptButton = Me.btnOk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(384, 147)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.grpRecent)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "OptionsForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Opzioni"
        Me.grpRecent.ResumeLayout(False)
        Me.grpRecent.PerformLayout()
        CType(Me.nudMaxRecentFiles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpRecent As System.Windows.Forms.GroupBox
    Friend WithEvents lblMaxRecentFiles As System.Windows.Forms.Label
    Friend WithEvents nudMaxRecentFiles As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblRecentHint As System.Windows.Forms.Label
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button

End Class
