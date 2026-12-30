<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DevExpressCountMap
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DevExpressCountMap))
        Me.pnlTopHeader = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbl_To = New System.Windows.Forms.Label()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.lbl_From = New System.Windows.Forms.Label()
        Me.BtnView = New DevExpress.XtraEditors.SimpleButton()
        Me.dtpToDate1 = New ctl_TextBox.ctl_TextBox()
        Me.dtpFromDate1 = New ctl_TextBox.ctl_TextBox()
        Me.MapControl1 = New DevExpress.XtraMap.MapControl()
        Me.pnlTopHeader.SuspendLayout()
        CType(Me.MapControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTopHeader
        '
        Me.pnlTopHeader.BackColor = System.Drawing.Color.LightCyan
        Me.pnlTopHeader.Controls.Add(Me.Label1)
        Me.pnlTopHeader.Controls.Add(Me.lbl_To)
        Me.pnlTopHeader.Controls.Add(Me.Label41)
        Me.pnlTopHeader.Controls.Add(Me.lbl_From)
        Me.pnlTopHeader.Controls.Add(Me.BtnView)
        Me.pnlTopHeader.Controls.Add(Me.dtpToDate1)
        Me.pnlTopHeader.Controls.Add(Me.dtpFromDate1)
        Me.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlTopHeader.Name = "pnlTopHeader"
        Me.pnlTopHeader.Size = New System.Drawing.Size(1200, 52)
        Me.pnlTopHeader.TabIndex = 14
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(250, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(12, 14)
        Me.Label1.TabIndex = 82257
        Me.Label1.Text = ":"
        '
        'lbl_To
        '
        Me.lbl_To.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_To.ForeColor = System.Drawing.Color.Black
        Me.lbl_To.Location = New System.Drawing.Point(193, 19)
        Me.lbl_To.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_To.Name = "lbl_To"
        Me.lbl_To.Size = New System.Drawing.Size(65, 14)
        Me.lbl_To.TabIndex = 82256
        Me.lbl_To.Text = "Date To"
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.Location = New System.Drawing.Point(86, 19)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(12, 14)
        Me.Label41.TabIndex = 82255
        Me.Label41.Text = ":"
        '
        'lbl_From
        '
        Me.lbl_From.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_From.ForeColor = System.Drawing.Color.Black
        Me.lbl_From.Location = New System.Drawing.Point(7, 19)
        Me.lbl_From.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_From.Name = "lbl_From"
        Me.lbl_From.Size = New System.Drawing.Size(83, 14)
        Me.lbl_From.TabIndex = 82254
        Me.lbl_From.Text = "Date From"
        '
        'BtnView
        '
        Me.BtnView.Appearance.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnView.Appearance.Options.UseFont = True
        Me.BtnView.ImageOptions.Image = CType(resources.GetObject("BtnView.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnView.Location = New System.Drawing.Point(359, 9)
        Me.BtnView.Name = "BtnView"
        Me.BtnView.Size = New System.Drawing.Size(75, 37)
        Me.BtnView.TabIndex = 3
        Me.BtnView.Text = "View"
        '
        'dtpToDate1
        '
        Me.dtpToDate1._AllowSpace = True
        Me.dtpToDate1.AcceptsReturn = True
        Me.dtpToDate1.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.dtpToDate1.BackColor = System.Drawing.Color.LightCyan
        Me.dtpToDate1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpToDate1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.dtpToDate1.Check_End_Date_Value_FY = "YES"
        Me.dtpToDate1.Check_Start_Date_Value_FY = "YES"
        Me.dtpToDate1.ClearField = True
        Me.dtpToDate1.CustomInputTypeString = Nothing
        Me.dtpToDate1.Date_for_Database = Nothing
        Me.dtpToDate1.Date_Tag = Nothing
        Me.dtpToDate1.EnterFocusColor = System.Drawing.Color.LightCyan
        Me.dtpToDate1.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.dtpToDate1.ExtraValue = ""
        Me.dtpToDate1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpToDate1.FontFocusColor = System.Drawing.Color.Blue
        Me.dtpToDate1.FontLeaveColor = System.Drawing.Color.Black
        Me.dtpToDate1.ForeColor = System.Drawing.Color.Black
        Me.dtpToDate1.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox
        Me.dtpToDate1.IsValidated = False
        Me.dtpToDate1.LeaveFocusColor = System.Drawing.Color.LightCyan
        Me.dtpToDate1.Location = New System.Drawing.Point(259, 18)
        Me.dtpToDate1.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.dtpToDate1.MandatoryField = False
        Me.dtpToDate1.MaxDate = Nothing
        Me.dtpToDate1.MinDate = Nothing
        Me.dtpToDate1.Name = "dtpToDate1"
        Me.dtpToDate1.NormalBorderColor = System.Drawing.Color.LightCyan
        Me.dtpToDate1.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.dtpToDate1.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.dtpToDate1.RegularExpression = Nothing
        Me.dtpToDate1.RegularExpressionErrorMessage = Nothing
        Me.dtpToDate1.ShowMessage = False
        Me.dtpToDate1.Size = New System.Drawing.Size(92, 22)
        Me.dtpToDate1.SpacerString = ""
        Me.dtpToDate1.TabIndex = 2
        Me.dtpToDate1.Tag = "BOOKNAME"
        Me.dtpToDate1.Text = "  /  /    "
        Me.dtpToDate1.TransparentBox = True
        Me.dtpToDate1.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'dtpFromDate1
        '
        Me.dtpFromDate1._AllowSpace = True
        Me.dtpFromDate1.AcceptsReturn = True
        Me.dtpFromDate1.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.dtpFromDate1.BackColor = System.Drawing.Color.LightCyan
        Me.dtpFromDate1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpFromDate1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.dtpFromDate1.Check_End_Date_Value_FY = "YES"
        Me.dtpFromDate1.Check_Start_Date_Value_FY = "YES"
        Me.dtpFromDate1.ClearField = True
        Me.dtpFromDate1.CustomInputTypeString = Nothing
        Me.dtpFromDate1.Date_for_Database = Nothing
        Me.dtpFromDate1.Date_Tag = Nothing
        Me.dtpFromDate1.EnterFocusColor = System.Drawing.Color.LightCyan
        Me.dtpFromDate1.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.dtpFromDate1.ExtraValue = ""
        Me.dtpFromDate1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDate1.FontFocusColor = System.Drawing.Color.Blue
        Me.dtpFromDate1.FontLeaveColor = System.Drawing.Color.Black
        Me.dtpFromDate1.ForeColor = System.Drawing.Color.Black
        Me.dtpFromDate1.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox
        Me.dtpFromDate1.IsValidated = False
        Me.dtpFromDate1.LeaveFocusColor = System.Drawing.Color.LightCyan
        Me.dtpFromDate1.Location = New System.Drawing.Point(97, 18)
        Me.dtpFromDate1.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.dtpFromDate1.MandatoryField = False
        Me.dtpFromDate1.MaxDate = Nothing
        Me.dtpFromDate1.MinDate = Nothing
        Me.dtpFromDate1.Name = "dtpFromDate1"
        Me.dtpFromDate1.NormalBorderColor = System.Drawing.Color.LightCyan
        Me.dtpFromDate1.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.dtpFromDate1.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.dtpFromDate1.RegularExpression = Nothing
        Me.dtpFromDate1.RegularExpressionErrorMessage = Nothing
        Me.dtpFromDate1.ShowMessage = False
        Me.dtpFromDate1.Size = New System.Drawing.Size(92, 22)
        Me.dtpFromDate1.SpacerString = ""
        Me.dtpFromDate1.TabIndex = 1
        Me.dtpFromDate1.Tag = "BOOKNAME"
        Me.dtpFromDate1.Text = "  /  /    "
        Me.dtpFromDate1.TransparentBox = True
        Me.dtpFromDate1.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'MapControl1
        '
        Me.MapControl1.Location = New System.Drawing.Point(0, 52)
        Me.MapControl1.Name = "MapControl1"
        Me.MapControl1.Size = New System.Drawing.Size(1200, 569)
        Me.MapControl1.TabIndex = 15
        '
        'DevExpressCountMap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 621)
        Me.Controls.Add(Me.pnlTopHeader)
        Me.Controls.Add(Me.MapControl1)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "DevExpressCountMap"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DevExpressCountMap"
        Me.pnlTopHeader.ResumeLayout(False)
        Me.pnlTopHeader.PerformLayout()
        CType(Me.MapControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lbl_To As Label
    Friend WithEvents Label41 As Label
    Friend WithEvents lbl_From As Label
    Friend WithEvents BtnView As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents dtpToDate1 As ctl_TextBox.ctl_TextBox
    Friend WithEvents dtpFromDate1 As ctl_TextBox.ctl_TextBox
    Friend WithEvents MapControl1 As DevExpress.XtraMap.MapControl
End Class
