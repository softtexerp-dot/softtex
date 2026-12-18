<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Rayon_StockInOutRegister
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Rayon_StockInOutRegister))
        Me.Date_frm = New ctl_TextBox.ctl_TextBox()
        Me.Date_to = New ctl_TextBox.ctl_TextBox()
        Me.lbl_line_3 = New System.Windows.Forms.Label()
        Me.lblEnding_challan_no = New System.Windows.Forms.Label()
        Me.lbl_line_2 = New System.Windows.Forms.Label()
        Me.lblstarting_challan_no = New System.Windows.Forms.Label()
        Me.Cmd_PartyWise = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Txt_MarkaShow = New ctl_TextBox.ctl_TextBox()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtViewShadeNo = New ctl_TextBox.ctl_TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Cmd_Party_LotWise = New System.Windows.Forms.Button()
        Me.But_ok = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.SuspendLayout()
        '
        'Date_frm
        '
        Me.Date_frm._AllowSpace = True
        Me.Date_frm.AcceptsReturn = True
        Me.Date_frm.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.Date_frm.BackColor = System.Drawing.Color.LightCyan
        Me.Date_frm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Date_frm.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Date_frm.Check_End_Date_Value_FY = "YES"
        Me.Date_frm.Check_Start_Date_Value_FY = "YES"
        Me.Date_frm.ClearField = True
        Me.Date_frm.CustomInputTypeString = Nothing
        Me.Date_frm.Date_for_Database = Nothing
        Me.Date_frm.Date_Tag = Nothing
        Me.Date_frm.Enabled = False
        Me.Date_frm.EnterFocusColor = System.Drawing.Color.Bisque
        Me.Date_frm.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.Date_frm.ExtraValue = ""
        Me.Date_frm.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Date_frm.FontFocusColor = System.Drawing.Color.Blue
        Me.Date_frm.FontLeaveColor = System.Drawing.Color.Black
        Me.Date_frm.ForeColor = System.Drawing.Color.Black
        Me.Date_frm.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox
        Me.Date_frm.IsValidated = False
        Me.Date_frm.LeaveFocusColor = System.Drawing.Color.LightCyan
        Me.Date_frm.Location = New System.Drawing.Point(408, 21)
        Me.Date_frm.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Date_frm.MandatoryField = False
        Me.Date_frm.MaxDate = Nothing
        Me.Date_frm.MinDate = Nothing
        Me.Date_frm.Name = "Date_frm"
        Me.Date_frm.NormalBorderColor = System.Drawing.Color.LightCyan
        Me.Date_frm.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.Date_frm.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.Date_frm.RegularExpression = Nothing
        Me.Date_frm.RegularExpressionErrorMessage = Nothing
        Me.Date_frm.ShowMessage = False
        Me.Date_frm.Size = New System.Drawing.Size(113, 22)
        Me.Date_frm.SpacerString = ""
        Me.Date_frm.TabIndex = 11
        Me.Date_frm.Tag = "BOOKNAME"
        Me.Date_frm.Text = "  /  /    "
        Me.Date_frm.TransparentBox = True
        Me.Date_frm.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'Date_to
        '
        Me.Date_to._AllowSpace = True
        Me.Date_to.AcceptsReturn = True
        Me.Date_to.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.Date_to.BackColor = System.Drawing.Color.LightCyan
        Me.Date_to.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Date_to.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Date_to.Check_End_Date_Value_FY = "YES"
        Me.Date_to.Check_Start_Date_Value_FY = "YES"
        Me.Date_to.ClearField = True
        Me.Date_to.CustomInputTypeString = Nothing
        Me.Date_to.Date_for_Database = Nothing
        Me.Date_to.Date_Tag = Nothing
        Me.Date_to.Enabled = False
        Me.Date_to.EnterFocusColor = System.Drawing.Color.Bisque
        Me.Date_to.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.Date_to.ExtraValue = ""
        Me.Date_to.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Date_to.FontFocusColor = System.Drawing.Color.Blue
        Me.Date_to.FontLeaveColor = System.Drawing.Color.Black
        Me.Date_to.ForeColor = System.Drawing.Color.Black
        Me.Date_to.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox
        Me.Date_to.IsValidated = False
        Me.Date_to.LeaveFocusColor = System.Drawing.Color.LightCyan
        Me.Date_to.Location = New System.Drawing.Point(408, 49)
        Me.Date_to.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Date_to.MandatoryField = False
        Me.Date_to.MaxDate = Nothing
        Me.Date_to.MinDate = Nothing
        Me.Date_to.Name = "Date_to"
        Me.Date_to.NormalBorderColor = System.Drawing.Color.LightCyan
        Me.Date_to.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.Date_to.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.Date_to.RegularExpression = Nothing
        Me.Date_to.RegularExpressionErrorMessage = Nothing
        Me.Date_to.ShowMessage = False
        Me.Date_to.Size = New System.Drawing.Size(113, 22)
        Me.Date_to.SpacerString = ""
        Me.Date_to.TabIndex = 12
        Me.Date_to.Tag = "BOOKNAME"
        Me.Date_to.Text = "  /  /    "
        Me.Date_to.TransparentBox = True
        Me.Date_to.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'lbl_line_3
        '
        Me.lbl_line_3.AutoSize = True
        Me.lbl_line_3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_line_3.Location = New System.Drawing.Point(390, 52)
        Me.lbl_line_3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_line_3.Name = "lbl_line_3"
        Me.lbl_line_3.Size = New System.Drawing.Size(12, 14)
        Me.lbl_line_3.TabIndex = 81948
        Me.lbl_line_3.Text = ":"
        '
        'lblEnding_challan_no
        '
        Me.lblEnding_challan_no.AutoSize = True
        Me.lblEnding_challan_no.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnding_challan_no.Location = New System.Drawing.Point(221, 51)
        Me.lblEnding_challan_no.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEnding_challan_no.Name = "lblEnding_challan_no"
        Me.lblEnding_challan_no.Size = New System.Drawing.Size(58, 14)
        Me.lblEnding_challan_no.TabIndex = 81947
        Me.lblEnding_challan_no.Text = "Date To"
        '
        'lbl_line_2
        '
        Me.lbl_line_2.AutoSize = True
        Me.lbl_line_2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_line_2.Location = New System.Drawing.Point(390, 22)
        Me.lbl_line_2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_line_2.Name = "lbl_line_2"
        Me.lbl_line_2.Size = New System.Drawing.Size(12, 14)
        Me.lbl_line_2.TabIndex = 81946
        Me.lbl_line_2.Text = ":"
        '
        'lblstarting_challan_no
        '
        Me.lblstarting_challan_no.AutoSize = True
        Me.lblstarting_challan_no.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblstarting_challan_no.Location = New System.Drawing.Point(221, 21)
        Me.lblstarting_challan_no.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblstarting_challan_no.Name = "lblstarting_challan_no"
        Me.lblstarting_challan_no.Size = New System.Drawing.Size(76, 14)
        Me.lblstarting_challan_no.TabIndex = 81945
        Me.lblstarting_challan_no.Text = "Date From"
        '
        'Cmd_PartyWise
        '
        Me.Cmd_PartyWise.BackColor = System.Drawing.Color.LightCyan
        Me.Cmd_PartyWise.FlatAppearance.BorderColor = System.Drawing.Color.Gray
        Me.Cmd_PartyWise.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cmd_PartyWise.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cmd_PartyWise.ForeColor = System.Drawing.Color.Black
        Me.Cmd_PartyWise.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Cmd_PartyWise.Location = New System.Drawing.Point(1, 2)
        Me.Cmd_PartyWise.Name = "Cmd_PartyWise"
        Me.Cmd_PartyWise.Size = New System.Drawing.Size(213, 33)
        Me.Cmd_PartyWise.TabIndex = 1
        Me.Cmd_PartyWise.Tag = "1"
        Me.Cmd_PartyWise.Text = "&1  - Party+Item Wise"
        Me.Cmd_PartyWise.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_PartyWise.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(214, 3)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(1, 250)
        Me.Label6.TabIndex = 81969
        Me.Label6.Text = " "
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.ForeColor = System.Drawing.Color.Black
        Me.Label37.Location = New System.Drawing.Point(390, 84)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(12, 14)
        Me.Label37.TabIndex = 91970
        Me.Label37.Text = ":"
        '
        'Txt_MarkaShow
        '
        Me.Txt_MarkaShow._AllowSpace = True
        Me.Txt_MarkaShow.AcceptsReturn = True
        Me.Txt_MarkaShow.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.Txt_MarkaShow.BackColor = System.Drawing.Color.LightCyan
        Me.Txt_MarkaShow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Txt_MarkaShow.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_MarkaShow.Check_End_Date_Value_FY = "YES"
        Me.Txt_MarkaShow.Check_Start_Date_Value_FY = "YES"
        Me.Txt_MarkaShow.ClearField = True
        Me.Txt_MarkaShow.CustomInputTypeString = Nothing
        Me.Txt_MarkaShow.Date_for_Database = Nothing
        Me.Txt_MarkaShow.Date_Tag = Nothing
        Me.Txt_MarkaShow.Enabled = False
        Me.Txt_MarkaShow.EnterFocusColor = System.Drawing.Color.Bisque
        Me.Txt_MarkaShow.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.Txt_MarkaShow.ExtraValue = ""
        Me.Txt_MarkaShow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_MarkaShow.FontFocusColor = System.Drawing.Color.Blue
        Me.Txt_MarkaShow.FontLeaveColor = System.Drawing.Color.Black
        Me.Txt_MarkaShow.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Txt_MarkaShow.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.SpacerType
        Me.Txt_MarkaShow.IsValidated = False
        Me.Txt_MarkaShow.LeaveFocusColor = System.Drawing.Color.LightCyan
        Me.Txt_MarkaShow.Location = New System.Drawing.Point(408, 80)
        Me.Txt_MarkaShow.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Txt_MarkaShow.MandatoryField = False
        Me.Txt_MarkaShow.MaxDate = Nothing
        Me.Txt_MarkaShow.MinDate = Nothing
        Me.Txt_MarkaShow.Name = "Txt_MarkaShow"
        Me.Txt_MarkaShow.NormalBorderColor = System.Drawing.Color.LightCyan
        Me.Txt_MarkaShow.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.Txt_MarkaShow.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.Txt_MarkaShow.ReadOnly = True
        Me.Txt_MarkaShow.RegularExpression = Nothing
        Me.Txt_MarkaShow.RegularExpressionErrorMessage = Nothing
        Me.Txt_MarkaShow.ShowMessage = False
        Me.Txt_MarkaShow.Size = New System.Drawing.Size(98, 22)
        Me.Txt_MarkaShow.SpacerString = "YES,NO"
        Me.Txt_MarkaShow.TabIndex = 13
        Me.Txt_MarkaShow.Tag = ""
        Me.Txt_MarkaShow.Text = "YES"
        Me.Txt_MarkaShow.TransparentBox = True
        Me.Txt_MarkaShow.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.ForeColor = System.Drawing.Color.Black
        Me.Label38.Location = New System.Drawing.Point(221, 84)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(166, 14)
        Me.Label38.TabIndex = 91969
        Me.Label38.Text = "Marka Show Party Wise"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(390, 112)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(12, 14)
        Me.Label1.TabIndex = 91973
        Me.Label1.Text = ":"
        '
        'TxtViewShadeNo
        '
        Me.TxtViewShadeNo._AllowSpace = True
        Me.TxtViewShadeNo.AcceptsReturn = True
        Me.TxtViewShadeNo.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.TxtViewShadeNo.BackColor = System.Drawing.Color.LightCyan
        Me.TxtViewShadeNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtViewShadeNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtViewShadeNo.Check_End_Date_Value_FY = "YES"
        Me.TxtViewShadeNo.Check_Start_Date_Value_FY = "YES"
        Me.TxtViewShadeNo.ClearField = True
        Me.TxtViewShadeNo.CustomInputTypeString = Nothing
        Me.TxtViewShadeNo.Date_for_Database = Nothing
        Me.TxtViewShadeNo.Date_Tag = Nothing
        Me.TxtViewShadeNo.Enabled = False
        Me.TxtViewShadeNo.EnterFocusColor = System.Drawing.Color.Bisque
        Me.TxtViewShadeNo.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.TxtViewShadeNo.ExtraValue = ""
        Me.TxtViewShadeNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtViewShadeNo.FontFocusColor = System.Drawing.Color.Blue
        Me.TxtViewShadeNo.FontLeaveColor = System.Drawing.Color.Black
        Me.TxtViewShadeNo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.TxtViewShadeNo.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.SpacerType
        Me.TxtViewShadeNo.IsValidated = False
        Me.TxtViewShadeNo.LeaveFocusColor = System.Drawing.Color.LightCyan
        Me.TxtViewShadeNo.Location = New System.Drawing.Point(408, 108)
        Me.TxtViewShadeNo.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.TxtViewShadeNo.MandatoryField = False
        Me.TxtViewShadeNo.MaxDate = Nothing
        Me.TxtViewShadeNo.MinDate = Nothing
        Me.TxtViewShadeNo.Name = "TxtViewShadeNo"
        Me.TxtViewShadeNo.NormalBorderColor = System.Drawing.Color.LightCyan
        Me.TxtViewShadeNo.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.TxtViewShadeNo.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.TxtViewShadeNo.ReadOnly = True
        Me.TxtViewShadeNo.RegularExpression = Nothing
        Me.TxtViewShadeNo.RegularExpressionErrorMessage = Nothing
        Me.TxtViewShadeNo.ShowMessage = False
        Me.TxtViewShadeNo.Size = New System.Drawing.Size(98, 22)
        Me.TxtViewShadeNo.SpacerString = "YES,NO"
        Me.TxtViewShadeNo.TabIndex = 14
        Me.TxtViewShadeNo.Tag = ""
        Me.TxtViewShadeNo.Text = "YES"
        Me.TxtViewShadeNo.TransparentBox = True
        Me.TxtViewShadeNo.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(221, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 14)
        Me.Label2.TabIndex = 91972
        Me.Label2.Text = "View ShadeNo"
        '
        'Cmd_Party_LotWise
        '
        Me.Cmd_Party_LotWise.BackColor = System.Drawing.Color.LightCyan
        Me.Cmd_Party_LotWise.FlatAppearance.BorderColor = System.Drawing.Color.Gray
        Me.Cmd_Party_LotWise.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cmd_Party_LotWise.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cmd_Party_LotWise.ForeColor = System.Drawing.Color.Black
        Me.Cmd_Party_LotWise.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Cmd_Party_LotWise.Location = New System.Drawing.Point(1, 34)
        Me.Cmd_Party_LotWise.Name = "Cmd_Party_LotWise"
        Me.Cmd_Party_LotWise.Size = New System.Drawing.Size(213, 33)
        Me.Cmd_Party_LotWise.TabIndex = 2
        Me.Cmd_Party_LotWise.Tag = "2"
        Me.Cmd_Party_LotWise.Text = "&2  - Party+Item+Lot Wise"
        Me.Cmd_Party_LotWise.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Party_LotWise.UseVisualStyleBackColor = False
        '
        'But_ok
        '
        Me.But_ok.Appearance.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.But_ok.Appearance.Options.UseFont = True
        Me.But_ok.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.But_ok.Location = New System.Drawing.Point(333, 171)
        Me.But_ok.Name = "But_ok"
        Me.But_ok.Size = New System.Drawing.Size(67, 37)
        Me.But_ok.TabIndex = 91974
        Me.But_ok.Text = "Ok"
        '
        'BtnClose
        '
        Me.BtnClose.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnClose.Appearance.Options.UseFont = True
        Me.BtnClose.ImageOptions.ImageUri.Uri = "Close"
        Me.BtnClose.Location = New System.Drawing.Point(406, 171)
        Me.BtnClose.Name = "BtnClose"
        Me.BtnClose.Size = New System.Drawing.Size(78, 37)
        Me.BtnClose.TabIndex = 91975
        Me.BtnClose.Text = "&Close"
        '
        'Rayon_StockInOutRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightCyan
        Me.ClientSize = New System.Drawing.Size(597, 255)
        Me.Controls.Add(Me.But_ok)
        Me.Controls.Add(Me.BtnClose)
        Me.Controls.Add(Me.Cmd_Party_LotWise)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtViewShadeNo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label37)
        Me.Controls.Add(Me.Txt_MarkaShow)
        Me.Controls.Add(Me.Label38)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Date_frm)
        Me.Controls.Add(Me.Date_to)
        Me.Controls.Add(Me.lbl_line_3)
        Me.Controls.Add(Me.lblEnding_challan_no)
        Me.Controls.Add(Me.lbl_line_2)
        Me.Controls.Add(Me.lblstarting_challan_no)
        Me.Controls.Add(Me.Cmd_PartyWise)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Rayon_StockInOutRegister"
        Me.Text = "Rayon Stock In Out Register"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Date_frm As ctl_TextBox.ctl_TextBox
    Friend WithEvents Date_to As ctl_TextBox.ctl_TextBox
    Friend WithEvents lbl_line_3 As Label
    Friend WithEvents lblEnding_challan_no As Label
    Friend WithEvents lbl_line_2 As Label
    Friend WithEvents lblstarting_challan_no As Label
    Friend WithEvents Cmd_PartyWise As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label37 As Label
    Friend WithEvents Txt_MarkaShow As ctl_TextBox.ctl_TextBox
    Friend WithEvents Label38 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtViewShadeNo As ctl_TextBox.ctl_TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Cmd_Party_LotWise As Button
    Friend WithEvents But_ok As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnClose As DevExpress.XtraEditors.SimpleButton
End Class
