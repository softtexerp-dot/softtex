Imports System.Text
Imports DevExpress.PivotGrid.PivotTable
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.TextEditController.Win32
Public Class MainMasterFormRead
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
    Private Grid2_Table_ColNames() As String
    Private Grid3_Table_ColNames() As String
    Private Grid4_Table_ColNames() As String
    Private Grid5_Table_ColNames() As String
    Private _Grid1ColNames As New StringBuilder
    Private _Grid2ColNames As New StringBuilder
    Private _Grid3ColNames As New StringBuilder
    Private _Grid4ColNames As New StringBuilder
    Private _Grid5ColNames As New StringBuilder
    Private _Grid1LastColNo As Integer = 0
    Private _Grid1ColType As New StringBuilder
    Private _RowNo As Integer
    Private _ColNo As Integer
    Dim Grid2 As New FlexCell.Grid()
    Dim Grid3 As New FlexCell.Grid()
    Dim Grid4 As New FlexCell.Grid()
    Dim Grid5 As New FlexCell.Grid()
    Private UC_Buttons1 As UC_Buttons
    Private _FORMMODE As String = ""
    Private _FrmLoad As Boolean = True
    Private Change_Grid_Data As Boolean = True
    Dim txtEntryno As String = ""
    Private CurrentBackNumber As Integer = 0
    Public MainMasterLoadFormName As String = ""
    Public Property FormNameValue As String
    Dim tmptbl As New DataTable
    Dim _FormCloseMode As Boolean = False
    Private PropertyGridPanel As Panel
    Private PositionButtonPanel As Panel
    Dim GetformName As String = ""
    Dim GetformId As Integer = 0
    Public flagstring As String = ""
    Private DynamicTabControl As TabControl = Nothing
    Private CurrentTabPage As TabPage = Nothing
    Dim lblTotalText As New Label()
    Dim allowedTotalCols_Grid_1 As New List(Of String)
    'Dim mandatoryCol As String = ""
    Dim madatoryCol As New List(Of String)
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
        UC_Buttons1.HideButtons("BtnPrint", "BtnReports", "BtnBack", "BtnNext")
    End Sub
#Region "Button Click"
    Private Sub UC_Buttons1_AddClick()
        Change_Grid_Data = True
        _FORMMODE = "ADD"
        _FrmLoad = False
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        If _FORMMODE = "ADD" Then
            Call Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
        End If
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_EditClick()
        _FORMMODE = "EDIT"
        _FrmLoad = False
        Call Ctrl_Visible_TrueForm(Me.Controls)
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        If _FORMMODE = "EDIT" Then
            Call Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
        End If
        Change_Grid_Data = True
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_DeleteClick()
        _FrmLoad = True
        _FORMMODE = "DELETE"
        Call Ctrl_Visible_TrueForm(Me.Controls)
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        If _FORMMODE = "DELETE" Then
            Call Ctrl_Visible_TrueForm(Me.Controls)
            _LoadDefaultData()
        End If
        Change_Grid_Data = True
        UC_Buttons1._ButtonEnableDisable("LOAD")
        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
    End Sub
    Private Sub UC_Buttons1_BackClick()
        _FrmLoad = False
        Call Ctrl_Visible_TrueForm(Me.Controls)
        If _FORMMODE = "EDIT" Then
            Dim LASTCODE As String = ""
            Dim formType As String = ""
            If _MainColumTbl.Rows.Count > 0 Then
                formType = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
            End If
            If formType = "MASTER FORM" Then
                strQuery = GetMaxCode()
                sqL = strQuery
                sql_connect_slect()
                If CurrentBackNumber > 1 Then
                    CurrentBackNumber -= 1
                End If
                LASTCODE = _SELECTEDCOMPANYCODE & "-" & CurrentBackNumber.ToString().PadLeft(9, "0")
                _KeyFieldValue = LASTCODE
                'Dim tblTmp1 As DataTable = Alter_Form(_KeyFieldValue)
                Dim tblTmp1 As DataTable = Alter_Form()
            End If
        End If
        Call Ctrl_Visible_TrueForm(Me.Controls)
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_NextClick()
        _FrmLoad = False
        Call Ctrl_Visible_TrueForm(Me.Controls)
        If _FORMMODE = "EDIT" Then
            Dim LASTCODE As String = ""
            Dim formType As String = ""
            If _MainColumTbl.Rows.Count > 0 Then
                formType = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
            End If
            If formType = "MASTER FORM" Then
                strQuery = GetMaxCode()
                sqL = strQuery
                sql_connect_slect()
                CurrentBackNumber += 1
                LASTCODE = _SELECTEDCOMPANYCODE & "-" & CurrentBackNumber.ToString().PadLeft(9, "0")
                _KeyFieldValue = LASTCODE
                Dim tblTmp1 As DataTable = Alter_Form()
            End If
        End If
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
    End Sub
    Private Sub UC_Buttons1_SaveClick()
        Dim EntryNo As String = ""
        _FrmLoad = False
        Dim Array_Opening(0, 4) As String
        Dim formType As String = ""
        Dim LASTCODE As String = ""
        SaveRecord()
        UC_Buttons1._ButtonEnableDisable("LOAD")
        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
        _FORMMODE = "VIEW"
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
    End Sub
    Private Sub UC_Buttons1_ReportsClick()
        _FORMMODE = "REPORTS"
        UC_Buttons1._ButtonEnableDisable(_FORMMODE)
    End Sub
    'Private Function Alter_Form(ByVal Designcode As String) As DataTable
    Private Function Alter_Form() As DataTable
        _FrmLoad = True
        Dim grd As FlexCell.Grid
        Dim gridname As String = ""
        Dim _strquery As New StringBuilder()
        Dim tblTmp As New DataTable
        'strQuery = getAlter_Form_Query(Designcode)
        strQuery = getAlter_Form_Query()
        sqL = strQuery.ToString()
        sql_connect_slect()
        tblTmp = DefaltSoftTable.Copy
        ObjCls_General.Fill_DataBase_Value_Into_Form_Objects(Me, tblTmp)
        If tblTmp IsNot Nothing AndAlso tblTmp.Rows.Count > 0 Then
            For Each ctrl As Control In GetAllControlsIncludingTabs(Me)
                If TypeOf ctrl Is TextBox Then
                    Dim txt As TextBox = DirectCast(ctrl, TextBox)
                    Dim tagText As String = ""
                    If txt.Tag IsNot Nothing Then
                        tagText = txt.Tag.ToString().Trim()
                    End If
                    If tagText.StartsWith("Attach Image", StringComparison.OrdinalIgnoreCase) Then
                        Dim dbColumn As String = ""
                        If txt.AccessibleName IsNot Nothing Then
                            dbColumn = txt.AccessibleName.ToString().Trim()
                        End If
                        If Not String.IsNullOrWhiteSpace(dbColumn) AndAlso tblTmp.Columns.Contains(dbColumn) Then
                            Dim imagePath As String = ""
                            If Not IsDBNull(tblTmp.Rows(0)(dbColumn)) Then
                                imagePath = tblTmp.Rows(0)(dbColumn).ToString().Trim()
                            End If
                            txt.AccessibleDescription = imagePath
                            If imagePath <> "" Then
                                txt.Text = IO.Path.GetFileName(imagePath)
                            Else
                                txt.Text = ""
                            End If
                        End If
                    Else
                        Dim dbColumn As String = ""
                        If txt.AccessibleDescription IsNot Nothing Then
                            dbColumn = txt.AccessibleDescription.ToString().Trim()
                        End If
                        If String.IsNullOrWhiteSpace(dbColumn) AndAlso txt.Tag IsNot Nothing Then
                            dbColumn = txt.Tag.ToString().Trim()
                        End If
                        If Not dbColumn.StartsWith("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) AndAlso tblTmp.Columns.Contains(dbColumn) Then
                            If Not IsDBNull(tblTmp.Rows(0)(dbColumn)) Then
                                txt.Text = tblTmp.Rows(0)(dbColumn).ToString()
                            Else
                                txt.Text = ""
                            End If
                        End If
                    End If
                ElseIf TypeOf ctrl Is System.Windows.Forms.CheckBox Then
                    Dim chk As System.Windows.Forms.CheckBox = DirectCast(ctrl, System.Windows.Forms.CheckBox)
                    Dim dbColumn As String = ""
                    If chk.Tag IsNot Nothing Then
                        dbColumn = chk.Tag.ToString().Trim()
                    End If
                    If String.IsNullOrWhiteSpace(dbColumn) AndAlso chk.AccessibleDescription IsNot Nothing Then
                        dbColumn = chk.AccessibleDescription.ToString().Trim()
                    End If
                    If Not String.IsNullOrWhiteSpace(dbColumn) AndAlso tblTmp.Columns.Contains(dbColumn) Then
                        Dim dbValue As String = ""
                        If Not IsDBNull(tblTmp.Rows(0)(dbColumn)) Then
                            dbValue = tblTmp.Rows(0)(dbColumn).ToString().Trim()
                        End If
                        If dbValue.Equals("YES", StringComparison.OrdinalIgnoreCase) OrElse dbValue.Equals("TRUE", StringComparison.OrdinalIgnoreCase) OrElse dbValue = "1" Then
                            chk.Checked = True
                        Else
                            chk.Checked = False
                        End If
                    End If
                ElseIf TypeOf ctrl Is System.Windows.Forms.ComboBox Then
                    Dim cmb As System.Windows.Forms.ComboBox = DirectCast(ctrl, System.Windows.Forms.ComboBox)
                    Dim dbColumn As String = ""
                    If cmb.Tag IsNot Nothing Then
                        dbColumn = cmb.Tag.ToString().Trim()
                    End If
                    If String.IsNullOrWhiteSpace(dbColumn) AndAlso
                       cmb.AccessibleName IsNot Nothing Then
                        dbColumn = cmb.AccessibleName.ToString().Trim()
                    End If
                    If String.IsNullOrWhiteSpace(dbColumn) AndAlso
                       cmb.AccessibleDescription IsNot Nothing Then
                        dbColumn = cmb.AccessibleDescription.ToString().Trim()
                    End If
                    If Not String.IsNullOrWhiteSpace(dbColumn) AndAlso
                       Not dbColumn.StartsWith("NO COLUMN USE",
                                               StringComparison.OrdinalIgnoreCase) AndAlso
                       tblTmp.Columns.Contains(dbColumn) Then

                        Dim dbValue As String = ""

                        If Not IsDBNull(tblTmp.Rows(0)(dbColumn)) Then
                            dbValue = tblTmp.Rows(0)(dbColumn).ToString().Trim()
                        End If
                        cmb.SelectedIndex = -1
                        If dbValue <> "" Then
                            Dim foundIndex As Integer = -1
                            For i As Integer = 0 To cmb.Items.Count - 1
                                If cmb.Items(i).ToString().Trim().Equals(
                                    dbValue,
                                    StringComparison.OrdinalIgnoreCase) Then
                                    foundIndex = i
                                    Exit For
                                End If
                            Next
                            If foundIndex >= 0 Then
                                cmb.SelectedIndex = foundIndex
                            Else
                                cmb.Items.Add(dbValue)
                                cmb.SelectedIndex = cmb.Items.Count - 1
                            End If
                        End If
                    End If
                ElseIf TypeOf ctrl Is FlexCell.Grid Then
                    grd = DirectCast(ctrl, FlexCell.Grid)
                    gridname = grd.Name.Trim()
                    If String.Equals(gridname, "Grid1", StringComparison.OrdinalIgnoreCase) Then
                        If tblTmp.Rows.Count > 0 Then
                            Fill_Records(tblTmp, Grid1_Table_ColNames, grd, 0, True, "", False)
                            'grd.Rows = grd.Rows + 1
                            Fill_Sr_No_Item(grd, _DataTableGrid1)
                        End If
                    End If
                    If String.Equals(gridname, "Grid2", StringComparison.OrdinalIgnoreCase) Then
                        If tblTmp.Rows.Count > 0 Then
                            Fill_Records(tblTmp, Grid2_Table_ColNames, grd, 0, True, "", False)
                            'grd.Rows = grd.Rows + 1
                            Fill_Sr_No_Item(grd, _DataTableGrid2)
                        End If
                    End If
                    If String.Equals(gridname, "Grid3", StringComparison.OrdinalIgnoreCase) Then
                        If tblTmp.Rows.Count > 0 Then
                            Fill_Records(tblTmp, Grid3_Table_ColNames, grd, 0, True, "", False)
                            'grd.Rows = grd.Rows + 1
                            Fill_Sr_No_Item(grd, _DataTableGrid3)
                        End If
                    End If
                    If String.Equals(gridname, "Grid4", StringComparison.OrdinalIgnoreCase) Then
                        If tblTmp.Rows.Count > 0 Then
                            Fill_Records(tblTmp, Grid4_Table_ColNames, grd, 0, True, "", False)
                            'grd.Rows = grd.Rows + 1
                            Fill_Sr_No_Item(grd, _DataTableGrid4)
                        End If
                    End If
                    If String.Equals(gridname, "Grid5", StringComparison.OrdinalIgnoreCase) Then
                        If tblTmp.Rows.Count > 0 Then
                            Fill_Records(tblTmp, Grid5_Table_ColNames, grd, 0, True, "", False)
                            'grd.Rows = grd.Rows + 1
                            Fill_Sr_No_Item(grd, _DataTableGrid5)
                        End If
                    End If
                End If
            Next
        End If
        If tblTmp.Rows.Count > 0 Then
            CalculateDynamicColumnTotal(grd, _DataTableGrid1, tmptbl)
        Else
            MsgBox("Record Not Found")
            ObjCls_General.Blank_Object(Me)
            'Clear_Grid(grd, 2)
            CalculateDynamicColumnTotal(grd, _DataTableGrid1, tmptbl)
            ClearAllDynamicGrids()
            UC_Buttons1._ButtonEnableDisable("LOAD")
            UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
        End If
        _FrmLoad = False
        Return tblTmp
    End Function
    Private Sub ClearAllDynamicGrids()
        Dim gridNames As String() = {"Grid1", "Grid2", "Grid3", "Grid4", "Grid5"}
        For Each gridName As String In gridNames
            Dim grd As FlexCell.Grid =
            TryCast(Me.Controls.Find(gridName, True).FirstOrDefault(), FlexCell.Grid)
            If grd IsNot Nothing Then
                Clear_Grid(grd, 2)
            End If
        Next
        _DataTableGrid1.Rows.Clear()
        _DataTableGrid2.Rows.Clear()
        _DataTableGrid3.Rows.Clear()
        _DataTableGrid4.Rows.Clear()
        _DataTableGrid5.Rows.Clear()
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
    Private Function GetAllControls(parent As Control) As List(Of Control)
        Dim result As New List(Of Control)
        For Each ctrl As Control In parent.Controls
            result.Add(ctrl)
            If ctrl.HasChildren Then
                result.AddRange(GetAllControls(ctrl))
            End If
        Next
        Return result
    End Function

#End Region
#Region "QUERY SECTION"
    Public Function GetMaxCode() As String
        GetMaxCode = obj_Party_Selection.Master_GetMaxCode(_KeyFieldName, _TblName, _SELECTEDCOMPANYCODE)
    End Function
    Private Sub SaveRecord()
        Dim CompleteQuery As String = ""
        Dim SaveQuery As String = ""
        Dim strQuery As String = ""
        Dim LASTCODE As String = ""
        If _FORMMODE = "ADD" Then
            strQuery = GetMaxCode()
            sqL = strQuery
            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                LASTCODE = Val(DefaltSoftTable.Rows(0).Item(0)) + 1
            Else
                LASTCODE = "1"
            End If
            LASTCODE = _SELECTEDCOMPANYCODE & "-" & LASTCODE.PadLeft(9, "0")
        Else
            LASTCODE = _KeyFieldValue
        End If
        If _KeyFieldName <> "" Then
            If tblFormValues.Columns.Contains(_KeyFieldName) Then
                tblFormValues.Rows(0)(_KeyFieldName) = LASTCODE
            End If
        End If
        ObjCls_General._InsertFormValueIntoDataTable(Me, tblFormValues)
        For Each ctrl As Control In GetAllControls(Me)
            If TypeOf ctrl Is TextBox Then
                Dim txt As TextBox = DirectCast(ctrl, TextBox)
                If txt.Tag Is Nothing Then Continue For
                Dim tagText As String = txt.Tag.ToString().Trim()
                If String.IsNullOrWhiteSpace(tagText) Then
                    Continue For
                End If
                If tagText.StartsWith("Attach Image", StringComparison.OrdinalIgnoreCase) Then
                    Dim dbColumn As String = ""
                    If txt.AccessibleName IsNot Nothing Then
                        dbColumn = txt.AccessibleName.ToString().Trim()
                    End If
                    If String.IsNullOrWhiteSpace(dbColumn) Then
                        Continue For
                    End If
                    Dim imagePath As String = ""
                    If txt.AccessibleDescription IsNot Nothing Then
                        imagePath = txt.AccessibleDescription.ToString().Trim()
                    End If
                    If tblFormValues.Columns.Contains(dbColumn) Then
                        tblFormValues.Rows(0)(dbColumn) = imagePath
                    End If
                    Dim chk As CheckBox = Nothing
                    For Each c As Control In GetAllControls(Me)
                        If TypeOf c Is CheckBox Then
                            Dim tempChk As CheckBox = DirectCast(c, CheckBox)
                            If tempChk.Tag IsNot Nothing AndAlso tempChk.Tag.ToString().Trim().Equals(tagText, StringComparison.OrdinalIgnoreCase) Then
                                chk = tempChk
                                Exit For
                            End If
                        End If
                    Next
                    If chk IsNot Nothing Then
                        Dim chkColumn As String = ""
                        If chk.AccessibleName IsNot Nothing Then
                            chkColumn =
                            chk.AccessibleName.ToString().Trim()
                        End If
                        If Not String.IsNullOrWhiteSpace(chkColumn) AndAlso tblFormValues.Columns.Contains(chkColumn) Then
                            tblFormValues.Rows(0)(chkColumn) = If(chk.Checked, "1", "0")
                        End If
                    End If
                    Continue For
                End If
                If tagText.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse tagText.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
                If tblFormValues.Columns.Contains(tagText) Then
                    tblFormValues.Rows(0)(tagText) = txt.Text.Trim()
                End If
            End If
            If TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = DirectCast(ctrl, CheckBox)
                Dim chkColumn As String = ""
                If chk.AccessibleName IsNot Nothing Then
                    chkColumn = chk.AccessibleName.ToString().Trim()
                End If
                If String.IsNullOrWhiteSpace(chkColumn) Then
                    If chk.Tag IsNot Nothing Then
                        chkColumn = chk.Tag.ToString().Trim()
                    End If
                End If
                If chkColumn.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse chkColumn.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
                If Not String.IsNullOrWhiteSpace(chkColumn) AndAlso tblFormValues.Columns.Contains(chkColumn) Then
                    tblFormValues.Rows(0)(chkColumn) = If(chk.Checked, "1", "0")
                End If
            End If
            If TypeOf ctrl Is System.Windows.Forms.ComboBox Then
                Dim cmb As System.Windows.Forms.ComboBox = DirectCast(ctrl, System.Windows.Forms.ComboBox)
                Dim dbColumn As String = ""
                If cmb.Tag IsNot Nothing Then
                    dbColumn = cmb.Tag.ToString().Trim()
                End If
                If String.IsNullOrWhiteSpace(dbColumn) AndAlso cmb.AccessibleName IsNot Nothing Then
                    dbColumn = cmb.AccessibleName.ToString().Trim()
                End If
                If String.IsNullOrWhiteSpace(dbColumn) AndAlso
                   cmb.AccessibleDescription IsNot Nothing Then
                    dbColumn = cmb.AccessibleDescription.ToString().Trim()
                End If
                If dbColumn.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse dbColumn.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
                Dim comboValue As String = ""
                If cmb.SelectedIndex >= 0 Then
                    If cmb.SelectedItem IsNot Nothing Then
                        comboValue = cmb.SelectedItem.ToString().Trim()
                    Else
                        comboValue = cmb.Text.Trim()
                    End If
                Else
                    comboValue = cmb.Text.Trim()
                End If
                If Not String.IsNullOrWhiteSpace(dbColumn) AndAlso
                   tblFormValues.Columns.Contains(dbColumn) Then
                    tblFormValues.Rows(0)(dbColumn) = comboValue
                End If
            End If
        Next
        For Each item In _UniqueValues
            Dim ctrlName As String = item.Item1
            Dim offMasterCode As String = item.Item2
            Dim codeValue As String = item.Item3
            offMasterCode = offMasterCode.Trim()
            If offMasterCode.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse offMasterCode.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            If tblFormValues.Columns.Contains(offMasterCode) Then
                tblFormValues.Rows(0)(offMasterCode) = codeValue
            End If
        Next
        Dim removeColumns As New List(Of DataColumn)
        For Each col As DataColumn In tblFormValues.Columns
            If col.ColumnName.Trim().StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
                removeColumns.Add(col)
            End If
        Next
        For Each col As DataColumn In removeColumns
            tblFormValues.Columns.Remove(col)
        Next
        Dim fieldNames As New List(Of String)
        Dim fieldValues As New List(Of String)
        FieldNameAndValues(0) = String.Join(",", fieldNames)
        FieldNameAndValues(1) = String.Join(",", fieldValues)
        ObjCls_General.MAKEQUERYFROMDATATABLE(_FORMMODE, tblFormValues, FieldNameAndValues)
        SaveQuery = getSaveQuery()
        sqL = SaveQuery
        sql_Data_Save_Delete_Update()
        ' Grid Fill 
        Dim Array_Opening(0, 4) As String
        Call Fill_Grid_Records_Into_DataTables()
        SetGridLastCode(_DataTableGrid1, LASTCODE)
        SetGridLastCode(_DataTableGrid2, LASTCODE)
        SetGridLastCode(_DataTableGrid3, LASTCODE)
        SetGridLastCode(_DataTableGrid4, LASTCODE)
        SetGridLastCode(_DataTableGrid5, LASTCODE)
        GridDetailsSaveQuery(Array_Opening)
        For I = 0 To UBound(Array_Opening)
            If Array_Opening(I, 4) <> "" Then
                strQuery = Array_Opening(I, 4)
                sqL = strQuery.ToString
                sql_Data_Save_Delete_Update()
            End If
        Next
        MsgBox("Records Successfully Saved", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
        ObjCls_General.Blank_Object(Me)
        Ctrl_Visible_Falseform(Me.Controls)
        For Each dr As DataRow In _MainColumTbl.Select("Columntype='Grid'")
            Dim gridname As String = dr("CntrlName").ToString().Trim()
            Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find(gridname, True).FirstOrDefault(), FlexCell.Grid)
            If grd Is Nothing Then Continue For
            Clear_Grid(grd, 2)
            Select Case gridname.ToUpper()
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
        Next
        _FORMMODE = ""
    End Sub

    Private Sub SetGridLastCode(ByVal gridTable As DataTable, ByVal lastCode As String)
        If gridTable Is Nothing Then Exit Sub
        If gridTable.Rows.Count = 0 Then Exit Sub
        If String.IsNullOrWhiteSpace(_KeyFieldName) Then Exit Sub
        If Not gridTable.Columns.Contains(_KeyFieldName) Then
            gridTable.Columns.Add(_KeyFieldName, GetType(String))
        End If
        For Each row As DataRow In gridTable.Rows
            row(_KeyFieldName) = lastCode
        Next
    End Sub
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
                    'If Val(grd.Cell(i, _DataTableGrid1.Columns.IndexOf(mandatoryCol) + 1).Text) > 0 Then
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
            'Dim strFilterString As String = ""
            Dim QueryDetailTable As String = ""
            Dim tables As New List(Of DataTable) From {_DataTableGrid1, _DataTableGrid2, _DataTableGrid3, _DataTableGrid4, _DataTableGrid5}
            Dim totalRows As Integer = tables.Sum(Function(t) If(t IsNot Nothing, t.Rows.Count, 0))
            If totalRows = 0 Then
                Exit Function
            End If
            Dim Query_Auto_Grid(totalRows - 1, 4) As String
            Dim rowIndex As Integer = 0
            For Each dt As DataTable In tables
                If dt Is Nothing OrElse dt.Rows.Count = 0 Then Continue For
                For Each dr As DataRow In dt.Rows
                    If rowIndex >= totalRows Then Exit For
                    For colIndex As Integer = 0 To 4
                        If colIndex < dt.Columns.Count Then
                            Query_Auto_Grid(rowIndex, colIndex) = dr(colIndex).ToString()
                        Else
                            Query_Auto_Grid(rowIndex, colIndex) = ""
                        End If
                    Next
                    rowIndex += 1
                Next
                If rowIndex >= totalRows Then Exit For
            Next
            'If mandatoryCol <> "" Then
            '    strFilterString = mandatoryCol & ">0"
            'End If
            Dim strFilterString As String = If(madatoryCol.Count > 0, String.Join(" AND ", madatoryCol.Select(Function(col) col & " > 0")), "")
            Dim _extrafielddatatable As New StringBuilder()
            Dim _extrafield_values_datatable As New StringBuilder()
            For Each dr As DataRow In _MainColumTbl.Select("(ColumnType='TextBox' OR ColumnType='CheckBox') AND " & "(UseMaster='NO' OR " & "(UseMaster='YES' AND " & "(OppMasterCode<>'' OR OppMasterCode='')))")
                _TableName = dr("DataBaseTable").ToString().Trim()
                Dim _InputType As String = dr("INPUTTYPE").ToString().Trim()
                Dim ctrlName As String = dr("CntrlName").ToString().Trim()
                Dim columnName As String = dr("DataBaseColumn").ToString().Trim()
                Dim existingItem = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrlName, StringComparison.OrdinalIgnoreCase))
                Dim ctrl As Control = Me.Controls.Find(ctrlName, True).FirstOrDefault()
                If ctrl Is Nothing Then
                    Continue For
                End If
                Dim value As String = ""
                If TypeOf ctrl Is System.Windows.Forms.CheckBox Then
                    Dim chk As System.Windows.Forms.CheckBox = DirectCast(ctrl, System.Windows.Forms.CheckBox)
                    If chk.Checked Then
                        value = "1"
                    Else
                        value = "0"
                    End If
                ElseIf TypeOf ctrl Is TextBox Then
                    Dim txt As TextBox = DirectCast(ctrl, TextBox)
                    value = txt.Text.Trim().Trim("'"c)
                    If _InputType.Equals("DateBox", StringComparison.OrdinalIgnoreCase) Then
                        If value <> "" Then
                            Dim dt As DateTime
                            If DateTime.TryParse(value, dt) Then
                                value = dt.ToString("yyyy-MM-dd")
                            Else
                                value = ""
                            End If
                        End If
                    End If
                Else
                    Continue For
                End If
                _extrafielddatatable.Append(columnName & ",")
                If value = "" Then
                    _extrafield_values_datatable.Append(value & ",")
                ElseIf IsNumeric(value) Then
                    _extrafield_values_datatable.Append(value & ",")
                Else
                    _extrafield_values_datatable.Append(value.Replace("'", "''") & ",")
                End If
                If existingItem IsNot Nothing Then
                    Dim oppColumnName As String = existingItem.Item2
                    Dim codeValue As String = existingItem.Item3
                    If Not String.IsNullOrWhiteSpace(oppColumnName) Then
                        _extrafielddatatable.Append(oppColumnName & ",")
                        If String.IsNullOrWhiteSpace(codeValue) Then
                            _extrafield_values_datatable.Append("NULL,")
                        ElseIf IsNumeric(codeValue) Then
                            _extrafield_values_datatable.Append(codeValue & ",")
                        Else
                            _extrafield_values_datatable.Append(codeValue.Replace("'", "''") & ",")
                        End If
                    End If
                End If
            Next
            If _extrafielddatatable.Length > 0 Then
                _extrafielddatatable.Length -= 1
            End If
            If _extrafield_values_datatable.Length > 0 Then
                _extrafield_values_datatable.Length -= 1
            End If
            QueryDetailTable = ObjCls_General.GetQueryArray(_TableName, "FORCELY_ADDED", strFilterString, Query_Auto_Grid, _DataTableGrid1, _FieldNotRequiredForSave.ToString.ToUpper, _RecordsKeyFieldName, "", "", "N", _extrafielddatatable.ToString.ToUpper, _extrafield_values_datatable.ToString.ToUpper, _ExtraFieldOthers.ToString.ToUpper, _ExtraField_Values_Others.ToString.ToUpper, _FieldDefaultValues.ToString.ToUpper)
            GridDetailsSaveQuery = QueryDetailTable & ""
            arr_object = Query_Auto_Grid
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Function
    Private Sub _GridColmTotal(grd As FlexCell.Grid, dt As DataTable)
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
    'Private Function getAlter_Form_Query(ByVal Designcode As String) As String
    Private Function getAlter_Form_Query() As String
        Dim leftJoin As New StringBuilder()
        Dim joinHeader As New StringBuilder()
        For Each dr As DataRow In _MainColumTbl.Select("USEMASTER='YES' AND MasterList > ''")
            Dim _DatabaseHeaderName As String = dr("UserText").ToString()
            Dim _OppositCode As String = dr("OppMasterCode").ToString()
            Dim _SelectionMastrName As String = dr("MasterList").ToString()
            Dim res = GetAccountMaster(_DatabaseHeaderName, _OppositCode, _SelectionMastrName)
            If res IsNot Nothing Then
                If Not String.IsNullOrWhiteSpace(res.LeftJoin) Then
                    leftJoin.Append(" ")
                    leftJoin.Append(res.LeftJoin)
                End If
                If Not String.IsNullOrWhiteSpace(res.JoinHeader) Then
                    joinHeader.Append(" ")
                    joinHeader.Append(res.JoinHeader)
                End If
            End If
        Next
        _strQuery = New StringBuilder()
        If _FORMMODE = "VIEW" Then
            With _strQuery
                .Append("SELECT DISTINCT A.* ")
                'Master fields
                .Append(joinHeader.ToString())
                .Append(" FROM ")
                .Append(_TblName)
                .Append(" AS A ")
                'All master joins
                .Append(leftJoin.ToString())
                .Append(" WHERE 1=1 ")
                .Append(" ORDER BY A.ID DESC")
            End With
        Else
            With _strQuery
                .Append("SELECT DISTINCT A.* ")
                'Master fields
                .Append(joinHeader.ToString())
                .Append(" FROM ")
                .Append(_TblName)
                .Append(" AS A ")
                'All master joins
                .Append(leftJoin.ToString())
                .Append(" WHERE 1=1 ")
                .Append(" AND A.")
                .Append(_KeyFieldName)
                .Append(" = '")
                .Append(_KeyFieldValue.Replace("'", "''"))
                '.Append(Designcode.Replace("'", "''"))
                .Append("' ")
                .Append(" ORDER BY A.ID DESC")
            End With
        End If
        Return _strQuery.ToString()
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
    Private Sub Delete_Row(ByVal GrdObj As FlexCell.Grid, ByVal DataTable_Name As DataTable)
        _FrmLoad = True
        If GrdObj.Cell(GrdObj.ActiveCell.Row, _DataTableGrid1.Columns.IndexOf("SRNO") + 1).ForeColor <> Color.Red Then
            GrdObj.Range(GrdObj.ActiveCell.Row, 0, GrdObj.ActiveCell.Row, GrdObj.Cols - 1).DeleteByRow()
            GrdObj.Cell(GrdObj.ActiveCell.Row, DataTable_Name.Columns.IndexOf("SRNO") + 1).Text = GrdObj.ActiveCell.Row
        End If
        _FrmLoad = False
    End Sub

    Private Sub Delete_Entry(ByVal DesignCode As String)
        _FrmLoad = True
        _strQuery = New StringBuilder
        Dim LASTCODE As String = ""
        Dim formType As String = ""
        If _MainColumTbl.Rows.Count > 0 Then
            formType = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
        End If
        If String.IsNullOrWhiteSpace(DesignCode) Then Return
        _KeyFieldValue = DesignCode
        If formType = "MASTER FORM" Then
            If _KeyFieldName <> "" AndAlso tblFormValues IsNot Nothing AndAlso tblFormValues.Rows.Count > 0 Then
                tblFormValues.Rows(0)(_KeyFieldName) = DesignCode
            End If
        End If
        Try
            strQuery = "DELETE FROM " & _TblName & " WHERE " & _KeyFieldName & " = " & "'" & _KeyFieldValue & "'"
            sqL = strQuery.ToString
            sql_connect_slect()
            MsgBox("Entry Successfully Deleted")
            ObjCls_General.Blank_Object(Me)
            Ctrl_Visible_Falseform(Me.Controls)
        Catch ex As Exception

            MsgBox("Error While Delete Entry")
        Finally
            cmd = Nothing
        End Try
        _FrmLoad = False
    End Sub
#End Region
    Private Sub RemoveControlIfExists(ctrlName As String)
        Dim oldCtrl As Control = Me.Controls.Cast(Of Control)().FirstOrDefault(Function(c) c.Name = ctrlName)
        If oldCtrl IsNot Nothing Then
            Me.Controls.Remove(oldCtrl)
            oldCtrl.Dispose()
        End If
    End Sub
#Region "New Region"
    Private Sub View_Record()
        Try
            DynamicTabControl = Nothing
            CurrentTabPage = Nothing
            UseChallanview.MainLoadFormName1 = MainMasterLoadFormName
            If String.IsNullOrWhiteSpace(MainMasterLoadFormName) Then
                BtnUpdatepos.Enabled = False
                btnmovecontrol.Enabled = False
                Return
            End If
            RemoveOldDynamicControls()
            _strQuery = New StringBuilder()
            _strQuery.Append("SELECT * FROM " & _DatabaseTableName)
            _strQuery.Append(" WHERE 1=1 AND FormName='" & MainMasterLoadFormName & "'")
            RS = _strQuery.ToString()
            MenuDesign_QueryLoad()
            _MainColumTbl = DefaltSoftTable.Copy()
            Dim gridColumns As New StringBuilder()
            'Create Dynamic Tabs
            Dim tabControls As New List(Of TabControl)
            Dim currentTab As TabControl = Nothing
            CreateDynamicTabs(tabControls, currentTab)
            'Create Dynamic Controls
            For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
                Dim colType As String = dr("ColumnType").ToString().Trim()
                If colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
                'Database Metadata
                Dim name As String = dr("CntrlName").ToString().Trim()
                Dim header As String = dr("UserText").ToString()
                Dim colName As String = dr("DataBaseColumn").ToString().Trim()
                Dim inputType As String = dr("INPUTTYPE").ToString().Trim()
                Dim masterKey As String = dr("USEMASTERKEY").ToString().Trim()
                Dim readOnlyValue As String = dr("ReadOnly").ToString().Trim()
                Dim oppMasterCode As String = dr("OppMasterCode").ToString()
                Dim x As Integer = Val(dr("LocationX").ToString())
                Dim y As Integer = Val(dr("LocationY").ToString())
                Dim w As Integer = Val(dr("SizeWidth").ToString())
                Dim h As Integer = Val(dr("SizeHeight").ToString())
                Dim tabIndex As Integer = 0
                Integer.TryParse(dr("Tabindex").ToString(), tabIndex)
                Dim visible As Boolean = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
                'Global Metadata
                _TblName = dr("DataBaseTable").ToString()
                If masterKey = "Y" Then
                    _KeyFieldName = colName
                End If
                FormId = dr("FormId").ToString()
                Id = dr("Id").ToString()
                If gridColumns.Length > 0 Then
                    gridColumns.Append(",")
                End If
                gridColumns.Append(colName)
                'Find Target Tab
                Dim targetTab As TabPage = GetTargetTabPage(dr, currentTab)
                'Create Spacer
                If inputType.Equals("SpacerType", StringComparison.OrdinalIgnoreCase) Then
                    CreateSpacerControl(dr, name, header, colName, x, y, w, h, tabIndex, visible, targetTab)
                    Continue For
                End If
                'Create Label
                If colType <> "CheckBox" AndAlso colType <> "ImgAdd" AndAlso colType <> "ImgView" Then
                    Dim lbl As Label = CreateDynamicLabel(name, header, x, y, h, visible)
                    If name.StartsWith("Grid", StringComparison.OrdinalIgnoreCase) Then
                        lbl.Visible = False
                    End If
                    AddDynamicControl(lbl, targetTab)
                    SetMouseEvents(lbl)
                End If
                'Create Controls
                Select Case colType.ToUpper()
                    Case "TEXTBOX"
                        If visible Then
                            CreateTextBoxControl(dr, name, colName, x, y, w, h, tabIndex, visible, readOnlyValue, targetTab)
                        End If
                    Case "IMGADD"
                        CreateImageButton(name, header, colName, x, y, targetTab, True)
                    Case "IMGVIEW"
                        CreateImageButton(name, header, colName, x, y, targetTab, False)
                    Case "BUTTON"
                        CreateButtonControl(name, header, colName, x, y, w, h, targetTab)
                    Case "GRID"
                        CreateGridControl(name, x, y, w, h, oppMasterCode, tabIndex, targetTab)
                    Case "CHECKBOX"
                        CreateCheckBoxControl(name, header, colName, x, y, w, h, tabIndex, targetTab)
                End Select
            Next
            'Create Form Values Table
            ObjCls_General.CreateDataTable(tblFormValues, gridColumns.ToString(), "YES")
            BtnUpdatepos.Enabled = True
            btnmovecontrol.Enabled = True
            'Initialize EDIT/DELETE
            InitializeFormMode()
        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.Critical, "Soft-Tex PRO")
        End Try
    End Sub
    Private Sub RemoveOldDynamicControls()
        If _MainColumTbl Is Nothing OrElse Not _MainColumTbl.Columns.Contains("CntrlId") Then Return
        If Not _MainColumTbl.Columns.Contains("CntrlName") Then Return
        For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
            Dim name As String = dr("CntrlName").ToString().Trim()
            RemoveControlIfExists(name)
            RemoveControlIfExists("Lbl_" & name)
        Next
    End Sub
    Private Sub CreateDynamicTabs(ByRef tabControls As List(Of TabControl), ByRef currentTab As TabControl)
        For Each dr As DataRow In _MainColumTbl.Rows
            If Not dr("ColumnType").ToString().Trim().
            Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            Dim name As String = dr("CntrlName").ToString().Trim()
            If String.IsNullOrWhiteSpace(name) Then name = "TabControl"
            Dim tab As New TabControl With {
            .Name = GetUniqueControlName(name),
            .Left = Val(dr("LocationX").ToString()) + 130,
            .Top = Val(dr("LocationY").ToString()),
            .Width = Val(dr("SizeWidth").ToString()),
            .Height = Val(dr("SizeHeight").ToString()),
            .Tag = dr("DataBaseColumn").ToString(),
            .TabIndex = Val(dr("Tabindex").ToString())
        }
            Dim tabNames As New List(Of String)
            If _MainColumTbl.Columns.Contains("TabName") Then
                Dim value As String = dr("TabName").ToString().Trim()
                If value <> "" Then
                    tabNames = value.Split(","c).
                    Select(Function(s) s.Trim()).
                    Where(Function(s) s <> "").
                    ToList()
                End If
            End If
            Dim tabCount As Integer = tabNames.Count
            If _MainColumTbl.Columns.Contains("TabElements") Then
                Dim configuredCount As Integer = 0
                Integer.TryParse(dr("TabElements").ToString(), configuredCount)
                If configuredCount > 0 Then
                    tabCount = configuredCount
                End If
            End If
            For i As Integer = 0 To Math.Min(tabCount, tabNames.Count) - 1
                If String.IsNullOrWhiteSpace(tabNames(i)) Then Continue For
                Dim page As New TabPage With {.Name = tab.Name & "_Tab" & (i + 1).ToString(), .Text = tabNames(i), .Tag = i + 1}
                tab.TabPages.Add(page)
            Next
            Me.Controls.Add(tab)
            tabControls.Add(tab)
            AddHandler tab.SelectedIndexChanged,
            Sub(sender As Object, e As EventArgs)
                Dim selectedTab As TabControl = TryCast(sender, TabControl)
                If selectedTab Is Nothing Then Return
                If selectedTab.SelectedTab Is Nothing Then Return
                'currentTab = selectedTab
                DynamicTabControl = selectedTab
                CurrentTabPage = selectedTab.SelectedTab
            End Sub
            SetMouseEvents(tab)
        Next
        If tabControls.Count > 0 Then
            currentTab = tabControls(0)
            DynamicTabControl = currentTab
            If currentTab.TabPages.Count > 0 Then
                currentTab.SelectedIndex = 0
                CurrentTabPage = currentTab.TabPages(0)
            Else
                CurrentTabPage = Nothing
            End If
        Else
            currentTab = Nothing
            DynamicTabControl = Nothing
            CurrentTabPage = Nothing
        End If
    End Sub
    Private Function GetUniqueControlName(baseName As String) As String
        Dim name As String = baseName
        Dim counter As Integer = 1
        While Me.Controls.ContainsKey(name)
            name = baseName & "_" & counter.ToString()
            counter += 1
        End While
        Return name
    End Function
    Private Function GetTargetTabPage(dr As DataRow, currentTab As TabControl) As TabPage
        If currentTab Is Nothing Then Return Nothing
        If Not _MainColumTbl.Columns.Contains("TabCountNo") Then
            Return Nothing
        End If
        Dim tabNo As Integer = 0
        Integer.TryParse(dr("TabCountNo").ToString(), tabNo)
        If tabNo >= 1 AndAlso tabNo <= currentTab.TabPages.Count Then
            Return currentTab.TabPages(tabNo - 1)
        End If
        Return Nothing
    End Function

    Private Sub AddDynamicControl(ctrl As Control, targetTab As TabPage)
        If targetTab IsNot Nothing Then
            targetTab.Controls.Add(ctrl)
        ElseIf DynamicTabControl Is Nothing Then
            Me.Controls.Add(ctrl)
        End If
    End Sub

    Private Sub SetMouseEvents(ctrl As Control)
        AddHandler ctrl.MouseDown, AddressOf Control_MouseDown
        AddHandler ctrl.MouseMove, AddressOf Control_MouseMove
        AddHandler ctrl.MouseUp, AddressOf Control_MouseUp
    End Sub
    Private Function CreateDynamicLabel(name As String, caption As String, x As Integer, y As Integer, height As Integer, visible As Boolean) As Label
        Return New Label With {
        .Name = "Lbl_" & name,
        .Text = caption,
        .Left = If(x < 0, x + 10, x),
        .Top = y,
        .Width = 120,
        .Height = height,
        .AutoSize = False,
        .Visible = visible,
        .TextAlign = ContentAlignment.MiddleLeft
    }
    End Function
    Private Sub CreateSpacerControl(dr As DataRow, name As String, header As String, colName As String, x As Integer, y As Integer, width As Integer, height As Integer, tabIndex As Integer, visible As Boolean, targetTab As TabPage)
        Dim lbl As Label = CreateDynamicLabel(name, header, x, y, height, visible)
        Dim cmb As New System.Windows.Forms.ComboBox With {
        .Name = name,
        .Left = x + 130,
        .Top = y,
        .Width = width,
        .Height = height,
        .DropDownStyle = ComboBoxStyle.DropDownList,
        .TabIndex = tabIndex,
        .Tag = colName,
        .Visible = visible,
        .AccessibleName = colName,
        .AccessibleDescription = colName
    }
        If _MainColumTbl.Columns.Contains("SpacerString") AndAlso
       Not IsDBNull(dr("SpacerString")) Then
            For Each item As String In dr("SpacerString").ToString().Split(","c)
                If item.Trim() <> "" Then
                    cmb.Items.Add(item.Trim())
                End If
            Next
        End If
        If cmb.Items.Count > 0 Then
            Dim index As Integer = 0
            If Not IsDBNull(dr("OrderNo")) Then
                Integer.TryParse(dr("OrderNo").ToString(), index)
            End If
            cmb.SelectedIndex = index Mod cmb.Items.Count
        Else
            cmb.SelectedIndex = -1
        End If
        AddDynamicControl(lbl, targetTab)
        AddDynamicControl(cmb, targetTab)
        SetMouseEvents(lbl)
        SetMouseEvents(cmb)
    End Sub
    Private Sub CreateTextBoxControl(dr As DataRow, name As String, colName As String, x As Integer, y As Integer, width As Integer, height As Integer, tabIndex As Integer, visible As Boolean, readOnlyValue As String, targetTab As TabPage)
        Dim userText As String = dr("UserText").ToString().Trim()
        Dim txt As New TextBox With {
        .Name = name,
        .Left = x + 130,
        .Top = y,
        .Width = width,
        .Height = height,
        .Visible = visible,
        .Text = dr("SaveDefaultvalue").ToString().Trim(),
        .TabIndex = tabIndex,
        .ReadOnly = readOnlyValue = "Y"
    }
        If userText.StartsWith("Attach Image", StringComparison.OrdinalIgnoreCase) Then
            txt.Tag = userText
            txt.AccessibleName = colName
            txt.AccessibleDescription = ""
        ElseIf _FORMMODE = "EDIT" Then
            txt.AccessibleDescription = colName
            If colName.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse colName.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
                txt.Tag = userText
            Else
                txt.Tag = colName
            End If
        Else
            txt.Tag = colName
            txt.AccessibleDescription = colName
        End If
        AddDynamicControl(txt, targetTab)
        If txt.TabIndex = 1 Then txt.Focus()
        SetMouseEvents(txt)
        AddHandler txt.KeyDown, AddressOf Control_KeyDown
    End Sub
    Private Sub CreateImageButton(name As String, header As String, colName As String, x As Integer, y As Integer, targetTab As TabPage, isAdd As Boolean)
        Dim btn As New SimpleButton With {
        .Name = name,
        .Left = x + 130,
        .Top = y,
        .Width = 65,
        .Height = 30,
        .Text = header,
        .Font = New Font("Verdana", 10, FontStyle.Bold)
    }
        Dim imageSource = If(isAdd, Me.SBimgadd.ImageOptions.Image, Me.SBImgView.ImageOptions.Image)
        If imageSource IsNot Nothing Then
            btn.ImageOptions.Image = New Bitmap(imageSource)
        End If
        btn.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
        Dim prefix As String = If(isAdd, "ImgAdd", "ImgView")
        Dim buttonNo As Integer = 0
        If name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) AndAlso Integer.TryParse(name.Substring(prefix.Length), buttonNo) Then
            btn.Tag = "Attach Image" & buttonNo.ToString()
        Else
            btn.Tag = colName
        End If
        AddDynamicControl(btn, targetTab)
        SetMouseEvents(btn)
        AddHandler btn.Click, AddressOf ButtonImgAdd_Click
    End Sub
    Private Sub CreateButtonControl(name As String, header As String, colName As String, x As Integer, y As Integer, width As Integer, height As Integer, targetTab As TabPage)
        Dim btn As New SimpleButton With {
        .Name = name,
        .Left = x + 130,
        .Top = y,
        .Width = width,
        .Height = height,
        .Text = header
    }
        Dim buttonNo As Integer = 0
        If name.StartsWith("Button", StringComparison.OrdinalIgnoreCase) AndAlso Integer.TryParse(name.Substring("Button".Length), buttonNo) Then
            Dim imageNo As Integer = ((buttonNo - 1) \ 2) + 1
            btn.Tag = "Attach Image" & imageNo.ToString()
        Else
            btn.Tag = colName
        End If
        AddDynamicControl(btn, targetTab)
        SetMouseEvents(btn)
        AddHandler btn.Click, AddressOf Button_Click
    End Sub
    Private Sub CreateGridControl(name As String, x As Integer, y As Integer, width As Integer, height As Integer, oppMasterCode As String, tabIndex As Integer, targetTab As TabPage)
        Dim grd As FlexCell.Grid = Nothing
        Dim gridData As DataTable = Nothing
        Select Case name.ToUpper()
            Case "GRID1"
                gridData = _DataTableGrid1
            Case "GRID2"
                gridData = _DataTableGrid2
            Case "GRID3"
                gridData = _DataTableGrid3
            Case "GRID4"
                gridData = _DataTableGrid4
            Case "GRID5"
                gridData = _DataTableGrid5
            Case Else
                Return
        End Select
        grd = SetupFlexGrid(name, gridData, x, y, width, height, oppMasterCode, tabIndex)
        If grd Is Nothing Then Return
        If name.Equals("GRID1", StringComparison.OrdinalIgnoreCase) Then
            grd.Visible = True
            grd.Enabled = True
            AddHandler grd.KeyDown, AddressOf Grid_Spacer_KeyDown
            Fill_Current_Row_Sr_No(_DataTableGrid1, grd)
            SetGridSpacerTypeColumns(grd, "GRID1")
        End If
        AddDynamicControl(grd, targetTab)
        SetMouseEvents(grd)
    End Sub
    Private Sub CreateCheckBoxControl(name As String, header As String, colName As String, x As Integer, y As Integer, width As Integer, height As Integer, tabIndex As Integer, targetTab As TabPage)
        Dim chk As New CheckBox With {
        .Name = name,
        .Text = header,
        .Left = x + 130,
        .Top = y,
        .Width = width,
        .Height = height,
        .TabIndex = tabIndex,
        .Tag = colName,
        .AccessibleName = colName,
        .AccessibleDescription = colName
    }
        AddDynamicControl(chk, targetTab)
        SetMouseEvents(chk)
    End Sub
    Private Sub InitializeFormMode()
        If _FORMMODE = "EDIT" OrElse _FORMMODE = "DELETE" Then
            If _MainColumTbl Is Nothing OrElse _MainColumTbl.Rows.Count = 0 Then Return
            Dim formType As String = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
            FormNameValue = _MainColumTbl.Rows(0)("Formname").ToString().Trim()
            Dim DesignCode As String = ""
            If formType = "MASTER FORM" Then
                DesignCode = GetSelectedDesignCode(_TblName)
                If String.IsNullOrWhiteSpace(DesignCode) Then Return
                strQuery = GetMaxCode()
                sqL = strQuery
                sql_connect_slect()
                Dim lastCode As String = "1"
                If DefaltSoftTable.Rows.Count > 0 Then
                    lastCode = Val(DefaltSoftTable.Rows(0).Item(0)).ToString()
                    CurrentBackNumber = Val(DefaltSoftTable.Rows(0).Item(0))
                Else
                    CurrentBackNumber = 1
                End If
                lastCode = _SELECTEDCOMPANYCODE & "-" & lastCode.PadLeft(9, "0")
                _KeyFieldValue = DesignCode
                Dim tblTmp1 As DataTable = Alter_Form()
            End If
            If _FORMMODE = "DELETE" Then
                If MsgBox("Do You Want To Delete (Y/N)", MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton2, "Delete ?") = MsgBoxResult.Yes Then
                    Call Delete_Entry(DesignCode)
                End If
            End If
        End If
    End Sub
    Private Function GetSelectedDesignCode(ByVal tblName As String) As String
        Dim DesignCode As String = ""
        Try
            ' Dynamic Selection Query
            Dim _LoadQuery As String =
            NewSelectionList.GetDynamicSelectionQuery(tblName, "")
            If String.IsNullOrWhiteSpace(_LoadQuery) Then
                Return ""
            End If
            Dim selected1 = SingleAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "SINGLE")
            If selected1 IsNot Nothing AndAlso selected1.ContainsKey("ACCOUNTCODE") Then
                DesignCode = selected1("ACCOUNTCODE").ToString()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return DesignCode
    End Function

#End Region
#Region "Old Region"
    '    Private Sub View_Record()
    '        Try
    '            Dim EntryNo As Integer = 1
    '            Dim _Grid1ColNames As New StringBuilder()
    '            Dim View_Filter_Condition As String = " AND FormName='" & MainMasterLoadFormName & "' "
    '            UseChallanview.MainLoadFormName1 = MainMasterLoadFormName
    '            DynamicTabControl = Nothing
    '            CurrentTabPage = Nothing
    '            Dim CurrentDynamicTabControl As TabControl = Nothing
    '            Dim DynamicTabControls As New List(Of TabControl)
    '            If MainMasterLoadFormName <> "" Then
    '                If _MainColumTbl IsNot Nothing AndAlso _MainColumTbl.Rows.Count > 0 Then
    '                    For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
    '                        Dim oldName As String = dr("CntrlName").ToString().Trim()
    '                        RemoveControlIfExists(oldName)
    '                        RemoveControlIfExists("Lbl_" & oldName)
    '                    Next
    '                End If
    '                _strQuery = New StringBuilder()
    '                With _strQuery
    '                    .Append("Select * FROM " & _DatabaseTableName & " WHERE 1=1 ")
    '                    .Append(View_Filter_Condition)
    '                End With
    '                RS = _strQuery.ToString()
    '                MenuDesign_QueryLoad()
    '                _MainColumTbl = DefaltSoftTable.Copy()
    '                Dim _UseMasterTabl As New DataTable
    '                _UseMasterTabl = _MainColumTbl.Clone()
    '                For Each dr As DataRow In _MainColumTbl.Select("USEMASTER='YES'")
    '                    _UseMasterTabl.ImportRow(dr)
    '                Next
    '#Region "Dynamic Controls"
    '                Dim _CntlMasterTabl As New DataTable
    '                _CntlMasterTabl = _MainColumTbl.Clone()
    '                Dim topPos As Integer
    '                Dim leftPos As Integer
    '                Dim height As Integer
    '                Dim width As Integer
    '                For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0 OR IsNull(CntrlId, 0) = 0")
    '                    Dim colType As String = dr("ColumnType").ToString().Trim()
    '                    If Not colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
    '                        Continue For
    '                    End If
    '                    Dim Name As String = dr("CntrlName").ToString().Trim()
    '                    Dim Tag As String = dr("DataBaseColumn").ToString().Trim()
    '                    Dim Tabindex As Integer = 0
    '                    Integer.TryParse(dr("Tabindex").ToString(), Tabindex)
    '                    leftPos = Val(dr("LocationX").ToString())
    '                    topPos = Val(dr("LocationY").ToString())
    '                    width = Val(dr("SizeWidth").ToString())
    '                    height = Val(dr("SizeHeight").ToString())
    '                    Dim tabControl As New TabControl()
    '                    Dim tabControlName As String = Name
    '                    If String.IsNullOrWhiteSpace(tabControlName) Then
    '                        tabControlName = "TabControl"
    '                    End If
    '                    Dim baseName As String = tabControlName
    '                    Dim counter As Integer = 1
    '                    While Me.Controls.ContainsKey(tabControlName)
    '                        tabControlName = baseName & "_" & counter.ToString()
    '                        counter += 1
    '                    End While
    '                    tabControl.Name = tabControlName
    '                    tabControl.Left = leftPos + 130
    '                    tabControl.Top = topPos
    '                    tabControl.Width = width
    '                    tabControl.Height = height
    '                    tabControl.Tag = Tag
    '                    tabControl.TabIndex = Tabindex
    '                    Dim tabNames As New List(Of String)
    '                    If _MainColumTbl.Columns.Contains("TabName") Then
    '                        Dim tabNameValue As String = dr("TabName").ToString().Trim()
    '                        If tabNameValue <> "" Then
    '                            tabNames = tabNameValue.Split(","c).Select(Function(x) x.Trim()).Where(Function(x) x <> "").ToList()
    '                        End If
    '                    End If
    '                    Dim tabElements As Integer = 0
    '                    If _MainColumTbl.Columns.Contains("TabElements") Then
    '                        Integer.TryParse(dr("TabElements").ToString().Trim(), tabElements)
    '                    End If
    '                    If tabElements <= 0 Then
    '                        tabElements = tabNames.Count
    '                    End If
    '                    For tabNo As Integer = 1 To tabElements
    '                        If tabNo > tabNames.Count Then
    '                            Exit For
    '                        End If
    '                        Dim tabCaption As String = tabNames(tabNo - 1).Trim()
    '                        If String.IsNullOrWhiteSpace(tabCaption) Then
    '                            Continue For
    '                        End If
    '                        Dim tabPage As New TabPage()
    '                        tabPage.Name = tabControl.Name & "_Tab" & tabNo.ToString()
    '                        tabPage.Text = tabCaption
    '                        tabPage.Tag = tabNo
    '                        tabControl.TabPages.Add(tabPage)
    '                    Next
    '                    Me.Controls.Add(tabControl)
    '                    DynamicTabControls.Add(tabControl)
    '                    If CurrentDynamicTabControl Is Nothing Then
    '                        CurrentDynamicTabControl = tabControl
    '                        DynamicTabControl = tabControl
    '                        If tabControl.TabPages.Count > 0 Then
    '                            tabControl.SelectedIndex = 0
    '                            CurrentTabPage = tabControl.TabPages(0)
    '                        End If
    '                    End If
    '                    AddHandler tabControl.SelectedIndexChanged,
    '                        Sub(sender As Object, e As EventArgs)
    '                            Dim tc As TabControl = TryCast(sender, TabControl)
    '                            If tc Is Nothing Then Return
    '                            If tc.SelectedTab Is Nothing Then Return
    '                            CurrentDynamicTabControl = tc
    '                            DynamicTabControl = tc
    '                            CurrentTabPage = tc.SelectedTab
    '                        End Sub
    '                    AddHandler tabControl.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler tabControl.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler tabControl.MouseUp, AddressOf Control_MouseUp
    '                Next
    '                If DynamicTabControls.Count > 0 Then
    '                    CurrentDynamicTabControl = DynamicTabControls(0)
    '                    DynamicTabControl = DynamicTabControls(0)
    '                    If DynamicTabControls(0).TabPages.Count > 0 Then
    '                        DynamicTabControls(0).SelectedIndex = 0
    '                        CurrentTabPage = DynamicTabControls(0).TabPages(0)
    '                    End If
    '                End If
    '                For Each dr As DataRow In _MainColumTbl.Select("IsNull(CntrlId,0) <> 0")
    '                    Dim _InputType As String = dr("INPUTTYPE").ToString().Trim()
    '                    Dim usemasterkey As String = dr("USEMASTERKEY").ToString().Trim()
    '                    Dim colType As String = dr("ColumnType").ToString().Trim()
    '                    Dim HeaderName As String = dr("UserText").ToString()
    '                    Dim Name As String = dr("CntrlName").ToString().Trim()
    '                    Dim visible As String = dr("Visible").ToString()
    '                    Dim Tabindex As Integer = 0
    '                    Integer.TryParse(dr("Tabindex").ToString(), Tabindex)
    '                    Dim colName As String = dr("DataBaseColumn").ToString().Trim()
    '                    _TblName = dr("DataBaseTable").ToString()
    '                    If usemasterkey = "Y" Then
    '                        _KeyFieldName = colName
    '                    End If
    '                    If _Grid1ColNames.Length > 0 Then
    '                        _Grid1ColNames.Append(",")
    '                    End If
    '                    _Grid1ColNames.Append(colName)
    '                    Dim Tag As String = dr("DataBaseColumn").ToString()
    '                    Dim oppMasterCode As String = dr("OppMasterCode").ToString()
    '                    Dim ctrlName As String = dr("CntrlName").ToString().Trim()
    '                    Dim _Readonly As String = dr("ReadOnly").ToString()
    '                    FormId = dr("FormId").ToString()
    '                    Id = dr("Id").ToString()
    '                    If colType.Equals("TabControl", StringComparison.OrdinalIgnoreCase) Then
    '                        Continue For
    '                    End If
    '                    leftPos = Val(dr("LocationX").ToString())
    '                    topPos = Val(dr("LocationY").ToString())
    '                    width = Val(dr("SizeWidth").ToString())
    '                    height = Val(dr("SizeHeight").ToString())
    '                    Dim targetTabPage As TabPage = Nothing
    '                    If CurrentDynamicTabControl IsNot Nothing Then
    '                        Dim tabCountNo As Integer = 0
    '                        If _MainColumTbl.Columns.Contains("TabCountNo") Then
    '                            Integer.TryParse(dr("TabCountNo").ToString().Trim(), tabCountNo)
    '                        End If
    '                        If tabCountNo >= 1 AndAlso
    '                       tabCountNo <= CurrentDynamicTabControl.TabPages.Count Then
    '                            targetTabPage = CurrentDynamicTabControl.TabPages(tabCountNo - 1)
    '                        End If
    '                    End If
    '                    If _InputType.Equals("SpacerType", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim lblSpacer As New Label()
    '                        lblSpacer.Name = "Lbl_" & Name
    '                        lblSpacer.Text = HeaderName
    '                        lblSpacer.AutoSize = False
    '                        lblSpacer.Width = 120
    '                        lblSpacer.Height = height
    '                        lblSpacer.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
    '                        lblSpacer.TextAlign = ContentAlignment.MiddleLeft
    '                        If leftPos < 0 Then
    '                            lblSpacer.Left = leftPos + 10
    '                        Else
    '                            lblSpacer.Left = leftPos
    '                        End If
    '                        lblSpacer.Top = topPos
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(lblSpacer)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(lblSpacer)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        Dim cmb As New System.Windows.Forms.ComboBox()
    '                        cmb.Name = Name.Trim()
    '                        cmb.Left = leftPos + 130
    '                        cmb.Top = topPos
    '                        cmb.Width = width
    '                        cmb.Height = height
    '                        cmb.DropDownStyle = ComboBoxStyle.DropDownList
    '                        cmb.TabIndex = Tabindex
    '                        cmb.Tag = colName
    '                        cmb.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
    '                        cmb.AccessibleName = colName
    '                        cmb.AccessibleDescription = colName
    '                        Dim spacerValue As String = ""
    '                        If _MainColumTbl.Columns.Contains("SpacerString") Then
    '                            If Not IsDBNull(dr("SpacerString")) Then
    '                                spacerValue = dr("SpacerString").ToString().Trim()
    '                            End If
    '                        End If
    '                        cmb.Items.Clear()
    '                        If spacerValue <> "" Then
    '                            For Each item As String In spacerValue.Split(","c)
    '                                Dim itemValue As String = item.Trim()
    '                                If itemValue <> "" Then
    '                                    cmb.Items.Add(itemValue)
    '                                End If
    '                            Next
    '                        End If
    '                        If cmb.Items.Count > 0 Then
    '                            Dim gridColumnIndex As Integer = 0
    '                            If Not IsDBNull(dr("OrderNo")) Then
    '                                Integer.TryParse(dr("OrderNo").ToString(), gridColumnIndex)
    '                            End If
    '                            gridColumnIndex = gridColumnIndex Mod cmb.Items.Count
    '                            cmb.SelectedIndex = gridColumnIndex
    '                        Else
    '                            cmb.SelectedIndex = -1
    '                        End If
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(cmb)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(cmb)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        AddHandler lblSpacer.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler lblSpacer.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler lblSpacer.MouseUp, AddressOf Control_MouseUp
    '                        AddHandler cmb.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler cmb.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler cmb.MouseUp, AddressOf Control_MouseUp
    '                        Continue For
    '                    End If
    '                    Dim lbl As New Label()
    '                    lbl.Name = "Lbl_" & Name
    '                    lbl.Text = HeaderName
    '                    lbl.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
    '                    If Name = "Grid1" OrElse Name = "Grid2" OrElse Name = "Grid3" OrElse Name = "Grid4" OrElse Name = "Grid5" Then
    '                        lbl.Visible = False
    '                    End If
    '                    If leftPos < 0 Then
    '                        lbl.Left = leftPos + 10
    '                    Else
    '                        lbl.Left = leftPos
    '                    End If
    '                    lbl.Top = topPos
    '                    lbl.AutoSize = False
    '                    lbl.Width = 120
    '                    lbl.Height = height
    '                    lbl.TextAlign = ContentAlignment.MiddleLeft
    '                    If Not colType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase) AndAlso Not colType.Equals("ImgAdd", StringComparison.OrdinalIgnoreCase) AndAlso Not colType.Equals("ImgView", StringComparison.OrdinalIgnoreCase) Then
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(lbl)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(lbl)
    '                            End If
    '                        End If
    '                    End If
    '                    AddHandler lbl.MouseDown, AddressOf Control_MouseDown
    '                    AddHandler lbl.MouseMove, AddressOf Control_MouseMove
    '                    AddHandler lbl.MouseUp, AddressOf Control_MouseUp
    '                    If colType.Equals("TextBox", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim txt As New TextBox()
    '                        txt.Name = Name
    '                        txt.Left = leftPos + 130
    '                        txt.Top = topPos
    '                        txt.Width = width
    '                        txt.Height = height
    '                        txt.Visible = dr("Visible").ToString().Trim().Equals("Y", StringComparison.OrdinalIgnoreCase)
    '                        txt.Text = dr("SaveDefaultvalue").ToString().Trim()
    '                        Dim userTextValue As String = dr("UserText").ToString().Trim()
    '                        Dim databaseColumn As String = dr("DataBaseColumn").ToString().Trim()
    '                        If userTextValue.StartsWith("Attach Image", StringComparison.OrdinalIgnoreCase) Then
    '                            txt.Tag = userTextValue
    '                            txt.AccessibleName = databaseColumn
    '                            txt.AccessibleDescription = ""
    '                        Else
    '                            If _FORMMODE = "EDIT" Then
    '                                txt.AccessibleDescription = databaseColumn
    '                                If databaseColumn.Equals("NO COLUMN USE", StringComparison.OrdinalIgnoreCase) OrElse databaseColumn.StartsWith("NO COLUMN USE ", StringComparison.OrdinalIgnoreCase) Then
    '                                    txt.Tag = userTextValue
    '                                Else
    '                                    txt.Tag = databaseColumn
    '                                End If
    '                            Else
    '                                txt.Tag = databaseColumn
    '                                txt.AccessibleDescription = databaseColumn
    '                            End If
    '                        End If
    '                        txt.TabIndex = Tabindex
    '                        If _Readonly = "Y" Then
    '                            txt.ReadOnly = True
    '                        Else
    '                            txt.ReadOnly = False
    '                        End If
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(txt)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(txt)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        If txt.TabIndex = 1 Then
    '                            txt.Focus()
    '                        End If
    '                        AddHandler txt.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler txt.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler txt.MouseUp, AddressOf Control_MouseUp
    '                        AddHandler txt.KeyDown, AddressOf Control_KeyDown
    '                    ElseIf colType.Equals("ImgAdd", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim btn As New SimpleButton()
    '                        btn.Name = Name
    '                        btn.Left = leftPos + 130
    '                        btn.Top = topPos
    '                        btn.Width = 65
    '                        btn.Height = 30
    '                        btn.Text = HeaderName
    '                        btn.Font = New Font("Verdana", 10, FontStyle.Bold)
    '                        If Me.SBimgadd.ImageOptions.Image IsNot Nothing Then
    '                            btn.ImageOptions.Image = New System.Drawing.Bitmap(Me.SBimgadd.ImageOptions.Image)
    '                        End If
    '                        btn.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
    '                        Dim buttonNo As Integer = 0
    '                        If Name.StartsWith("ImgAdd", StringComparison.OrdinalIgnoreCase) Then
    '                            Dim numberPart As String = Name.Substring("ImgAdd".Length)
    '                            If Integer.TryParse(numberPart, buttonNo) Then
    '                                btn.Tag = "Attach Image" & buttonNo.ToString()
    '                            Else
    '                                btn.Tag = Tag
    '                            End If
    '                        Else
    '                            btn.Tag = Tag
    '                        End If
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(btn)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(btn)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        AddHandler btn.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler btn.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler btn.MouseUp, AddressOf Control_MouseUp
    '                        AddHandler btn.Click, AddressOf ButtonImgAdd_Click
    '                    ElseIf colType.Equals("ImgView", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim btn As New SimpleButton()
    '                        Dim buttonNo As Integer = 0
    '                        btn.Name = Name
    '                        btn.Left = leftPos + 130
    '                        btn.Top = topPos
    '                        btn.Width = 65
    '                        btn.Height = 30
    '                        btn.Text = HeaderName
    '                        btn.Font = New Font("Verdana", 10, FontStyle.Bold)
    '                        If Me.SBImgView.ImageOptions.Image IsNot Nothing Then
    '                            btn.ImageOptions.Image = New System.Drawing.Bitmap(Me.SBImgView.ImageOptions.Image)
    '                        End If
    '                        btn.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter
    '                        If Name.StartsWith("ImgView", StringComparison.OrdinalIgnoreCase) Then
    '                            Dim numberPart As String = Name.Substring("ImgView".Length)
    '                            If Integer.TryParse(numberPart, buttonNo) Then
    '                                btn.Tag = "Attach Image" & buttonNo.ToString()
    '                            Else
    '                                btn.Tag = Tag
    '                            End If
    '                        Else
    '                            btn.Tag = Tag
    '                        End If
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(btn)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(btn)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        AddHandler btn.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler btn.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler btn.MouseUp, AddressOf Control_MouseUp
    '                        AddHandler btn.Click, AddressOf ButtonImgAdd_Click
    '                    ElseIf colType.Equals("Button", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim btn As New SimpleButton()
    '                        btn.Name = Name
    '                        btn.Left = leftPos + 130
    '                        btn.Top = topPos
    '                        btn.Width = width
    '                        btn.Height = height
    '                        btn.Text = HeaderName
    '                        Dim buttonNo As Integer = 0
    '                        If Name.StartsWith("Button", StringComparison.OrdinalIgnoreCase) Then
    '                            Dim numberPart As String =
    '                        Name.Substring("Button".Length)
    '                            If Integer.TryParse(numberPart, buttonNo) Then
    '                                Dim imageNo As Integer = ((buttonNo - 1) \ 2) + 1
    '                                btn.Tag = "Attach Image" & imageNo.ToString()
    '                            Else
    '                                btn.Tag = Tag
    '                            End If
    '                        Else
    '                            btn.Tag = Tag
    '                        End If
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(btn)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(btn)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        AddHandler btn.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler btn.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler btn.MouseUp, AddressOf Control_MouseUp
    '                        AddHandler btn.Click, AddressOf Button_Click
    '                    ElseIf colType.Equals("Grid", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim gridname As String = Name
    '                        If String.IsNullOrWhiteSpace(gridname) Then
    '                            Continue For
    '                        End If
    '                        Dim grd As FlexCell.Grid = Nothing
    '                        Select Case gridname.ToUpper()
    '                            Case "GRID1"
    '                                grd = SetupFlexGrid(gridname, _DataTableGrid1, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                                If grd IsNot Nothing Then
    '                                    grd.Visible = True
    '                                    grd.Enabled = True
    '                                    AddHandler grd.KeyDown, AddressOf Grid_Spacer_KeyDown
    '                                    Fill_Current_Row_Sr_No(_DataTableGrid1, grd)
    '                                    SetGridSpacerTypeColumns(grd, "GRID1")
    '                                End If
    '                            Case "GRID2"
    '                                grd = SetupFlexGrid(gridname, _DataTableGrid2, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                            Case "GRID3"
    '                                grd = SetupFlexGrid(gridname, _DataTableGrid3, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                            Case "GRID4"
    '                                grd = SetupFlexGrid(gridname, _DataTableGrid4, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                            Case "GRID5"
    '                                grd = SetupFlexGrid(gridname, _DataTableGrid5, leftPos, topPos, width, height, oppMasterCode, Tabindex)
    '                            Case Else
    '                                Continue For
    '                        End Select
    '                        If grd Is Nothing Then
    '                            Continue For
    '                        End If
    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(grd)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(grd)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        AddHandler grd.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler grd.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler grd.MouseUp, AddressOf Control_MouseUp
    '                    ElseIf colType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase) Then
    '                        Dim chk As New CheckBox()
    '                        chk.Name = Name.Trim()
    '                        chk.Text = HeaderName
    '                        chk.Left = leftPos + 130
    '                        chk.Top = topPos
    '                        chk.Width = width
    '                        chk.Height = height
    '                        chk.TabIndex = Tabindex
    '                        chk.Tag = colName
    '                        chk.AccessibleName = colName
    '                        chk.AccessibleDescription = colName

    '                        If targetTabPage IsNot Nothing Then
    '                            targetTabPage.Controls.Add(chk)
    '                        Else
    '                            If CurrentDynamicTabControl Is Nothing Then
    '                                Me.Controls.Add(chk)
    '                            Else
    '                                Continue For
    '                            End If
    '                        End If
    '                        AddHandler chk.MouseDown, AddressOf Control_MouseDown
    '                        AddHandler chk.MouseMove, AddressOf Control_MouseMove
    '                        AddHandler chk.MouseUp, AddressOf Control_MouseUp
    '                    End If
    '                Next
    '                ObjCls_General.CreateDataTable(tblFormValues, _Grid1ColNames.ToString(), "YES")
    '#End Region
    '                BtnUpdatepos.Enabled = True
    '                btnmovecontrol.Enabled = True
    '            Else
    '                BtnUpdatepos.Enabled = False
    '                btnmovecontrol.Enabled = False
    '            End If
    '            Dim LASTCODE As String = ""
    '            If _FORMMODE = "EDIT" Then
    '                Dim formType As String = ""
    '                If _MainColumTbl.Rows.Count > 0 Then
    '                    formType = _MainColumTbl.Rows(0)("FormType").ToString().Trim()
    '                    FormNameValue = _MainColumTbl.Rows(0)("Formname").ToString().Trim()
    '                End If
    '                If formType = "MASTER FORM" Then
    '                    strQuery = GetMaxCode()
    '                    sqL = strQuery
    '                    sql_connect_slect()
    '                    If DefaltSoftTable.Rows.Count > 0 Then
    '                        LASTCODE = Val(DefaltSoftTable.Rows(0).Item(0))
    '                    Else
    '                        LASTCODE = "1"
    '                    End If
    '                    LASTCODE = _SELECTEDCOMPANYCODE & "-" & LASTCODE.PadLeft(9, "0")
    '                    _KeyFieldValue = LASTCODE
    '                    If DefaltSoftTable.Rows.Count > 0 Then
    '                        CurrentBackNumber = Val(DefaltSoftTable.Rows(0).Item(0))
    '                    Else
    '                        CurrentBackNumber = 1
    '                    End If
    '                    Dim tblTmp1 As DataTable = Alter_Form()
    '                End If
    '            ElseIf _FORMMODE = "DELETE" Then
    '                If MsgBox("Do You Want To Delete (Y/N)", MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton2, "Delete ?") = MsgBoxResult.Yes Then
    '                    'Call Delete_Entry()
    '                End If
    '            End If
    '        Catch ex As Exception
    '            MsgBox(ex.ToString, MsgBoxStyle.Critical, "Soft-Tex PRO")
    '        Finally
    '        End Try
    '    End Sub
#End Region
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

    Private Sub Grid_Spacer_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
        Try
            If e.KeyCode <> Keys.Space Then Exit Sub
            Dim grd As FlexCell.Grid = TryCast(sender, FlexCell.Grid)
            If grd Is Nothing Then Exit Sub
            Dim rowIndex As Integer = grd.ActiveCell.Row
            Dim colIndex As Integer = grd.ActiveCell.Col
            If rowIndex <= 0 Then Exit Sub
            If colIndex <= 0 Then Exit Sub
            Dim gridName As String = grd.Name.Trim()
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
                Case Else
                    Exit Sub
            End Select
            If dt Is Nothing Then Exit Sub
            Dim dtColumnIndex As Integer = colIndex - 1
            If dtColumnIndex < 0 OrElse dtColumnIndex >= dt.Columns.Count Then
                Exit Sub
            End If
            Dim columnName As String = dt.Columns(dtColumnIndex).ColumnName.Trim()
            Dim spacerRows() As DataRow = _MainColumTbl.Select("DataBaseColumn='" & columnName.Replace("'", "''") & "' AND InputType='SpacerType'")
            If spacerRows.Length = 0 Then
                Exit Sub
            End If
            Dim spacerString As String = ""
            If _MainColumTbl.Columns.Contains("SpacerString") Then
                If Not IsDBNull(spacerRows(0)("SpacerString")) Then
                    spacerString = spacerRows(0)("SpacerString").ToString().Trim()
                End If
            End If
            If String.IsNullOrWhiteSpace(spacerString) Then
                Exit Sub
            End If
            Dim spacerItems As New List(Of String)
            For Each item As String In spacerString.Split(","c)
                Dim value As String = item.Trim()
                If value <> "" Then
                    spacerItems.Add(value)
                End If
            Next
            If spacerItems.Count = 0 Then Exit Sub
            Dim currentValue As String = grd.Cell(rowIndex, colIndex).Text.Trim()
            Dim currentIndex As Integer = spacerItems.FindIndex(Function(x) x.Equals(currentValue, StringComparison.OrdinalIgnoreCase))
            Dim nextIndex As Integer
            If currentIndex < 0 Then
                nextIndex = 0
            Else
                nextIndex = (currentIndex + 1) Mod spacerItems.Count
            End If
            Dim nextValue As String = spacerItems(nextIndex)
            grd.Cell(rowIndex, colIndex).Text = nextValue
            If rowIndex - 1 < dt.Rows.Count Then
                dt.Rows(rowIndex - 1)(columnName) =
                nextValue
            End If
            e.Handled = True
            e.SuppressKeyPress = True
        Catch ex As Exception
            MsgBox("Grid Spacer Error : " & ex.Message, MsgBoxStyle.Exclamation, "Soft-Tex PRO")
        End Try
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
        'grd.CellBorderColorFixed = Color.Red
        'grd.CellBorderColor = Color.Red
        grd.SelectionBorderColor = Color.Red
        defineGridColName()
        If gridName = "Grid1" Then
            GenerateTable(_DataTableGrid1, grd)
            GridFormatting(_DataTableGrid1, grd)
        ElseIf gridName = "Grid2" Then
            GenerateTable(_DataTableGrid2, grd)
            GridFormatting(_DataTableGrid2, grd)
        ElseIf gridName = "Grid3" Then
            GenerateTable(_DataTableGrid3, grd)
            GridFormatting(_DataTableGrid3, grd)
        ElseIf gridName = "Grid4" Then
            GenerateTable(_DataTableGrid4, grd)
            GridFormatting(_DataTableGrid4, grd)
        ElseIf gridName = "Grid5" Then
            GenerateTable(_DataTableGrid5, grd)
            GridFormatting(_DataTableGrid5, grd)
        End If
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
    Private Sub SetGridSpacerString(ByVal grd As FlexCell.Grid, ByVal gridTable As DataTable)
        If grd Is Nothing OrElse _MainColumTbl Is Nothing OrElse gridTable Is Nothing Then Exit Sub
        For Each dr As DataRow In _MainColumTbl.Select("", "OrderNo")
            Dim colName As String = dr("DataBaseColumn").ToString().Trim()
            Dim inputType As String = dr("InputType").ToString().Trim().ToUpper()
            If inputType <> "SPACERTYPE" Then Continue For
            If colName = "" OrElse Not gridTable.Columns.Contains(colName) Then Continue For
            Dim spacerString As String = ""
            If _MainColumTbl.Columns.Contains("SpacerString") AndAlso Not IsDBNull(dr("SpacerString")) Then
                spacerString = dr("SpacerString").ToString()
            End If
            If spacerString = "" Then Continue For
            Dim colIndex As Integer = gridTable.Columns.IndexOf(colName) + 1
            For rowIndex As Integer = 1 To grd.Rows
                grd.Cell(rowIndex, colIndex).Text = spacerString
            Next
        Next
    End Sub
    Private Sub defineGridColName()
        _Grid1ColNames = New StringBuilder()
        _FieldHeader = New StringBuilder()
        _FieldHeaderAlignment = New StringBuilder()
        _FieldAlignMent = New StringBuilder()
        _FieldWidthSet = New StringBuilder()
        _FieldNotVisibile = New StringBuilder()
        _FieldLocked = New StringBuilder()
        _Grid1ColType = New StringBuilder()
        _FieldMasking = New StringBuilder()
        _FieldUsemaster = New StringBuilder()
        _Fieldmasterlist = New StringBuilder()
        _FieldNotRequiredForSave = New StringBuilder()
        If _MainColumTbl.Rows.Count > 0 Then
            'For Each dr As DataRow In _MainColumTbl.Select("ColumnType='Grid'", "OrderNo")
            For Each dr As DataRow In _MainColumTbl.Select("", "OrderNo")
                Dim colName As String = dr("DataBaseColumn").ToString().Trim()
                Dim colType As String = dr("ColumnType").ToString().Trim()
                Dim header As String = dr("UserText").ToString().Trim()
                'Dim header As String = dr("Text").ToString().Trim()
                Dim alignVal As String = dr("TextAlign").ToString().Trim().ToUpper()
                If alignVal = "" Then alignVal = "L"
                If header = "" OrElse colName = "" Then
                    Continue For
                End If
                ' Grid Col Names
                If _Grid1ColNames.Length > 0 Then
                    _Grid1ColNames.Append(",")
                End If
                _Grid1ColNames.Append(colName)
                ' Field Header
                If header.Trim > "" Then
                    If _FieldHeader.Length > 0 Then
                        _FieldHeader.Append(",")
                    End If
                    _FieldHeader.Append(colName & ":" & header)
                End If
                ' Header Alignment
                If _FieldHeaderAlignment.Length > 0 Then
                    _FieldHeaderAlignment.Append(",")
                End If
                _FieldHeaderAlignment.Append(colName & ":" & alignVal)
                ' Field Alignment
                If _FieldAlignMent.Length > 0 Then
                    _FieldAlignMent.Append(",")
                End If
                _FieldAlignMent.Append(colName & ":" & alignVal)
                ' Width
                Dim widthVal As Int32 = dr("SizeWidth").ToString().Trim()
                If _FieldWidthSet.Length > 0 Then
                    _FieldWidthSet.Append(",")
                End If
                _FieldWidthSet.Append(colName & ":" & widthVal)
                ' Not Visible
                Dim visibleVal As String = dr("Visible").ToString().Trim().ToUpper()
                _FieldNotVisibile.Append(",")
                _FieldNotVisibile.Append(colName & ":" & visibleVal)
                If colType <> "Grid" Then
                    visibleVal = "N"
                    _FieldNotVisibile.Append(",")
                    _FieldNotVisibile.Append(colName & ":" & visibleVal)
                End If
                ' Locked
                Dim lockVal As String = dr("ReadOnly").ToString().Trim().ToUpper()
                If lockVal = "" Then lockVal = "N"
                If _FieldLocked.Length > 0 Then
                    _FieldLocked.Append(",")
                End If
                _FieldLocked.Append(colName & ":" & lockVal)
                ' Col Type
                Dim colInputType As String = dr("InputType").ToString().Trim().ToUpper()
                If colInputType = "NUMERIC" Then
                    colType = "N"
                    If _Grid1ColType.Length > 0 Then
                        _Grid1ColType.Append(",")
                    End If
                    _Grid1ColType.Append(colName & ":" & colType)
                End If
                ' Masking
                Dim prec As Integer = Val(dr("Masking"))
                If colInputType = "NUMERIC" Then
                    Dim maskVal As String = "NO-" & prec.ToString()
                    If _FieldMasking.Length > 0 Then
                        _FieldMasking.Append(",")
                    End If
                    _FieldMasking.Append(colName & ":" & maskVal)
                End If
                Dim notrequired As String = dr("SaveYN").ToString().Trim().ToUpper()
                If notrequired = "N" Then
                    If _FieldNotRequiredForSave.Length > 0 AndAlso Not _FieldNotRequiredForSave.ToString().EndsWith(",") Then
                        _FieldNotRequiredForSave.Append(",")
                    End If
                    _FieldNotRequiredForSave.Append(colName & ":" & notrequired)
                End If
            Next
            Grid1_Table_ColNames = _Grid1ColNames.ToString.ToUpper.Split(",")
        End If
    End Sub

#Region "Normal Button and View"
    Private Sub Button_Click(sender As Object, e As EventArgs)
        If isMoveMode Then Exit Sub
        Dim btn As SimpleButton = TryCast(sender, SimpleButton)
        If btn Is Nothing Then Exit Sub
        Dim buttonText As String = btn.Text.Trim().ToUpper()
        If buttonText = "ADD" Then
            AddImage(btn)
        ElseIf buttonText = "VIEW" Then
            ViewImage(btn)
        End If
    End Sub
    Private Sub AddImage(btn As SimpleButton)
        Try
            If _FORMMODE = "ADD" Then
                flagstring = "save"
            ElseIf _FORMMODE = "EDIT" Then
                flagstring = "update"
            End If
            If btn.Tag Is Nothing Then
                MessageBox.Show("Image TextBox reference not found.")
                Exit Sub
            End If
            Dim txt As TextBox =
            FindTextBoxByTag(Me, btn.Tag.ToString())
            If txt Is Nothing Then
                MessageBox.Show("Image TextBox not found." & vbCrLf & "Tag : " & btn.Tag.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Using ofd As New OpenFileDialog()
                ofd.Title = "Select Image"
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|" & "All Files|*.*"
                If ofd.ShowDialog() <> DialogResult.OK Then
                    Exit Sub
                End If
                Dim imagePath As String = ofd.FileName.Trim()

                If String.IsNullOrWhiteSpace(imagePath) Then
                    Exit Sub
                End If
                Dim sSource As String = imagePath
                txt.AccessibleDescription = imagePath
                txt.Text = IO.Path.GetFileName(imagePath)
                SaveImageToLocalAndServer(sSource)
                If btn.Name.Equals("Button1", StringComparison.OrdinalIgnoreCase) Then
                    If My.Computer.Network.IsAvailable Then
                        txt.Text = ""
                        'Dim resultPath As String = SubmitComplaintAsync(imagePath, flagstring, "", _FORMMODE)
                        Dim resultPath As String = UploadImageInServer(imagePath)
                        If Not String.IsNullOrWhiteSpace(resultPath) Then
                            _Imagepath1 = resultPath
                            txt.AccessibleDescription = resultPath
                            txt.Text = resultPath
                        Else
                            txt.Text = IO.Path.GetFileName(imagePath)
                        End If
                    Else
                        txt.AccessibleDescription = imagePath
                        txt.Text = IO.Path.GetFileName(imagePath)
                    End If
                ElseIf btn.Name.Equals("Button3", StringComparison.OrdinalIgnoreCase) Then
                    If My.Computer.Network.IsAvailable Then
                        txt.Text = ""
                        'Dim resultPath2 As String = SubmitComplaintAsync2(imagePath, flagstring, "", _FORMMODE)
                        Dim resultPath2 As String = UploadImageInServer(imagePath)
                        If Not String.IsNullOrWhiteSpace(resultPath2) Then
                            _Imagepath2 = resultPath2
                            txt.AccessibleDescription = resultPath2
                            txt.Text = resultPath2
                        Else
                            txt.Text = IO.Path.GetFileName(imagePath)
                        End If
                    Else
                        txt.AccessibleDescription = imagePath
                        txt.Text = IO.Path.GetFileName(imagePath)
                    End If
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Async Sub ViewImage(btn As SimpleButton)
        Try
            If btn.Tag Is Nothing Then
                MessageBox.Show("Image TextBox reference not found.")
                Exit Sub
            End If
            '==================================================
            ' TEXTBOX FIND
            '==================================================
            Dim txt As TextBox =
            FindTextBoxByTag(Me, btn.Tag.ToString())
            If txt Is Nothing Then
                MessageBox.Show("Image TextBox not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            '==================================================
            ' IMAGE PATH / URL
            '==================================================
            Dim imagePath As String = ""
            If txt.AccessibleDescription IsNot Nothing Then
                imagePath = txt.AccessibleDescription.ToString().Trim()
            End If
            If String.IsNullOrWhiteSpace(imagePath) Then
                MessageBox.Show("Please select an image first.", "Image", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            '==================================================
            ' SERVER URL
            '==================================================
            If imagePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse imagePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                ShowImagePopupFromUrl(imagePath)
            Else
                '==================================================
                ' LOCAL FILE
                '==================================================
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
#End Region
#Region "Image Button and View"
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
            'Move Mode me button ka Click execute nahi hoga
            If isMoveMode Then Exit Sub
            '==================================================
            ' SAVE / UPDATE
            '==================================================
            Dim flagstring As String = ""
            If _FORMMODE = "ADD" Then
                flagstring = "save"
            ElseIf _FORMMODE = "EDIT" Then
                flagstring = "update"
            End If
            '==================================================
            ' BUTTON TAG CHECK
            '==================================================
            If btn Is Nothing OrElse btn.Tag Is Nothing Then
                MessageBox.Show("Image TextBox reference not found.")
                Exit Sub
            End If
            '==================================================
            ' BUTTON TAG SE TEXTBOX FIND
            '==================================================
            Dim txt As TextBox = FindTextBoxByTag(Me, btn.Tag.ToString())
            If txt Is Nothing Then
                MessageBox.Show("Image TextBox not found." & vbCrLf & "Tag : " & btn.Tag.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            '==================================================
            ' OPEN IMAGE
            '==================================================
            Using ofd As New OpenFileDialog()
                ofd.Title = "Select Image"
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*"
                If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub
                Dim imagePath As String = ofd.FileName.Trim()
                If String.IsNullOrWhiteSpace(imagePath) Then Exit Sub
                '==================================================
                ' INITIAL LOCAL PATH
                '==================================================
                txt.AccessibleDescription = imagePath
                txt.Text = IO.Path.GetFileName(imagePath)
                '==================================================
                ' ONLINE
                '==================================================
                If My.Computer.Network.IsAvailable Then
                    txt.Text = ""
                    'Dim resultPath As String = SubmitComplaintAsync(imagePath, flagstring, "", _FORMMODE)
                    Dim resultPath As String = UploadImageInServer(imagePath)
                    '==================================================
                    ' SERVER PATH
                    '==================================================
                    If Not String.IsNullOrWhiteSpace(resultPath) Then
                        resultPath = resultPath.Trim()
                        'Database ke liye actual path
                        txt.AccessibleDescription = resultPath
                        'Display
                        txt.Text = resultPath
                    Else
                        '==================================================
                        ' SERVER PATH NAHI MILA
                        '==================================================
                        txt.AccessibleDescription = imagePath
                        txt.Text = IO.Path.GetFileName(imagePath)
                    End If
                Else
                    '==================================================
                    ' OFFLINE
                    '==================================================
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
            'Move Mode me Click disable
            If isMoveMode Then Exit Sub
            If btn.Tag Is Nothing Then
                MessageBox.Show("Image TextBox reference not found.")
                Exit Sub
            End If
            '==================================================
            ' TEXTBOX FIND
            '==================================================
            Dim txt As TextBox =
            FindTextBoxByTag(Me, btn.Tag.ToString())
            If txt Is Nothing Then
                MessageBox.Show("Image TextBox not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            '==================================================
            ' IMAGE PATH / URL
            '==================================================
            Dim imagePath As String = ""
            If txt.AccessibleDescription IsNot Nothing Then
                imagePath = txt.AccessibleDescription.ToString().Trim()
            End If
            If String.IsNullOrWhiteSpace(imagePath) Then
                MessageBox.Show("Please select an image first.", "Image", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            '==================================================
            ' SERVER URL
            '==================================================
            If imagePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse imagePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                ShowImagePopupFromUrl(imagePath)
            Else
                '==================================================
                ' LOCAL FILE
                '==================================================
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
            '==================================================
            ' URL se Image Load
            '==================================================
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
    Private Function FindControlByName(parent As Control, controlName As String) As Control
        For Each ctrl As Control In parent.Controls
            If ctrl.Name.Equals(controlName, StringComparison.OrdinalIgnoreCase) Then
                Return ctrl
            End If
            If ctrl.HasChildren Then
                Dim foundControl As Control = FindControlByName(ctrl, controlName)
                If foundControl IsNot Nothing Then
                    Return foundControl
                End If
            End If
        Next
        Return Nothing
    End Function
    Private Sub Grid_RowColChange(sender As Object, ByVal e As FlexCell.Grid.RowColChangeEventArgs)
        _ActivatedColName = Trim(UCase(sender.Cell(0, sender.ActiveCell.Col).TAG))
    End Sub

    Private Sub Control_KeyDown(sender As Object, e As KeyEventArgs)
        Dim ctrl As Control = TryCast(sender, Control)
        If ctrl Is Nothing Then Exit Sub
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
                Dim ActivetextName As String = grd.Cell(grd.ActiveCell.Row, _DataTableGrid1.Columns.IndexOf(_ActivatedColName) + 1).Text
                'Dim ActivetextName = grd.Cell(grd.ActiveCell.Row, _DataTableGrid1.Columns.IndexOf(_ActivatedColName) + 1).Text
                'If grd.Rows - 1 = grd.ActiveCell.Row Then
                '    grd.Rows = grd.Rows + 1
                '    Call Fill_Sr_No_Item(grd, _DataTableGrid1)
                'End If
                Dim gridRows() As DataRow = _MainColumTbl.Select("ColumnType='Grid' AND CntrlName='" & grd.Name & "' AND FormDesignType='GRID DETAIL DESIGN' " & "AND DataBaseTable IS NOT NULL AND DataBaseTable<>''", "OrderNo")
                Dim activeColIndex As Integer = _DataTableGrid1.Columns.IndexOf(_ActivatedColName)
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
                                Dim colIndex As Integer = _DataTableGrid1.Columns.IndexOf(colName)
                                For colIndex = 0 To _DataTableGrid1.Columns.Count - 1
                                    grd.Cell(newRowNo, colIndex + 1).Text = grd.Cell(oldRowNo, colIndex + 1).Text
                                Next
                            End If
                        Next
                        Call Fill_Sr_No_Item(grd, _DataTableGrid1)
                    End If
                End If
                _savedefaultrowBlank(grd, _DataTableGrid1)
                ApplyGridFormula(grd, _DataTableGrid1)
                _GridColmTotal(grd, _DataTableGrid1)
                RunActivatedColumnMasterSelection(_ActivatedColName, ActivetextName)
                SendKeys.Send("{TAB}")
            Else
                Dim ActivetextName As String = ctrl.Text
                RunActivatedColumnMasterSelection(ctrl.Tag, ActivetextName)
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
    Private Sub _savedefaultrowBlank(grd As FlexCell.Grid, dt As DataTable)
        'Dim formulaStr As String = GetQuery(tmptbl, "SAVEMEDETORYCOLUMNNAME", "TOTAL COLUMN")
        'If String.IsNullOrWhiteSpace(formulaStr) Then Exit Sub
        'mandatoryCol = formulaStr.Trim().ToUpper()
        'If String.IsNullOrWhiteSpace(mandatoryCol) Then Exit Sub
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
        '        If grd.Cell(0, c).Text.ToUpper() = mandatoryCol Then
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
            Dim col1 = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.ToLower() = col1Name.ToLower())
            Dim col2 = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.ToLower() = col2Name.ToLower())
            Dim colResult = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.ToLower() = resultColName.ToLower())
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

    Private Sub RunActivatedColumnMasterSelection(ByVal ctrlmasterName As String, ByVal ActivetextName As String)

        Dim _MaxEntrytxt As New TextBox()
        _MaxEntrytxt.Name = txtEntryno


        For Each dr As DataRow In _MainColumTbl.Select("DataBaseColumn='" & ctrlmasterName & "'")
            Dim offmastercode As String = dr("OPPMASTERCODE").ToString()
            Dim masterName As String = dr("MASTERLIST").ToString()
            Dim ctrlNameStr As String = dr("CntrlName").ToString().Trim()
            Dim ctrl As Control = Me.Controls.Find(ctrlNameStr, True).FirstOrDefault()
            If offmastercode <> "" Then
                HandleMasterSelection(masterName, ctrlmasterName, offmastercode, ctrl, ActivetextName, "SINGLE", "", _MainColumTbl, _FORMMODE, _MaxEntrytxt, Me)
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

    Private Sub GenerateTable(ByRef gridTable As DataTable, ByRef grdObj As FlexCell.Grid)
        ObjCls_General.CreateDataTable(gridTable, _Grid1ColNames.ToString.ToUpper, "NO", _Grid1ColType.ToString)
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
        FormNameValue = _getformName()
        'If _FORMMODE = "LOAD" Then
        '    tmptbl = _GetFormQuery(FormNameValue, "TOTAL COLUMN")
        'End If
        If _FORMMODE = "VIEW" Then
            Dim LASTCODE As String = ""
            strQuery = GetMaxCode()
            sqL = strQuery
            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                LASTCODE = Val(DefaltSoftTable.Rows(0).Item(0))
            Else
                LASTCODE = "1"
            End If
            LASTCODE = _SELECTEDCOMPANYCODE & "-" & LASTCODE.PadLeft(9, "0")
            _KeyFieldValue = LASTCODE
            If DefaltSoftTable.Rows.Count > 0 Then
                CurrentBackNumber = Val(DefaltSoftTable.Rows(0).Item(0))
            Else
                CurrentBackNumber = 1
            End If
            Dim tblTmp1 As DataTable = Alter_Form()
            tmptbl = _GetFormQuery(FormNameValue, "VIEW")
            If tmptbl.Rows.Count > 0 Then
                'LoadViewData(tmptbl)
                LoadViewDataWithQuery(tmptbl)
            Else
                LoadViewDataWithQuery(tblTmp1)
            End If

        End If
    End Sub
    Private Sub txtFormName_KeyDown(sender As Object, e As KeyEventArgs)
        isMoveMode = False
        isDragging = False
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
                strQuery = "UPDATE " & _DatabaseTableName & " Set LocationX=" & leftpos & ",LocationY=" & topPos & ",SizeHeight=" & Height & "  WHERE CntrlName='" & ctrlName & "' and FormId=" & FormId & ""
            Else
                strQuery = "UPDATE " & _DatabaseTableName & " Set LocationX=" & leftpos & ",LocationY=" & topPos & ",SizeHeight=" & Height & ",SizeWidth=" & Width & ",TabIndex=" & Tabindex & "  WHERE CntrlName='" & ctrlName & "' and FormId=" & FormId & ""
            End If
            RS = strQuery.ToString
            MenuDesign_QueryLoad()
        Catch ex As Exception
            MsgBox("Error While update Entry")
        Finally
            cmd = Nothing
        End Try
    End Sub
    Private Sub BtnUpdatepos_Click(sender As Object, e As EventArgs) Handles BtnUpdatepos.Click
        SaveAllControlPositions(Me)
        MsgBox("Update Successfully")
        PanlPropartiesWindow.Visible = False
        isMoveMode = False
        isDragging = False
    End Sub
    Private Sub SaveAllControlPositions(ByVal parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is Label OrElse TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is System.Windows.Forms.ComboBox OrElse TypeOf ctrl Is DevExpress.XtraEditors.ComboBoxEdit OrElse TypeOf ctrl Is Button OrElse TypeOf ctrl Is SimpleButton OrElse TypeOf ctrl Is FlexCell.Grid OrElse TypeOf ctrl Is CheckBox OrElse TypeOf ctrl Is TabControl OrElse TypeOf ctrl Is DevExpress.XtraTab.XtraTabControl Then
                SaveControlPosition(ctrl)
            End If
            'TabControl, TabPage, Panel आदि के अंदर के controls भी
            If ctrl.HasChildren Then
                SaveAllControlPositions(ctrl)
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
    End Sub

    Private Sub MainMasterFormRead_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
                Else
                    Select Case _STRTRNOBJECT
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
                            Next
                            _KeyFieldValue = 0
                            UC_Buttons1._ButtonEnableDisable("LOAD")
                            UC_Buttons1.Set_Focus_Last_Clicked_Btn(_FORMMODE)
                            Ctrl_Visible_Falseform(Me.Controls)
                            _FrmLoad = False
                            _FORMMODE = ""
                    End Select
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
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID1", True).FirstOrDefault(), FlexCell.Grid)
                    grd.Cell(1, _DataTableGrid1.Columns.IndexOf("SRNO") + 1).SetFocus()
                    UC_Buttons1.BtnSave.Focus()
                Case Else
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID1", True).FirstOrDefault(), FlexCell.Grid)
                    grd.Cell(1, _DataTableGrid1.Columns.IndexOf("SRNO") + 1).SetFocus()
                    grd.Focus()
                    grd.Select()
            End Select
        ElseIf e.KeyCode = Keys.F3 Then
            Select Case _STRTRNOBJECT
                Case "GRID1"
                    _FrmLoad = True
                    Dim grd As FlexCell.Grid = TryCast(Me.Controls.Find("GRID1", True).FirstOrDefault(), FlexCell.Grid)
                    Delete_Row(grd, _DataTableGrid1)
                    Call Fill_Sr_No_Item(grd, _DataTableGrid1)
                    _FrmLoad = False
            End Select
        End If

    End Sub


    Private Sub MainMasterFormRead_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _FORMMODE = "LOAD"
        _SELECTEDCOMPANYCODE = COMPANY_TBL.Rows(0).Item("Comp_Year_Code").ToString.Trim.PadLeft(4, "0")
        Me.KeyPreview = True
        Me.Location = New POINT(0, 0)
        _FrmLoad = True
        CreateButtonsControl()
        AttachButtonFocusEvents(Me)
        PanlPropartiesWindow.Height = Me.Height - 80
        PropertyGrid1.Width = PanlPropartiesWindow.Width - 10
        PropertyGrid1.Height = PanlPropartiesWindow.Height - 55
        PanlPropartiesWindow.Location = New POINT(Me.Width - 320, 0)
        PnlGrdView.Width = Me.Width
        PnlGrdView.Height = Me.Height
        PnlGrdView.Location = New POINT(0, 0)
        GridControl1.Width = PnlGrdView.Width - 25
        GridControl1.Height = PnlGrdView.Height - 100
        GridControl1.Location = New POINT(3, 53)
        _LoadDefaultData()
        Dim grd As FlexCell.Grid = TryCast(Me.Controls("Grid1"), FlexCell.Grid)
        'If grd Is Nothing Then Exit Sub
        ApplyGridFormula(grd, _DataTableGrid1)
        CalculateDynamicColumnTotal(grd, _DataTableGrid1, tmptbl)
        Ctrl_Visible_Falseform(Me.Controls)
        _FrmLoad = False
        UC_Buttons1.Enabled = True
        UC_Buttons1.TabStop = True
        UC_Buttons1.BtnAdd.Enabled = True
        UC_Buttons1.BtnAdd.TabStop = True
        UC_Buttons1.BtnAdd.Focus()
        UC_Buttons1.BtnAdd.Select()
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

    Private Sub SimpleButton2_Click_1(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        LoadViewData(tmptbl)
    End Sub
    Public Sub LoadViewData(ByVal tmptbl As DataTable)
        Generate_Date_For_DataBase(Txt_ViewFrom)
        Generate_Date_For_DataBase(Txt_ViewTO)
        'Dim FilterBookcode As String = " '" & _Bookcode & "' "
        Dim FilterFrom As String = "'" & Txt_ViewFrom.Date_for_Database & "'"
        Dim FilterTO As String = " '" & Txt_ViewTO.Date_for_Database & "'"
        ' 🔹 Queries Read
        Dim ViewQuery As String = GetQuery(tmptbl, "VIEWQUERY", "VIEW")
        If ViewQuery = "" Then
            If MainMasterLoadFormName = "" Then
                Exit Sub
            Else
                MsgBox("View Query Not Found")
                Exit Sub
            End If
        End If
        'ViewQuery = ViewQuery.Replace("FilterBookcode", FilterBookcode)
        ViewQuery = ViewQuery.Replace("FilterFrom", FilterFrom)
        ViewQuery = ViewQuery.Replace("FilterTO", FilterTO)
        sqL = ViewQuery
        sql_connect_slect()
        Dim ResultTable As New DataTable
        ResultTable = DefaltSoftTable.Copy
        FirstStage.Columns.Clear()
        If ResultTable.Rows.Count > 0 Then
            GridControl1.DataSource = ResultTable.Copy
            DevGridFitColumn(GridControl1, FirstStage)
            FirstStage.OptionsView.ShowFooter = True
            Dim ViewQueryTotal As String = GetQuery(tmptbl, "ViewGridColumnTotal", "VIEW")
            Dim ColumnList As String = ViewQueryTotal
            Dim Columns() As String = ColumnList.Split(","c)
            For Each col As String In Columns
                If FirstStage.Columns.ColumnByFieldName(col) IsNot Nothing Then
                    'Total
                    FirstStage.Columns(col).Summary.Clear()
                    FirstStage.Columns(col).Summary.Add(DevExpress.Data.SummaryItemType.Sum, col, "{0:n2}")
                End If
            Next
            ViewQueryTotal = GetQuery(tmptbl, "ViewGridColumnHide", "VIEW")
            ColumnList = ViewQueryTotal
            Dim HideColumns() As String = ColumnList.Split(","c)
            For Each col As String In HideColumns
                If FirstStage.Columns.ColumnByFieldName(col) IsNot Nothing Then
                    'Hide
                    FirstStage.Columns(col).Visible = False
                End If
            Next
            PnlGrdView.Visible = True
            FirstStage.BestFitColumns()
            FirstStage.Focus()
            PnlGrdView.BringToFront()
            GridControl1.BringToFront()
        Else
            MsgBox("Record Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
        End If

    End Sub
    Public Sub LoadViewDataWithQuery(ByVal tmptbl As DataTable)
        Try
            Generate_Date_For_DataBase(Txt_ViewFrom)
            Generate_Date_For_DataBase(Txt_ViewTO)
            Dim ResultTable As New DataTable
            If tmptbl IsNot Nothing AndAlso tmptbl.Rows.Count > 0 AndAlso Not tmptbl.Columns.Contains("Mainid") Then
                ResultTable = tmptbl.Copy()
            Else
                Dim FilterFrom As String = "'" & Txt_ViewFrom.Date_for_Database & "'"
                Dim FilterTO As String = "'" & Txt_ViewTO.Date_for_Database & "'"
                Dim ViewQuery As String = GetQuery(tmptbl, "VIEWQUERY", "VIEW")
                If ViewQuery = "" Then
                    If MainMasterLoadFormName = "" Then
                        Exit Sub
                    Else
                        MsgBox("View Query Not Found")
                        Exit Sub
                    End If
                End If
                ViewQuery = ViewQuery.Replace("FilterFrom", FilterFrom)
                ViewQuery = ViewQuery.Replace("FilterTO", FilterTO)
                sqL = ViewQuery
                sql_connect_slect()
                ResultTable = DefaltSoftTable.Copy()
            End If
            FirstStage.Columns.Clear()
            If ResultTable IsNot Nothing AndAlso ResultTable.Rows.Count > 0 Then
                GridControl1.DataSource = Nothing
                GridControl1.DataSource = ResultTable.Copy()
                DevGridFitColumn(GridControl1, FirstStage)
                FirstStage.OptionsView.ShowFooter = True
                Dim ViewQueryTotal As String = GetQuery(tmptbl, "ViewGridColumnTotal", "VIEW")
                If ViewQueryTotal <> "" Then
                    Dim Columns() As String = ViewQueryTotal.Split(","c)
                    For Each col As String In Columns
                        col = col.Trim()
                        If col <> "" AndAlso
                           FirstStage.Columns.ColumnByFieldName(col) IsNot Nothing Then
                            FirstStage.Columns(col).Summary.Clear()
                            FirstStage.Columns(col).Summary.Add(DevExpress.Data.SummaryItemType.Sum, col, "{0:n2}")
                        End If
                    Next
                End If
                Dim ViewQueryHide As String = GetQuery(tmptbl, "ViewGridColumnHide", "VIEW")
                If ViewQueryHide <> "" Then
                    Dim HideColumns() As String = ViewQueryHide.Split(","c)
                    For Each col As String In HideColumns
                        col = col.Trim()
                        If col <> "" AndAlso FirstStage.Columns.ColumnByFieldName(col) IsNot Nothing Then
                            FirstStage.Columns(col).Visible = False
                        End If
                    Next
                End If
                PnlGrdView.Visible = True
                FirstStage.BestFitColumns()
                FirstStage.Focus()
                PnlGrdView.BringToFront()
                GridControl1.BringToFront()
            Else
                MsgBox("Record Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
        End Try
    End Sub

    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        Dim _RptTiltle = " Report From :" & Txt_ViewFrom.Text & " To : " & Txt_ViewTO.Text
        _DevExpressPrintPrivew(_RptTiltle, FirstStage)
    End Sub

    Private Sub BtnExport_Click(sender As Object, e As EventArgs) Handles BtnExport.Click
        _DevExpressExcelExport(GridControl1)
    End Sub
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            MasterMenuLoad.RestoreMenuFocus(Me.Tag, MasterMenuLoad.MenuStrip1)
        End If
    End Sub
    Public Sub CalculateDynamicColumnTotal(grd As FlexCell.Grid, dt As DataTable, tmptbl As DataTable)
        Dim ViewQueryTotal As String = GetQuery(tmptbl, "GRIDCOLUMSUM", "TOTAL COLUMN")
        If String.IsNullOrWhiteSpace(ViewQueryTotal) Then Exit Sub
        Dim Columns() As String = ViewQueryTotal.Split(","c)

        allowedTotalCols_Grid_1.Clear()
        For Each col As String In Columns
            Dim cleanCol As String = col.Trim()
            Dim matchedCol = dt.Columns.Cast(Of DataColumn)().FirstOrDefault(Function(c) c.ColumnName.ToLower() = cleanCol.ToLower())
            If matchedCol IsNot Nothing Then
                allowedTotalCols_Grid_1.Add(matchedCol.ColumnName)
            End If
        Next
        _GridColmTotal(grd, dt)
    End Sub
End Class