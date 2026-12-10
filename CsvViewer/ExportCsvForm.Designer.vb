<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ExportCsvForm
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
        Me.grpDelimiter = New System.Windows.Forms.GroupBox()
        Me.rbSemicolon = New System.Windows.Forms.RadioButton()
        Me.rbComma = New System.Windows.Forms.RadioButton()
        Me.rbTab = New System.Windows.Forms.RadioButton()
        Me.rbPipe = New System.Windows.Forms.RadioButton()
        Me.rbOther = New System.Windows.Forms.RadioButton()
        Me.txtOther = New System.Windows.Forms.TextBox()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.lblError = New System.Windows.Forms.Label()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.grpDelimiter.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpDelimiter
        '
        Me.grpDelimiter.Controls.Add(Me.rbSemicolon)
        Me.grpDelimiter.Controls.Add(Me.rbComma)
        Me.grpDelimiter.Controls.Add(Me.rbTab)
        Me.grpDelimiter.Controls.Add(Me.rbPipe)
        Me.grpDelimiter.Controls.Add(Me.rbOther)
        Me.grpDelimiter.Controls.Add(Me.txtOther)
        Me.grpDelimiter.Location = New System.Drawing.Point(12, 12)
        Me.grpDelimiter.Name = "grpDelimiter"
        Me.grpDelimiter.Size = New System.Drawing.Size(320, 150)
        Me.grpDelimiter.TabIndex = 0
        Me.grpDelimiter.TabStop = False
        Me.grpDelimiter.Text = "Separatore di campo"
        '
        'rbSemicolon
        '
        Me.rbSemicolon.AutoSize = True
        Me.rbSemicolon.Checked = True
        Me.rbSemicolon.Location = New System.Drawing.Point(14, 22)
        Me.rbSemicolon.Name = "rbSemicolon"
        Me.rbSemicolon.Size = New System.Drawing.Size(130, 17)
        Me.rbSemicolon.TabIndex = 0
        Me.rbSemicolon.TabStop = True
        Me.rbSemicolon.Text = "Punto e virgola ( ; )"
        Me.rbSemicolon.UseVisualStyleBackColor = True
        '
        'rbComma
        '
        Me.rbComma.AutoSize = True
        Me.rbComma.Location = New System.Drawing.Point(14, 46)
        Me.rbComma.Name = "rbComma"
        Me.rbComma.Size = New System.Drawing.Size(90, 17)
        Me.rbComma.TabIndex = 1
        Me.rbComma.Text = "Virgola ( , )"
        Me.rbComma.UseVisualStyleBackColor = True
        '
        'rbTab
        '
        Me.rbTab.AutoSize = True
        Me.rbTab.Location = New System.Drawing.Point(14, 70)
        Me.rbTab.Name = "rbTab"
        Me.rbTab.Size = New System.Drawing.Size(90, 17)
        Me.rbTab.TabIndex = 2
        Me.rbTab.Text = "Tabulazione"
        Me.rbTab.UseVisualStyleBackColor = True
        '
        'rbPipe
        '
        Me.rbPipe.AutoSize = True
        Me.rbPipe.Location = New System.Drawing.Point(14, 94)
        Me.rbPipe.Name = "rbPipe"
        Me.rbPipe.Size = New System.Drawing.Size(130, 17)
        Me.rbPipe.TabIndex = 3
        Me.rbPipe.Text = "Barra verticale ( | )"
        Me.rbPipe.UseVisualStyleBackColor = True
        '
        'rbOther
        '
        Me.rbOther.AutoSize = True
        Me.rbOther.Location = New System.Drawing.Point(14, 118)
        Me.rbOther.Name = "rbOther"
        Me.rbOther.Size = New System.Drawing.Size(52, 17)
        Me.rbOther.TabIndex = 4
        Me.rbOther.Text = "Altro:"
        Me.rbOther.UseVisualStyleBackColor = True
        '
        'txtOther
        '
        Me.txtOther.Enabled = False
        Me.txtOther.Location = New System.Drawing.Point(80, 116)
        Me.txtOther.MaxLength = 1
        Me.txtOther.Name = "txtOther"
        Me.txtOther.Size = New System.Drawing.Size(30, 20)
        Me.txtOther.TabIndex = 5
        Me.txtOther.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblHint
        '
        Me.lblHint.ForeColor = System.Drawing.SystemColors.GrayText
        Me.lblHint.Location = New System.Drawing.Point(12, 168)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New System.Drawing.Size(320, 30)
        Me.lblHint.TabIndex = 1
        Me.lblHint.Text = "I valori che contengono il separatore vengono racchiusi tra virgolette, quindi il file resta leggibile."
        '
        'lblError
        '
        Me.lblError.ForeColor = System.Drawing.Color.DarkRed
        Me.lblError.Location = New System.Drawing.Point(12, 200)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New System.Drawing.Size(320, 16)
        Me.lblError.TabIndex = 2
        '
        'btnOk
        '
        Me.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnOk.Location = New System.Drawing.Point(176, 222)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(75, 23)
        Me.btnOk.TabIndex = 3
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Location = New System.Drawing.Point(257, 222)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 23)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "Annulla"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'ExportCsvForm
        '
        Me.AcceptButton = Me.btnOk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(344, 257)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.grpDelimiter)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ExportCsvForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Esporta in CSV"
        Me.grpDelimiter.ResumeLayout(False)
        Me.grpDelimiter.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpDelimiter As System.Windows.Forms.GroupBox
    Friend WithEvents rbSemicolon As System.Windows.Forms.RadioButton
    Friend WithEvents rbComma As System.Windows.Forms.RadioButton
    Friend WithEvents rbTab As System.Windows.Forms.RadioButton
    Friend WithEvents rbPipe As System.Windows.Forms.RadioButton
    Friend WithEvents rbOther As System.Windows.Forms.RadioButton
    Friend WithEvents txtOther As System.Windows.Forms.TextBox
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents lblError As System.Windows.Forms.Label
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button

End Class
