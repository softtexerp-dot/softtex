Imports System.Text
Imports CrystalDecisions.CrystalReports.Engine
Public Class Rayon_TranferToOtherChallanPrint
    Private obj_Party_Selection As New Multi_Selection_Master
    Public DT_FOM As String = ""
    Public DT_TO As String = ""
    Dim Filter_Condition As String = ""


#Region "FORM LOAD"
    Private focusedForeColor As Color = Color.Black
    Private focusedBackColor As Color = Color.Coral
    Private Function GetAllControls(control As Control) As IEnumerable(Of Control)
        Dim controls = control.Controls.Cast(Of Control)()
        Return controls.SelectMany(Function(ctrl) GetAllControls(ctrl)).Concat(controls)
    End Function
    Public Sub New()
        InitializeComponent()
        Me.GetAllControls(Me).OfType(Of Button)().ToList() _
          .ForEach(Sub(b)
                       b.Tag = Tuple.Create(b.ForeColor, b.BackColor)
                       AddHandler b.GotFocus, AddressOf b_GotFocus
                       AddHandler b.LostFocus, AddressOf b_LostFocus
                   End Sub)
    End Sub
    Private Sub b_LostFocus(sender As Object, e As EventArgs)
        Dim b = DirectCast(sender, Button)
        Dim colors = DirectCast(b.Tag, Tuple(Of Color, Color))
        b.ForeColor = colors.Item1
        b.BackColor = colors.Item2
    End Sub
    Private Sub b_GotFocus(sender As Object, e As EventArgs)
        Dim b = DirectCast(sender, Button)
        b.ForeColor = focusedForeColor
        b.BackColor = focusedBackColor
    End Sub

    Private Sub Process_Challan_Printing_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            If txt_book_type.Enabled = True Then
                TEXT_DISABLE()
            Else
                CLOSE_MNU_LOAD()
            End If
        ElseIf e.KeyCode = Keys.F1 Then
            But_ok.Focus()
            But_ok.Select()
        End If
    End Sub
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            Main_MDI_Frm.RestoreMenuFocus(Me.Tag, Main_MDI_Frm.MenuStrip1)
        End If
    End Sub

    Private Sub Grey_Challan_Printing_Load(sender As Object, e As EventArgs) Handles Me.Load

        Process_Challan_New._UPDATEDATA()


        If FORM_SELECTION_BY.Text = "ENTRY_DATA_FORM" Then
        Else
            Dim x As Integer
            Dim y As Integer
            x = 0
            y = Screen.PrimaryScreen.WorkingArea.Height - 728
            Me.Location = New Point(0, 0)
        End If
    End Sub

#End Region


#Region "Keypress_Events"
    Private Sub TEXT_ENABLED()
        Date_frm.Enabled = True
        Date_to.Enabled = True
        txt_book_type.Enabled = True
        txt_stationary_type.Enabled = True
        But_ok.Enabled = True
        txt_print_order_by.Enabled = True

        BOOKVNO.Text = ""
        BOOK_CODE.Text = ""


        If lblbuttonname.Text = "Challan No. Wise" Then
            lblstarting_challan_no.Text = "Starting Chl-No"
            lblEnding_challan_no.Text = "Ending Chl-No"
            Date_frm.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.Normal
            Date_to.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.Normal
            Date_frm.Text = "0"
            Date_to.Text = "0"
        Else
            lblstarting_challan_no.Text = "Date From"
            lblEnding_challan_no.Text = "Date To"
            Date_frm.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox
            Date_to.InputType = ctl_TextBox.ctl_TextBox.KTB_INPUTTYPES_SETTINGS.DateBox

            Date_frm.Text = CDate(Date.Now).ToString("dd/MM/yyyy")
            Date_to.Text = CDate(Date.Now).ToString("dd/MM/yyyy")


        End If

        txt_book_type.Focus()
        txt_book_type.SelectAll()
    End Sub
    Private Sub TEXT_DISABLE()
        Date_frm.Enabled = False
        Date_to.Enabled = False
        txt_book_type.Enabled = False
        txt_stationary_type.Enabled = False
        But_ok.Enabled = False
        txt_print_order_by.Enabled = False

        BOOKVNO.Text = ""
        BOOK_CODE.Text = ""

        If lblbuttonname.Text = "Challan No. Wise" Then
            cmd_No_Wise.Focus()
        ElseIf lblbuttonname.Text = "Date Range Wise" Then
            cmd_Date_Wise.Focus()
        ElseIf lblbuttonname.Text = "Selected  Challan" Then
            cmd_Selected.Focus()
        ElseIf lblbuttonname.Text = "Party Wise" Then
            Cmd_PartyWise.Focus()
        End If

    End Sub
    Private Sub CLOSE_MNU_LOAD()
        Me.Close()
        Me.Dispose(True)
        LEDGER_ENTER_DISPLAY_FROM = ""
    End Sub
    Private Sub txt_book_type_KeyPress_1(sender As Object, e As KeyPressEventArgs) Handles txt_book_type.KeyPress
        Try
            If e.KeyChar = Chr(27) Then
                TEXT_DISABLE()
                Exit Sub
            End If

            Party_selection.txtSearch.Text = txt_book_type.Text
            Party_selection.Label1.Text = "Grey_Process_Challan_printing_Book_Wise"
            Party_selection.Label8.Text = "Grey_Process_Challan_printing"
            BOOK_CATGER = ""
            BOOK_BHEWAR = ""
            'BOOK_CATGER = "PROCESS-CHALLAN' AND OP4='RAYON"
            'BOOK_BHEWAR = "PROCESS BOOK"
            ''BOOK_TRTYPE = "  AND  BOOKTRTYPE='DN-PH' OR BOOKTRTYPE='GR-PH' OR BOOKTRTYPE='GT-PH' "
            'BOOK_TRTYPE = " AND A.BOOKCATEGORY in ('PROCESS-CHALLAN','GREY-CHALLAN-RETURN','GR P.H.','D/N P.H.')  "

            'obj_Party_Selection.BOOK_SELECTION_FORM_NAME()
            'txt_book_type.Text = MULTY_SELECTION_COLOUM_1_DATA
            'BOOK_CODE.Text = MULTY_SELECTION_COLOUM_3_DATA
            BOOK_BHEWAR = "ACTIVE_STATUS_YES"
            BOOK_CATGER = "RAYON JOB PROCESS"
            BOOK_BHEWAR = "RAYON"

            Dim _FilterAccountcode As String = "And A.BOOKCATEGORY='RAYON JOB PROCESS' and A.BEHAVIOUR='RAYON'"
            Dim _LoadQuery = NewSelectionList.MstBookSelection(_FilterAccountcode)
            Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), txt_book_type.Text, "SINGLE")
            If selected IsNot Nothing Then
                If selected.ContainsKey("ACCOUNTCODE") Then BOOK_CODE.Text = selected("ACCOUNTCODE").ToString()
                If selected.ContainsKey("BookName") Then txt_book_type.Text = selected("BookName").ToString()
            End If

            If lblbuttonname.Text = "Challan No. Wise" Then
                sqL2 = "SELECT * FROM    Trn_Rayon_FinishRcpt_Process WHERE   ENTRYNO = (SELECT MAX(ENTRYNO)  FROM Trn_Rayon_FinishRcpt_Process WHERE  BookCode='" & BOOK_CODE.Text & "')"
                ConnDB()
                cmd2 = New SqlClient.SqlCommand(sqL2, conn)
                dr2 = cmd2.ExecuteReader(CommandBehavior.CloseConnection)
                Do While dr2.Read = True
                    Date_frm.Text = (dr2("ENTRYNO") & "")
                    Date_to.Text = (dr2("ENTRYNO") & "")
                Loop
            End If

            Date_frm.Focus()
            Date_frm.SelectAll()

        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
        CLOSE_MNU_LOAD()
    End Sub
#End Region

#Region "Button Click Events"
    Private Sub cmd_No_Wise_Click(sender As Object, e As EventArgs) Handles cmd_No_Wise.Click
        lblbuttonname.Text = "Challan No. Wise"
        TEXT_ENABLED()
        txt_book_type.Focus()
        txt_book_type.SelectAll()
    End Sub
    Private Sub cmd_Date_Wise_Click(sender As Object, e As EventArgs) Handles cmd_Date_Wise.Click
        lblbuttonname.Text = "Date Range Wise"
        TEXT_ENABLED()
        txt_book_type.Focus()
        txt_book_type.SelectAll()
    End Sub
    Private Sub cmd_Selected_Click(sender As Object, e As EventArgs) Handles cmd_Selected.Click
        lblbuttonname.Text = "Selected  Challan"
        TEXT_ENABLED()
        txt_book_type.Focus()
        txt_book_type.SelectAll()
    End Sub
    Private Sub Cmd_PartyWise_Click(sender As Object, e As EventArgs) Handles Cmd_PartyWise.Click
        lblbuttonname.Text = "Party Wise"
        TEXT_ENABLED()
        txt_book_type.Focus()
        txt_book_type.SelectAll()
    End Sub
#End Region


#Region "VIEW REPORT"
    Private Sub But_ok_Click_1(sender As Object, e As EventArgs) Handles But_ok.Click
        Try
            Dim Order_Acc_To As String = ""


            Party_selection_multy.Close()
            Party_selection_multy.Dispose()
            Party_selection.Close()
            Party_selection.Dispose()

            If lblbuttonname.Text <> "Challan No. Wise" Then
                Dim dateTime As String = Date_frm.Text
                Dim dt1 As DateTime = Convert.ToDateTime(dateTime)
                Dim format1 As String = "yyyy-MM-dd"
                DT_FOM = dt1.ToString(format1)

                Dim dateTime2 As String = Date_to.Text
                Dim dt2 As DateTime = Convert.ToDateTime(dateTime2)
                Dim format2 As String = "yyyy-MM-dd"
                DT_TO = (dt2.ToString(format2))
            End If


            If BOOK_CODE.Text = "" Then
                TEXT_DISABLE()
                Exit Sub
            End If


            Filter_Condition = ""



            sqL = "SELECT * FROM MstBook WHERE BookCode='" & BOOK_CODE.Text & "'"
            sql_connect_slect()

            Dim No_Of_Row_For_Detail As Integer = 45
            REPORT_TITAL = DefaltSoftTable.Rows(0).Item("REPORT_TITLE")

            If txt_stationary_type.Text = "PLAIN" Then
                REPORT_RPT_FILE_NAME = DefaltSoftTable.Rows(0).Item("RptFileName_Plain")
                If DefaltSoftTable.Rows(0).Item("ROW_FOR_DETAIL_PLAIN") > 0 Then
                    No_Of_Row_For_Detail = DefaltSoftTable.Rows(0).Item("ROW_FOR_DETAIL_PLAIN")
                End If

            Else
                REPORT_RPT_FILE_NAME = DefaltSoftTable.Rows(0).Item("RptFileName_Printed")
                If DefaltSoftTable.Rows(0).Item("ROW_FOR_DETAIL_PRINTED") > 0 Then
                    No_Of_Row_For_Detail = DefaltSoftTable.Rows(0).Item("ROW_FOR_DETAIL_PRINTED")
                End If
            End If


            If lblbuttonname.Text = "Challan No. Wise" Then
                Filter_Condition = " AND (A.ENTRYNO)>= " & (Date_frm.Text) & "  AND  (A.ENTRYNO)<= " & (Date_to.Text) & ""
            ElseIf lblbuttonname.Text = "Date Range Wise" Then
                Filter_Condition = " AND (A.CHALLANDATE>='" & DT_FOM & "' AND A.CHALLANDATE<='" & DT_TO & "')"
            ElseIf lblbuttonname.Text = "Selected  Challan" Then
                Party_selection_multy.Label1.Text = "Grey_Process_Challan_Printing_multy_party"
                Party_selection_multy.Label8.Text = "Grey_Process_Challan_register_printing_multy_party"
                obj_Party_Selection.MULTY_Bill_Printing_SELECTION()
                If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                    Filter_Condition = " AND A.BOOKVNO In " & MULTY_SELECTION_COLOUM_3_DATA
                End If
            ElseIf lblbuttonname.Text = "Party Wise" Then

                MULTY_SELECTION_COLOUM_3_DATA = ""
                'obj_Party_Selection.Invoice_Party_Selection()
                Dim _FilterAccountcode As String = ""
                Dim _LoadQuery = NewSelectionList.MstMasterAccount_Select(_FilterAccountcode)
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), MULTY_SELECTION_COLOUM_1_DATA, "SINGLE")
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ACCOUNTCODE") Then MULTY_SELECTION_COLOUM_3_DATA = selected("ACCOUNTCODE").ToString()
                    If selected.ContainsKey("AccountName") Then MULTY_SELECTION_COLOUM_1_DATA = selected("AccountName").ToString()
                End If
                If MULTY_SELECTION_COLOUM_3_DATA <> "" Then
                    Dim Str_Condition As String = ""
                    Str_Condition = " AND A.GODOWNCODE='" & MULTY_SELECTION_COLOUM_3_DATA & "' "
                    _strQuery = New StringBuilder
                    With _strQuery
                        .Append(" SELECT ")
                        .Append(" LTRIM(STR(A.ENTRYNO))+'/'+A.CHALLANNO + '/' + b.accountname as [Entry No/Chal No/Party], ")
                        .Append(" A.entryno as [Entry No], ")
                        .Append(" A.BOOKVNO AS VALUECODE, ")
                        .Append(" A.BOOKVNO AS VALUECODE, ")
                        .Append(" A.BOOKVNO AS VALUECODE ")
                        .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A,MstMasterAccount AS B ")
                        .Append(" WHERE 1=1 AND A.GODOWNCODE=B.ACCOUNTCODE ")
                        .Append(Str_Condition)
                        .Append(" AND A.CHALLANDATE>='" & DT_FOM & "' AND A.CHALLANDATE<='" & DT_TO & "' ")
                        .Append("  group by  A.ENTRYNO, b.accountname,A.BOOKVNO,A.CHALLANNO ORDER BY A.ENTRYNO ")
                    End With
                    sqL = _strQuery.ToString
                    sql_connect_slect()
                    MULTY_SELECTION_COLOUM_3_DATA = ""
                    obj_Party_Selection.MULTI_SELECTION_GRID_SETTING()
                    If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                        Filter_Condition = " AND A.BOOKVNO In " & MULTY_SELECTION_COLOUM_3_DATA
                    End If
                Else
                    TEXT_DISABLE()
                End If
            End If


            Order_Acc_To = " ORDER BY A.ENTRYNO,A.SRNO "
            Dim Str_Qry As String = Process_Challan_Printing_Get_Challan_Printing_Qry("", BOOK_CODE.Text, Filter_Condition, Order_Acc_To)

            Challan_Preview(txt_stationary_type.Text, "NO", "YES", Str_Qry, BOOK_CODE.Text, "", True, "NO", "FULL")

            TEXT_DISABLE()
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try


    End Sub
#Region "PROCESS CHALLAN PREVIEW "
    Public Sub Challan_Preview(ByVal Stationary_Type As String, ByVal Dbl_Copy As String, ByVal On_Line_Print As String, ByVal strquery As String, ByVal Book_Code As String, ByVal strDateRange As String, Optional ByVal compNamePrint As Boolean = True, Optional ByVal Print_ADj_Detail As String = "", Optional ByVal Paper_Print_Size As String = "")

        '---- General Variable Start
        Dim _TmpDataRow As DataRow
        Dim _TmpDataTable As New DataTable
        Dim dsGroup_BookVno_Total As DataSet, dsHelper As dsHelper.DataSetHelper
        Dim _TmpBookVnRow As DataRow

        Dim TmpDataTable As New DataTable
        Dim Book_Vno As String = ""
        '---- General Variable Finish

        '---- Book Variable Start
        sqL = "SELECT A.* FROM MSTBOOK A WHERE A.BOOKCODE='" & Book_Code & "' "
        sql_connect_slect()
        _TmpDataTable = DefaltSoftTable.Copy

        _TmpDataRow = _TmpDataTable.Rows(0)
        Dim rptFileName As String = IIf(Stationary_Type = "PLAIN", _TmpDataRow("RPTFILENAME_PLAIN"), _TmpDataRow("RPTFILENAME_PRINTED"))

        Dim No_Of_Row_For_Detail As Integer = 45
        If txt_stationary_type.Text = "PLAIN" Then
            If Val(_TmpDataRow("ROW_FOR_DETAIL_PLAIN").ToString) > 0 Then
                No_Of_Row_For_Detail = Val(_TmpDataRow("ROW_FOR_DETAIL_PLAIN").ToString)
            End If
        Else
            If Val(_TmpDataRow("ROW_FOR_DETAIL_PRINTED").ToString) > 0 Then
                No_Of_Row_For_Detail = Val(_TmpDataRow("ROW_FOR_DETAIL_PRINTED").ToString)
            End If
        End If

        Dim rptTitle As String = "CHALLAN : " & _TmpDataRow("BOOKNAME").ToString
        '---- Book Variable Finish



        rptDS = New Report_set
        rptDS.Tables("rptTable").Clear()


        sqL = strquery
        sql_connect_slect()
        TmpDataTable = DefaltSoftTable.Copy

        If TmpDataTable.Rows.Count = 0 Then
            MsgBox("No Record Found !", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            TEXT_DISABLE()
            Exit Sub
        End If

        dsGroup_BookVno_Total = New DataSet

        dsHelper = New dsHelper.DataSetHelper(dsGroup_BookVno_Total)
        dsHelper.CreateGroupByTable("GROUP_TABLE", TmpDataTable, "BOOKVNO,PIECENO,SIDEDAYS")
        dsHelper.InsertGroupByInto(dsGroup_BookVno_Total.Tables!GROUP_TABLE, TmpDataTable, "BOOKVNO,COUNT(PIECENO) SIDEDAYS", "", "BOOKVNO")
        Dim Book_Vno_Rows As Integer = 0
        Dim i As Integer = 0
        Dim Row_Cnt As Integer = 1

        For Each dr As DataRow In dsGroup_BookVno_Total.Tables("GROUP_TABLE").Rows
            If Len(dr("BOOKVNO").ToString) > 0 Then

                ' First Copy Start
                Book_Vno = Trim(dr("BOOKVNO").ToString)
                Book_Vno_Rows = 0

                Dim TotalShrPer As Double = 0
                Dim TotalShrRow As Double = 0
                Dim TotalGreyMtr As Double = 0
                Dim TotalProcessMtr As Double = 0

                For Each BkVno_DR As DataRow In TmpDataTable.Select("BOOKVNO='" & Book_Vno & "' ", "SRNO")

                    If BkVno_DR("Y_LOTNO").ToString = "MANUAL" Then
                        TotalShrPer += BkVno_DR("SHK_PER")
                        TotalShrRow += 1
                        BkVno_DR("day1") = TotalShrPer / TotalShrRow
                    Else
                        TotalGreyMtr += BkVno_DR("GMTR")
                        TotalProcessMtr += BkVno_DR("PMTR")
                        BkVno_DR("day1") = Math.Round(((TotalGreyMtr - TotalProcessMtr) * 100) / TotalGreyMtr, 2)
                    End If


                    BkVno_DR("SIDEDAYS") = Val(dr("SIDEDAYS").ToString)
                    If Mid(Book_Vno, 1, 2) <> "PC" Then
                        BkVno_DR("PMTR") = 0
                        BkVno_DR("SHK_MTR") = 0
                        BkVno_DR("SHK_PER") = 0
                    End If
                    BkVno_DR("CASENO") = Row_Cnt
                    BkVno_DR("PCS") = Row_Cnt


                    rptDS.Tables("rptTable").ImportRow(BkVno_DR)
                    Book_Vno_Rows = Book_Vno_Rows + 1
                    Row_Cnt = Row_Cnt + 1
                Next

                If No_Of_Row_For_Detail > 0 And Book_Vno_Rows < No_Of_Row_For_Detail Then
                    _TmpDataRow = rptDS.Tables("rptTable").Rows(rptDS.Tables("rptTable").Rows.Count - 1)
                    For i = 1 To No_Of_Row_For_Detail - Book_Vno_Rows
                        rptDS.Tables("rptTable").ImportRow(_TmpDataRow)
                        _TmpBookVnRow = rptDS.Tables("rptTable").Rows(rptDS.Tables("rptTable").Rows.Count - 1)

                        _TmpBookVnRow("GMTR") = 0
                        _TmpBookVnRow("PMTR") = 0
                        _TmpBookVnRow("SHK_MTR") = 0
                        _TmpBookVnRow("SHK_PER") = 0
                        _TmpBookVnRow("WEIGHT") = 0
                        _TmpBookVnRow("PCAVGWT") = 0
                        _TmpBookVnRow("PICK") = 0
                        _TmpBookVnRow("LOOMNO") = ""
                        _TmpBookVnRow("BEAMNO") = ""
                        _TmpBookVnRow("PIECENO") = ""

                        _TmpBookVnRow("BILLNO") = ""
                        _TmpBookVnRow("F_BILLDATE") = ""
                        _TmpBookVnRow("BILLAMT") = 0
                        _TmpBookVnRow("PCS_BALES") = 0
                        _TmpBookVnRow("RD") = 0
                        _TmpBookVnRow("CD") = 0
                        _TmpBookVnRow("GR") = 0
                        _TmpBookVnRow("AGCOMM") = 0
                        _TmpBookVnRow("OTHER") = 0
                        _TmpBookVnRow("INTAMT") = 0
                        _TmpBookVnRow("ALREADYPAID") = 0
                        _TmpBookVnRow("BILLAMT") = 0
                        _TmpBookVnRow("PYMTAMOUNT") = 0
                        _TmpBookVnRow("BALANCE") = 0

                        _TmpBookVnRow("CUTNAME") = ""
                        _TmpBookVnRow("ITEMNAME") = ""
                        _TmpBookVnRow("SUPPCASENO") = ""
                        _TmpBookVnRow("SHADENO") = ""
                        _TmpBookVnRow("CASENO") = ""
                        _TmpBookVnRow("DESCR") = ""
                        _TmpBookVnRow("MTR_WEIGHT") = 0
                        _TmpBookVnRow("RATE") = 0
                        _TmpBookVnRow("RATEON") = ""
                        _TmpBookVnRow("ROWREMARK") = ""
                        _TmpBookVnRow("PROCESSNAME") = ""
                        _TmpBookVnRow("DESIGNNO") = ""
                        _TmpBookVnRow("LOTNO") = ""
                        _TmpBookVnRow("OFFERNO") = ""
                        _TmpBookVnRow("AVGWEIGHT") = 0
                        _TmpBookVnRow("PICKRATE") = 0
                        _TmpBookVnRow("RD") = 0
                        _TmpBookVnRow("RDON") = ""
                        _TmpBookVnRow("TAXTYPE") = ""
                        _TmpBookVnRow("CD") = 0
                        _TmpBookVnRow("CDON") = ""
                        _TmpBookVnRow("PCS") = 0
                        _TmpBookVnRow("SEND") = 0
                        _TmpBookVnRow("S_PCS") = 0
                        _TmpBookVnRow("T_PCS") = 0
                        _TmpBookVnRow("GROSSAMOUNT") = 0
                        'Row_Cnt = Row_Cnt + 1
                    Next
                End If
                ' First Copy Finish

                ' Second Copy Start
                If Dbl_Copy = "YES" Then
                    Row_Cnt = 1
                    Book_Vno = Trim(dr("BOOKVNO").ToString)
                    Book_Vno_Rows = 0

                    For Each BkVno_DR As DataRow In TmpDataTable.Select("BOOKVNO='" & Book_Vno & "' ", "")
                        BkVno_DR("CASENO") = Row_Cnt
                        BkVno_DR("BOOKVNO") = Trim(BkVno_DR("BOOKVNO").ToString) + "A"
                        rptDS.Tables("rptTable").ImportRow(BkVno_DR)
                        Book_Vno_Rows = Book_Vno_Rows + 1
                        Row_Cnt = Row_Cnt + 1
                    Next

                    If No_Of_Row_For_Detail > 0 And Book_Vno_Rows < No_Of_Row_For_Detail Then
                        _TmpDataRow = rptDS.Tables("rptTable").Rows(rptDS.Tables("rptTable").Rows.Count - 1)
                        For i = 1 To No_Of_Row_For_Detail - Book_Vno_Rows
                            rptDS.Tables("rptTable").ImportRow(_TmpDataRow)
                            _TmpBookVnRow = rptDS.Tables("rptTable").Rows(rptDS.Tables("rptTable").Rows.Count - 1)

                            '_TmpBookVnRow("CASENO") = Row_Cnt
                            _TmpBookVnRow("BILLNO") = ""
                            _TmpBookVnRow("F_BILLDATE") = ""
                            _TmpBookVnRow("BILLAMT") = 0
                            _TmpBookVnRow("RD") = 0
                            _TmpBookVnRow("CD") = 0
                            _TmpBookVnRow("GR") = 0
                            _TmpBookVnRow("AGCOMM") = 0
                            _TmpBookVnRow("OTHER") = 0
                            _TmpBookVnRow("INTAMT") = 0
                            _TmpBookVnRow("ALREADYPAID") = 0
                            _TmpBookVnRow("BILLAMT") = 0
                            _TmpBookVnRow("PYMTAMOUNT") = 0
                            _TmpBookVnRow("PCS_BALES") = 0
                            _TmpBookVnRow("BALANCE") = 0

                            _TmpBookVnRow("CUTNAME") = ""
                            _TmpBookVnRow("BOOKVNO") = Trim(Book_Vno) + "A"
                            _TmpBookVnRow("ITEMNAME") = ""
                            _TmpBookVnRow("SUPPCASENO") = ""
                            _TmpBookVnRow("CASENO") = ""
                            _TmpBookVnRow("DESCR") = ""
                            _TmpBookVnRow("SHADENO") = ""
                            _TmpBookVnRow("MTR_WEIGHT") = 0
                            _TmpBookVnRow("RATE") = 0
                            _TmpBookVnRow("RATEON") = ""
                            _TmpBookVnRow("ROWREMARK") = ""
                            _TmpBookVnRow("PROCESSNAME") = ""
                            _TmpBookVnRow("DESIGNNO") = ""
                            _TmpBookVnRow("LOTNO") = ""
                            _TmpBookVnRow("TAXTYPE") = ""
                            _TmpBookVnRow("OFFERNO") = ""
                            _TmpBookVnRow("AVGWEIGHT") = 0
                            _TmpBookVnRow("PICKRATE") = 0
                            _TmpBookVnRow("RD") = 0
                            _TmpBookVnRow("RDON") = ""
                            _TmpBookVnRow("CD") = 0
                            _TmpBookVnRow("CDON") = ""
                            _TmpBookVnRow("PCS") = 0
                            _TmpBookVnRow("S_PCS") = 0
                            _TmpBookVnRow("T_PCS") = 0
                            _TmpBookVnRow("SEND") = 0
                            _TmpBookVnRow("GROSSAMOUNT") = 0
                            'Row_Cnt = Row_Cnt + 1
                        Next
                    End If
                End If
                ' Second Copy Finish
            End If
        Next

        strReportPath = ""
        'strReportPath = (System.Windows.Forms.Application.StartupPath + "\Reports\" & REPORT_RPT_FILE_NAME & ".rpt")
        strReportPath = _reportFileSelection(REPORT_RPT_FILE_NAME)
        If IO.File.Exists(strReportPath) Then
        Else
            MsgBox("File Not Found:" & strReportPath, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            REPORT_RPT_FILE_NAME = ""
            Exit Sub
        End If

        cryRpt = New ReportDocument
        'cryRpt.Refresh()
        Report_viewer.Text = REPORT_RPT_FILE_NAME
        cryRpt.Load(strReportPath)
        cryRpt.SetDataSource(rptDS)


        _ReportViewerTbl.Clear()
        _ReportViewerTbl = rptDS.Tables("rptTable").Copy


        cryRpt.SetParameterValue("Comp_name", COMPANY_NAME)
        cryRpt.SetParameterValue("rptTitle", rptTitle)
        cryRpt.SetParameterValue("strDateRange", strDateRange)
        'cryRpt.SetParameterValue("Shrink_Calc_By", "GMTR")


        Report_viewer.CrystalReportViewer1.ReportSource = cryRpt
        Report_viewer.CrystalReportViewer1.Zoom(1)


        Report_viewer.ShowDialog()


        Report_viewer.Close()
        Report_viewer.Dispose()

    End Sub
#End Region
    Public Function Process_Challan_Printing_Get_Challan_Printing_Qry(ByVal Shk_Calc_By As String, ByVal Book_Coode As String, ByVal Filter_Condition As String, ByVal Order_Acc_To As String)

        If txt_print_order_by.Text = "ITEM" Then
            Order_Acc_To = " ORDER BY A.ENTRYNO,E.ITENNAME  "
        ElseIf txt_print_order_by.Text = "BEAM" Then
            Order_Acc_To = " ORDER BY A.ENTRYNO,A.Proc_BeamNo  "
        ElseIf txt_print_order_by.Text = "SNO" Then
            Order_Acc_To = " ORDER BY A.ENTRYNO,A.SRNO  "
        ElseIf txt_print_order_by.Text = "FLAG" Then
            Order_Acc_To = " ORDER BY A.ENTRYNO,A.FLAG  "
        ElseIf txt_print_order_by.Text = "SHADE" Then
            Order_Acc_To = " ORDER BY A.ENTRYNO,G.SHADE  "
        Else
            Order_Acc_To = " ORDER BY A.ENTRYNO,A.SRNO "
        End If

        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT ")
            .Append(" '" & Shk_Calc_By & "'   AS RATEON, ")
            .Append(" '" & Comp_name & "'   AS COMP_NAME, ")
            .Append((" '" & Comp_Add1 & "'   AS COMP_ADD1, "))
            .Append((" '" & Comp_Add2 & "'   AS COMP_ADD2, "))
            .Append((" '" & Comp_Add3 & "'   AS COMP_ADD3, "))
            .Append((" '" & Comp_Add4 & "'   AS COMP_ADD4, "))
            .Append((" '" & Comp_Tin & "'   AS COMP_TIN, "))
            .Append((" '" & Comp_Cin & "'   AS COMP_CIN, "))
            .Append((" '" & Comp_Tan & "'   AS COMP_TAN, "))
            .Append((" '" & Comp_Pan & "'   AS COMP_PAN, "))
            .Append((" '" & Comp_Tel_no & "'   AS COMP_TEL_NO, "))
            .Append((" '" & Comp_email & "'   AS COMP_EMAIL, "))
            .Append((" '" & Comp_Subject & "'   AS COMP_SUBJECT, "))
            .Append((" '" & Comp_Bank_Name & "'   AS COMP_BANK_NAME, "))
            .Append((" '" & Comp_Bank_Ac_No & "'   AS COMP_BANK_AC_NO, "))
            .Append((" '" & Comp_Bank_IFSCode & "'   AS COMP_BANK_IFSCODE, "))
            .Append((" 'GSTIN: " & COMP_GSTIN & "'  AS COMP_GSTIN, "))
            .Append((" 'AADHAR NO:" & COMP_AADHARNO & "'  AS COMP_AADHARNO, "))
            .Append((" 'MSME NO: " & Comp_MSME_No & "'  AS COMP_STATECODE, "))
            .Append(" A.*,0 AS CASENO,0 AS PCS,0 AS SIDEDAYS, ")
            '.Append(" 0 AS CASENO,0 AS PCS,0 AS SIDEDAYS, ")
            .Append(" FORMAT(A.CHALLANDATE,'dd/MM/yyyy') AS F_ADVISEDATE, ")
            .Append(" FORMAT(K.CHALLANDATE,'dd/MM/yyyy') AS F_BILLDATE, ")
            .Append(" K.CHALLANNO AS BILLNO, ")
            .Append(" A.CHALLANNO AS OFFERNO,A.PROC_BEAMNO AS BEAMNO, ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME, ")

            .Append("  isnull (B.ADDRESS1,'') +','+  isnull (B.ADDRESS2,'') +','+  isnull (B.ADDRESS3,'')   AS PARTYADDRESS, ")
            .Append(" B.PHONE+','+B.MOBILE AS MOBILENO, ")
            .Append(" LTRIM(B.PHONE+'    '+B.MOBILE) AS PHONENO, ")
            .Append(" LTRIM(B.GSTIN) AS ACCOUNTTINNO,B.AADHARNO AS PartyAddhar,")

            .Append(" F.Design_Name AS DESIGNNO, G.SHADE, ")
            .Append(" J.CITYNAME  +'-'+ J.PINCODE AS ACCOUNTCITYNAME,E.ITENNAME AS ITEMNAME ")
            .Append(",E.HSNCODE ")
            .Append(",L.StateName AS STATE ")
            .Append(",A.Proc_BeamNo AS BEAMNO ")
            .Append(",1 AS SEND")



            If txt_print_order_by.Text = "ITEM" Then
                .Append("   ,E.ITENNAME AS TAXTYPE ")
            ElseIf txt_print_order_by.Text = "BEAM" Then
                '.Append("   A.BEAMNO AS ORDER_BY ")
                .Append("   ,A.Proc_BeamNo AS TAXTYPE ")

            ElseIf txt_print_order_by.Text = "SNO" Then
                .Append("   ,'' AS TAXTYPE ")

            ElseIf txt_print_order_by.Text = "FLAG" Then
                .Append("  ,A.FLAG AS TAXTYPE ")

            ElseIf txt_print_order_by.Text = "SHADE" Then
                .Append("   ,G.SHADE AS TAXTYPE ")
            End If

            .Append(" ,N.ACCOUNTNAME AS FACTORYNAME ")
            .Append(" ,isnull (N.ADDRESS1,'') +','+  isnull (N.ADDRESS2,'') +','+  isnull (N.ADDRESS3,'')   AS PROCESSCODE ")
            .Append(" ,N.PHONE+','+N.MOBILE AS FACTORYCODE ")
            .Append(" ,LTRIM(N.GSTIN) AS INS_COMP_NAME ")
            .Append(" ,M.CITYNAME  +'-'+ M.PINCODE AS LRTHROUGH ")
            .Append(" ,A.OP4 AS SNO1") 'BALENO
            .Append(" ,A.OP5 AS LrNo") 'LRNO
            .Append(" ,A.OP12 AS T_PCS")
            .Append(" ,A.OP11 AS CONES")
            .Append(" ,A.OP13 AS GR")
            .Append(" ,A.OP14 AS GRONAC")
            .Append(" ,A.DPR_RCPT_MTR AS RD")
            .Append(" ,A.GMTR")
            .Append(" ,O.fabric_GroupName AS TERM1 ")
            .Append(" ,E.ITENNAME AS TERM2 ")
            .Append(" ,A.OP8 AS SHADENO ")
            .Append(" ,A.Grey_Fold_Pcs_ID AS RATEON ")
            .Append(" ,A.op15 AS RATE ")

            '.Append(" ,A.op15 * A.PMTR  AS GROSSAMOUNT ") ' grey value
            '.Append(" ,IIF(A.OP19>0,((A.OP16-(A.op16*A.OP19/100)) *A.PMTR),A.op16 * A.PMTR )  AS AMOUNTADD") ' job value
            '.Append(" ,IIF(A.OP19>0,((((A.OP16-(A.op16*A.OP19/100))*A.PMTR)+(A.op15 * A.PMTR)) *5/100),  ((A.op16 * A.PMTR)+ (A.op15 * A.PMTR)) *5/100 )  AS IGSTAMT") ' igst amt



            .Append(" ,IIF(A.Grey_Fold_Pcs_ID = 'PCS', A.op15 * A.DPR_RCPT_MTR, A.op15 * A.PMTR) AS GROSSAMOUNT ")

            ' AMOUNTADD WITH PCS CONDITION
            .Append(" ,IIF(A.Grey_Fold_Pcs_ID = 'PCS', ")
            .Append("        IIF(A.OP19 > 0, (A.OP16 - (A.OP16 * A.OP19 / 100)) * A.DPR_RCPT_MTR, A.OP16 * A.DPR_RCPT_MTR), ")
            .Append("        IIF(A.OP19 > 0, (A.OP16 - (A.OP16 * A.OP19 / 100)) * A.PMTR, A.OP16 * A.PMTR) ")
            .Append(" ) AS AMOUNTADD ")

            ' IGSTAMT WITH PCS CONDITION
            .Append(" ,IIF(A.Grey_Fold_Pcs_ID = 'PCS', ")
            .Append("        IIF(A.OP19 > 0, (((A.OP16 - (A.OP16 * A.OP19 / 100)) * A.DPR_RCPT_MTR) + (A.op15 * A.DPR_RCPT_MTR)) * 5/100, ")
            .Append("                         ((A.OP16 * A.DPR_RCPT_MTR) + (A.op15 * A.DPR_RCPT_MTR)) * 5/100), ")
            .Append("        IIF(A.OP19 > 0, (((A.OP16 - (A.OP16 * A.OP19 / 100)) * A.PMTR) + (A.op15 * A.PMTR)) * 5/100, ")
            .Append("                         ((A.OP16 * A.PMTR) + (A.op15 * A.PMTR)) * 5/100) ")
            .Append(" ) AS IGSTAMT ")



            .Append(" ,IIF(A.OP9='0000-000000001',LTRIM(B.ACCOUNTNAME),P.AC_NAME) AS ACOFNAME ")
            .Append(" ,IIF(A.OP9='0000-000000001',LTRIM(J.CITYNAME),R.CITYNAME) AS ACOFCITYNAME ")
            .Append(" ,IIF(A.OP9='0000-000000001',isnull (B.ADDRESS1,'') +','+ isnull (B.ADDRESS2,'') +','+ isnull (B.ADDRESS3,''),isnull (P.ADD1,'')+','+ isnull (P.ADD2,'') +','+isnull (P.ADD3,'')) AS ACOFADDRESS ")
            .Append(" ,IIF(A.OP9='0000-000000001',LTRIM(B.GSTIN),P.GSTIN) AS ACOFTINNO ")
            .Append(" ,IIF(P.GSTIN<>'',P.GSTIN,B.GSTIN) AS TINNO ")
            .Append(" ,(P.PINCODE ) AS LABEL_LINE1_3")
            .Append(" ,Q.TRANSPORTNAME ")
            .Append(" ,Q.GSTIN AS TRANSPORTGSTIN,Q.GSTIN AS ADJBOOKVNO ")
            .Append(" ,a.Process_OT1 as FINREMARK ")
            .Append(" ,a.Process_OT2 as H_BILLNO ")
            .Append(" ,S.RemarkName AS LIA_TYPE   ")
            .Append(" ,a.PROCESS_OT4 as Y_LOTNO   ")
            .Append(" ,0.00 AS day1   ")
            .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A ")
            .Append(" Left JOIN Trn_Rayon_GreyDesp_Process K  ON A.GREY_DESP_PCS_ID=K.GREY_DESP_PCS_ID ")
            .Append(" LEFT JOIN  MstMasterAccount AS B ON A.PROCESSCODE=B.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MSTFABRICITEM AS E ON A.FABRIC_ITEMCODE=E.ID ")
            .Append(" LEFT JOIN  Mst_Fabric_Design AS F ON A.FABRIC_DESIGNCODE=F.Design_code  ")
            .Append(" LEFT JOIN  Mst_Fabric_Shade AS G ON A.FABRIC_SHADECODE=G.ID ")
            .Append(" LEFT JOIN  MSTCITY J ON B.CITYCODE=J.CITYCODE  ")
            .Append(" LEFT JOIN  MstState AS L ON J.STATEID=L.STATEID ")
            .Append(" LEFT JOIN  MstMasterAccount AS N ON K.FACTORYCODE=N.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MSTCITY M ON N.CITYCODE=M.CITYCODE  ")
            .Append(" LEFT JOIN MstFabricGroup AS O ON  A.ProcessCode_Transfer=O.ID  ")
            .Append(" LEFT JOIN  Mst_Acof_Supply AS P ON A.OP9=P.ID")
            .Append(" LEFT JOIN  MstTransport AS Q ON A.OP10=Q.ID")
            .Append(" LEFT JOIN MSTCITY AS R ON  P.CITY_CODE=R.CITYCODE ")
            .Append(" LEFT JOIN MstRemark AS S ON  A.Process_OT3=S.RemarkCode ")

            .Append(" WHERE 1=1 ")

            .Append(" AND A.BOOKCODE='" & Book_Coode & "' ")
            .Append(Filter_Condition)
            .Append(Order_Acc_To)
        End With
        Return _strQuery.ToString
    End Function




#End Region
End Class