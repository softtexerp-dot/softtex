Imports System.Text
Imports CrystalDecisions.ReportAppServer.DataDefModel
Imports DevExpress.Data.Controls
Imports DevExpress.Utils.Controls
Imports DevExpress.Xpo.DB.Helpers
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.TextEditController.Win32


Public Class MainFormRead
    Private _DatabaseTableName = "FormControl"
    Dim _ActivatedColName As String = ""
    Dim _MainColumTbl As New DataTable
    Dim isDragging As Boolean = False
    Dim dragOffset As POINT
    Dim _TableName As String = ""
    Dim _TblName As String = ""
    Private _KeyFieldValue As String = ""
    Private _KeyFieldName As String = ""
    Private FieldNameAndValues(1) As String
    Private tblFormValues As New DataTable
    Private _FieldWidthSet As New StringBuilder
    Private _FieldHeader As New StringBuilder
    Private _FieldHeaderAlignment As New StringBuilder
    Private _FieldAlignMent As New StringBuilder
    Private _FieldNotVisibile As New StringBuilder
    Private _FieldLocked As New StringBuilder
    Private _FieldMasking As New StringBuilder
    Private _FieldUsemaster As New StringBuilder
    Private _Fieldmasterlist As New StringBuilder
    Private _FieldNotRequiredForSave As New StringBuilder
    Private _RecordsKeyFieldName As String = ""
    Private _ExtraFieldOthers As New StringBuilder
    Private _ExtraField_Values_Others As New StringBuilder
    Private _FieldDefaultValues As New StringBuilder
    Private isMoveMode As Boolean = False
    Private selectedCtrl As Control = Nothing
    Private _isLayoutApplied As Boolean = False
    Dim FormId As String = "0"
    Dim Id As String = "0"
    Dim _OldFormListtbl As New DataTable
    Private _DefaultColOfGrid As Integer = 0
    Private Grid1_Table_ColNames() As String
    Private _Grid1ColNames As New StringBuilder
    Private _Grid1LastColNo As Integer = 0
    Private _Grid1ColType As New StringBuilder
    Private Grid2_Table_ColNames() As String
    Private _Grid2ColNames As New StringBuilder
    Private _Grid2LastColNo As Integer = 0
    Private _Grid2ColType As New StringBuilder
    Private Grid3_Table_ColNames() As String
    Private _Grid3ColNames As New StringBuilder
    Private _Grid3LastColNo As Integer = 0
    Private _Grid3ColType As New StringBuilder
    Private Grid4_Table_ColNames() As String
    Private _Grid4ColNames As New StringBuilder
    Private _Grid4LastColNo As Integer = 0
    Private _Grid4ColType As New StringBuilder
    Private Grid5_Table_ColNames() As String
    Private _Grid5ColNames As New StringBuilder
    Private _Grid5LastColNo As Integer = 0
    Private _Grid5ColType As New StringBuilder
    Private _RowNo As Integer
    Private _ColNo As Integer
    Private UC_Buttons1 As UC_Buttons
    Private _FORMMODE As String = ""
    Private _FrmLoad As Boolean = True
    Private Change_Grid_Data As Boolean = True
    Dim txtEntryno As String = ""
    Public MainLoadFormName As String = ""
    Public _Bookcode As String = ""
    'Dim _Bookcode As New List(Of String)
    Dim _BookBehaviour As New List(Of String)
    Dim _Bookcategory As New List(Of String)
    Dim _Booktrtype As String = ""
    Dim _BookVNo As String = ""
    Dim _FormCloseMode As Boolean = False
    Public Property FormNameValue As String
    Dim allText As String
    Dim tmptbl As New DataTable
    Dim lbl_Pcs_Total As Label
    Dim Label22 As Label
    Dim allowedTotalCols_Grid_1 As New List(Of String)
    Dim isRowBlank As Boolean = True
    'Dim madatoryCol As String = ""
    Dim madatoryCol As New List(Of String)
    Private _PrevColIndex As Integer = -1
    Dim lblTotalText As New Label()
    Dim GetformName As String = ""
    Dim GetformId As Integer = 0
    Private DynamicTabControl As TabControl = Nothing
    Private CurrentTabPage As TabPage = Nothing
    Dim ImagePaths As New Dictionary(Of Integer, String)
    Private _FieldUseHeaderColumn As New StringBuilder()
    Private _UseChallanForm As UseChallanview = Nothing
    Dim txt_entryNo As New TextBox()
    Dim txt_Bookcode As New TextBox()
    Public _CurrentBookCode As String = ""

    Private Sub MainFormRead_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _UseChallanForm = Nothing
        Me.KeyPreview = True
        _FORMMODE = "LOAD"
        _SELECTEDCOMPANYCODE = COMPANY_TBL.Rows(0).Item("Comp_Year_Code").ToString.Trim.PadLeft(4, "0")
        Me.Location = New POINT(0, 0)
        _FrmLoad = True
        CreateButtonsControl()
        AttachButtonFocusEvents(Me)
        'Propaerties Grid
        PanlPropartiesWindow.Height = Me.Height - 80
        PropertyGrid1.Width = PanlPropartiesWindow.Width - 10
        PropertyGrid1.Height = PanlPropartiesWindow.Height - 55
        PanlPropartiesWindow.Location = New POINT(Me.Width - 320, 0)
        'View Report Grid
        PnlGrdView.Width = Me.Width
        PnlGrdView.Height = Me.Height
        PnlGrdView.Location = New POINT(0, 0)
        GridControl1.Width = PnlGrdView.Width - 25
        GridControl1.Height = PnlGrdView.Height - 100
        GridControl1.Location = New POINT(3, 53)
        _LoadDefaultData()
        For i As Integer = 1 To 5
            Dim gridName As String = "Grid" & i
            Dim grd As FlexCell.Grid = TryCast(Me.Controls(gridName), FlexCell.Grid)
            If grd Is Nothing Then
                Continue For
            End If
            Dim gridDt As DataTable = Nothing
            Select Case i
                Case 1
                    gridDt = _DataTableGrid1
                Case 2
                    gridDt = _DataTableGrid2
                Case 3
                    gridDt = _DataTableGrid3
                Case 4
                    gridDt = _DataTableGrid4
                Case 5
                    gridDt = _DataTableGrid5
            End Select
            If gridDt Is Nothing Then
                Continue For
            End If
            ApplyGridFormula(grd, gridDt)
            CalculateDynamicColumnTotal(grd, gridDt, tmptbl)
            SetGridSpacerTypeColumns(grd, gridName)
        Next
        Ctrl_Visible_Falseform(Me.Controls)
        _FrmLoad = False
        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
    End Sub
    Private Sub SetGridSpacerTypeColumns(ByVal grd As FlexCell.Grid, ByVal gridName As String)
        Try
            If grd Is Nothing Then Exit Sub
            Dim gridRows() As DataRow = _MainColumTbl.Select("InputType='SpacerType'", "OrderNo")
            If gridRows.Length = 0 Then Exit Sub
            Dim dt As DataTable = Nothing
            Select Case gridName.ToUpper()
                Case "GRID1"
                    dt = _DataTableGrid1
                Case "GRID2"
                    dt = _DataTableGrid2
                Case "GRID3"
                    dt = _DataTableGrid3
                Case "GRID4"
                    dt = _DataTableGrid4
                Case "GRID5"
                    dt = _DataTableGrid5
            End Select
            If dt Is Nothing Then Exit Sub
            For Each dr As DataRow In gridRows
                Dim columnName As String = ""
                If _MainColumTbl.Columns.Contains("DataBaseColumn") Then
                    columnName = dr("DataBaseColumn").ToString().Trim()
                End If
                If String.IsNullOrWhiteSpace(columnName) Then
                    Continue For
                End If
                If Not dt.Columns.Contains(columnName) Then
                    Continue For
                End If
                Dim dataColumnIndex As Integer = dt.Columns.IndexOf(columnName)
                If dataColumnIndex < 0 Then
                    Continue For
                End If
                Dim flexColumnIndex As Integer = dataColumnIndex + 1
                Dim spacerString As String = ""
                If _MainColumTbl.Columns.Contains("SpacerString") Then
                    If Not IsDBNull(dr("SpacerString")) Then
                        spacerString =
                        dr("SpacerString").ToString().Trim()
                    End If
                End If
                If String.IsNullOrWhiteSpace(spacerString) Then
                    Continue For
                End If
                Dim spacerItems As New List(Of String)
                For Each item As String In spacerString.Split(","c)
                    If Not String.IsNullOrWhiteSpace(item) Then
                        spacerItems.Add(item.Trim())
                    End If
                Next
                If spacerItems.Count = 0 Then
                    Continue For
                End If
                For rowIndex As Integer = 1 To grd.Rows - 1
                    Dim spacerIndex As Integer = (rowIndex - 1) Mod spacerItems.Count
                    grd.Cell(rowIndex, flexColumnIndex).Text = spacerItems(spacerIndex)
                Next
            Next
        Catch ex As Exception
            MsgBox("SetGridSpacerTypeColumns Error : " & ex.Message, MsgBoxStyle.Exclamation, "Soft-Tex PRO")
        End Try
    End Sub
    Private Sub CreateButtonsControl()
        UC_Buttons1 = New UC_Buttons()
        With UC_Buttons1
            .Name = "UC_Buttons1"
            .Dock = DockStyle.Bottom
            .Visible = True
        End With
        Me.Controls.Add(UC_Buttons1)
        UC_Buttons1.BringToFront()
        AddHandler UC_Buttons1.AddClick, AddressOf UC_Buttons1_AddClick
        AddHandler UC_Buttons1.EditClick, AddressOf UC_Buttons1_EditClick
        AddHandler UC_Buttons1.DeleteClick, AddressOf UC_Buttons1_DeleteClick
        AddHandler UC_Buttons1.BackClick, AddressOf UC_Buttons1_BackClick
        AddHandler UC_Buttons1.NextClick, AddressOf UC_Buttons1_NextClick
        AddHandler UC_Buttons1.SaveClick, AddressOf UC_Buttons1_SaveClick
        AddHandler UC_Buttons1.CloseClick, AddressOf UC_Buttons1_CloseClick
        AddHandler UC_Buttons1.ViewClick, AddressOf UC_Buttons1_ViewClick
        AddHandler UC_Buttons1.PrintClick, AddressOf UC_Buttons1_PrintClick
        AddHandler UC_Buttons1.ReportsClick, AddressOf UC_Buttons1_ReportsClick
    End Sub
    Private Sub SamplerRateContract_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        UC_Buttons1.HideButtons("BtnPrint", "BtnReports")
    End Sub
#Region "Button Click"
    Private Sub UC_Buttons1_AddClick()
        Change_Grid_Data = True
        _FormCloseMode = False
        _FORMMODE = "ADD"
        _FrmLoad = False
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        If _FORMMODE = "ADD" Then
            _BookVNo = ""
            Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
            _GridEnable()
        End If
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_EditClick()
        Change_Grid_Data = True
        _FormCloseMode = False
        _FORMMODE = "EDIT"
        _FrmLoad = False
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        If _FORMMODE = "EDIT" Then
            Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
            _GridEnable()
        End If
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_CloseClick()
        If _FORMMODE = "" Then
            Me.Close()
            Exit Sub
        End If
        Me.Close()
        Me.Dispose(True)
    End Sub
    Private Sub UC_Buttons1_ViewClick()
        _FrmLoad = False
        _FORMMODE = "VIEW"
        _FormCloseMode = False
        Dim _BookName As String = ""
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        Txt_ViewFrom.Text = Main_MDI_Frm.FINE_YEAR_START.Text
        Txt_ViewTO.Text = CDate(Date.Now).ToString("dd/MM/yyyy")
        If _FORMMODE = "VIEW" Then
            Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
        End If
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_PrintClick()
        _FORMMODE = "PRINT"
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        ' print logic yahan add kar sakte ho
    End Sub
    Private Sub UC_Buttons1_ReportsClick()
        _FORMMODE = "REPORTS"
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        ' reports logic yahan add kar sakte ho
    End Sub
    Private Function Alter_EntryFormHeader(ByVal Entryno As String, ByVal _FilterTableName As String, ByVal Tmptbl As DataTable, ByVal _bookcode1 As String) As DataTable
        Dim tblTmp As New DataTable
        Try
            _FrmLoad = True
            sqL = getAlter_Form_EntryQuery(Entryno, _FilterTableName, "", Tmptbl, _bookcode1)
            sql_connect_slect()
            tblTmp = DefaltSoftTable.Copy
            ObjCls_General.Fill_DataBase_Value_Into_Form_Objects(Me, tblTmp)
            If tblTmp.Rows.Count > 0 Then
                _BookVNo = tblTmp.Rows(0).Item("bookvno").ToString
            End If
            _FrmLoad = False

        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
        End Try
        Return tblTmp   ' 👈 yaha return kar diya
    End Function

    Private Sub UC_Buttons1_DeleteClick()
        _FrmLoad = True
        _FormCloseMode = False
        _FORMMODE = "DELETE"
        _FrmLoad = False
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        If _FORMMODE = "DELETE" Then
            Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
        End If
    End Sub
    Private Sub UC_Buttons1_BackClick()
        _FrmLoad = False
        _FormCloseMode = False
        If _FORMMODE = "EDIT" Then
            Dim ctrl As Control() = Me.Controls.Find(txtEntryno, True)
            If ctrl.Length > 0 Then
                Dim Entytxt As TextBox = CType(ctrl(0), TextBox)
                If Entytxt.Text = "" Then
                Else
                    _GetAlterData(Entytxt.Text - 1, _MainColumTbl, "")
                End If
            End If
        End If
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_NextClick()
        _FrmLoad = False
        _FormCloseMode = False
        If _FORMMODE = "EDIT" Then
            UC_Buttons1._ButtonEnableDisable(_FORMMODE)
            Dim ctrl As Control() = Me.Controls.Find(txtEntryno, True)
            If ctrl.Length > 0 Then
                Dim Entytxt As TextBox = CType(ctrl(0), TextBox)
                If Entytxt.Text = "" Then
                Else
                    _GetAlterData(Entytxt.Text + 1, _MainColumTbl, "")
                End If
            End If
        End If
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_SaveClick()
        Try
            Dim EntryNo As String = ""
            _FrmLoad = False
            Dim Array_Opening(0, 4) As String
            Dim formType As String = ""
            Dim LASTCODE As String = ""
            If _MainColumTbl.Rows.Count > 0 Then
                formType =
                    _MainColumTbl.Rows(0)("FormType").ToString().Trim()
            End If
            If formType = "ENTRY FORM" Then
                Call Fill_Grid_Records_Into_DataTables()
                Dim AllQueries As String = GridDetailsSaveQuery(Array_Opening)
                If Not String.IsNullOrWhiteSpace(AllQueries) Then
                    Dim QueryList() As String = AllQueries.Split(New String() {";" & vbCrLf, ";" & vbLf}, StringSplitOptions.RemoveEmptyEntries)

                    Dim ctrl As Control() = Me.Controls.Find(txtEntryno, True)
                    Dim Entytxt As TextBox = CType(ctrl(0), TextBox)
                    Dim controlRows() As DataRow = _MainColumTbl.Select()
                    Dim delQry As New StringBuilder()
                    For Each tableGroup In controlRows.GroupBy(Function(r) r("DataBaseTable").ToString().Trim())
                        Dim dataBaseTable As String = tableGroup.Key
                        If String.IsNullOrWhiteSpace(dataBaseTable) Then Continue For
                        delQry.AppendLine("DELETE FROM " & dataBaseTable & " WHERE BOOKVNO='" & _BookVNo.Replace("'", "''") & "';")
                    Next
                    delQry.AppendLine(AllQueries)
                    sqL = delQry.ToString
                    sql_Data_Save_Delete_Update()
                End If
                Dim Pcs_Row_No As Integer = 0
                Interaction.MsgBox("Records Successfully Saved", MsgBoxStyle.Information, "Soft-Tex PRO")
                ObjCls_General.Blank_Object(Me)
                For Each dr As DataRow In _MainColumTbl.Select("Columntype='Grid'")
                    Dim gridname As String = dr("CntrlName").ToString().Trim()
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(gridname, True).FirstOrDefault(), FlexCell.Grid)
                    If grd IsNot Nothing Then
                        Clear_Grid(grd, 2)
                        Select Case grd.Name.ToUpper()
                            Case "GRID1"
                                _GridColmTotal(grd, _DataTableGrid1)
                            Case "GRID2"
                                _GridColmTotal(grd, _DataTableGrid2)
                            Case "GRID3"
                                _GridColmTotal(grd, _DataTableGrid3)
                            Case "GRID4"
                                _GridColmTotal(grd, _DataTableGrid4)
                            Case "GRID5"
                                _GridColmTotal(grd, _DataTableGrid5)
                        End Select
                    End If
                Next
            End If
            UC_Buttons1._ButtonEnableDisable("LOAD")
            UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
        Catch ex As Exception
            MsgBox("Failed to save transaction: " & ex.Message, MsgBoxStyle.Critical, "Transaction Error")
            Throw ex
        End Try
    End Sub

    Private Function GetAllControls(parent As Control) As List(Of Control)
        Dim result As New List(Of Control)
        If parent Is Nothing Then Return result
        For Each ctrl As Control In parent.Controls
            result.Add(ctrl)
            ' TabControl / Panel / GroupBox / UserControl etc.
            If ctrl.HasChildren Then
                result.AddRange(GetAllControls(ctrl))
            End If
        Next
        Return result
    End Function
    Private Function getSaveQuery()
        _strQuery = New StringBuilder
        If _FORMMODE = "ADD" Then
            _strQuery.Append(" INSERT INTO " & _TblName & "(" & FieldNameAndValues(0) & ")  VALUES  (" & FieldNameAndValues(1) & ")")
        ElseIf _FORMMODE = "EDIT" Then
            _strQuery.Append(" UPDATE " & _TblName & " SET " & FieldNameAndValues(1) & " WHERE " & _KeyFieldName & "= " & " '" & _KeyFieldValue & "'")
        End If
        getSaveQuery = _strQuery.ToString
    End Function


    Private Sub BtnLayOutSave_Click(sender As Object, e As EventArgs) Handles BtnLayOutSave.Click

    End Sub

    Private Sub Btn_LayoutLoad_Click(sender As Object, e As EventArgs) Handles Btn_LayoutLoad.Click

    End Sub

    Private Sub SimpleButton2_Click_1(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        Dim frm = TryCast(Me, MainFormRead)
        If frm IsNot Nothing Then
            _Bookcode = frm._CurrentBookCode.Trim()
            If String.IsNullOrWhiteSpace(_Bookcode) Then
                MsgBox("BookCode Not Found")
                Exit Sub
            End If
            frm._CurrentBookCode = _Bookcode
            LoadViewData(tmptbl, _Bookcode)
        End If
    End Sub

    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        Dim _RptTiltle = " Report From :" & Txt_ViewFrom.Text & " To : " & Txt_ViewTO.Text
        _DevExpressPrintPrivew(_RptTiltle, FirstStage)
    End Sub

    Private Sub BtnExport_Click(sender As Object, e As EventArgs) Handles BtnExport.Click
        _DevExpressExcelExport(GridControl1)
    End Sub
#End Region
#Region "QUERY SECTION"
    Private Function getAlter_Form_EntryQuery(ByVal EntryNo As String, ByVal _FilterTableName As String, ByVal FillColumnType As String, ByVal Tmptbl As DataTable, ByRef _bookcode1 As String) As String
        Dim leftJoin As New StringBuilder()
        Dim joinHeader As New StringBuilder()
        Dim usedAliases As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim filterCondition As String = ""
        If FillColumnType.Equals("Grid", StringComparison.OrdinalIgnoreCase) Then
            filterCondition = "ColumnType='Grid' AND " & "DataBaseTable='" & _FilterTableName.Replace("'", "''") & "'"
        Else
            filterCondition = "USEMASTER='YES' AND " & "MasterList > '' AND " & "DataBaseTable='" & _FilterTableName.Replace("'", "''") & "'"
        End If
        Dim gridRows() As DataRow = Tmptbl.Select(filterCondition)
        For Each dr As DataRow In gridRows
            Dim _CntrlName As String = ""
            If FillColumnType.Equals("Grid", StringComparison.OrdinalIgnoreCase) Then
                _CntrlName = dr("CntrlName").ToString().Trim()
                Dim visibleValue As String = dr("Visible").ToString().Trim()
                Dim designType As String = dr("FormDesignType").ToString().Trim()
                If Not visibleValue.Equals("Y", StringComparison.OrdinalIgnoreCase) Then
                    'Continue For
                End If
                If Not designType.Equals("GRID DETAIL DESIGN", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
            End If
            Dim databaseColumn As String = dr("DataBaseColumn").ToString().Trim()
            Dim _joinTableName As String = dr("JoinerTableName").ToString().Trim()
            Dim _JoinColumnName As String = dr("JoinerTableColumn").ToString().Trim()
            Dim _DatabaseHeaderName As String = dr("UserText").ToString().Trim()
            Dim _OppositCode As String = dr("OppMasterCode").ToString().Trim()
            Dim _SelectionMastrName As String = dr("MasterList").ToString().Trim()
            Dim res = GetAccountMaster(_DatabaseHeaderName, _OppositCode, _SelectionMastrName)
            If res IsNot Nothing Then
                Dim masterJoin As String = res.LeftJoin
                Dim masterHeader As String = res.JoinHeader
                If Not String.IsNullOrWhiteSpace(masterJoin) Then
                    Dim aliasMatches = System.Text.RegularExpressions.Regex.Matches(masterJoin, "\bAS\s+([A-Za-z_][A-Za-z0-9_]*)", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                    For Each match As System.Text.RegularExpressions.Match In aliasMatches
                        Dim oldAlias As String = match.Groups(1).Value
                        Dim newAlias As String = oldAlias
                        Dim counter As Integer = 2
                        While usedAliases.Contains(newAlias)
                            newAlias = oldAlias & "_" & counter
                            counter += 1
                        End While
                        usedAliases.Add(newAlias)
                        If Not oldAlias.Equals(newAlias, StringComparison.OrdinalIgnoreCase) Then
                            Dim pattern As String = "\b" & System.Text.RegularExpressions.Regex.Escape(oldAlias) & "\b"
                            masterJoin = System.Text.RegularExpressions.Regex.Replace(masterJoin, pattern, newAlias, System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                            masterHeader = System.Text.RegularExpressions.Regex.Replace(masterHeader, pattern, newAlias, System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                        End If
                    Next
                    leftJoin.AppendLine(masterJoin)
                End If
                If Not String.IsNullOrWhiteSpace(masterHeader) Then
                    joinHeader.AppendLine(masterHeader)
                End If
            End If
        Next
        _strQuery = New StringBuilder()
        With _strQuery
            .Append(" SELECT A.* ")
            .Append(joinHeader.ToString())
            .Append(" FROM " & _FilterTableName & " AS A ")
            .Append(leftJoin.ToString())
            .Append(" WHERE 1=1 ")
            .Append(" AND A.BOOKCODE in ('" & _Bookcode & "')")
            If _FORMMODE = "VIEW" Then
            Else
                .Append(" AND A.EntryNo=" & EntryNo)
            End If
            .Append(" ORDER BY A.EntryNo DESC")
        End With
        Return _strQuery.ToString()
    End Function
#End Region
    Private Sub Fill_Grid_Records_Into_DataTables()
        Try
            _DataTableGrid1.Rows.Clear()
            _DataTableGrid2.Rows.Clear()
            _DataTableGrid3.Rows.Clear()
            _DataTableGrid4.Rows.Clear()
            _DataTableGrid5.Rows.Clear()
            Dim gridTableMap As New Dictionary(Of String, DataTable) From {{"Grid1", _DataTableGrid1}, {"Grid2", _DataTableGrid2}, {"Grid3", _DataTableGrid3}, {"Grid4", _DataTableGrid4}, {"Grid5", _DataTableGrid5}}
            Dim distinctGrids = _MainColumTbl.AsEnumerable().Where(Function(r) r("Columntype").ToString() = "Grid").Select(Function(r) r("CntrlName").ToString()).Distinct()
            For Each gridname As String In distinctGrids
                Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(gridname, True).FirstOrDefault(), FlexCell.Grid)
                If grd Is Nothing Then Continue For
                If Not gridTableMap.ContainsKey(gridname) Then Continue For
                Dim dt As DataTable = gridTableMap(gridname)
                dt.Rows.Clear()
                For i As Integer = 1 To grd.Rows - 1
                    'If Val(grd.Cell(i, _DataTableGrid1.Columns.IndexOf(madatoryCol) + 1).Text) > 0 Then
                    Dim isMandatoryValid As Boolean = True

                    For Each colName As String In madatoryCol

                        Dim colIndex As Integer = dt.Columns.IndexOf(colName)

                        If colIndex >= 0 Then
                            If Val(grd.Cell(i, colIndex + 1).Text) <= 0 Then
                                isMandatoryValid = False
                                Exit For
                            End If
                        End If

                    Next
                    If isMandatoryValid Then
                        Dim FieldDr As DataRow = dt.NewRow()
                        Dim isRowBlank As Boolean = True
                        For j As Integer = 1 To grd.Cols - 1
                            Dim cellValue As String = grd.Cell(i, j).Text.Trim()
                            If cellValue <> "" Then
                                isRowBlank = False
                            End If
                            If dt.Columns(j - 1).DataType IsNot GetType(String) Then
                                FieldDr(j - 1) = If(cellValue = "", DBNull.Value, Val(cellValue))
                            Else
                                FieldDr(j - 1) = cellValue
                            End If
                        Next
                        If Not isRowBlank Then
                            dt.Rows.Add(FieldDr)
                        End If
                    Else
                        'Dim FieldDr As DataRow = dt.NewRow()
                        'Dim isRowBlank As Boolean = True
                        'For j As Integer = 1 To grd.Cols - 1
                        '    Dim cellValue As String = grd.Cell(i, j).Text.Trim()
                        '    If cellValue <> "" Then
                        '        isRowBlank = False
                        '    End If
                        '    If dt.Columns(j - 1).DataType IsNot GetType(String) Then
                        '        FieldDr(j - 1) = If(cellValue = "", DBNull.Value, Val(cellValue))
                        '    Else
                        '        FieldDr(j - 1) = cellValue
                        '    End If
                        'Next
                        'If Not isRowBlank Then
                        '    dt.Rows.Add(FieldDr)
                        'End If
                    End If
                Next
            Next
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Sub

    Private Function GridDetailsSaveQuery(ByRef arr_object(,) As String) As String
        Try
            _FieldNotVisibile = New StringBuilder()
            Dim FinalQuery As New StringBuilder()
            'Dim strFilterString As String = If(madatoryCol <> "", madatoryCol & ">0", "")
            Dim strFilterString As String = If(madatoryCol.Count > 0, String.Join(" AND ", madatoryCol.Select(Function(col) col & " > 0")), "")
            Dim ctrl_1 As Control() = Me.Controls.Find(txtEntryno, True)
            Dim Entytxt As TextBox = CType(ctrl_1(0), TextBox)
            '_BookVNo = Generate_Book_Vno(Entytxt.Text, _Booktrtype)
            Dim tables As New List(Of DataTable) From {_DataTableGrid1, _DataTableGrid2, _DataTableGrid3, _DataTableGrid4, _DataTableGrid5}
            Dim gridNames() As String = {"Grid1", "Grid2", "Grid3", "Grid4", "Grid5"}

            Dim ControlQueries As New List(Of String)
            Dim GridQueries As New List(Of String)
            '================ CONTROL TABLES ================
            Dim controlRows() As DataRow = _MainColumTbl.Select("(ColumnType='TextBox' OR ColumnType='CheckBox') AND DataBaseTable IS NOT NULL AND DataBaseTable<>''", "DataBaseTable,OrderNo")
            For Each tableGroup In controlRows.GroupBy(Function(r) r("DataBaseTable").ToString().Trim())
                Dim tableName As String = tableGroup.Key
                If String.IsNullOrWhiteSpace(tableName) Then Continue For
                'Grid mein bhi same table hai to alag Control INSERT nahi karna
                Dim gridTableExists As Boolean = _MainColumTbl.AsEnumerable().Any(Function(r) r("ColumnType").ToString().Trim().Equals("Grid", StringComparison.OrdinalIgnoreCase) AndAlso r("FormDesignType").ToString().Trim().Equals("GRID DETAIL DESIGN", StringComparison.OrdinalIgnoreCase) AndAlso r("DataBaseTable").ToString().Trim().Equals(tableName, StringComparison.OrdinalIgnoreCase))
                If gridTableExists Then Continue For
                Dim fields As New StringBuilder()
                Dim values As New StringBuilder()
                For Each dr As DataRow In tableGroup
                    Dim columnName As String = dr("DataBaseColumn").ToString().Trim()
                    Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                    'If columnName.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse columnName.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) OrElse dr("SaveYN").ToString() = "N" Then
                    If dr("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase) OrElse dr("SaveYN").ToString() = "N" Then
                        Dim oppMasterCode As String = dr("OppMasterCode").ToString().Trim()
                        If Not String.IsNullOrWhiteSpace(oppMasterCode) Then
                            Dim existingItem = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrlName, StringComparison.OrdinalIgnoreCase))
                            If existingItem IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(existingItem.Item3.ToString().Trim()) Then
                                AddSqlField(fields, values, oppMasterCode, existingItem.Item3.ToString().Trim())
                            End If
                            _Bookcode = existingItem.Item3.ToString().Trim()
                            If _Bookcode <> "" Then
                                sqL = "select * from mstbook where bookcode='" & _Bookcode & "'"
                                sql_connect_slect()
                                If DefaltSoftTable.Rows.Count > 0 Then
                                    _Booktrtype = DefaltSoftTable.Rows(0).Item("booktrtype").ToString()
                                Else
                                    MsgBox("Book Not Find Please Define Book", MsgBoxStyle.Critical)
                                End If
                            End If
                            _BookVNo = Generate_Book_Vno(Entytxt.Text, _Booktrtype)
                        End If
                        Continue For
                    End If
                    If columnName = "" Then Continue For
                    Dim ctrl As Control = Me.Controls.Find(ctrlName, True).FirstOrDefault()
                    If ctrl Is Nothing Then Continue For
                    AddSqlField(fields, values, columnName, GetControlValue(ctrl, dr("INPUTTYPE").ToString().Trim()))
                    Dim existingItem2 = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrlName, StringComparison.OrdinalIgnoreCase))
                    If existingItem2 IsNot Nothing AndAlso existingItem2.Item2.ToString().Trim() <> "" Then
                        AddSqlField(fields, values, existingItem2.Item2.ToString().Trim(), existingItem2.Item3.ToString().Trim())
                    End If
                Next
                Dim tableColumns As New HashSet(Of String)(tableGroup.Where(Function(r) Not r("DataBaseColumn").ToString().Trim().StartsWith("NO COLUMN USE", StringComparison.OrdinalIgnoreCase)).Select(Function(r) r("DataBaseColumn").ToString().Trim()), StringComparer.OrdinalIgnoreCase)
                If tableColumns.Contains("BOOKVNO") Then
                    AddSqlField(fields, values, "BOOKVNO", _BookVNo)
                End If
                If tableColumns.Contains("BOOKCODE") Then
                    AddSqlField(fields, values, "BOOKCODE", _Bookcode)
                End If
                If tableColumns.Contains("BOOKTRTYPE") Then
                    AddSqlField(fields, values, "BOOKTRTYPE", _Booktrtype)
                End If
                RemoveLastComma(fields)
                RemoveLastComma(values)
                If fields.Length > 0 Then
                    ControlQueries.Add("INSERT INTO " & tableName & "(" & fields.ToString().ToUpper() & ") VALUES (" & values.ToString() & ")")
                End If
            Next
            '================ GRID TABLES ================
            For gridIndex As Integer = 0 To tables.Count - 1
                Dim gridDt As DataTable = tables(gridIndex)
                If gridDt Is Nothing OrElse gridDt.Rows.Count = 0 Then Continue For
                Dim gridName As String = gridNames(gridIndex)
                Dim gridRows() As DataRow = _MainColumTbl.Select("ColumnType='Grid' AND CntrlName='" & gridName.Replace("'", "''") & "' AND FormDesignType='GRID DETAIL DESIGN' " & "AND DataBaseTable IS NOT NULL AND DataBaseTable<>''", "OrderNo")
                If gridRows.Length = 0 Then Continue For
                Dim tableName As String = gridRows(0)("DataBaseTable").ToString().Trim()
                If tableName = "" Then Continue For
                _TableName = tableName
                Dim SaveGridDt As DataTable = gridDt.Copy()
                '========== SAME TABLE TEXTBOX VALUES MERGE ==========
                Dim headerRows() As DataRow = _MainColumTbl.Select("(ColumnType='TextBox' OR ColumnType='CheckBox') AND " & "DataBaseTable='" & tableName.Replace("'", "''") & "' AND " & "DataBaseColumn IS NOT NULL AND DataBaseColumn<>''", "OrderNo")
                For Each dr As DataRow In headerRows
                    Dim columnName As String = dr("DataBaseColumn").ToString().Trim()
                    Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                    'If columnName.StartsWith("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) Then
                    '    Continue For
                    'End If
                    Dim saveColumn As String = columnName
                    Dim saveValue As String = ""
                    If dr("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase) OrElse dr("SaveYN").ToString().Trim().Equals("N", StringComparison.OrdinalIgnoreCase) Then
                        Dim oppMasterCode As String = dr("OppMasterCode").ToString().Trim()
                        If String.IsNullOrWhiteSpace(oppMasterCode) Then Continue For
                        Dim existingItem = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrlName, StringComparison.OrdinalIgnoreCase))
                        If existingItem Is Nothing OrElse existingItem.Item3 Is Nothing Then Continue For
                        saveColumn = oppMasterCode
                        saveValue = existingItem.Item3.ToString().Trim()
                        _Bookcode = saveValue
                        If _Bookcode <> "" Then
                            sqL = "select * from mstbook where bookcode='" & _Bookcode & "'"
                            sql_connect_slect()
                            If DefaltSoftTable.Rows.Count > 0 Then
                                _Booktrtype = DefaltSoftTable.Rows(0).Item("booktrtype").ToString()
                            Else
                                MsgBox("Book Not Find Please Define Book", MsgBoxStyle.Critical)
                            End If
                        End If
                        _BookVNo = Generate_Book_Vno(Entytxt.Text, _Booktrtype)
                    Else
                        Dim ctrl As Control = Me.Controls.Find(ctrlName, True).FirstOrDefault()
                        If ctrl Is Nothing Then Continue For
                        saveValue = GetControlValue(ctrl, dr("INPUTTYPE").ToString().Trim())
                    End If
                    'Column pehle se hai to uski value update karein
                    If SaveGridDt.Columns.Contains(saveColumn) Then
                        For Each saveRow As DataRow In SaveGridDt.Rows
                            saveRow(saveColumn) = saveValue
                        Next
                    Else
                        'Column nahi hai to add karke sabhi rows mein value set karein
                        SaveGridDt.Columns.Add(saveColumn, GetType(String))
                        For Each saveRow As DataRow In SaveGridDt.Rows
                            saveRow(saveColumn) = saveValue
                        Next
                    End If
                Next
                For Each dr As DataRow In gridRows
                    Dim columnName As String = dr("DataBaseColumn").ToString().Trim()
                    If Not columnName.StartsWith("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) Then
                        If Not dr("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                            Continue For
                        End If
                    End If
                    Dim oppMasterCode As String = dr("OppMasterCode").ToString().Trim()
                    If String.IsNullOrWhiteSpace(oppMasterCode) Then Continue For
                    If SaveGridDt.Columns.Contains(oppMasterCode) Then
                        If SaveGridDt.Columns.Contains(columnName) Then
                            SaveGridDt.Columns.Remove(columnName)
                        End If
                    ElseIf SaveGridDt.Columns.Contains(columnName) Then
                        SaveGridDt.Columns(columnName).ColumnName = oppMasterCode
                    End If
                Next
                Dim usedGridRows() As DataRow = gridRows.Where(Function(r) r("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase)).ToArray()
                If usedGridRows.Length = 0 Then Continue For
                Dim Query_Auto_Grid(SaveGridDt.Rows.Count - 1, 4) As String
                For r As Integer = 0 To SaveGridDt.Rows.Count - 1
                    For c As Integer = 0 To 4
                        If c >= SaveGridDt.Columns.Count Then
                            Query_Auto_Grid(r, c) = ""
                        Else
                            Query_Auto_Grid(r, c) = SaveGridDt.Rows(r)(c).ToString()
                        End If
                    Next
                Next
                Dim fields As New StringBuilder()
                Dim values As New StringBuilder()
                Dim gridColumns As New HashSet(Of String)(gridRows.Select(Function(r) r("DataBaseColumn").ToString().Trim()), StringComparer.OrdinalIgnoreCase)
                If gridColumns.Contains("BOOKVNO") Then
                    fields.Append("BOOKVNO,")
                    values.Append(_BookVNo & ",")
                End If
                If gridColumns.Contains("BOOKCODE") Then
                    fields.Append("BOOKCODE,")
                    values.Append(_Bookcode & ",")
                End If
                If gridColumns.Contains("BOOKTRTYPE") Then
                    fields.Append("BOOKTRTYPE,")
                    values.Append(_Booktrtype & ",")
                End If
                RemoveLastComma(fields)
                RemoveLastComma(values)
                Dim QueryDetailTable As String = ObjCls_General.GetQueryArray(tableName, "FORCELY_ADDED", strFilterString, Query_Auto_Grid, SaveGridDt, _FieldNotRequiredForSave.ToString().ToUpper(), _RecordsKeyFieldName, "", "", "N", fields.ToString().ToUpper(), values.ToString(), _ExtraFieldOthers.ToString().ToUpper(), _ExtraField_Values_Others.ToString().ToUpper(), _FieldDefaultValues.ToString().ToUpper())
                If Not String.IsNullOrWhiteSpace(QueryDetailTable) Then
                    GridQueries.Add(QueryDetailTable.Trim())
                End If
                arr_object = Query_Auto_Grid
            Next
            For Each q As String In ControlQueries.Concat(GridQueries)
                If String.IsNullOrWhiteSpace(q) Then Continue For
                If FinalQuery.Length > 0 Then FinalQuery.AppendLine()
                FinalQuery.AppendLine(q.TrimEnd(";"c) & ";")
            Next
            Return FinalQuery.ToString()
        Catch ex As Exception
            MsgBox(ex.ToString())
            Return ""
        End Try
    End Function
    Private Function GetControlValue(ctrl As Control, inputType As String) As String
        Dim value As String = ""
        If TypeOf ctrl Is CheckBox Then
            value = If(DirectCast(ctrl, CheckBox).Checked, "1", "0")
        ElseIf TypeOf ctrl Is TextBox Then
            value = DirectCast(ctrl, TextBox).Text.Trim().Trim("'"c)
            If inputType.Equals("DateBox", StringComparison.OrdinalIgnoreCase) AndAlso value <> "" Then
                Dim dt As DateTime
                value = If(DateTime.TryParse(value, dt), dt.ToString("yyyy-MM-dd"), "")
            End If
        End If
        Return value
    End Function

    Private Function SqlValue(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then Return "NULL"
        If IsNumeric(value) Then Return value
        Return "'" & value.Replace("'", "''") & "'"
    End Function

    Private Sub AddSqlField(ByVal fields As StringBuilder, ByVal values As StringBuilder, ByVal fieldName As String, ByVal value As String)
        fields.Append(fieldName).Append(",")
        values.Append(SqlValue(value)).Append(",")
    End Sub

    Private Sub RemoveLastComma(ByVal sb As StringBuilder)
        If sb.Length > 0 Then sb.Length -= 1
    End Sub
    Public Sub LoadViewData(ByVal tmptbl As DataTable, ByVal _Bookcode As String)
        Try
            Generate_Date_For_DataBase(Txt_ViewFrom)
            Generate_Date_For_DataBase(Txt_ViewTO)
            Txt_ViewFrom.Visible = True
            Txt_ViewTO.Visible = True
            Dim ResultTable As New DataTable
            If tmptbl IsNot Nothing AndAlso tmptbl.Rows.Count > 0 AndAlso Not tmptbl.Columns.Contains("Mainid") Then
                ResultTable = tmptbl.Copy()
            Else
                Dim FilterBookcode As String = " '" & _Bookcode & "' "
                Dim FilterFrom As String = "'" & Txt_ViewFrom.Date_for_Database & "'"
                Dim FilterTO As String = " '" & Txt_ViewTO.Date_for_Database & "'"
                Dim ViewQuery As String = GetQuery(tmptbl, "VIEWQUERY", "VIEW")
                If ViewQuery = "" Then
                    If MainLoadFormName = "" Then
                        Exit Sub
                    Else
                        MsgBox("View Query Not Found")
                        Exit Sub
                    End If
                End If
                ViewQuery = ViewQuery.Replace("FilterBookcode", FilterBookcode)
                ViewQuery = ViewQuery.Replace("FilterFrom", FilterFrom)
                ViewQuery = ViewQuery.Replace("FilterTO", FilterTO)
                sqL = ViewQuery
                sql_connect_slect()
                If DefaltSoftTable IsNot Nothing Then
                    ResultTable = DefaltSoftTable.Copy()
                End If
                Dim UseChallanFilter1 As String = _Bookcode
                Dim UseChallanFilter2 As String = ""
                Dim UseChallanFilter3 As String = ""
                Dim UseChallanFilter4 As String = ""
                Dim UseChallanFilter5 As String = ""
                Dim UseChallanFilter6 As String = ""
                Dim UseChallanFilter7 As String = ""
                Dim UseChallanFilter8 As String = ""
                Dim UseChallanFilter9 As String = ""
                Dim UseChallanFilter10 As String = ""
            End If
            FirstStage.Columns.Clear()
            If ResultTable IsNot Nothing AndAlso ResultTable.Rows.Count > 0 Then
                GridControl1.DataSource = Nothing
                GridControl1.DataSource = ResultTable.Copy()
                DevGridFitColumn(GridControl1, FirstStage)
                FirstStage.OptionsView.ShowFooter = True
                Dim ViewQueryTotal As String = GetQuery(tmptbl, "ViewGridColumnTotal", "VIEW")
                If ViewQueryTotal <> "" Then
                    Dim ColumnList As String = ViewQueryTotal
                    Dim Columns() As String = ColumnList.Split(","c)
                    For Each col As String In Columns
                        col = col.Trim()
                        If col <> "" AndAlso FirstStage.Columns.ColumnByFieldName(col) IsNot Nothing Then
                            FirstStage.Columns(col).Summary.Clear()
                            FirstStage.Columns(col).Summary.Add(DevExpress.Data.SummaryItemType.Sum, col, "{0:n2}")
                        End If
                    Next
                End If
                Dim ViewQueryHide As String = GetQuery(tmptbl, "ViewGridColumnHide", "VIEW")
                If ViewQueryHide <> "" Then
                    Dim ColumnList As String = ViewQueryHide
                    Dim HideColumns() As String = ColumnList.Split(","c)
                    For Each col As String In HideColumns
                        col = col.Trim()
                        If col <> "" AndAlso FirstStage.Columns.ColumnByFieldName(col) IsNot Nothing Then
                            FirstStage.Columns(col).Visible = False
                        End If
                    Next
                End If
                Me.PnlGrdView.Visible = True
                Me.FirstStage.BestFitColumns()
                Me.FirstStage.Focus()
                Me.PnlGrdView.BringToFront()
                Me.GridControl1.BringToFront()
            Else
                MsgBox("Record Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                'Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
        End Try
    End Sub
#Region "DELETE CODE"
    Private Sub Delete_Row(ByVal GrdObj As FlexCell.Grid, ByVal DataTable_Name As DataTable)
        _FrmLoad = True
        If GrdObj.Cell(GrdObj.ActiveCell.Row, _DataTableGrid1.Columns.IndexOf("SRNO") + 1).ForeColor <> Color.Red Then
            GrdObj.Range(GrdObj.ActiveCell.Row, 0, GrdObj.ActiveCell.Row, GrdObj.Cols - 1).DeleteByRow()
            GrdObj.Cell(GrdObj.ActiveCell.Row, DataTable_Name.Columns.IndexOf("SRNO") + 1).Text = GrdObj.ActiveCell.Row
        End If
        _FrmLoad = False
    End Sub
    Private Sub Delete_Entry(ByVal _EntryNo As Integer)
        Try
            _FrmLoad = True
            Dim I As Integer = 0
            Dim _LastID As Integer = 0
            _strQuery = New StringBuilder
            Try
                strQuery = "DELETE FROM " & _TblName & " WHERE   BOOKCODE='" & _Bookcode & "'  AND EntryNo='" & _EntryNo & "' "
                sqL = strQuery.ToString
                sql_connect_slect()
                MsgBox("Entry Successfully Deleted")
            Catch ex As Exception
                MsgBox("Error While Delete Entry")
            Finally
                cmd = Nothing
            End Try
            _FrmLoad = False
        Catch ex As Exception
            MsgBox("Error While Delete Entry")
        End Try
    End Sub
#End Region

    Private Sub defineGridColName(ByVal columnTypeFilter As String, ByVal ctrlname As String)
        _Grid1ColNames = New StringBuilder()
        _Grid2ColNames = New StringBuilder()
        _Grid3ColNames = New StringBuilder()
        _Grid4ColNames = New StringBuilder()
        _Grid5ColNames = New StringBuilder()
        _FieldHeader = New StringBuilder()
        _FieldHeaderAlignment = New StringBuilder()
        _FieldAlignMent = New StringBuilder()
        _FieldWidthSet = New StringBuilder()
        _FieldNotVisibile = New StringBuilder()
        _FieldLocked = New StringBuilder()
        _Grid1ColType = New StringBuilder()
        _FieldMasking = New StringBuilder()
        _FieldUseHeaderColumn = New StringBuilder()
        Dim filter As String = "ColumnType='" & columnTypeFilter.Replace("'", "''") & "' AND CntrlName='" & ctrlname.Replace("'", "''") & "'"
        Dim gridColNames As StringBuilder = Nothing
        Select Case ctrlname.ToUpper()
            Case "GRID1" : gridColNames = _Grid1ColNames
            Case "GRID2" : gridColNames = _Grid2ColNames
            Case "GRID3" : gridColNames = _Grid3ColNames
            Case "GRID4" : gridColNames = _Grid4ColNames
            Case "GRID5" : gridColNames = _Grid5ColNames
            Case Else : Exit Sub
        End Select
        For Each dr As DataRow In _MainColumTbl.Select(filter, "OrderNo")
            _TblName = dr("DataBaseTable").ToString().Trim()
            Dim colName As String = dr("DataBaseColumn").ToString().Trim()
            Dim colType As String = dr("ColumnType").ToString().Trim()
            Dim header As String = dr("UserText").ToString().Trim()
            Dim alignVal As String = dr("TextAlign").ToString().Trim().ToUpper()
            If alignVal = "" Then alignVal = "L"
            If dr("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                colName = header.Trim()
                If String.IsNullOrWhiteSpace(colName) Then
                    colName = dr("UserText").ToString().Trim()
                End If
                dr("DataBaseColumn") = colName
            End If
            If String.IsNullOrWhiteSpace(header) OrElse String.IsNullOrWhiteSpace(colName) Then Continue For
            'Grid Column Names
            If gridColNames.Length > 0 Then gridColNames.Append(",")
            gridColNames.Append(colName)
            'Header
            If _FieldHeader.Length > 0 Then _FieldHeader.Append(",")
            _FieldHeader.Append(colName & ":" & header)
            'Alignment
            If _FieldHeaderAlignment.Length > 0 Then _FieldHeaderAlignment.Append(",")
            _FieldHeaderAlignment.Append(colName & ":" & alignVal)
            If _FieldAlignMent.Length > 0 Then _FieldAlignMent.Append(",")
            _FieldAlignMent.Append(colName & ":" & alignVal)
            'Use Header Column
            Dim useHeader As String = dr("UseHeaderColumn").ToString().Trim()
            If _FieldUseHeaderColumn.Length > 0 Then _FieldUseHeaderColumn.Append(",")
            _FieldUseHeaderColumn.Append(colName & ":" & useHeader)
            'Width
            Dim widthVal As Integer = Val(dr("SizeWidth").ToString())
            If _FieldWidthSet.Length > 0 Then _FieldWidthSet.Append(",")
            _FieldWidthSet.Append(colName & ":" & widthVal)
            'Visible
            Dim visibleVal As String = dr("Visible").ToString().Trim().ToUpper()
            If visibleVal = "" Then visibleVal = "N"
            If _FieldNotVisibile.Length > 0 Then _FieldNotVisibile.Append(",")
            _FieldNotVisibile.Append(colName & ":" & visibleVal)
            'ReadOnly
            Dim lockVal As String = dr("ReadOnly").ToString().Trim().ToUpper()
            If lockVal = "" Then lockVal = "N"
            If _FieldLocked.Length > 0 Then _FieldLocked.Append(",")
            _FieldLocked.Append(colName & ":" & lockVal)
            'Input Type
            Dim inputType As String = dr("InputType").ToString().Trim().ToUpper()
            If inputType = "NUMERIC" Then
                colType = "N"
                If _Grid1ColType.Length > 0 Then _Grid1ColType.Append(",")
                _Grid1ColType.Append(colName & ":" & colType)
                Dim prec As Integer = Val(dr("Masking").ToString())
                Dim maskVal As String = "NO-" & prec
                If _FieldMasking.Length > 0 Then _FieldMasking.Append(",")
                _FieldMasking.Append(colName & ":" & maskVal)
            End If
            'SaveYN
            Dim saveYN As String = dr("SaveYN").ToString().Trim().ToUpper()
            If saveYN = "N" Then
                If _FieldNotRequiredForSave.Length > 0 Then
                    _FieldNotRequiredForSave.Append(",")
                End If

                _FieldNotRequiredForSave.Append(colName & ":" & saveYN)
            End If
        Next
        If ctrlname = "Grid1" Then
            Grid1_Table_ColNames = _Grid1ColNames.ToString().ToUpper().Split(",")
        ElseIf ctrlname = "Grid2" Then
            Grid2_Table_ColNames = _Grid2ColNames.ToString().ToUpper().Split(",")
        ElseIf ctrlname = "Grid3" Then
            Grid3_Table_ColNames = _Grid3ColNames.ToString().ToUpper().Split(",")
        ElseIf ctrlname = "Grid4" Then
            Grid4_Table_ColNames = _Grid4ColNames.ToString().ToUpper().Split(",")
        ElseIf ctrlname = "Grid5" Then
            Grid5_Table_ColNames = _Grid5ColNames.ToString().ToUpper().Split(",")
        End If
    End Sub
    Private Sub RemoveControlIfExists(ctrlName As String)

        Dim oldCtrl As Control = Me.Controls.Cast(Of Control)().FirstOrDefault(Function(c) c.Name = ctrlName)
        If oldCtrl IsNot Nothing Then
            Me.Controls.Remove(oldCtrl)
            oldCtrl.Dispose()
        End If
    End Sub
#Region "New view Region"
    Private Sub View_Record()
        Try
            Dim EntryNo As Integer = 1
            Dim _Grid1ColNames As New StringBuilder()
            Dim _Grid1HeaderNames As New List(Of String)
            Dim View_Filter_Condition As String = " AND FormName='" & MainLoadFormName & "' "
            UseChallanview.MainLoadFormName1 = MainLoadFormName
            DynamicTabControl = Nothing
            CurrentTabPage = Nothing
            Dim CurrentDynamicTabControl As TabControl = Nothing
            Dim DynamicTabControls As New List(Of TabControl)
            If MainLoadFormName = "" Then
                BtnUpdatepos.Enabled = False
                btnmovecontrol.Enabled = False
                Exit Sub
            End If
            If _MainColumTbl IsNot Nothing AndAlso _MainColumTbl.Rows.Count > 0 Then
                For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
                    Dim oldName As String = dr("CntrlName").ToString().Trim()
                    RemoveControlIfExists(oldName)
                    RemoveControlIfExists("Lbl_" & oldName)
                Next
            End If
            _strQuery = New StringBuilder()
            With _strQuery
                .Append("Select * FROM " & _DatabaseTableName & " WHERE 1=1 ")
                .Append(View_Filter_Condition)
            End With
            RS = _strQuery.ToString
            MenuDesign_QueryLoad()
            _MainColumTbl = DefaltSoftTable.Copy
            Dim _UseMasterTabl As New DataTable
            _UseMasterTabl = _MainColumTbl.Clone()
            '_Bookcode = ""
            For Each dr As DataRow In _MainColumTbl.Select("USEMASTER='YES'")
                _UseMasterTabl.ImportRow(dr)
            Next
#Region "Dynamic Form Controls"
            Dim _CntlMasterTabl As New DataTable
            _CntlMasterTabl = _MainColumTbl.Clone()
            Dim topPos As Integer = 0
            Dim leftPos As Integer = 0
            Dim height As Integer = 25
            Dim width As Integer = 100
            For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
                Dim colType As String = dr("ColumnType").ToString().Trim()
                If Not colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
                Dim Name As String = dr("CntrlName").ToString().Trim()
                Dim Tag As String = dr("DataBaseColumn").ToString().Trim()
                leftPos = Val(dr("LocationX").ToString())
                topPos = Val(dr("LocationY").ToString())
                width = Val(dr("SizeWidth").ToString())
                height = Val(dr("SizeHeight").ToString())
                Dim tabControl As New TabControl()
                Dim tabControlName As String = Name
                If String.IsNullOrWhiteSpace(tabControlName) Then
                    tabControlName = "TabControl"
                End If
                Dim baseName As String = tabControlName
                Dim counter As Integer = 1
                While Me.Controls.ContainsKey(tabControlName)
                    tabControlName = baseName & "_" & counter.ToString()
                    counter += 1
                End While
                tabControl.Name = tabControlName
                tabControl.Left = leftPos + 130
                tabControl.Top = topPos
                tabControl.Width = width
                tabControl.Height = height
                tabControl.Tag = Tag
                tabControl.TabIndex = TabIndex
                Dim tabNames As New List(Of String)
                If _MainColumTbl.Columns.Contains("TabName") Then
                    Dim tabNameValue As String = dr("TabName").ToString().Trim()
                    If tabNameValue <> "" Then
                        tabNames = tabNameValue.Split(","c).Select(Function(x) x.Trim()).Where(Function(x) x <> "").ToList()
                    End If
                End If
                Dim tabElements As Integer = 0
                If _MainColumTbl.Columns.Contains("TabElements") Then
                    Integer.TryParse(dr("TabElements").ToString().Trim(), tabElements)
                End If
                If tabElements <= 0 Then
                    tabElements = tabNames.Count
                End If
                For tabNo As Integer = 1 To tabElements
                    If tabNo > tabNames.Count Then
                        Exit For
                    End If
                    Dim tabCaption As String = tabNames(tabNo - 1).Trim()
                    If String.IsNullOrWhiteSpace(tabCaption) Then
                        Continue For
                    End If
                    Dim tabPage As New TabPage()
                    tabPage.Name = tabControl.Name & "_Tab" & tabNo.ToString()
                    tabPage.Text = tabCaption
                    tabPage.Tag = tabNo
                    tabControl.TabPages.Add(tabPage)
                Next
                Me.Controls.Add(tabControl)
                DynamicTabControls.Add(tabControl)
                If CurrentDynamicTabControl Is Nothing Then
                    CurrentDynamicTabControl = tabControl
                    DynamicTabControl = tabControl
                    If tabControl.TabPages.Count > 0 Then
                        tabControl.SelectedIndex = 0
                        CurrentTabPage = tabControl.TabPages(0)
                    End If
                End If
                AddHandler tabControl.SelectedIndexChanged,
                        Sub(sender As Object, e As EventArgs)
                            Dim tc As TabControl = TryCast(sender, TabControl)
                            If tc Is Nothing Then Return
                            If tc.SelectedTab Is Nothing Then Return
                            CurrentDynamicTabControl = tc
                            DynamicTabControl = tc
                            CurrentTabPage = tc.SelectedTab
                        End Sub
                AddHandler tabControl.MouseDown, AddressOf Control_MouseDown
                AddHandler tabControl.MouseMove, AddressOf Control_MouseMove
                AddHandler tabControl.MouseUp, AddressOf Control_MouseUp
            Next
            If DynamicTabControls.Count > 0 Then
                CurrentDynamicTabControl = DynamicTabControls(0)
                DynamicTabControl = DynamicTabControls(0)
                If DynamicTabControls(0).TabPages.Count > 0 Then
                    DynamicTabControls(0).SelectedIndex = 0
                    CurrentTabPage = DynamicTabControls(0).TabPages(0)
                End If
            End If
            For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
                Dim _InputType As String = dr("INPUTTYPE").ToString().Trim()
                Dim usemasterkey As String = dr("USEMASTERKEY").ToString().Trim()
                Dim colType As String = dr("ColumnType").ToString().Trim()
                Dim HeaderName As String = dr("UserText").ToString().Trim()
                Dim Name As String = dr("CntrlName").ToString().Trim()
                Dim visible As String = dr("Visible").ToString().Trim()
                Dim controlTableRows() As DataRow = _MainColumTbl.Select("CntrlName='" & Name.Replace("'", "''") & "' AND " & "DataBaseTable IS NOT NULL AND " & "DataBaseTable<>''")
                If controlTableRows.Length > 0 Then
                    _TblName = controlTableRows(0)("DataBaseTable").ToString().Trim()
                Else
                    _TblName = ""
                End If
                Dim Tabindex As Integer = 0
                Integer.TryParse(dr("Tabindex").ToString(), Tabindex)
                Dim code As String = dr("Bookcode").ToString().Trim()
                If code <> "" AndAlso Not _BookBehaviour.Contains(code) Then
                    _BookBehaviour.Add(code)
                End If
                Dim categorycode As String = dr("BookName").ToString().Trim()
                If categorycode <> "" AndAlso Not _Bookcategory.Contains(categorycode) Then
                    _Bookcategory.Add(categorycode)
                End If
                Dim colName As String = dr("DataBaseColumn").ToString().Trim()
                Dim formtype As String = dr("FormType").ToString().Trim()
                If usemasterkey = "Y" Then
                    _KeyFieldName = colName
                End If
                Dim Tag As String = dr("DataBaseColumn").ToString()
                Dim oppMasterCode As String = dr("OppMasterCode").ToString()
                Dim _Readonly As String = dr("ReadOnly").ToString()
                FormId = dr("FormId").ToString()
                Id = dr("Id").ToString()
                If colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
                leftPos = Val(dr("LocationX").ToString())
                topPos = Val(dr("LocationY").ToString())
                width = Val(dr("SizeWidth").ToString())
                height = Val(dr("SizeHeight").ToString())
                Dim tabCountNo As Integer = 0
                If _MainColumTbl.Columns.Contains("TabCountNo") Then
                    If Not IsDBNull(dr("TabCountNo")) Then
                        Integer.TryParse(dr("TabCountNo").ToString().Trim(), tabCountNo)
                    End If
                End If
                Dim targetTabControlName As String = ""
                If _MainColumTbl.Columns.Contains("TabControlName") Then
                    If Not IsDBNull(dr("TabControlName")) Then
                        targetTabControlName = dr("TabControlName").ToString().Trim()
                    End If
                End If
                Dim targetTabControl As TabControl = Nothing
                Dim targetTabPage As TabPage = Nothing
                ' TabControl ko uske actual Name se find karein
                If targetTabControlName <> "" Then
                    targetTabControl = DynamicTabControls.FirstOrDefault(Function(tc) String.Equals(tc.Name, targetTabControlName, StringComparison.OrdinalIgnoreCase))
                End If
                ' Agar sirf ek TabControl hai to use default lein
                If targetTabControl Is Nothing AndAlso DynamicTabControls.Count = 1 Then
                    targetTabControl = DynamicTabControls(0)
                End If
                ' TabPage ko TabCountNo se find karein
                If targetTabControl IsNot Nothing AndAlso tabCountNo > 0 Then targetTabPage = targetTabControl.TabPages.Cast(Of TabPage)().FirstOrDefault(Function(tp) Val(Convert.ToString(tp.Tag)) = tabCountNo)
                If _InputType.Equals("SpacerType", StringComparison.OrdinalIgnoreCase) Then
                    Dim lblSpacer As New Label()
                    lblSpacer.Name = "Lbl_" & Name
                    lblSpacer.Text = HeaderName
                    lblSpacer.AutoSize = False
                    lblSpacer.Width = 120
                    lblSpacer.Height = height
                    lblSpacer.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
                    lblSpacer.TextAlign = ContentAlignment.MiddleLeft
                    If leftPos < 0 Then
                        lblSpacer.Left = leftPos + 10
                    Else
                        lblSpacer.Left = leftPos
                    End If
                    lblSpacer.Top = topPos
                    If targetTabPage IsNot Nothing Then
                        targetTabPage.Controls.Add(lblSpacer)
                    Else
                        If CurrentDynamicTabControl Is Nothing Then
                            Me.Controls.Add(lblSpacer)
                        Else
                            Continue For
                        End If
                    End If
                    Dim cmb As New System.Windows.Forms.ComboBox()
                    cmb.Name = Name.Trim()
                    cmb.Left = leftPos + 130
                    cmb.Top = topPos
                    cmb.Width = width
                    cmb.Height = height
                    cmb.DropDownStyle = ComboBoxStyle.DropDownList
                    cmb.TabIndex = Tabindex
                    cmb.Tag = colName
                    cmb.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
                    cmb.AccessibleName = colName
                    cmb.AccessibleDescription = colName
                    Dim spacerValue As String = ""
                    If _MainColumTbl.Columns.Contains("SpacerString") Then
                        If Not IsDBNull(dr("SpacerString")) Then
                            spacerValue = dr("SpacerString").ToString().Trim()
                        End If
                    End If
                    cmb.Items.Clear()
                    If spacerValue <> "" Then
                        For Each item As String In spacerValue.Split(","c)
                            Dim itemValue As String = item.Trim()
                            If itemValue <> "" Then
                                cmb.Items.Add(itemValue)
                            End If
                        Next
                    End If
                    If cmb.Items.Count > 0 Then
                        Dim gridColumnIndex As Integer = 0
                        If Not IsDBNull(dr("OrderNo")) Then
                            Integer.TryParse(dr("OrderNo").ToString(), gridColumnIndex)
                        End If
                        gridColumnIndex = gridColumnIndex Mod cmb.Items.Count
                        cmb.SelectedIndex = gridColumnIndex
                    Else
                        cmb.SelectedIndex = -1
                    End If
                    If targetTabPage IsNot Nothing Then
                        targetTabPage.Controls.Add(cmb)
                    Else
                        If CurrentDynamicTabControl Is Nothing Then
                            Me.Controls.Add(cmb)
                        Else
                            Continue For
                        End If
                    End If
                    Dim useChallan As String = ""
                    If _MainColumTbl.Columns.Contains("UseChallan") AndAlso Not IsDBNull(dr("UseChallan")) Then
                        useChallan = dr("UseChallan").ToString().Trim()
                    End If
                    AddControlMouseEvents(lblSpacer)
                    AddControlMouseEvents(cmb)
                    If useChallan.Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                        AddHandler cmb.KeyDown, AddressOf SpacerComboBox_KeyDown
                    Else
                        'AddHandler cmb.KeyDown, AddressOf SpacerComboBox_KeyDown
                    End If
                    Continue For
                End If
                Dim NeedLabel As Boolean = True
                If colType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("ImgAdd", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("ImgView", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("Grid", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
                    NeedLabel = False
                End If
                If Name.Equals("Grid1", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid2", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid3", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid4", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid5", StringComparison.OrdinalIgnoreCase) Then
                    NeedLabel = False
                End If
                If visible.Equals("N", StringComparison.OrdinalIgnoreCase) Then
                    NeedLabel = False
                End If
                If HeaderName <> "" AndAlso NeedLabel Then
                    Dim lbl As New Label()
                    lbl.Name = "Lbl_" & Name
                    lbl.Text = HeaderName
                    lbl.Left = Math.Max(5, leftPos)
                    lbl.Top = topPos
                    lbl.Width = 120
                    lbl.Height = Math.Max(20, height)
                    lbl.TextAlign = ContentAlignment.MiddleLeft
                    lbl.AutoSize = False
                    If tabCountNo > 0 Then
                        If targetTabPage IsNot Nothing Then
                            targetTabPage.Controls.Add(lbl)
                        End If
                    Else
                        Me.Controls.Add(lbl)
                    End If
                    AddControlMouseEvents(lbl)
                End If
                If colType.Equals("TextBox", StringComparison.OrdinalIgnoreCase) AndAlso visible.Equals("Y", StringComparison.OrdinalIgnoreCase) Then
                    Dim txt As New TextBox With {.Name = Name, .Left = leftPos + 130, .Top = topPos, .Width = width, .Height = height, .TabIndex = Tabindex}
                    Dim userTextValue As String = dr("UserText").ToString().Trim()
                    Dim databaseColumn As String = dr("DataBaseColumn").ToString().Trim()
                    txt.Text = dr("SaveDefaultvalue").ToString().Trim()
                    txt.AccessibleDescription = databaseColumn
                    If userTextValue.StartsWith("Attach Image", StringComparison.OrdinalIgnoreCase) Then
                        txt.Tag = userTextValue
                        txt.AccessibleName = databaseColumn
                        txt.AccessibleDescription = ""
                    Else
                        txt.Tag = databaseColumn
                        If dr("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                            Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                            Dim oppMasterCode1 As String = dr("OppMasterCode").ToString().Trim()
                            If Not String.IsNullOrWhiteSpace(oppMasterCode1) Then
                                Dim existingItem = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrlName, StringComparison.OrdinalIgnoreCase))
                                If existingItem IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(existingItem.Item3.ToString().Trim()) Then
                                    _Bookcode = existingItem.Item3.ToString().Trim()
                                End If
                                If _Bookcode <> "" Then
                                    sqL = "SELECT * FROM mstbook WHERE bookcode='" & _Bookcode & "'"
                                    sql_connect_slect()
                                    If DefaltSoftTable.Rows.Count > 0 Then
                                        _Booktrtype = DefaltSoftTable.Rows(0).Item("booktrtype").ToString()
                                    Else
                                        MsgBox("Book Not Find Please Define Book", MsgBoxStyle.Critical)
                                    End If
                                End If
                            End If
                        End If
                    End If
                    txt.ReadOnly = _Readonly.Equals("Y", StringComparison.OrdinalIgnoreCase)
                    AddDynamicControl(txt, targetTabPage, tabCountNo)
                    If formtype = "ENTRY FORM" Then
                        If Tag = "ENTRYNO" Then
                            txtEntryno = Name
                            If _FORMMODE = "EDIT" OrElse _FORMMODE = "DELETE" Then
                                AddHandler txt.KeyDown, AddressOf EntryNoControl_KeyDown
                            End If
                        End If
                        If _InputType.Equals("DateBox", StringComparison.OrdinalIgnoreCase) Then
                            txt.MaxLength = 10
                            txt.Text = Today.ToString("dd/MM/yyyy")
                            AddHandler txt.KeyPress, AddressOf DateBox_KeyPress
                            AddHandler txt.Leave, AddressOf DateBox_Validate
                        End If
                        If txt.TabIndex = 1 Then txt.Focus()
                    End If
                    AddControlMouseEvents(txt)
                    AddHandler txt.KeyDown, AddressOf Control_KeyDown
                End If
                'Imgadd and ImgView button
                If colType = "ImgAdd" OrElse colType = "ImgView" Then
                    Dim imageNo As String = Name.Replace(colType, "")
                    Dim btnTag As String = If(IsNumeric(imageNo), "Attach Image" & imageNo, Tag)
                    Dim img As Image = If(colType = "ImgAdd", SBimgadd.ImageOptions.Image, SBImgView.ImageOptions.Image)
                    CreateImageButton(Name, HeaderName, btnTag, leftPos, topPos, targetTabPage, img)
                    Continue For
                End If
                If colType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase) Then
                    Dim chk As New CheckBox()
                    chk.Name = Name.Trim()
                    chk.Text = HeaderName
                    chk.Left = leftPos + 130
                    chk.Top = topPos
                    chk.Width = width
                    chk.Height = height
                    chk.TabIndex = Tabindex
                    chk.Tag = colName
                    chk.AccessibleName = colName
                    chk.AccessibleDescription = colName
                    If tabCountNo > 0 Then
                        If targetTabPage IsNot Nothing Then
                            targetTabPage.Controls.Add(chk)
                        Else
                            Continue For
                        End If
                    Else
                        Me.Controls.Add(chk)
                    End If
                    AddControlMouseEvents(chk)
                End If
                If colType.Equals("Grid", StringComparison.OrdinalIgnoreCase) Then
                    Dim gridTables As New Dictionary(Of String, DataTable) From {{"Grid1", _DataTableGrid1}, {"Grid2", _DataTableGrid2}, {"Grid3", _DataTableGrid3}, {"Grid4", _DataTableGrid4}, {"Grid5", _DataTableGrid5}}
                    If gridTables.ContainsKey(Name) Then
                        Dim grd As FlexCell.Grid = SetupFlexGrid(Name, gridTables(Name), leftPos, topPos, width, height, oppMasterCode, Tabindex)
                        If grd IsNot Nothing Then
                            grd.Visible = True
                            grd.Enabled = True
                            Fill_Current_Row_Sr_No(gridTables(Name), grd)
                        End If
                    End If
                    Continue For
                End If
            Next
#End Region
            BtnUpdatepos.Enabled = True
            btnmovecontrol.Enabled = True
        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
        Finally
        End Try
    End Sub
    Private Sub CreateImageButton(name As String, caption As String, buttonTag As String, x As Integer, y As Integer, tabPage As TabPage, image As Image)
        Dim btn As New SimpleButton With {
        .Name = name,
        .Text = caption,
        .Left = x + 130,
        .Top = y,
        .Width = 65,
        .Height = 30,
        .Font = New Font("Verdana", 10, FontStyle.Bold),
        .Tag = buttonTag
    }
        If image IsNot Nothing Then
            btn.ImageOptions.Image = New Bitmap(image)
        End If
        btn.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        If tabPage IsNot Nothing Then
            tabPage.Controls.Add(btn)
        Else
            Me.Controls.Add(btn)
        End If
        AddControlMouseEvents(btn)
        AddHandler btn.Click, AddressOf ButtonImgAdd_Click
    End Sub
    Private Sub AddControlMouseEvents(ctrl As Control)
        AddHandler ctrl.MouseDown, AddressOf Control_MouseDown
        AddHandler ctrl.MouseMove, AddressOf Control_MouseMove
        AddHandler ctrl.MouseUp, AddressOf Control_MouseUp
    End Sub
    Private Sub AddDynamicControl(ctrl As Control, tabPage As TabPage, tabCountNo As Integer)
        If tabCountNo > 0 Then
            If tabPage Is Nothing Then Exit Sub
            tabPage.Controls.Add(ctrl)
        Else
            Me.Controls.Add(ctrl)
        End If
    End Sub
#End Region

#Region "Old view Region"
    '    Private Sub View_Record()
    '        Try
    '            Dim EntryNo As Integer = 1
    '            Dim _Grid1ColNames As New StringBuilder()
    '            Dim _Grid1HeaderNames As New List(Of String)
    '            Dim View_Filter_Condition As String = " AND FormName='" & MainLoadFormName & "' "
    '            UseChallanview.MainLoadFormName1 = MainLoadFormName
    '            DynamicTabControl = Nothing
    '            CurrentTabPage = Nothing
    '            Dim CurrentDynamicTabControl As TabControl = Nothing
    '            Dim DynamicTabControls As New List(Of TabControl)
    '            If MainLoadFormName = "" Then
    '                BtnUpdatepos.Enabled = False
    '                btnmovecontrol.Enabled = False
    '                Exit Sub
    '            End If
    '            If _MainColumTbl IsNot Nothing AndAlso _MainColumTbl.Rows.Count > 0 Then
    '                For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
    '                    Dim oldName As String = dr("CntrlName").ToString().Trim()
    '                    RemoveControlIfExists(oldName)
    '                    RemoveControlIfExists("Lbl_" & oldName)
    '                Next
    '            End If
    '            _strQuery = New StringBuilder()
    '            With _strQuery
    '                .Append("Select * FROM " & _DatabaseTableName & " WHERE 1=1 ")
    '                .Append(View_Filter_Condition)
    '            End With
    '            RS = _strQuery.ToString
    '            MenuDesign_QueryLoad()
    '            _MainColumTbl = DefaltSoftTable.Copy
    '            Dim _UseMasterTabl As New DataTable
    '            _UseMasterTabl = _MainColumTbl.Clone()
    '            '_Bookcode = ""
    '            For Each dr As DataRow In _MainColumTbl.Select("USEMASTER='YES'")
    '                _UseMasterTabl.ImportRow(dr)
    '            Next
    '#Region "Dynamic Form Controls"
    '            Dim _CntlMasterTabl As New DataTable
    '            _CntlMasterTabl = _MainColumTbl.Clone()
    '            Dim topPos As Integer = 0
    '            Dim leftPos As Integer = 0
    '            Dim height As Integer = 25
    '            Dim width As Integer = 100
    '            For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
    '                Dim colType As String = dr("ColumnType").ToString().Trim()
    '                If Not colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
    '                    Continue For
    '                End If
    '                Dim Name As String = dr("CntrlName").ToString().Trim()
    '                Dim Tag As String = dr("DataBaseColumn").ToString().Trim()
    '                leftPos = Val(dr("LocationX").ToString())
    '                topPos = Val(dr("LocationY").ToString())
    '                width = Val(dr("SizeWidth").ToString())
    '                height = Val(dr("SizeHeight").ToString())
    '                Dim tabControl As New TabControl()
    '                Dim tabControlName As String = Name
    '                If String.IsNullOrWhiteSpace(tabControlName) Then
    '                    tabControlName = "TabControl"
    '                End If
    '                Dim baseName As String = tabControlName
    '                Dim counter As Integer = 1
    '                While Me.Controls.ContainsKey(tabControlName)
    '                    tabControlName = baseName & "_" & counter.ToString()
    '                    counter += 1
    '                End While
    '                tabControl.Name = tabControlName
    '                tabControl.Left = leftPos + 130
    '                tabControl.Top = topPos
    '                tabControl.Width = width
    '                tabControl.Height = height
    '                tabControl.Tag = Tag
    '                tabControl.TabIndex = TabIndex
    '                Dim tabNames As New List(Of String)
    '                If _MainColumTbl.Columns.Contains("TabName") Then
    '                    Dim tabNameValue As String = dr("TabName").ToString().Trim()
    '                    If tabNameValue <> "" Then
    '                        tabNames = tabNameValue.Split(","c).Select(Function(x) x.Trim()).Where(Function(x) x <> "").ToList()
    '                    End If
    '                End If
    '                Dim tabElements As Integer = 0
    '                If _MainColumTbl.Columns.Contains("TabElements") Then
    '                    Integer.TryParse(dr("TabElements").ToString().Trim(), tabElements)
    '                End If
    '                If tabElements <= 0 Then
    '                    tabElements = tabNames.Count
    '                End If
    '                For tabNo As Integer = 1 To tabElements
    '                    If tabNo > tabNames.Count Then
    '                        Exit For
    '                    End If
    '                    Dim tabCaption As String = tabNames(tabNo - 1).Trim()
    '                    If String.IsNullOrWhiteSpace(tabCaption) Then
    '                        Continue For
    '                    End If
    '                    Dim tabPage As New TabPage()
    '                    tabPage.Name = tabControl.Name & "_Tab" & tabNo.ToString()
    '                    tabPage.Text = tabCaption
    '                    tabPage.Tag = tabNo
    '                    tabControl.TabPages.Add(tabPage)
    '                Next
    '                Me.Controls.Add(tabControl)
    '                DynamicTabControls.Add(tabControl)
    '                If CurrentDynamicTabControl Is Nothing Then
    '                    CurrentDynamicTabControl = tabControl
    '                    DynamicTabControl = tabControl
    '                    If tabControl.TabPages.Count > 0 Then
    '                        tabControl.SelectedIndex = 0
    '                        CurrentTabPage = tabControl.TabPages(0)
    '                    End If
    '                End If
    '                AddHandler tabControl.SelectedIndexChanged,
    '                        Sub(sender As Object, e As EventArgs)
    '                            Dim tc As TabControl = TryCast(sender, TabControl)
    '                            If tc Is Nothing Then Return
    '                            If tc.SelectedTab Is Nothing Then Return
    '                            CurrentDynamicTabControl = tc
    '                            DynamicTabControl = tc
    '                            CurrentTabPage = tc.SelectedTab
    '                        End Sub
    '                AddHandler tabControl.MouseDown, AddressOf Control_MouseDown
    '                AddHandler tabControl.MouseMove, AddressOf Control_MouseMove
    '                AddHandler tabControl.MouseUp, AddressOf Control_MouseUp
    '            Next
    '            If DynamicTabControls.Count > 0 Then
    '                CurrentDynamicTabControl = DynamicTabControls(0)
    '                DynamicTabControl = DynamicTabControls(0)
    '                If DynamicTabControls(0).TabPages.Count > 0 Then
    '                    DynamicTabControls(0).SelectedIndex = 0
    '                    CurrentTabPage = DynamicTabControls(0).TabPages(0)
    '                End If
    '            End If
    '            For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
    '                Dim _InputType As String = dr("INPUTTYPE").ToString().Trim()
    '                Dim usemasterkey As String = dr("USEMASTERKEY").ToString().Trim()
    '                Dim colType As String = dr("ColumnType").ToString().Trim()
    '                Dim HeaderName As String = dr("UserText").ToString().Trim()
    '                Dim Name As String = dr("CntrlName").ToString().Trim()
    '                Dim visible As String = dr("Visible").ToString().Trim()
    '                Dim controlTableRows() As DataRow = _MainColumTbl.Select("CntrlName='" & Name.Replace("'", "''") & "' AND " & "DataBaseTable IS NOT NULL AND " & "DataBaseTable<>''")
    '                If controlTableRows.Length > 0 Then
    '                    _TblName = controlTableRows(0)("DataBaseTable").ToString().Trim()
    '                Else
    '                    _TblName = ""
    '                End If
    '                Dim Tabindex As Integer = 0
    '                Integer.TryParse(dr("Tabindex").ToString(), Tabindex)
    '                Dim code As String = dr("Bookcode").ToString().Trim()
    '                If code <> "" AndAlso Not _BookBehaviour.Contains(code) Then
    '                    _BookBehaviour.Add(code)
    '                End If
    '                Dim categorycode As String = dr("BookName").ToString().Trim()
    '                If categorycode <> "" AndAlso Not _Bookcategory.Contains(categorycode) Then
    '                    _Bookcategory.Add(categorycode)
    '                End If
    '                Dim colName As String = dr("DataBaseColumn").ToString().Trim()
    '                Dim formtype As String = dr("FormType").ToString().Trim()
    '                If formtype = "ENTRY FORM" Then
    '                    If _FORMMODE = "EDIT" Or _FORMMODE = "DELETE" Then
    '                        'EntryNo = _GetMaxEntryNo(_Bookcode)
    '                    End If
    '                End If
    '                If usemasterkey = "Y" Then
    '                    _KeyFieldName = colName
    '                End If
    '                Dim Tag As String = dr("DataBaseColumn").ToString()
    '                Dim oppMasterCode As String = dr("OppMasterCode").ToString()
    '                Dim _Readonly As String = dr("ReadOnly").ToString()
    '                FormId = dr("FormId").ToString()
    '                Id = dr("Id").ToString()
    '                If colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
    '                    Continue For
    '                End If
    '                leftPos = Val(dr("LocationX").ToString())
    '                topPos = Val(dr("LocationY").ToString())
    '                width = Val(dr("SizeWidth").ToString())
    '                height = Val(dr("SizeHeight").ToString())
    '                Dim tabCountNo As Integer = 0
    '                If _MainColumTbl.Columns.Contains("TabCountNo") Then
    '                    If Not IsDBNull(dr("TabCountNo")) Then
    '                        Integer.TryParse(dr("TabCountNo").ToString().Trim(), tabCountNo)
    '                    End If
    '                End If
    '                Dim targetTabControlName As String = ""
    '                If _MainColumTbl.Columns.Contains("TabControlName") Then
    '                    If Not IsDBNull(dr("TabControlName")) Then
    '                        targetTabControlName = dr("TabControlName").ToString().Trim()
    '                    End If
    '                End If
    '                Dim targetTabControl As TabControl = Nothing
    '                Dim targetTabPage As TabPage = Nothing
    '                Dim tabNo As Integer = 0
    '                Integer.TryParse(dr("TabCountNo").ToString().Trim(), tabNo)
    '                If targetTabControlName <> "" Then
    '                    For Each tc As TabControl In DynamicTabControls
    '                        For Each tp As TabPage In tc.TabPages
    '                            Dim pageNo As Integer = 0
    '                            Integer.TryParse(tp.Tag?.ToString(), pageNo)
    '                            If pageNo = tabNo Then
    '                                targetTabPage = tp
    '                                Exit For
    '                            End If
    '                        Next
    '                        If targetTabPage IsNot Nothing Then Exit For
    '                    Next
    '                End If
    '                If targetTabControl Is Nothing AndAlso DynamicTabControls.Count = 1 Then
    '                    targetTabControl = DynamicTabControls(0)
    '                End If
    '                'Dim targetTabPage As TabPage = Nothing
    '                If tabCountNo >= 1 AndAlso targetTabControl IsNot Nothing Then
    '                    If tabCountNo <= targetTabControl.TabPages.Count Then
    '                        targetTabPage = targetTabControl.TabPages(tabCountNo - 1)
    '                    End If
    '                End If
    '                If _InputType.Equals("SpacerType", StringComparison.OrdinalIgnoreCase) Then
    '                    Dim lblSpacer As New Label()
    '                    lblSpacer.Name = "Lbl_" & Name
    '                    lblSpacer.Text = HeaderName
    '                    lblSpacer.AutoSize = False
    '                    lblSpacer.Width = 120
    '                    lblSpacer.Height = height
    '                    lblSpacer.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
    '                    lblSpacer.TextAlign = ContentAlignment.MiddleLeft
    '                    If leftPos < 0 Then
    '                        lblSpacer.Left = leftPos + 10
    '                    Else
    '                        lblSpacer.Left = leftPos
    '                    End If
    '                    lblSpacer.Top = topPos
    '                    If targetTabPage IsNot Nothing Then
    '                        targetTabPage.Controls.Add(lblSpacer)
    '                    Else
    '                        If CurrentDynamicTabControl Is Nothing Then
    '                            Me.Controls.Add(lblSpacer)
    '                        Else
    '                            Continue For
    '                        End If
    '                    End If
    '                    Dim cmb As New System.Windows.Forms.ComboBox()
    '                    cmb.Name = Name.Trim()
    '                    cmb.Left = leftPos + 130
    '                    cmb.Top = topPos
    '                    cmb.Width = width
    '                    cmb.Height = height
    '                    cmb.DropDownStyle = ComboBoxStyle.DropDownList
    '                    cmb.TabIndex = Tabindex
    '                    cmb.Tag = colName
    '                    cmb.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
    '                    cmb.AccessibleName = colName
    '                    cmb.AccessibleDescription = colName
    '                    Dim spacerValue As String = ""
    '                    If _MainColumTbl.Columns.Contains("SpacerString") Then
    '                        If Not IsDBNull(dr("SpacerString")) Then
    '                            spacerValue = dr("SpacerString").ToString().Trim()
    '                        End If
    '                    End If
    '                    cmb.Items.Clear()
    '                    If spacerValue <> "" Then
    '                        For Each item As String In spacerValue.Split(","c)
    '                            Dim itemValue As String = item.Trim()
    '                            If itemValue <> "" Then
    '                                cmb.Items.Add(itemValue)
    '                            End If
    '                        Next
    '                    End If
    '                    If cmb.Items.Count > 0 Then
    '                        Dim gridColumnIndex As Integer = 0
    '                        If Not IsDBNull(dr("OrderNo")) Then
    '                            Integer.TryParse(dr("OrderNo").ToString(), gridColumnIndex)
    '                        End If
    '                        gridColumnIndex = gridColumnIndex Mod cmb.Items.Count
    '                        cmb.SelectedIndex = gridColumnIndex
    '                    Else
    '                        cmb.SelectedIndex = -1
    '                    End If
    '                    If targetTabPage IsNot Nothing Then
    '                        targetTabPage.Controls.Add(cmb)
    '                    Else
    '                        If CurrentDynamicTabControl Is Nothing Then
    '                            Me.Controls.Add(cmb)
    '                        Else
    '                            Continue For
    '                        End If
    '                    End If
    '                    Dim useChallan As String = ""

    '                    If _MainColumTbl.Columns.Contains("UseChallan") AndAlso Not IsDBNull(dr("UseChallan")) Then
    '                        useChallan = dr("UseChallan").ToString().Trim()
    '                    End If
    '                    AddHandler lblSpacer.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler lblSpacer.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler lblSpacer.MouseUp, AddressOf Control_MouseUp
    '                    AddHandler cmb.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler cmb.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler cmb.MouseUp, AddressOf Control_MouseUp
    '                    If useChallan.Equals("YES", StringComparison.OrdinalIgnoreCase) Then
    '                        AddHandler cmb.KeyDown, AddressOf SpacerComboBox_KeyDown
    '                    Else
    '                        'AddHandler cmb.KeyDown, AddressOf SpacerComboBox_KeyDown
    '                    End If
    '                    Continue For
    '                End If
    '                Dim NeedLabel As Boolean = True
    '                If colType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("ImgAdd", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("ImgView", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("Grid", StringComparison.OrdinalIgnoreCase) OrElse colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
    '                    NeedLabel = False
    '                End If
    '                If Name.Equals("Grid1", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid2", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid3", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid4", StringComparison.OrdinalIgnoreCase) OrElse Name.Equals("Grid5", StringComparison.OrdinalIgnoreCase) Then
    '                    NeedLabel = False
    '                End If
    '                If visible.Equals("N", StringComparison.OrdinalIgnoreCase) Then
    '                    NeedLabel = False
    '                End If
    '                If HeaderName <> "" AndAlso NeedLabel Then
    '                    Dim lbl As New Label()
    '                    lbl.Name = "Lbl_" & Name
    '                    lbl.Text = HeaderName
    '                    lbl.Left = Math.Max(5, leftPos)
    '                    lbl.Top = topPos
    '                    lbl.Width = 120
    '                    lbl.Height = Math.Max(20, height)
    '                    lbl.TextAlign = ContentAlignment.MiddleLeft
    '                    lbl.AutoSize = False
    '                    If tabCountNo > 0 Then
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(lbl)
    '                        End If
    '                    Else
    '                        Me.Controls.Add(lbl)
    '                    End If
    '                    AddHandler lbl.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler lbl.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler lbl.MouseUp, AddressOf Control_MouseUp
    '                End If
    '                If colType.Equals("TextBox", StringComparison.OrdinalIgnoreCase) AndAlso visible.Equals("Y", StringComparison.OrdinalIgnoreCase) Then
    '                    Dim txt As New TextBox()
    '                    txt.Name = Name
    '                    txt.Left = leftPos + 130
    '                    txt.Top = topPos
    '                    txt.Width = width
    '                    txt.Height = height
    '                    txt.TabIndex = Tabindex
    '                    Dim userTextValue As String = dr("UserText").ToString().Trim()
    '                    Dim databaseColumn As String = dr("DataBaseColumn").ToString().Trim()
    '                    If userTextValue.StartsWith("Attach Image", StringComparison.OrdinalIgnoreCase) Then
    '                        txt.Tag = userTextValue
    '                        txt.AccessibleName = databaseColumn
    '                        txt.AccessibleDescription = ""
    '                    Else
    '                        txt.AccessibleDescription = databaseColumn
    '                        If dr("UseMaster").ToString().Trim().Equals("YES", StringComparison.OrdinalIgnoreCase) Then
    '                            'txt.Tag = userTextValue
    '                            txt.Tag = databaseColumn
    '                            Dim fields As New StringBuilder()
    '                            Dim values As New StringBuilder()
    '                            Dim columnName As String = dr("DataBaseColumn").ToString().Trim()
    '                            Dim ctrlName As String = dr("CntrlName").ToString().Trim()
    '                            Dim oppMasterCode1 As String = dr("OppMasterCode").ToString().Trim()
    '                            If Not String.IsNullOrWhiteSpace(oppMasterCode1) Then
    '                                Dim existingItem = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrlName, StringComparison.OrdinalIgnoreCase))
    '                                If existingItem IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(existingItem.Item3.ToString().Trim()) Then
    '                                    _Bookcode = existingItem.Item3.ToString().Trim()
    '                                End If
    '                                If _Bookcode <> "" Then
    '                                    sqL = "select * from mstbook where bookcode='" & _Bookcode & "'"
    '                                    sql_connect_slect()
    '                                    If DefaltSoftTable.Rows.Count > 0 Then
    '                                        _Booktrtype = DefaltSoftTable.Rows(0).Item("booktrtype").ToString()
    '                                    Else
    '                                        MsgBox("Book Not Find Please Define Book", MsgBoxStyle.Critical)
    '                                    End If
    '                                End If
    '                            End If
    '                        Else
    '                            txt.Tag = databaseColumn
    '                            txt.AccessibleDescription = databaseColumn
    '                        End If
    '                    End If

    '                    If _Readonly.Equals("Y", StringComparison.OrdinalIgnoreCase) Then
    '                        txt.ReadOnly = True
    '                    Else
    '                        txt.ReadOnly = False
    '                    End If
    '                    If tabCountNo > 0 Then
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(txt)
    '                        Else
    '                            Continue For
    '                        End If
    '                    Else
    '                        Me.Controls.Add(txt)
    '                    End If
    '                    If formtype = "ENTRY FORM" Then
    '                        If Tag = "ENTRYNO" Then
    '                            txtEntryno = Name
    '                            'If _FORMMODE = "EDIT" Or _FORMMODE = "DELETE" Or _FORMMODE = "VIEW" Then
    '                            If _FORMMODE = "EDIT" Or _FORMMODE = "DELETE" Then
    '                                AddHandler txt.KeyDown, AddressOf EntryNoControl_KeyDown
    '                            End If
    '                        End If
    '                        If _InputType.Equals("DateBox", StringComparison.OrdinalIgnoreCase) Then
    '                            txt.MaxLength = 10
    '                            txt.Text = Today.ToString("dd/MM/yyyy")
    '                            AddHandler txt.KeyPress, AddressOf DateBox_KeyPress
    '                            AddHandler txt.Leave, AddressOf DateBox_Validate
    '                        End If
    '                        If txt.TabIndex = 1 Then
    '                            txt.Focus()
    '                        End If
    '                    End If
    '                    AddHandler txt.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler txt.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler txt.MouseUp, AddressOf Control_MouseUp
    '                    AddHandler txt.KeyDown, AddressOf Control_KeyDown

    '                End If
    '                If colType.Equals("ImgAdd", StringComparison.OrdinalIgnoreCase) Then
    '                    Dim btn As New SimpleButton()
    '                    btn.Name = Name
    '                    btn.Left = leftPos + 130
    '                    btn.Top = topPos
    '                    btn.Width = 65
    '                    btn.Height = 30
    '                    btn.Text = HeaderName
    '                    btn.Font = New Font("Verdana", 10, FontStyle.Bold)
    '                    If Me.SBimgadd.ImageOptions.Image IsNot Nothing Then
    '                        btn.ImageOptions.Image = New Bitmap(Me.SBimgadd.ImageOptions.Image)
    '                    End If
    '                    btn.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
    '                    Dim buttonNo As Integer = 0
    '                    If Name.StartsWith("ImgAdd", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim numberPart As String = Name.Substring("ImgAdd".Length)
    '                        If Integer.TryParse(numberPart, buttonNo) Then
    '                            btn.Tag = "Attach Image" & buttonNo.ToString()
    '                        Else
    '                            btn.Tag = Tag
    '                        End If
    '                    Else
    '                        btn.Tag = Tag
    '                    End If
    '                    If tabCountNo > 0 Then
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(btn)
    '                        Else
    '                            Continue For
    '                        End If
    '                    Else
    '                        Me.Controls.Add(btn)
    '                    End If
    '                    AddHandler btn.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler btn.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler btn.MouseUp, AddressOf Control_MouseUp
    '                    AddHandler btn.Click, AddressOf ButtonImgAdd_Click
    '                End If
    '                If colType.Equals("ImgView", StringComparison.OrdinalIgnoreCase) Then
    '                    Dim btn As New SimpleButton()
    '                    btn.Name = Name
    '                    btn.Left = leftPos + 130
    '                    btn.Top = topPos
    '                    btn.Width = 65
    '                    btn.Height = 30
    '                    btn.Text = HeaderName
    '                    btn.Font = New Font("Verdana", 10, FontStyle.Bold)
    '                    If Me.SBImgView.ImageOptions.Image IsNot Nothing Then
    '                        btn.ImageOptions.Image = New Bitmap(Me.SBImgView.ImageOptions.Image)
    '                    End If
    '                    btn.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
    '                    Dim buttonNo As Integer = 0
    '                    If Name.StartsWith("ImgView", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim numberPart As String = Name.Substring("ImgView".Length)
    '                        If Integer.TryParse(numberPart, buttonNo) Then
    '                            btn.Tag = "Attach Image" & buttonNo.ToString()
    '                        Else
    '                            btn.Tag = Tag
    '                        End If
    '                    Else
    '                        btn.Tag = Tag
    '                    End If
    '                    If tabCountNo > 0 Then
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(btn)
    '                        Else
    '                            Continue For
    '                        End If
    '                    Else
    '                        Me.Controls.Add(btn)
    '                    End If
    '                    AddHandler btn.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler btn.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler btn.MouseUp, AddressOf Control_MouseUp
    '                    AddHandler btn.Click, AddressOf ButtonImgAdd_Click
    '                End If
    '                If colType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase) Then
    '                    Dim chk As New CheckBox()
    '                    chk.Name = Name.Trim()
    '                    chk.Text = HeaderName
    '                    chk.Left = leftPos + 130
    '                    chk.Top = topPos
    '                    chk.Width = width
    '                    chk.Height = height
    '                    chk.TabIndex = Tabindex
    '                    chk.Tag = colName
    '                    chk.AccessibleName = colName
    '                    chk.AccessibleDescription = colName
    '                    If tabCountNo > 0 Then
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(chk)
    '                        Else
    '                            Continue For
    '                        End If
    '                    Else
    '                        Me.Controls.Add(chk)
    '                    End If
    '                    AddHandler chk.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler chk.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler chk.MouseUp, AddressOf Control_MouseUp
    '                End If
    '                If colType = "Grid" Then
    '                    Dim gridname As String = dr("CntrlName").ToString().Trim()
    '                    If gridname = "Grid1" Then
    '                        Dim grid1 As FlexCell.Grid = SetupFlexGrid(gridname, _DataTableGrid1, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                        'Fill_Current_Row_Sr_No(_DataTableGrid1, grid1)
    '                        If grid1 IsNot Nothing Then
    '                            grid1.Visible = True
    '                            grid1.Enabled = True
    '                            Fill_Current_Row_Sr_No(_DataTableGrid1, grid1)
    '                        End If
    '                    ElseIf gridname = "Grid2" Then
    '                        Dim grid2 As FlexCell.Grid = SetupFlexGrid(gridname, _DataTableGrid2, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                        If grid2 IsNot Nothing Then
    '                            grid2.Visible = True
    '                            grid2.Enabled = True
    '                            Fill_Current_Row_Sr_No(_DataTableGrid2, grid2)
    '                        End If
    '                    ElseIf gridname = "Grid3" Then
    '                        Dim grid3 As FlexCell.Grid = SetupFlexGrid(gridname, _DataTableGrid3, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                        If grid3 IsNot Nothing Then
    '                            grid3.Visible = True
    '                            grid3.Enabled = True
    '                            Fill_Current_Row_Sr_No(_DataTableGrid3, grid3)
    '                        End If
    '                    ElseIf gridname = "Grid4" Then
    '                        Dim grid4 As FlexCell.Grid = SetupFlexGrid(gridname, _DataTableGrid4, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                        If grid4 IsNot Nothing Then
    '                            grid4.Visible = True
    '                            grid4.Enabled = True
    '                            Fill_Current_Row_Sr_No(_DataTableGrid4, grid4)
    '                        End If
    '                    ElseIf gridname = "Grid5" Then
    '                        Dim grid5 As FlexCell.Grid = SetupFlexGrid(gridname, _DataTableGrid5, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                        If grid5 IsNot Nothing Then
    '                            grid5.Visible = True
    '                            grid5.Enabled = True
    '                            Fill_Current_Row_Sr_No(_DataTableGrid5, grid5)
    '                        End If
    '                    End If
    '                End If
    '            Next
    '#End Region
    '            BtnUpdatepos.Enabled = True
    '            btnmovecontrol.Enabled = True
    '        Catch ex As Exception
    '            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
    '        Finally
    '        End Try
    '    End Sub
#End Region
#Region "Use Challan"
    Private Sub SpacerComboBox_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Space Then
            Dim cmb As System.Windows.Forms.ComboBox = DirectCast(sender, System.Windows.Forms.ComboBox)
            Dim spacerValue As String = cmb.Text.Trim()
            If spacerValue.Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                e.Handled = True
                e.SuppressKeyPress = True
                If _UseChallanForm Is Nothing OrElse _UseChallanForm.IsDisposed Then
                    _UseChallanForm = New UseChallanview()
                End If
                UseChallanview.ParentForm = Me
                If Not _UseChallanForm.Visible Then
                    UseChallanview.Show()
                Else
                    _UseChallanForm.Activate()
                End If
            End If
        End If
        If e.KeyCode = Keys.Enter Then
            Dim cmb As System.Windows.Forms.ComboBox = DirectCast(sender, System.Windows.Forms.ComboBox)
            Dim spacerValue As String = cmb.Text.Trim()
            If spacerValue.Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                e.Handled = True
                e.SuppressKeyPress = True
                If _UseChallanForm Is Nothing OrElse _UseChallanForm.IsDisposed Then
                    _UseChallanForm = New UseChallanview()
                End If
                UseChallanview.ParentForm = Me
                If Not _UseChallanForm.Visible Then
                    UseChallanview.Show()
                Else
                    _UseChallanForm.Activate()
                End If
            End If
        End If
    End Sub

#End Region
#Region "control view"
    Private Sub ButtonImgAdd_Click(sender As Object, e As EventArgs)
        If isMoveMode Then Exit Sub
        Dim btn As SimpleButton = TryCast(sender, SimpleButton)
        If btn Is Nothing Then Exit Sub
        Dim buttonText As String = btn.Text.Trim().ToUpper()
        If buttonText = "ADD" Then
            ImgAddImage(btn)
        ElseIf buttonText = "VIEW" Then
            ImgViewImage(btn)
        End If
    End Sub
    Private Sub ImgAddImage(btn As SimpleButton)
        Try
            If isMoveMode Then Exit Sub
            Dim flagstring As String = ""
            If _FORMMODE = "ADD" Then
                flagstring = "save"
            ElseIf _FORMMODE = "EDIT" Then
                flagstring = "update"
            End If
            If btn Is Nothing OrElse btn.Tag Is Nothing Then
                MessageBox.Show("Image TextBox reference not found.")
                Exit Sub
            End If
            Dim txt As TextBox = FindTextBoxByTag(Me, btn.Tag.ToString())
            If txt Is Nothing Then
                MessageBox.Show("Image TextBox not found." & vbCrLf & "Tag : " & btn.Tag.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Using ofd As New OpenFileDialog()
                ofd.Title = "Select Image"
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*"
                If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub
                Dim imagePath As String = ofd.FileName.Trim()
                If String.IsNullOrWhiteSpace(imagePath) Then Exit Sub
                txt.AccessibleDescription = imagePath
                txt.Text = IO.Path.GetFileName(imagePath)
                If My.Computer.Network.IsAvailable Then
                    txt.Text = ""
                    Dim resultPath As String = UploadImageInServer(imagePath)
                    If Not String.IsNullOrWhiteSpace(resultPath) Then
                        resultPath = resultPath.Trim()
                        txt.AccessibleDescription = resultPath
                        txt.Text = resultPath
                    Else
                        txt.AccessibleDescription = imagePath
                        txt.Text = IO.Path.GetFileName(imagePath)
                    End If
                Else
                    txt.AccessibleDescription = imagePath
                    txt.Text = IO.Path.GetFileName(imagePath)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub ImgViewImage(btn As SimpleButton)
        Try
            If isMoveMode Then Exit Sub
            If btn.Tag Is Nothing Then
                MessageBox.Show("Image TextBox reference not found.")
                Exit Sub
            End If
            Dim txt As TextBox =
            FindTextBoxByTag(Me, btn.Tag.ToString())
            If txt Is Nothing Then
                MessageBox.Show("Image TextBox not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Dim imagePath As String = ""
            If txt.AccessibleDescription IsNot Nothing Then
                imagePath = txt.AccessibleDescription.ToString().Trim()
            End If
            If String.IsNullOrWhiteSpace(imagePath) Then
                MessageBox.Show("Please select an image first.", "Image", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            If imagePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse imagePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                ShowImagePopupFromUrl(imagePath)
            Else
                If Not IO.File.Exists(imagePath) Then
                    MessageBox.Show("Image file not found." & vbCrLf & imagePath, "Image", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                ShowImagePopup(imagePath)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function FindTextBoxByTag(parent As Control, searchTag As String) As TextBox
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                If ctrl.Tag IsNot Nothing AndAlso
               String.Equals(ctrl.Tag.ToString().Trim(), searchTag.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return DirectCast(ctrl, TextBox)
                End If
            End If
            If ctrl.HasChildren Then
                Dim foundTextBox As TextBox = FindTextBoxByTag(ctrl, searchTag)
                If foundTextBox IsNot Nothing Then
                    Return foundTextBox
                End If
            End If
        Next
        Return Nothing
    End Function
    Private Sub ShowImagePopupFromUrl(imageUrl As String)
        Try
            Dim frm As New Form()
            frm.Text = "Image Preview"
            frm.StartPosition = FormStartPosition.CenterParent
            frm.Width = 800
            frm.Height = 600
            Dim pic As New PictureBox()
            pic.Dock = DockStyle.Fill
            pic.SizeMode = PictureBoxSizeMode.Zoom
            Dim request As System.Net.WebRequest = System.Net.WebRequest.Create(imageUrl)
            Using response As System.Net.WebResponse = request.GetResponse()
                Using stream As IO.Stream = response.GetResponseStream()
                    Using tempImage As System.Drawing.Image =
                    System.Drawing.Image.FromStream(stream)
                        pic.Image = New System.Drawing.Bitmap(tempImage)
                    End Using
                End Using
            End Using
            frm.Controls.Add(pic)
            frm.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Unable to load image." & vbCrLf & ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub ShowImagePopup(imagePath As String)
        Dim frm As New Form()
        frm.Text = "Image Preview"
        frm.StartPosition = FormStartPosition.CenterParent
        frm.Width = 800
        frm.Height = 600
        Dim pic As New PictureBox()
        pic.Dock = DockStyle.Fill
        pic.SizeMode = PictureBoxSizeMode.Zoom
        Using fs As New System.IO.FileStream(imagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
            Using tempImage As System.Drawing.Image = System.Drawing.Image.FromStream(fs)
                pic.Image = New System.Drawing.Bitmap(tempImage)
            End Using
        End Using
        frm.Controls.Add(pic)
        frm.ShowDialog()
    End Sub
#End Region
    Private Sub DateBox_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        If e.KeyChar = ChrW(Keys.Back) Then Exit Sub
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
            Exit Sub
        End If
        Dim pos As Integer = txt.SelectionStart
        If pos = 2 OrElse pos = 5 Then pos += 1
        If pos >= 10 Then
            e.Handled = True
            Exit Sub
        End If
        Dim value As String = txt.Text.PadRight(10, " "c)
        value = value.Remove(2, 1).Insert(2, "/")
        value = value.Remove(5, 1).Insert(5, "/")
        value = value.Remove(pos, 1).Insert(pos, e.KeyChar)
        txt.Text = value
        txt.SelectionStart = Math.Min(pos + 1, 10)
        e.Handled = True
    End Sub
    Private Sub DateBox_Validate(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim dt As DateTime
        If String.IsNullOrWhiteSpace(txt.Text) Then
            txt.Text = DateTime.Now.ToString("dd/MM/yyyy")
            Exit Sub
        End If
        If DateTime.TryParse(txt.Text, dt) Then
            txt.Text = dt.ToString("dd/MM/yyyy")
        Else
            MessageBox.Show("Invalid Date. Enter valid date in DD/MM/YYYY format.")
            txt.Focus()
        End If
    End Sub
    Public Function _GetMaxEntryNo(ByRef _Bookcode As String, ByVal TmTable As DataTable, ByVal _GetFormMode As String, ByRef _MaxEntrytxt As TextBox, ByVal FormNameCurrent As Form) As Int64
        Try
            Dim ENTRYNO As Int64 = 0
            Dim Tbltmp As DataTable
            Dim ControlName As String = ""

            Dim controlTableRows() As DataRow = TmTable.Select("DataBaseColumn = 'ENTRYNO' AND DataBaseTable IS NOT NULL AND DataBaseTable <> ''")
            If controlTableRows.Length > 0 Then
                ControlName = controlTableRows(0)("CntrlName").ToString().Trim()
            End If
            If ControlName <> "" Then
                controlTableRows = TmTable.Select("CntrlName='" & ControlName.Replace("'", "''") & "' AND DataBaseTable IS NOT NULL AND DataBaseTable<>''")
                If controlTableRows.Length > 0 Then
                    _TblName = controlTableRows(0)("DataBaseTable").ToString().Trim()
                End If
            End If
            If String.IsNullOrWhiteSpace(_TblName) OrElse String.IsNullOrWhiteSpace(_Bookcode) Then Return 0
            sqL = "SELECT TOP 1 ENTRYNO FROM " & _TblName & " WHERE BOOKCODE='" & _Bookcode.Replace("'", "''") & "' ORDER BY ENTRYNO DESC"
            sql_connect_slect()
            Tbltmp = DefaltSoftTable.Copy
            If Tbltmp.Rows.Count > 0 AndAlso Not IsDBNull(Tbltmp.Rows(0)(0)) Then
                ENTRYNO = Val(Tbltmp.Rows(0)(0))
            End If
            Dim ctrlList As New List(Of Control)
            GetAllDynamicControls(FormNameCurrent, ctrlList)
            Dim txt As TextBox = ctrlList.OfType(Of TextBox)().FirstOrDefault(Function(x) x.Name = ControlName)
            If _GetFormMode = "ADD" Then
                txt.Text = ENTRYNO + 1
            ElseIf _GetFormMode = "EDIT" Or _GetFormMode = "DELETE" Then
                Dim frm = TryCast(FormNameCurrent, MainFormRead)
                If frm IsNot Nothing Then
                    frm._CurrentBookCode = _Bookcode.Trim()
                End If
                txt.Text = ENTRYNO
            ElseIf _GetFormMode = "VIEW" Then
                Dim frm = TryCast(FormNameCurrent, MainFormRead)
                If frm IsNot Nothing Then
                    frm._CurrentBookCode = _Bookcode.Trim()
                    _Bookcode = _Bookcode.Trim()
                    If TmTable IsNot Nothing Then
                        _MainColumTbl = TmTable.Copy()
                    End If
                    LoadViewRecord(_Bookcode)
                    'frm.PnlGrdView.Show()
                End If
            End If
            Return ENTRYNO
        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
            Return 0
        End Try
    End Function

    Dim ctrlList As New List(Of Control)

    Private Sub GetAllDynamicControls(parent As Control, ctrlList As List(Of Control))
        For Each ctrl As Control In parent.Controls
            ctrlList.Add(ctrl)

            If ctrl.HasChildren Then
                GetAllDynamicControls(ctrl, ctrlList)
            End If
        Next
    End Sub


#Region "GRID GENERAL FUNCTION"
    Private Sub Fill_Current_Row_Sr_No(ByRef Data_Table_Obj As DataTable, ByRef grdObj As FlexCell.Grid)
        If grdObj.Cell(grdObj.ActiveCell.Row, Data_Table_Obj.Columns.IndexOf("SRNO") + 1).Text = "" Then
            grdObj.Cell(grdObj.ActiveCell.Row, Data_Table_Obj.Columns.IndexOf("SRNO") + 1).Text = grdObj.ActiveCell.Row
        End If
    End Sub
#End Region
    Public Function SetupFlexGrid(ByVal gridName As String, ByVal gridTable As DataTable, ByVal leftPos As Integer, ByVal topPos As Integer, ByVal width As Integer, ByVal height As Integer, ByVal tagValue As Object, ByVal TabIndex As Integer) As FlexCell.Grid
        If String.IsNullOrWhiteSpace(gridName) Then Return Nothing
        Dim grd As FlexCell.Grid = TryCast(Me.Controls(gridName), FlexCell.Grid)
        If grd Is Nothing Then
            grd = New FlexCell.Grid()
            grd.Name = gridName
            Me.Controls.Add(grd)
        End If
        ' Basic properties
        grd.Visible = True
        grd.Left = leftPos + 130
        grd.Top = topPos
        grd.Width = width
        grd.Height = height
        grd.Tag = tagValue
        grd.TabIndex = TabIndex
        grd.Enabled = False
        grd.SelectionBorderColor = Color.Red

        defineGridColName("Grid", gridName)
        If gridName = "Grid1" Then
            If _Grid1ColNames Is Nothing OrElse _Grid1ColNames.Length = 0 Then
                MsgBox("Column design is not available for '" & gridName & "'. Please configure the grid columns and try again.", "Grid Design Required", MessageBoxButtons.OK)
            End If
            GenerateTable(_DataTableGrid1, grd, _Grid1ColNames)
            GridFormatting(_DataTableGrid1, grd)
            SetGridSpacerTypeColumns(grd, gridName)
        ElseIf gridName = "Grid2" Then
            If _Grid2ColNames Is Nothing OrElse _Grid2ColNames.Length = 0 Then
                MsgBox("Column design is not available for '" & gridName & "'. Please configure the grid columns and try again.", "Grid Design Required", MessageBoxButtons.OK)
            End If
            GenerateTable(_DataTableGrid2, grd, _Grid2ColNames)
            GridFormatting(_DataTableGrid2, grd)
            SetGridSpacerTypeColumns(grd, gridName)
        ElseIf gridName = "Grid3" Then
            If _Grid3ColNames Is Nothing OrElse _Grid3ColNames.Length = 0 Then
                MsgBox("Column design is not available for '" & gridName & "'. Please configure the grid columns and try again.", "Grid Design Required", MessageBoxButtons.OK)
            End If
            GenerateTable(_DataTableGrid3, grd, _Grid3ColNames)
            GridFormatting(_DataTableGrid3, grd)
            SetGridSpacerTypeColumns(grd, gridName)
        ElseIf gridName = "Grid4" Then
            If _Grid4ColNames Is Nothing OrElse _Grid4ColNames.Length = 0 Then
                MsgBox("Column design is not available for '" & gridName & "'. Please configure the grid columns and try again.", "Grid Design Required", MessageBoxButtons.OK)
            End If
            GenerateTable(_DataTableGrid4, grd, _Grid4ColNames)
            GridFormatting(_DataTableGrid4, grd)
            SetGridSpacerTypeColumns(grd, gridName)
        ElseIf gridName = "Grid5" Then
            If _Grid5ColNames Is Nothing OrElse _Grid5ColNames.Length = 0 Then
                MsgBox("Column design is not available for '" & gridName & "'. Please configure the grid columns and try again.", "Grid Design Required", MessageBoxButtons.OK)
            End If
            GenerateTable(_DataTableGrid5, grd, _Grid5ColNames)
            GridFormatting(_DataTableGrid5, grd)
            SetGridSpacerTypeColumns(grd, gridName)
        End If
        ApplyGridFormula(grd, gridTable)
        CalculateDynamicColumnTotal(grd, gridTable, tmptbl)
        RemoveHandler grd.MouseDown, AddressOf Control_MouseDown
        RemoveHandler grd.MouseMove, AddressOf Control_MouseMove
        RemoveHandler grd.MouseUp, AddressOf Control_MouseUp
        AddHandler grd.MouseDown, AddressOf Control_MouseDown
        AddHandler grd.MouseMove, AddressOf Control_MouseMove
        AddHandler grd.MouseUp, AddressOf Control_MouseUp
        AddHandler grd.KeyDown, AddressOf Control_KeyDown
        AddHandler grd.RowColChange, AddressOf Grid_RowColChange
        grd.Cell(1, gridTable.Columns.IndexOf("SRNO") + 1).SetFocus()
        FocusSetToGridDefaultColumn(grd, _DefaultColOfGrid)
        Return grd
    End Function
    Private _PrevRow As Integer = -1
    Private _PrevCol As Integer = -1
    Private Sub Grid_RowColChange(sender As Object, ByVal e As FlexCell.Grid.RowColChangeEventArgs)
        _ActivatedColName = Trim(UCase(sender.Cell(0, sender.ActiveCell.Col).TAG))
    End Sub

    Private Sub EntryNoControl_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            If _FORMMODE = "EDIT" Or _FORMMODE = "DELETE" Then
                Dim ctrl As Control() = Me.Controls.Find(txtEntryno, True)
                If ctrl.Length > 0 Then
                    Dim ControlName As String = ""
                    Dim controlTableRows() As DataRow = _MainColumTbl.Select("DataBaseColumn = 'ENTRYNO' AND DataBaseTable IS NOT NULL AND DataBaseTable <> ''")
                    ControlName = controlTableRows(0)("CntrlName").ToString().Trim()
                    Dim ctrlList As New List(Of Control)
                    GetAllDynamicControls(Me, ctrlList)
                    Dim txt As TextBox = ctrlList.OfType(Of TextBox)().FirstOrDefault(Function(x) x.Name = ControlName)
                    _Bookcode = Me._CurrentBookCode.Trim()
                    If String.IsNullOrWhiteSpace(_Bookcode) Then
                        MsgBox("BookCode Not Found")
                        Exit Sub
                    End If
                    If _FORMMODE = "EDIT" Then
                        _GetAlterData(txt.Text, _MainColumTbl, _Bookcode)
                    End If
                    If _FORMMODE = "DELETE" Then
                        If MsgBox("Do You Want To Delete (Y/N)", MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton2, "Delete ?") = MsgBoxResult.Yes Then
                            Call Delete_Entry(txt.Text)
                            ObjCls_General.Blank_Object(Me)
                            Ctrl_Visible_Falseform(Me.Controls)
                            UC_Buttons1._ButtonEnableDisable("LOAD")
                            UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub LoadViewRecord(ByRef _Bookcode As String)
        Try
            If String.IsNullOrWhiteSpace(_Bookcode) Then
                MsgBox("BookCode Not Found")
                Exit Sub
            End If
            Dim formType As String = ""
            Dim UseChallan As String = ""
            If _MainColumTbl.Rows.Count > 0 Then
                formType = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
                FormNameValue = _MainColumTbl.Rows(0)("FormName").ToString().Trim()
            End If
            FormNameValue = _getformName()
            Dim tblTmp1 As New DataTable
            tmptbl = _GetFormQuery(FormNameValue, "VIEW")
            If tmptbl.Rows.Count > 0 Then
                LoadViewData(tmptbl, _Bookcode)
            Else
                Dim TableNames As New List(Of Tuple(Of String, String, String))
                For Each dr As DataRow In _MainColumTbl.Select("DataBaseTable IS NOT NULL AND DataBaseTable<>''", "Id ASC")
                    Dim TableName As String = dr("DataBaseTable").ToString().Trim()
                    Dim ColumnType As String = dr("ColumnType").ToString().Trim()
                    Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                    If TableName <> "" Then
                        Dim Exists As Boolean = TableNames.Any(Function(x) _
                        x.Item1.Equals(TableName, StringComparison.OrdinalIgnoreCase) AndAlso
                        x.Item2.Equals(ColumnType, StringComparison.OrdinalIgnoreCase) AndAlso
                        x.Item3.Equals(ctrlName, StringComparison.OrdinalIgnoreCase))
                        If Not Exists Then
                            TableNames.Add(Tuple.Create(TableName, ColumnType, ctrlName))
                        End If

                    End If
                Next
                For Each item In TableNames
                    tblTmp1 = Alter_EntryFormHeader("", item.Item1, _MainColumTbl, _Bookcode)
                Next
                LoadViewData(tblTmp1, _Bookcode)
            End If
        Catch ex As Exception
            MsgBox(ex.ToString())
        End Try
    End Sub

    Private Sub _GetAlterData(ByVal _EntryNo As String, ByVal Tmptbl As DataTable, ByVal _bookcode1 As String)
        Try
            Dim TableNames As New List(Of Tuple(Of String, String, String))
            'For Each dr As DataRow In Tmptbl.Select("DataBaseTable IS NOT NULL AND DataBaseTable<>''")
            For Each dr As DataRow In Tmptbl.Select("DataBaseTable IS NOT NULL AND DataBaseTable<>''", "Id ASC")
                Dim TableName As String = dr("DataBaseTable").ToString().Trim()
                Dim ColumnType As String = dr("ColumnType").ToString().Trim()
                Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                If TableName <> "" Then
                    Dim Exists As Boolean = TableNames.Any(Function(x) _
                        x.Item1.Equals(TableName, StringComparison.OrdinalIgnoreCase) AndAlso
                        x.Item2.Equals(ColumnType, StringComparison.OrdinalIgnoreCase) AndAlso
                        x.Item3.Equals(ctrlName, StringComparison.OrdinalIgnoreCase))
                    If Not Exists Then
                        TableNames.Add(Tuple.Create(TableName, ColumnType, ctrlName))
                    End If
                End If
            Next
            Dim tblTmp As DataTable
            For Each item In TableNames
                Dim TableName As String = item.Item1
                Dim FiltColumnType As String = item.Item2
                Dim ctrlName As String = item.Item3
                If FiltColumnType = "TextBox" Then
                    Alter_EntryFormHeader(_EntryNo, TableName, Tmptbl, _bookcode1)
                ElseIf FiltColumnType = "Grid" Then
                    sqL = getAlter_Form_EntryQuery(_EntryNo, TableName, FiltColumnType, Tmptbl, _bookcode1)
                    sql_connect_slect()
                    tblTmp = DefaltSoftTable.Copy
                    Dim currentCtrl As Control = Nothing
                    Dim grd As FlexCell.Grid
                    Dim gridname As String = ctrlName
                    Dim ImagePaths As New Dictionary(Of Integer, String)
                    If Me.Controls.ContainsKey(gridname) Then
                        grd = Me.Controls(gridname)
                    End If
                    Dim _GridColmName As String()
                    If ctrlName = "Grid1" Then
                        _GridColmName = Grid1_Table_ColNames
                    ElseIf ctrlName = "Grid2" Then
                        _GridColmName = Grid2_Table_ColNames
                    ElseIf ctrlName = "Grid3" Then
                        _GridColmName = Grid3_Table_ColNames
                    ElseIf ctrlName = "Grid4" Then
                        _GridColmName = Grid4_Table_ColNames
                    ElseIf ctrlName = "Grid5" Then
                        _GridColmName = Grid5_Table_ColNames
                    End If
                    If gridname.StartsWith(ctrlName) Then
                        If tblTmp.Rows.Count > 0 Then
                            If grd IsNot Nothing Then
                                grd.Range(0, 0, grd.Rows - 1, grd.Cols - 1).DeleteByRow()
                                Fill_Records(tblTmp, _GridColmName, grd, 0, True, "", False)
                                grd.Rows = grd.Rows + 1
                                Call Fill_Sr_No_Item(grd, _DataTableGrid1)
                                Call Fill_Sr_No_Item(grd, _DataTableGrid2)
                                Call Fill_Sr_No_Item(grd, _DataTableGrid3)
                                Call Fill_Sr_No_Item(grd, _DataTableGrid4)
                                Call Fill_Sr_No_Item(grd, _DataTableGrid5)
                            End If
                        End If
                    End If
                    If tblTmp.Rows.Count > 0 Then
                        If _DataTableGrid1 IsNot Nothing AndAlso _DataTableGrid1.Columns.Count > 0 Then
                            CalculateDynamicColumnTotal(grd, _DataTableGrid1, tblTmp)
                            ApplyGridFormula(grd, _DataTableGrid1)
                            _GridColmTotal(grd, _DataTableGrid1)
                        End If
                        If _DataTableGrid2 IsNot Nothing AndAlso _DataTableGrid2.Rows.Count > 0 Then
                            CalculateDynamicColumnTotal(grd, _DataTableGrid2, tblTmp)
                            ApplyGridFormula(grd, _DataTableGrid2)
                            _GridColmTotal(grd, _DataTableGrid2)
                        End If
                        If _DataTableGrid3 IsNot Nothing AndAlso _DataTableGrid3.Rows.Count > 0 Then
                            CalculateDynamicColumnTotal(grd, _DataTableGrid3, tblTmp)
                            ApplyGridFormula(grd, _DataTableGrid3)
                            _GridColmTotal(grd, _DataTableGrid3)
                        End If
                        If _DataTableGrid4 IsNot Nothing AndAlso _DataTableGrid4.Rows.Count > 0 Then
                            CalculateDynamicColumnTotal(grd, _DataTableGrid4, tblTmp)
                            ApplyGridFormula(grd, _DataTableGrid4)
                            _GridColmTotal(grd, _DataTableGrid4)
                        End If
                        If _DataTableGrid5 IsNot Nothing AndAlso _DataTableGrid5.Rows.Count > 0 Then
                            CalculateDynamicColumnTotal(grd, _DataTableGrid5, tblTmp)
                            ApplyGridFormula(grd, _DataTableGrid5)
                            _GridColmTotal(grd, _DataTableGrid5)
                        End If

                    Else
                        MsgBox("Record Not Found")
                        ObjCls_General.Blank_Object(Me)
                        Clear_Grid(grd, 2)
                        'grd.Visible = False
                    End If
                End If
            Next
        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
        End Try
    End Sub
    Private Function GetAllControlsIncludingTabs(ByVal parent As Control) As List(Of Control)
        Dim result As New List(Of Control)
        For Each ctrl As Control In parent.Controls
            result.Add(ctrl)
            If TypeOf ctrl Is System.Windows.Forms.TabControl Then
                Dim tc As System.Windows.Forms.TabControl = DirectCast(ctrl, System.Windows.Forms.TabControl)
                For Each tp As System.Windows.Forms.TabPage In tc.TabPages
                    result.Add(tp)
                    If tp.HasChildren Then
                        result.AddRange(GetAllControlsIncludingTabs(tp))
                    End If
                Next
            ElseIf ctrl.HasChildren Then
                result.AddRange(GetAllControlsIncludingTabs(ctrl))
            End If
        Next
        Return result
    End Function
    Private Sub Control_KeyDown(sender As Object, e As KeyEventArgs)
        Dim ctrl As Control = TryCast(sender, Control)
        If ctrl Is Nothing Then Exit Sub
        If TypeOf ctrl Is FlexCell.Grid Then
            Dim grd As FlexCell.Grid = DirectCast(ctrl, FlexCell.Grid)
            ' SPACE KEY - SpacerType YES / NO
            If e.KeyCode = Keys.Space Then
                Dim rowIndex As Integer = grd.ActiveCell.Row
                Dim colIndex As Integer = grd.ActiveCell.Col
                If rowIndex <= 0 OrElse colIndex <= 0 Then Exit Sub
                Dim columnName As String = grd.Cell(0, colIndex).Tag.ToString().Trim()
                Dim spacerRow() As DataRow = _MainColumTbl.Select("InputType='SpacerType' AND DataBaseColumn='" & columnName.Replace("'", "''") & "'")
                If spacerRow.Length > 0 Then
                    e.Handled = True
                    e.SuppressKeyPress = True
                    Dim currentValue As String = grd.Cell(rowIndex, colIndex).Text.Trim()
                    If currentValue.Equals("YES", StringComparison.OrdinalIgnoreCase) Then
                        grd.Cell(rowIndex, colIndex).Text = "NO"
                    Else
                        grd.Cell(rowIndex, colIndex).Text = "YES"
                    End If
                    Exit Sub
                End If
            End If
        End If
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If TypeOf ctrl Is FlexCell.Grid Then
                Dim grd As FlexCell.Grid = DirectCast(ctrl, FlexCell.Grid)
                Dim gridDt As DataTable = Nothing
                If grd.Name = "Grid1" Then
                    gridDt = _DataTableGrid1
                ElseIf grd.Name = "Grid2" Then
                    gridDt = _DataTableGrid2
                ElseIf grd.Name = "Grid3" Then
                    gridDt = _DataTableGrid3
                ElseIf grd.Name = "Grid4" Then
                    gridDt = _DataTableGrid4
                ElseIf grd.Name = "Grid5" Then
                    gridDt = _DataTableGrid5
                End If
                If gridDt Is Nothing Then Exit Sub
                _ActivatedColName = Trim(UCase(grd.Cell(0, grd.ActiveCell.Col).Tag))
                Dim ActivetextName As String = grd.Cell(grd.ActiveCell.Row, gridDt.Columns.IndexOf(_ActivatedColName) + 1).Text
                Dim gridRows() As DataRow = _MainColumTbl.Select("ColumnType='Grid' AND CntrlName='" & grd.Name & "' AND FormDesignType='GRID DETAIL DESIGN' " & "AND DataBaseTable IS NOT NULL AND DataBaseTable<>''", "OrderNo")
                Dim activeColIndex As Integer = gridDt.Columns.IndexOf(_ActivatedColName)
                If activeColIndex >= 0 AndAlso grd.Rows - 1 = grd.ActiveCell.Row Then
                    ' Active column metadata find karein
                    Dim activeRow As DataRow = gridRows.FirstOrDefault(Function(x) x("DataBaseColumn").ToString().Trim() = _ActivatedColName)
                    If activeRow IsNot Nothing AndAlso activeRow("InsertAfternewColumn").ToString().Trim().ToUpper() = "Y" Then
                        Dim oldRowNo As Integer = grd.ActiveCell.Row
                        Dim newRowNo As Integer = grd.Rows
                        grd.Rows += 1
                        ' RepeatColumnextRow = Y wale columns ka data copy karein
                        For Each dr As DataRow In gridRows
                            If dr("RepeatColumnextRow").ToString().Trim().ToUpper() = "Y" Then
                                Dim colName As String = dr("DataBaseColumn").ToString().Trim()
                                Dim colIndex As Integer = gridDt.Columns.IndexOf(colName)
                                For colIndex = 0 To gridDt.Columns.Count - 1
                                    grd.Cell(newRowNo, colIndex + 1).Text = grd.Cell(oldRowNo, colIndex + 1).Text
                                Next
                            End If
                        Next
                        Call Fill_Sr_No_Item(grd, gridDt)
                    End If
                End If
                _savedefaultrowBlank(grd, gridDt)
                ApplyGridFormula(grd, gridDt)
                _GridColmTotal(grd, gridDt)
                RunActivatedColumnMasterSelection(_ActivatedColName, ActivetextName, ctrl)
                SendKeys.Send("{TAB}")
            Else
                Dim ActivetextName As String = ctrl.Text
                RunActivatedColumnMasterSelection(ctrl.Tag, ActivetextName, ctrl)
                Me.SelectNextControl(ctrl, True, True, True, True)
            End If
        ElseIf e.KeyCode = Keys.Up Then
            If Not TypeOf ctrl Is FlexCell.Grid Then
                Dim ActivetextName As String = ctrl.Text
                Me.SelectNextControl(DirectCast(sender, Control), False, True, True, True)
            End If
        ElseIf e.KeyCode = Keys.Down Then
            If Not TypeOf ctrl Is FlexCell.Grid Then
                Dim ActivetextName As String = ctrl.Text
                Me.SelectNextControl(ctrl, True, True, True, True)
            End If
        End If
    End Sub
    Private Function IsNumericColumn(colName As String) As Boolean
        Return _Grid1ColType.ToString().Contains(colName & ":N")
    End Function

    Public Sub CalculateDynamicColumnTotal(grd As FlexCell.Grid, dt As DataTable, tmptbl As DataTable)
        Dim ViewQueryTotal As String = GetQuery(tmptbl, "GRIDCOLUMSUM", "TOTAL COLUMN")
        If String.IsNullOrWhiteSpace(ViewQueryTotal) Then Exit Sub
        Dim Columns() As String = ViewQueryTotal.Split(","c)
        allowedTotalCols_Grid_1.Clear()
        For Each col As String In Columns
            Dim cleanCol As String = col.Trim()
            Dim matchedCol As DataColumn = Nothing
            If dt IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cleanCol) Then
                matchedCol = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.Equals(cleanCol.Trim(), StringComparison.OrdinalIgnoreCase))
            End If
            If matchedCol IsNot Nothing Then
                allowedTotalCols_Grid_1.Add(matchedCol.ColumnName)
            End If
        Next
        _GridColmTotal(grd, dt)
    End Sub

    Private Sub _GridColmTotal(grd As FlexCell.Grid, dt As DataTable)
        If grd Is Nothing OrElse grd.IsDisposed Then Exit Sub
        Dim footerTop As Integer = grd.Top + grd.Height + 5
        For i As Integer = Me.Controls.Count - 1 To 0 Step -1
            If TypeOf Me.Controls(i) Is Label AndAlso Me.Controls(i).Name.StartsWith("lblTotal_") Then
                Me.Controls.RemoveAt(i)
            End If
        Next
        lblTotalText.Name = "lblTotal_Text"
        lblTotalText.Text = "Total"
        lblTotalText.Top = footerTop
        lblTotalText.Left = grd.Left
        lblTotalText.Width = 80
        lblTotalText.Font = New Font("Tahoma", 9, FontStyle.Bold)
        Me.Controls.Add(lblTotalText)
        Dim total As Double = 0
        Dim startLeft As Integer = grd.Left + 500
        Dim gap As Integer = 120
        Dim iCol As Integer = 0
        Dim isAnyTotalAvailable As Boolean = False
        If allowedTotalCols_Grid_1 IsNot Nothing AndAlso allowedTotalCols_Grid_1.Count > 0 Then
            For Each col As String In allowedTotalCols_Grid_1
                total = 0
                Dim colIndex As Integer = dt.Columns.IndexOf(col)
                If colIndex < 0 Then Continue For
                Dim gridColIndex As Integer = colIndex + 1
                For i As Integer = 1 To grd.Rows - 1
                    Dim GetValuegval = Val(grd.Cell(i, gridColIndex).Text)
                    total += GetValuegval
                Next
                Dim lbl As New Label()
                SetTotalObjectPosition(col, _DataTableGrid1, grd, lbl, lblTotalText)
                lbl.Name = "lblTotal_" & col
                lbl.Text = total.ToString("0.00")
                lbl.Top = footerTop
                lbl.Width = 80
                lbl.TextAlign = ContentAlignment.MiddleRight
                lbl.Font = New Font("Verdana", 9, FontStyle.Bold)
                Me.Controls.Add(lbl)
                If lbl.Text = 0 Then
                    lbl.Visible = False
                Else
                    lbl.Visible = True
                    isAnyTotalAvailable = True
                End If
                iCol += 1
            Next
            If isAnyTotalAvailable Then
                lblTotalText.Visible = True
                lblTotalText.Text = "Total"
            Else
                lblTotalText.Visible = False
            End If
        Else
            lblTotalText.Text = ""
            lblTotalText.Visible = False
        End If
    End Sub
    Private Sub _savedefaultrowBlank(grd As FlexCell.Grid, dt As DataTable)
        'Dim formulaStr As String = GetQuery(tmptbl, "SAVEMEDETORYCOLUMNNAME", "TOTAL COLUMN")
        'If String.IsNullOrWhiteSpace(formulaStr) Then Exit Sub
        'madatoryCol = formulaStr.Trim().ToUpper()
        'If String.IsNullOrWhiteSpace(madatoryCol) Then Exit Sub
        'For r As Integer = 1 To grd.Rows - 1
        '    Dim isRowBlank As Boolean = True
        '    For c As Integer = 1 To grd.Cols - 1
        '        Dim val As String = grd.Cell(r, c).Text.Trim()
        '        If val <> "" AndAlso val <> "0" AndAlso val <> "0.00" Then
        '            isRowBlank = False
        '            Exit For
        '        End If
        '    Next
        '    If isRowBlank Then Continue For
        '    For c As Integer = 1 To grd.Cols - 1
        '        If grd.Cell(0, c).Text.ToUpper() = madatoryCol Then
        '            Dim val As String = grd.Cell(r, c).Text.Trim()
        '            If val = "" Then
        '                grd.Cell(r, c).Text = "0"
        '            End If
        '        End If
        '    Next
        'Next
        Dim formulaStr As String = GetQuery(tmptbl, "SAVEMEDETORYCOLUMNNAME", "TOTAL COLUMN")
        If String.IsNullOrWhiteSpace(formulaStr) Then Exit Sub
        madatoryCol = formulaStr.Trim().ToUpper().Split(","c).Select(Function(x) x.Trim()).Where(Function(x) x <> "").ToList()
        If madatoryCol.Count = 0 Then Exit Sub
        For r As Integer = 1 To grd.Rows - 1
            Dim isRowBlank As Boolean = True
            For c As Integer = 1 To grd.Cols - 1
                Dim cellValue As String = grd.Cell(r, c).Text.Trim()
                If cellValue <> "" AndAlso cellValue <> "0" AndAlso cellValue <> "0.00" Then
                    isRowBlank = False
                    Exit For
                End If
            Next
            If isRowBlank Then Continue For
            For c As Integer = 1 To grd.Cols - 1
                Dim colName As String = grd.Cell(0, c).Text.Trim().ToUpper()
                If madatoryCol.Contains(colName) Then
                    Dim cellValue As String = grd.Cell(r, c).Text.Trim()
                    If cellValue = "" Then
                        grd.Cell(r, c).Text = "0"
                    End If
                End If
            Next
        Next
    End Sub
    Private Sub ApplyGridFormula(grd As FlexCell.Grid, dt As DataTable)
        Dim formulaStr As String = GetQuery(tmptbl, "GRIDCOLUMMULTIPLY", "TOTAL COLUMN")
        If String.IsNullOrWhiteSpace(formulaStr) Then Exit Sub
        Dim formulas() As String = formulaStr.Split(","c)
        For Each formula As String In formulas
            formula = formula.Trim()
            If formula = "" Then Continue For
            Dim parts() As String = formula.Split("="c)
            If parts.Length <> 2 Then Continue For
            Dim leftPart As String = parts(0).Trim()
            Dim resultColName As String = parts(1).Trim()
            Dim operands() As String = leftPart.Split("*"c)
            If operands.Length <> 2 Then Continue For
            Dim col1Name As String = operands(0).Trim()
            Dim col2Name As String = operands(1).Trim()
            Dim col1 As DataColumn = Nothing
            If dt IsNot Nothing AndAlso dt.Columns IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(col1Name) Then
                col1 = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.Equals(col1Name.Trim(), StringComparison.OrdinalIgnoreCase))
            End If
            Dim col2 As DataColumn = Nothing
            If dt IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(col2Name) Then
                col2 = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.Equals(col2Name.Trim(), StringComparison.OrdinalIgnoreCase))
            End If
            Dim colResult As DataColumn = Nothing
            If dt IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(resultColName) Then
                colResult = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.Equals(resultColName.Trim(), StringComparison.OrdinalIgnoreCase))
            End If
            If col1 Is Nothing Or col2 Is Nothing Or colResult Is Nothing Then Continue For
            Dim colIndex1 As Integer = dt.Columns.IndexOf(col1.ColumnName) + 1
            Dim colIndex2 As Integer = dt.Columns.IndexOf(col2.ColumnName) + 1
            Dim colResultIndex As Integer = dt.Columns.IndexOf(colResult.ColumnName) + 1
            Dim total As Double = 0
            For i As Integer = 1 To grd.Rows - 1
                Dim val1 As Double = 0
                Dim val2 As Double = 0
                Double.TryParse(grd.Cell(i, colIndex1).Text, val1)
                Double.TryParse(grd.Cell(i, colIndex2).Text, val2)
                Dim result As Double = val1 * val2
                total = result
                grd.Cell(i, colResultIndex).Text = result.ToString("")
                grd.Cell(i, colResultIndex).Locked = True
            Next
            If total = 0 Then
                grd.Cell(grd.Rows - 1, colResultIndex).Text = ""
                grd.Cell(grd.Rows - 1, colResultIndex).Locked = True
            Else
                grd.Cell(grd.Rows - 1, colResultIndex).Text = total.ToString("0.00")
                grd.Cell(grd.Rows - 1, colResultIndex).Locked = True
                End If
            grd.Cell(grd.Rows - 1, colResultIndex).Locked = True
        Next
    End Sub
    Private Sub RunActivatedColumnMasterSelection(ByVal ctrlmasterName As String, ByVal ActivetextName As String, ByRef _MaxEntrytxt As Control)
        For Each dr As DataRow In _MainColumTbl.Select("DataBaseColumn='" & ctrlmasterName & "'")
            Dim offmastercode As String = dr("OPPMASTERCODE").ToString()
            Dim masterName As String = dr("MASTERLIST").ToString()
            Dim ctrlNameStr As String = dr("CntrlName").ToString().Trim()
            Dim ctrl As Control = Me.Controls.Find(ctrlNameStr, True).FirstOrDefault()
            Dim BOOKBEHAVIOUR As String = If(_BookBehaviour Is Nothing OrElse _BookBehaviour.Count = 0 OrElse _BookBehaviour.All(Function(x) String.IsNullOrWhiteSpace(x)), "''", String.Join(",", _BookBehaviour.SelectMany(Function(x) x.Split(","c)).Select(Function(x) "'" & x.Trim().Replace("'", "''") & "'")))
            Dim bookCategory As String = If(_Bookcategory Is Nothing OrElse _Bookcategory.Count = 0 OrElse _Bookcategory.All(Function(x) String.IsNullOrWhiteSpace(x)), "''", String.Join(",", _Bookcategory.SelectMany(Function(x) x.Split(","c)).Select(Function(x) "'" & x.Trim().Replace("'", "''") & "'")))
            Dim _BookMasterFilter As String = " and A.BOOKCATEGORY IN (" & bookCategory & ")  AND BEHAVIOUR IN(" & BOOKBEHAVIOUR & ") "
            If offmastercode <> "" Then
                HandleMasterSelection(masterName, ctrlmasterName, offmastercode, ctrl, ActivetextName, "SINGLE", _BookMasterFilter, _MainColumTbl, _FORMMODE, _MaxEntrytxt, Me)
            End If
        Next
    End Sub
    Private Sub HandleControlAction(ByVal sender As Object)
        If isDragging Then
            HandleControlAction(sender)
        End If
    End Sub
    Private Sub Control_MouseDown(sender As Object, e As MouseEventArgs)
        If Not isMoveMode Then Exit Sub   ' ❌ move disabled
        isDragging = True
        selectedCtrl = DirectCast(sender, Control)
        dragOffset = e.Location
        If e.Button = MouseButtons.Left Then
            selectedCtrl = DirectCast(sender, Control)
            PropertyGrid1.SelectedObject = selectedCtrl
        End If
    End Sub

    Private Sub Control_MouseMove(sender As Object, e As MouseEventArgs)
        If Not isMoveMode OrElse Not isDragging Then Exit Sub

        Dim ctrl As Control = DirectCast(sender, Control)
        ctrl.Left += e.X - dragOffset.X
        ctrl.Top += e.Y - dragOffset.Y
    End Sub

    Private Sub Control_MouseUp(sender As Object, e As MouseEventArgs)
        If Not isMoveMode Then Exit Sub
        isDragging = False
        SaveControlPosition(DirectCast(sender, Control))
    End Sub
    Private Sub SaveControlPosition(ctrl As Control)

        If ctrl Is Nothing Then Exit Sub
        Dim leftPos As Integer = ctrl.Left - 130
        Dim topPos As Integer = ctrl.Top
        Dim height As Integer = ctrl.Height
        Dim width As Integer = ctrl.Width
        Dim ctrlName As String = ctrl.Name
        Dim Tabindex As Integer = ctrl.TabIndex
        updatepossition(leftPos, topPos, height, width, ctrlName, Tabindex, FormId, Id)
    End Sub

    Private Sub GenerateTable(ByRef gridTable As DataTable, ByRef grdObj As FlexCell.Grid, ByVal GrdgenColmName As StringBuilder)
        ObjCls_General.CreateDataTable(gridTable, GrdgenColmName.ToString.ToUpper, "NO", GrdgenColmName.ToString)
        'grdObj.ExtendLastCol = True
        _Grid1LastColNo = gridTable.Columns.Count
        grdObj.Cols = gridTable.Columns.Count + 1
        grdObj.Rows = 2
    End Sub


    Private Sub GridFormatting(ByRef gridTable As DataTable, ByRef grdObj As FlexCell.Grid)
        If grdObj Is Nothing OrElse grdObj.Cols = 0 Then Exit Sub
        grdObj.AutoRedraw = False
        grdObj.FixedRows = 1
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "VISIBLE", _FieldNotVisibile.ToString)
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "HEADER", _FieldHeader.ToString)
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "HALIGNMENT", _FieldHeaderAlignment.ToString)
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "ALIGNMENT", _FieldAlignMent.ToString)
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "MASK", _FieldMasking.ToString)
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "WIDTH", _FieldWidthSet.ToString)
        ObjCls_General._LibGridFormatting(gridTable, grdObj, "LOCK", _FieldLocked.ToString)
        Dim xFont As New Font("Verdana", 9, FontStyle.Bold)
        For i As Integer = 0 To grdObj.Cols - 1
            grdObj.Cell(0, i).Font = xFont
        Next
        grdObj.AutoRedraw = True
        grdObj.Refresh()
    End Sub
    Private Sub _LoadDefaultData()
        View_Record()
        Dim formType As String = ""
        Dim UseChallan As String = ""
        If _MainColumTbl.Rows.Count > 0 Then
            formType = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
            FormNameValue = _MainColumTbl.Rows(0)("FormName").ToString().Trim()
            UseChallan = _MainColumTbl.Rows(0)("UseChallan").ToString().Trim()
        End If
        FormNameValue = _getformName()
        If _FORMMODE = "LOAD" Then
            tmptbl = _GetFormQuery(FormNameValue, "TOTAL COLUMN")
        End If
        isMoveMode = False
        isDragging = False
    End Sub

    Private Sub MainFormRead_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Dim _STRTRNOBJECT As String = ""
        _STRTRNOBJECT = ActivatedControl(Me)
        If e.KeyCode = Keys.Escape Then
            If _FORMMODE = "" Then
                Me.Close()
            Else
                If PnlGrdView.Visible = True AndAlso _FORMMODE = "VIEW" Then
                    PnlGrdView.Visible = False
                    UC_Buttons1._ButtonEnableDisable("LOAD")
                    UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
                    ObjCls_General.Blank_Object(Me)
                    Ctrl_Visible_Falseform(Me.Controls)
                    Exit Sub
                ElseIf PanlPropartiesWindow.Visible = True Then
                    PanlPropartiesWindow.Visible = False
                    'ElseIf _FormCloseMode = False Then
                    '    UC_Buttons1._ButtonEnableDisable("LOAD")
                    '    UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
                    '    ObjCls_General.Blank_Object(Me)
                    '    Ctrl_Visible_Falseform(Me.Controls)
                    '    _FormCloseMode = True
                    '    _FORMMODE = ""
                Else
                    Dim gridDt As DataTable = Nothing
                    Select Case _STRTRNOBJECT
                        Case "GRID1", "GRID2", "GRID3", "GRID4", "GRID5"
                            _FrmLoad = True
                            Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(_STRTRNOBJECT, True).FirstOrDefault(), FlexCell.Grid)
                            grd.BoldFixedCell = False
                            Clear_Grid(grd, 2)
                            _FrmLoad = False
                            _FORMMODE = ""
                            ApplyGridFormula(grd, gridDt)
                            CalculateDynamicColumnTotal(grd, gridDt, tmptbl)
                        Case Else
                            _FrmLoad = True
                            ObjCls_General.Blank_Object(Me)
                            For i As Integer = 1 To 5
                                Dim gridName As String = "GRID" & i.ToString()
                                Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(gridName, True).FirstOrDefault(), FlexCell.Grid)
                                If grd IsNot Nothing Then
                                    Clear_Grid(grd, 2)
                                    grd.BoldFixedCell = False
                                    Ctrl_Visibility_With_One_Grid(False, Me.Controls, grd)
                                    grd.BoldFixedCell = False
                                End If
                                Select Case i
                                    Case 1
                                        gridDt = _DataTableGrid1
                                    Case 2
                                        gridDt = _DataTableGrid2
                                    Case 3
                                        gridDt = _DataTableGrid3
                                    Case 4
                                        gridDt = _DataTableGrid4
                                    Case 5
                                        gridDt = _DataTableGrid5
                                End Select
                                If gridDt Is Nothing Then
                                    Continue For
                                End If
                                ApplyGridFormula(grd, gridDt)
                                CalculateDynamicColumnTotal(grd, gridDt, tmptbl)
                            Next
                    End Select
                    _KeyFieldValue = 0
                    UC_Buttons1._ButtonEnableDisable("LOAD")
                    UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
                    Ctrl_Visible_Falseform(Me.Controls)
                    _FrmLoad = False
                    _FORMMODE = ""
                End If
            End If
        ElseIf e.KeyCode = Keys.F6 Then
            PanlPropartiesWindow.Visible = True
            If PropertyGrid1.SelectedObject Is Nothing AndAlso Me.ActiveControl IsNot Nothing Then
                PropertyGrid1.SelectedObject = Me.ActiveControl
            End If
        ElseIf e.Control AndAlso e.KeyCode = Keys.Q Then
            Dim entryformname As New QueryLoad()
            entryformname.GetformName = Me._getformName()
            entryformname.GetformId = _getformId()
            entryformname.Show()
            'QueryLoad.Show()
        ElseIf e.KeyCode = Keys.F1 Then
            Select Case _STRTRNOBJECT
                Case "GRID1"
                    If _DataTableGrid1 IsNot Nothing AndAlso _DataTableGrid1.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID1", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid1.Columns.IndexOf("SRNO") + 2).SetFocus()
                            grd.Focus()
                            UC_Buttons1.BtnSave.Focus()
                        End If
                    ElseIf _DataTableGrid2 IsNot Nothing AndAlso _DataTableGrid2.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID2", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid2.Columns.IndexOf("SRNO") + 2).SetFocus()
                            grd.Focus()
                        End If
                    ElseIf _DataTableGrid3 IsNot Nothing AndAlso _DataTableGrid3.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID3", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid3.Columns.IndexOf("SRNO") + 1).SetFocus()
                            grd.Focus()
                        End If
                    Else
                        UC_Buttons1.BtnSave.Focus()
                    End If
                Case "GRID2"
                    If _DataTableGrid3 IsNot Nothing AndAlso _DataTableGrid3.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID3", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid3.Columns.IndexOf("SRNO") + 1).SetFocus()
                            grd.Focus()
                        End If
                    Else
                        UC_Buttons1.BtnSave.Focus()
                    End If
                Case "GRID3"
                    If _DataTableGrid4 IsNot Nothing AndAlso _DataTableGrid4.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID4", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid4.Columns.IndexOf("SRNO") + 1).SetFocus()
                            grd.Focus()
                        End If
                    Else
                        UC_Buttons1.BtnSave.Focus()
                    End If
                Case "GRID4"
                    If _DataTableGrid5 IsNot Nothing AndAlso _DataTableGrid5.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID5", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid5.Columns.IndexOf("SRNO") + 1).SetFocus()
                            grd.Focus()
                        End If
                    Else
                        UC_Buttons1.BtnSave.Focus()
                    End If
                Case "GRID5"
                    UC_Buttons1.BtnSave.Focus()
                Case Else
                    If _DataTableGrid1 IsNot Nothing AndAlso _DataTableGrid1.Columns.Count > 0 Then
                        _FrmLoad = True
                        Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID1", True).FirstOrDefault(), FlexCell.Grid)
                        If grd IsNot Nothing Then
                            grd.Cell(1, _DataTableGrid1.Columns.IndexOf("SRNO") + 2).SetFocus()
                            grd.Focus()
                        End If
                    Else
                        UC_Buttons1.BtnSave.Focus()
                    End If
            End Select
        ElseIf e.KeyCode = Keys.F3 Then
            Select Case _STRTRNOBJECT
                Case "GRID1"
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(_STRTRNOBJECT, True).FirstOrDefault(), FlexCell.Grid)
                    Delete_Row(grd, _DataTableGrid1)
                    Call Fill_Sr_No_Item(grd, _DataTableGrid1)
                    _FrmLoad = False
                Case "GRID2"
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(_STRTRNOBJECT, True).FirstOrDefault(), FlexCell.Grid)
                    Delete_Row(grd, _DataTableGrid2)
                    Call Fill_Sr_No_Item(grd, _DataTableGrid2)
                    _FrmLoad = False
                Case "GRID3"
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(_STRTRNOBJECT, True).FirstOrDefault(), FlexCell.Grid)
                    Delete_Row(grd, _DataTableGrid3)
                    Call Fill_Sr_No_Item(grd, _DataTableGrid3)
                    _FrmLoad = False
                Case "GRID4"
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(_STRTRNOBJECT, True).FirstOrDefault(), FlexCell.Grid)
                    Delete_Row(grd, _DataTableGrid4)
                    Call Fill_Sr_No_Item(grd, _DataTableGrid4)
                    _FrmLoad = False
                Case "GRID5"
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(_STRTRNOBJECT, True).FirstOrDefault(), FlexCell.Grid)
                    Delete_Row(grd, _DataTableGrid5)
                    Call Fill_Sr_No_Item(grd, _DataTableGrid5)
                    _FrmLoad = False
            End Select
        End If
    End Sub
#Region "FILL SR NO"
    Private Sub Fill_Sr_No_Item(ByVal GrdObj As FlexCell.Grid, ByVal Data_Table As DataTable)
        Dim i As Integer = 0
        For i = 1 To GrdObj.Rows - 1
            GrdObj.Cell(i, Data_Table.Columns.IndexOf("SRNO") + 1).Text = i
        Next
    End Sub
#End Region
    Private Sub updatepossition(ByVal leftpos As String, ByVal topPos As String, ByVal Height As String, ByVal Width As String, ByVal ctrlName As String, ByVal Tabindex As String, ByVal FormId As String, ByVal Id As String)
        _strQuery = New StringBuilder
        Try
            If ctrlName = "Grid1" Or ctrlName = "Grid2" Or ctrlName = "Grid3" Or ctrlName = "Grid4" Or ctrlName = "Grid5" Then
                strQuery = "UPDATE " & _DatabaseTableName & " Set LocationX=" & leftpos & ",LocationY=" & topPos & ",SizeHeight=" & Height & " WHERE CntrlName='" & ctrlName & "' and FormId=" & FormId & ""
            Else
                strQuery = "UPDATE " & _DatabaseTableName & " Set LocationX=" & leftpos & ",LocationY=" & topPos & ",SizeHeight=" & Height & ",SizeWidth=" & Width & ",TabIndex=" & Tabindex & "  WHERE CntrlName='" & ctrlName & "' and FormId=" & FormId & ""
            End If
            RS = strQuery.ToString
            MenuDesign_QueryLoad()
        Catch ex As Exception
            MsgBox("Error While update Entry Design Position")
        Finally
            cmd = Nothing
        End Try
    End Sub
    Private Sub BtnUpdatepos_Click(sender As Object, e As EventArgs) Handles BtnUpdatepos.Click
        SaveAllControlPositions(Me)
        isMoveMode = False
        isDragging = False
        MsgBox("Update Successfully")
        PanlPropartiesWindow.Visible = False
        Ctrl_Visible_TrueForm(Me.Controls)
    End Sub
    Private Sub SaveAllControlPositions(ByVal parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is Label OrElse TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is System.Windows.Forms.ComboBox OrElse TypeOf ctrl Is DevExpress.XtraEditors.ComboBoxEdit OrElse TypeOf ctrl Is Button OrElse TypeOf ctrl Is SimpleButton OrElse TypeOf ctrl Is FlexCell.Grid OrElse TypeOf ctrl Is CheckBox OrElse TypeOf ctrl Is TabControl OrElse TypeOf ctrl Is DevExpress.XtraTab.XtraTabControl Then
                SaveControlPosition(ctrl)
            End If
            If ctrl.HasChildren Then
                SaveAllControlPositions(ctrl)
            End If
        Next
    End Sub
    Private Sub _GridEnable()
        For i As Integer = 1 To 5
            Dim grd As FlexCell.Grid = TryCast(Me.Controls("Grid" & i), FlexCell.Grid)
            If grd IsNot Nothing Then
                grd.Enabled = True
            End If
        Next
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles btnmovecontrol.Click
        isMoveMode = True
        If isMoveMode = False Then
            PanlPropartiesWindow.Visible = False
        End If
        If isMoveMode Then
            PanlPropartiesWindow.Visible = True
            If PropertyGrid1.SelectedObject Is Nothing AndAlso Me.ActiveControl IsNot Nothing Then
                PropertyGrid1.SelectedObject = Me.ActiveControl
            End If
        Else
            PanlPropartiesWindow.Visible = False
        End If
        Ctrl_Visible_TrueForm(Me.Controls)
        _GridEnable()
    End Sub


    Public Function _getformName() As String
        If _MainColumTbl IsNot Nothing AndAlso _MainColumTbl.Rows.Count > 0 Then
            Return _MainColumTbl.Rows(0)("FormName").ToString().Trim()
        End If
        Return ""
    End Function
    Public Function _getformId() As String
        If _MainColumTbl IsNot Nothing AndAlso _MainColumTbl.Rows.Count > 0 Then
            Return _MainColumTbl.Rows(0)("FormId").ToString().Trim()
        End If
        Return ""
    End Function
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            MasterMenuLoad.RestoreMenuFocus(Me.Tag, MasterMenuLoad.MenuStrip1)
        End If
    End Sub
#Region "Use Challan Mapping Data"
    Public Sub Fill_SelectedData_To_Form(ByVal SelectedData As DataTable)
        Try
            If SelectedData Is Nothing OrElse SelectedData.Rows.Count = 0 Then Exit Sub
            Dim SelectedRow As DataRow = SelectedData.Rows(0)
            ' Dynamic Header TextBox Mapping
            For Each dr As DataRow In _MainColumTbl.Rows
                Dim ColumnType As String = dr("ColumnType").ToString().Trim()
                Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                Dim DataBaseColumn As String = dr("DataBaseColumn").ToString().Trim()
                If ColumnType.Equals("TextBox", StringComparison.OrdinalIgnoreCase) Then
                    If ctrlName = "" OrElse DataBaseColumn = "" Then Continue For
                    ' Find Dynamic Control
                    Dim ctrl As Control() = Me.Controls.Find(ctrlName, True)
                    If ctrl.Length = 0 Then Continue For
                    ' Find matching DataBaseColumn in SelectedData
                    Dim matchingColumn As DataColumn = Nothing
                    For Each dc As DataColumn In SelectedData.Columns
                        If dc.ColumnName.Equals(DataBaseColumn, StringComparison.OrdinalIgnoreCase) Then
                            matchingColumn = dc
                            Exit For
                        End If
                    Next
                    If matchingColumn Is Nothing Then Continue For
                    ' Fill TextBox
                    ctrl(0).Text = If(IsDBNull(SelectedRow(matchingColumn)), "", Convert.ToString(SelectedRow(matchingColumn)))
                End If
            Next
            Dim ProcessedGrids As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each dr As DataRow In _MainColumTbl.Rows
                Dim ColumnType As String = dr("ColumnType").ToString().Trim()
                Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                If Not ColumnType.Equals("Grid", StringComparison.OrdinalIgnoreCase) Then Continue For
                If ctrlName = "" OrElse Not ProcessedGrids.Add(ctrlName) Then Continue For
                Dim tblTmp As DataTable = SelectedData.Copy()
                Dim grd As FlexCell.Grid = Nothing
                Dim ctrl As Control() = Me.Controls.Find(ctrlName, True)
                If ctrl.Length > 0 Then
                    grd = TryCast(ctrl(0), FlexCell.Grid)
                End If
                If grd Is Nothing Then Continue For
                Dim _GridColmName As String() = Nothing
                Dim currentGridTable As DataTable = Nothing
                Select Case ctrlName.ToUpperInvariant()
                    Case "GRID1"
                        _GridColmName = Grid1_Table_ColNames
                        currentGridTable = _DataTableGrid1
                    Case "GRID2"
                        _GridColmName = Grid2_Table_ColNames
                        currentGridTable = _DataTableGrid2
                    Case "GRID3"
                        _GridColmName = Grid3_Table_ColNames
                        currentGridTable = _DataTableGrid3
                    Case "GRID4"
                        _GridColmName = Grid4_Table_ColNames
                        currentGridTable = _DataTableGrid4
                    Case "GRID5"
                        _GridColmName = Grid5_Table_ColNames
                        currentGridTable = _DataTableGrid5
                End Select
                If _GridColmName Is Nothing Then Continue For
                If tblTmp.Rows.Count > 0 Then
                    grd.Range(0, 0, grd.Rows - 1, grd.Cols - 1).DeleteByRow()
                    Fill_Records(tblTmp, _GridColmName, grd, 0, True, "", False)
                    grd.Rows = grd.Rows + 1
                    Fill_Sr_No_Item(grd, currentGridTable)
                    CalculateDynamicColumnTotal(grd, currentGridTable, tblTmp)
                    ApplyGridFormula(grd, currentGridTable)
                    _GridColmTotal(grd, currentGridTable)
                End If
            Next
        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
        End Try
    End Sub
#End Region
End Class