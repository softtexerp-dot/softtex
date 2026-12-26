<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Rayon_TransferToOtherStockReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Rayon_TransferToOtherStockReport))
        Me.BtnExport = New DevExpress.XtraEditors.SimpleButton()
        Me.btnView = New DevExpress.XtraEditors.SimpleButton()
        Me.lbl_line5 = New System.Windows.Forms.Label()
        Me.txt_NilStock = New ctl_TextBox.ctl_TextBox()
        Me.Lbl_Double_Copy = New System.Windows.Forms.Label()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Secondstage = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LayoutView2 = New DevExpress.XtraGrid.Views.Layout.LayoutView()
        Me.LayoutViewCard2 = New DevExpress.XtraGrid.Views.Layout.LayoutViewCard()
        Me.BtnPrint = New DevExpress.XtraEditors.SimpleButton()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.FirstStage = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LayoutView1 = New DevExpress.XtraGrid.Views.Layout.LayoutView()
        Me.LayoutViewCard1 = New DevExpress.XtraGrid.Views.Layout.LayoutViewCard()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_Date_To = New ctl_TextBox.ctl_TextBox()
        Me.lbl_Range2 = New System.Windows.Forms.Label()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Secondstage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutViewCard2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FirstStage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnExport
        '
        Me.BtnExport.Appearance.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExport.Appearance.Options.UseFont = True
        Me.BtnExport.ImageOptions.Image = CType(resources.GetObject("BtnExport.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnExport.Location = New System.Drawing.Point(902, 2)
        Me.BtnExport.Name = "BtnExport"
        Me.BtnExport.Size = New System.Drawing.Size(90, 35)
        Me.BtnExport.TabIndex = 81975
        Me.BtnExport.Text = "Export"
        '
        'btnView
        '
        Me.btnView.Appearance.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnView.Appearance.Options.UseFont = True
        Me.btnView.ImageOptions.Image = CType(resources.GetObject("btnView.ImageOptions.Image"), System.Drawing.Image)
        Me.btnView.Location = New System.Drawing.Point(716, 2)
        Me.btnView.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(90, 35)
        Me.btnView.TabIndex = 81973
        Me.btnView.Text = "View"
        '
        'lbl_line5
        '
        Me.lbl_line5.AutoSize = True
        Me.lbl_line5.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_line5.Location = New System.Drawing.Point(413, 9)
        Me.lbl_line5.Name = "lbl_line5"
        Me.lbl_line5.Size = New System.Drawing.Size(12, 14)
        Me.lbl_line5.TabIndex = 81981
        Me.lbl_line5.Text = ":"
        '
        'txt_NilStock
        '
        Me.txt_NilStock._AllowSpace = True
        Me.txt_NilStock.AcceptsReturn = True
        Me.txt_NilStock.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.txt_NilStock.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_NilStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_NilStock.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_NilStock.Check_End_Date_Value_FY = "YES"
        Me.txt_NilStock.Check_Start_Date_Value_FY = "YES"
        Me.txt_NilStock.ClearField = True
        Me.txt_NilStock.CustomInputTypeString = Nothing
        Me.txt_NilStock.Date_for_Database = Nothing
        Me.txt_NilStock.Date_Tag = Nothing
        Me.txt_NilStock.EnterFocusColor = System.Drawing.Color.Bisque
        Me.txt_NilStock.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.txt_NilStock.ExtraValue = ""
        Me.txt_NilStock.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_NilStock.FontFocusColor = System.Drawing.Color.Blue
        Me.txt_NilStock.FontLeaveColor = System.Drawing.Color.Black
        Me.txt_NilStock.ForeColor = System.Drawing.Color.Black
        Me.txt_NilStock.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.SpacerType
        Me.txt_NilStock.IsValidated = False
        Me.txt_NilStock.LeaveFocusColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_NilStock.Location = New System.Drawing.Point(433, 5)
        Me.txt_NilStock.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txt_NilStock.MandatoryField = False
        Me.txt_NilStock.MaxDate = Nothing
        Me.txt_NilStock.MinDate = Nothing
        Me.txt_NilStock.Name = "txt_NilStock"
        Me.txt_NilStock.NormalBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_NilStock.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.txt_NilStock.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.txt_NilStock.RegularExpression = Nothing
        Me.txt_NilStock.RegularExpressionErrorMessage = Nothing
        Me.txt_NilStock.ShowMessage = False
        Me.txt_NilStock.Size = New System.Drawing.Size(78, 22)
        Me.txt_NilStock.SpacerString = "NO,YES"
        Me.txt_NilStock.TabIndex = 81972
        Me.txt_NilStock.Tag = "BOOKNAME"
        Me.txt_NilStock.Text = "NO"
        Me.txt_NilStock.TransparentBox = True
        Me.txt_NilStock.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'Lbl_Double_Copy
        '
        Me.Lbl_Double_Copy.AutoSize = True
        Me.Lbl_Double_Copy.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Double_Copy.Location = New System.Drawing.Point(300, 9)
        Me.Lbl_Double_Copy.Name = "Lbl_Double_Copy"
        Me.Lbl_Double_Copy.Size = New System.Drawing.Size(107, 14)
        Me.Lbl_Double_Copy.TabIndex = 81980
        Me.Lbl_Double_Copy.Text = "Show Nil Stock"
        '
        'GridView3
        '
        Me.GridView3.GridControl = Me.Secondstage
        Me.GridView3.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.None, "", Nothing, ""), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "Shade", Nothing, ""), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Balance", Nothing, "Balance Stock :{0}")})
        Me.GridView3.Name = "GridView3"
        Me.GridView3.OptionsBehavior.Editable = False
        Me.GridView3.OptionsFind.AlwaysVisible = True
        Me.GridView3.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.GridView3.OptionsView.ShowAutoFilterRow = True
        '
        'Secondstage
        '
        Me.Secondstage.Location = New System.Drawing.Point(289, 43)
        Me.Secondstage.MainView = Me.GridView1
        Me.Secondstage.Name = "Secondstage"
        Me.Secondstage.Size = New System.Drawing.Size(185, 527)
        Me.Secondstage.TabIndex = 81979
        Me.Secondstage.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1, Me.LayoutView2, Me.GridView3})
        Me.Secondstage.Visible = False
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.Secondstage
        Me.GridView1.HorzScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Always
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.[False]
        Me.GridView1.OptionsBehavior.Editable = False
        Me.GridView1.OptionsFind.AlwaysVisible = True
        Me.GridView1.OptionsMenu.ShowAddNewSummaryItem = DevExpress.Utils.DefaultBoolean.[False]
        Me.GridView1.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.GridView1.OptionsView.ShowAutoFilterRow = True
        Me.GridView1.OptionsView.ShowFooter = True
        Me.GridView1.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Always
        '
        'LayoutView2
        '
        Me.LayoutView2.GridControl = Me.Secondstage
        Me.LayoutView2.Name = "LayoutView2"
        Me.LayoutView2.OptionsBehavior.Editable = False
        Me.LayoutView2.OptionsFind.AlwaysVisible = True
        Me.LayoutView2.TemplateCard = Me.LayoutViewCard2
        '
        'LayoutViewCard2
        '
        Me.LayoutViewCard2.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.AfterText
        Me.LayoutViewCard2.Name = "LayoutViewCard1"
        '
        'BtnPrint
        '
        Me.BtnPrint.Appearance.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnPrint.Appearance.Options.UseFont = True
        Me.BtnPrint.ImageOptions.Image = CType(resources.GetObject("BtnPrint.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnPrint.Location = New System.Drawing.Point(809, 2)
        Me.BtnPrint.Name = "BtnPrint"
        Me.BtnPrint.Size = New System.Drawing.Size(90, 35)
        Me.BtnPrint.TabIndex = 81974
        Me.BtnPrint.Text = "Print"
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.GridControl1
        Me.GridView2.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.None, "", Nothing, ""), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "Shade", Nothing, ""), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Balance", Nothing, "Balance Stock :{0}")})
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsBehavior.Editable = False
        Me.GridView2.OptionsFind.AlwaysVisible = True
        Me.GridView2.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.GridView2.OptionsView.ShowAutoFilterRow = True
        '
        'GridControl1
        '
        Me.GridControl1.Location = New System.Drawing.Point(0, 40)
        Me.GridControl1.MainView = Me.FirstStage
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.Size = New System.Drawing.Size(243, 600)
        Me.GridControl1.TabIndex = 81978
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.FirstStage, Me.LayoutView1, Me.GridView2})
        '
        'FirstStage
        '
        Me.FirstStage.GridControl = Me.GridControl1
        Me.FirstStage.HorzScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Always
        Me.FirstStage.Name = "FirstStage"
        Me.FirstStage.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.[False]
        Me.FirstStage.OptionsBehavior.Editable = False
        Me.FirstStage.OptionsFind.AlwaysVisible = True
        Me.FirstStage.OptionsMenu.ShowAddNewSummaryItem = DevExpress.Utils.DefaultBoolean.[False]
        Me.FirstStage.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.FirstStage.OptionsView.ShowAutoFilterRow = True
        Me.FirstStage.OptionsView.ShowFooter = True
        Me.FirstStage.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Always
        '
        'LayoutView1
        '
        Me.LayoutView1.GridControl = Me.GridControl1
        Me.LayoutView1.Name = "LayoutView1"
        Me.LayoutView1.OptionsBehavior.Editable = False
        Me.LayoutView1.OptionsFind.AlwaysVisible = True
        Me.LayoutView1.TemplateCard = Me.LayoutViewCard1
        '
        'LayoutViewCard1
        '
        Me.LayoutViewCard1.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.AfterText
        Me.LayoutViewCard1.Name = "LayoutViewCard1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(149, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(12, 14)
        Me.Label5.TabIndex = 81977
        Me.Label5.Text = ":"
        '
        'txt_Date_To
        '
        Me.txt_Date_To._AllowSpace = True
        Me.txt_Date_To.AcceptsReturn = True
        Me.txt_Date_To.AutoFormat = ctl_TextBox.ctl_TextBox.KTB_AUTOFORMAT_SETTINGS.None
        Me.txt_Date_To.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_Date_To.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_Date_To.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_Date_To.Check_End_Date_Value_FY = "YES"
        Me.txt_Date_To.Check_Start_Date_Value_FY = "NO"
        Me.txt_Date_To.ClearField = True
        Me.txt_Date_To.CustomInputTypeString = Nothing
        Me.txt_Date_To.Date_for_Database = Nothing
        Me.txt_Date_To.Date_Tag = Nothing
        Me.txt_Date_To.EnterFocusColor = System.Drawing.Color.Bisque
        Me.txt_Date_To.ERequired = ctl_TextBox.ctl_TextBox.EnterRequired.yes
        Me.txt_Date_To.ExtraValue = ""
        Me.txt_Date_To.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_Date_To.FontFocusColor = System.Drawing.Color.Blue
        Me.txt_Date_To.FontLeaveColor = System.Drawing.Color.Black
        Me.txt_Date_To.ForeColor = System.Drawing.Color.Black
        Me.txt_Date_To.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox
        Me.txt_Date_To.IsValidated = False
        Me.txt_Date_To.LeaveFocusColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_Date_To.Location = New System.Drawing.Point(167, 5)
        Me.txt_Date_To.MandatoryColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txt_Date_To.MandatoryField = False
        Me.txt_Date_To.MaxDate = Nothing
        Me.txt_Date_To.MinDate = Nothing
        Me.txt_Date_To.Name = "txt_Date_To"
        Me.txt_Date_To.NormalBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_Date_To.NullDate = ctl_TextBox.ctl_TextBox.AllowNullDate.yes
        Me.txt_Date_To.Precision = ctl_TextBox.ctl_TextBox.KTB_PRECISION_SETTINGS.None
        Me.txt_Date_To.RegularExpression = Nothing
        Me.txt_Date_To.RegularExpressionErrorMessage = Nothing
        Me.txt_Date_To.ShowMessage = False
        Me.txt_Date_To.Size = New System.Drawing.Size(104, 22)
        Me.txt_Date_To.SpacerString = ""
        Me.txt_Date_To.TabIndex = 81971
        Me.txt_Date_To.Tag = "BOOKNAME"
        Me.txt_Date_To.Text = "  /  /    "
        Me.txt_Date_To.TransparentBox = True
        Me.txt_Date_To.UpDownKeyRequired = ctl_TextBox.ctl_TextBox.ArrowKeyRequired.yes
        '
        'lbl_Range2
        '
        Me.lbl_Range2.AutoSize = True
        Me.lbl_Range2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Range2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbl_Range2.Location = New System.Drawing.Point(12, 9)
        Me.lbl_Range2.Name = "lbl_Range2"
        Me.lbl_Range2.Size = New System.Drawing.Size(130, 14)
        Me.lbl_Range2.TabIndex = 81976
        Me.lbl_Range2.Text = "Stock As On Dated"
        '
        'Rayon_TransferToOtherStockReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1248, 641)
        Me.Controls.Add(Me.BtnExport)
        Me.Controls.Add(Me.btnView)
        Me.Controls.Add(Me.lbl_line5)
        Me.Controls.Add(Me.txt_NilStock)
        Me.Controls.Add(Me.Lbl_Double_Copy)
        Me.Controls.Add(Me.BtnPrint)
        Me.Controls.Add(Me.Secondstage)
        Me.Controls.Add(Me.GridControl1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txt_Date_To)
        Me.Controls.Add(Me.lbl_Range2)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Rayon_TransferToOtherStockReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Rayon Transfer To Other Process Stock Report"
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Secondstage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutViewCard2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FirstStage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExport As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnView As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl_line5 As Label
    Friend WithEvents txt_NilStock As ctl_TextBox.ctl_TextBox
    Friend WithEvents Lbl_Double_Copy As Label
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Secondstage As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LayoutView2 As DevExpress.XtraGrid.Views.Layout.LayoutView
    Friend WithEvents LayoutViewCard2 As DevExpress.XtraGrid.Views.Layout.LayoutViewCard
    Friend WithEvents BtnPrint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents FirstStage As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LayoutView1 As DevExpress.XtraGrid.Views.Layout.LayoutView
    Friend WithEvents LayoutViewCard1 As DevExpress.XtraGrid.Views.Layout.LayoutViewCard
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_Date_To As ctl_TextBox.ctl_TextBox
    Friend WithEvents lbl_Range2 As Label
End Class
