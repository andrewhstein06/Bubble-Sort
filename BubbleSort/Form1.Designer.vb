<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lstthevalues = New System.Windows.Forms.ListBox()
        Me.btnDotSort = New System.Windows.Forms.Button()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.btnMySort = New System.Windows.Forms.Button()
        Me.lstsortedvalues = New System.Windows.Forms.ListBox()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstthevalues
        '
        Me.lstthevalues.FormattingEnabled = True
        Me.lstthevalues.Location = New System.Drawing.Point(7, 73)
        Me.lstthevalues.Name = "lstthevalues"
        Me.lstthevalues.Size = New System.Drawing.Size(120, 134)
        Me.lstthevalues.TabIndex = 0
        '
        'btnDotSort
        '
        Me.btnDotSort.BackColor = System.Drawing.Color.RosyBrown
        Me.btnDotSort.Location = New System.Drawing.Point(210, 213)
        Me.btnDotSort.Name = "btnDotSort"
        Me.btnDotSort.Size = New System.Drawing.Size(50, 23)
        Me.btnDotSort.TabIndex = 1
        Me.btnDotSort.Text = ".Sort"
        Me.btnDotSort.UseVisualStyleBackColor = False
        '
        'lblInfo
        '
        Me.lblInfo.AutoSize = True
        Me.lblInfo.Location = New System.Drawing.Point(12, 36)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(193, 26)
        Me.lblInfo.TabIndex = 2
        Me.lblInfo.Text = "Click GO to enter your values and then " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "enter how you want it sorted. "
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(272, 24)
        Me.MenuStrip1.TabIndex = 3
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'btnGO
        '
        Me.btnGO.BackColor = System.Drawing.Color.LimeGreen
        Me.btnGO.Location = New System.Drawing.Point(7, 213)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(112, 37)
        Me.btnGO.TabIndex = 4
        Me.btnGO.Text = "GO"
        Me.btnGO.UseVisualStyleBackColor = False
        '
        'btnMySort
        '
        Me.btnMySort.BackColor = System.Drawing.Color.Coral
        Me.btnMySort.Location = New System.Drawing.Point(140, 213)
        Me.btnMySort.Name = "btnMySort"
        Me.btnMySort.Size = New System.Drawing.Size(64, 23)
        Me.btnMySort.TabIndex = 5
        Me.btnMySort.Text = "My Sort"
        Me.btnMySort.UseVisualStyleBackColor = False
        '
        'lstsortedvalues
        '
        Me.lstsortedvalues.FormattingEnabled = True
        Me.lstsortedvalues.Location = New System.Drawing.Point(140, 73)
        Me.lstsortedvalues.Name = "lstsortedvalues"
        Me.lstsortedvalues.Size = New System.Drawing.Size(120, 134)
        Me.lstsortedvalues.TabIndex = 6
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(272, 267)
        Me.Controls.Add(Me.lstsortedvalues)
        Me.Controls.Add(Me.btnMySort)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.btnDotSort)
        Me.Controls.Add(Me.lstthevalues)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Bubble Sort"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstthevalues As ListBox
    Friend WithEvents btnDotSort As Button
    Friend WithEvents lblInfo As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnGO As Button
    Friend WithEvents btnMySort As Button
    Friend WithEvents lstsortedvalues As ListBox
End Class
