Imports System.Text
Imports DevExpress.Xpo.DB.DataStoreLongrunnersWatch

Friend Class Rayon_StockInOutRegister


    Private obj_Party_Selection As New Multi_Selection_Master

    Public DT_FOM As String = ""
    Public DT_TO As String = ""
    Public GREY_DT_FOM As String = ""
    Public GREY_DT_TO As String = ""
    Dim SELECTION_BUTTON As String = ""
    Dim Filter_Condition_Date_Vno As String = ""
    Dim Filter_Condition_Beam As String = ""
    Dim Filter_Condition_Quality As String = ""
    Dim LMTypeCode As String = ""
    Dim Filter_Condition_Party As String = ""
    Dim Filter_Condition_Process As String = ""
    Dim _StrinFilterBeamWise As String = ""
    Dim Comp_Proc_Shk_By As String = ""
    Dim Filter_Condition_Design As String = ""
    Dim Filter_Condition_Shade As String = ""
    Dim Filter_BookVno_Str As String = ""
    Dim Filter_LotWise As String = ""
    Dim Date_Range As String = ""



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
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            Main_MDI_Frm.RestoreMenuFocus(Me.Tag, Main_MDI_Frm.MenuStrip1)
        End If
    End Sub

    Private Sub Rayon_StockInOutRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Location = New Point(0, 0)
        Date_frm.Text = Main_MDI_Frm.FINE_YEAR_START.Text
        Date_to.Text = obj_Party_Selection.GetFinancaleYearDate("")
    End Sub
    Private Sub Process_FoldingRegister_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            But_ok.Focus()
            But_ok.Select()
        ElseIf e.KeyCode = Keys.Escape Then
            If Date_frm.Enabled = False Then
                _CloseFrom()
            Else
                TEXT_DISABLE()
            End If
        End If
    End Sub

    Private Sub _CloseFrom()
        Me.Close()
        Me.Dispose(True)
        LEDGER_ENTER_DISPLAY_FROM = ""
    End Sub

#End Region

#Region "BUTTON Click Event"

    Private Sub TEXT_ENABLED()
        Date_frm.Enabled = True
        Date_to.Enabled = True
        But_ok.Enabled = True
        Txt_MarkaShow.Enabled = True
        TxtViewShadeNo.Enabled = True
        Date_frm.Focus()
        Date_frm.SelectAll()
    End Sub

    Private Sub TEXT_DISABLE()

        If SELECTION_BUTTON = "Party Wise+Item Wise" Then
            Cmd_PartyWise.Focus()
        ElseIf SELECTION_BUTTON = "Party+Lot Wise" Then
            Cmd_Party_LotWise.Focus()
        End If

        Date_frm.Enabled = False
        Date_to.Enabled = False
        But_ok.Enabled = False
        TxtViewShadeNo.Enabled = False
        Txt_MarkaShow.Enabled = False

    End Sub

    Private Sub Cmd_DateWise_Click(sender As Object, e As EventArgs) Handles Cmd_PartyWise.Click
        SELECTION_BUTTON = "Party Wise+Item Wise"
        TEXT_ENABLED()
    End Sub
    Private Sub Cmd_Party_LotWise_Click(sender As Object, e As EventArgs) Handles Cmd_Party_LotWise.Click
        SELECTION_BUTTON = "Party+Lot Wise"
        TEXT_ENABLED()
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
        _CloseFrom()
    End Sub
    Private Sub btnClose_KeyPress(sender As Object, e As KeyPressEventArgs)
        If e.KeyChar = Chr(27) Then
            _CloseFrom()
        End If
    End Sub

#End Region
    Private Sub But_ok_Click(sender As Object, e As EventArgs) Handles But_ok.Click


        Generate_Date_For_DataBase(Date_frm)
        Generate_Date_For_DataBase(Date_to)




        _StrinFilterBeamWise = ""
        Filter_LotWise = ""
        Filter_Condition_Process = ""
        Dim _FilterItemcode As String = ""

        Filter_Condition_Date_Vno = " AND (A.CHALLANDATE>='" & Date_frm.Date_for_Database & "' AND A.CHALLANDATE<='" & Date_to.Date_for_Database & "')"
        Dim _FilterOrderBy As String = ""



        If SELECTION_BUTTON = "Party Wise+Item Wise" Then
            REPORT_RPT_FILE_NAME = "RayonStockInOut_1"
            obj_Party_Selection.Invoice_Party_Selection()
            If MULTY_SELECTION_COLOUM_3_DATA = "" Then
                TEXT_DISABLE()
                Exit Sub
            Else
                Filter_Condition_Process = " AND A.PROCESSCODE  ='" & MULTY_SELECTION_COLOUM_3_DATA & "'"
                If Txt_MarkaShow.Text = "NO" Then
                    obj_Party_Selection.MULTY_ITEM_SELECTION()
                Else
                    Dim _FilterMillcode As String = " AND ( A.OP7='" & MULTY_SELECTION_COLOUM_3_DATA & "'  OR A.ID='0000-000000001' )"
                    obj_Party_Selection.MillWiseQualitySelection(_FilterMillcode, "MULTY")
                End If
                If MULTY_SELECTION_COLOUM_3_DATA = "" Then
                    TEXT_DISABLE()
                    Exit Sub
                Else
                    _FilterItemcode = " AND A.FABRIC_ITEMCODE  IN " & MULTY_SELECTION_COLOUM_3_DATA
                    _GetQuery(Filter_Condition_Process, _FilterItemcode, "", "")
                End If
            End If
        ElseIf SELECTION_BUTTON = "Party+Lot Wise" Then
            REPORT_RPT_FILE_NAME = "RayonStockInOut_2"
            TxtViewShadeNo.Text = "YES"

            Dim _FilterMillcode As String = ""
            obj_Party_Selection.Invoice_Party_Selection()
            If MULTY_SELECTION_COLOUM_3_DATA = "" Then
                TEXT_DISABLE()
                Exit Sub
            Else
                Dim LotWiseFilter As String = ""
                Dim ProcessFilter As String = MULTY_SELECTION_COLOUM_3_DATA
                Filter_Condition_Process = " AND A.PROCESSCODE  ='" & MULTY_SELECTION_COLOUM_3_DATA & "'"
                If MULTY_SELECTION_COLOUM_3_DATA = "" Then
                    TEXT_DISABLE()
                    Exit Sub
                Else
                    If Txt_MarkaShow.Text = "NO" Then
                        obj_Party_Selection.MULTY_ITEM_SELECTION()
                    Else
                        _FilterMillcode = " AND ( A.OP7='" & ProcessFilter & "'  OR A.ID='0000-000000001' )"
                        obj_Party_Selection.MillWiseQualitySelection(_FilterMillcode, "MULTY")
                    End If

                    If MULTY_SELECTION_COLOUM_3_DATA = "" Then
                        TEXT_DISABLE()
                        Exit Sub
                    Else
                        Dim _filterItem As String = MULTY_SELECTION_COLOUM_3_DATA
                        _PartyWiseLotIn(Filter_Condition_Process)
                        LotWiseFilter = MULTY_SELECTION_COLOUM_3_DATA

                        _FilterItemcode = " AND A.FABRIC_ITEMCODE  IN " & _filterItem
                        Dim _FilterFirst = " AND A.BEAMNO  IN " & LotWiseFilter
                        Dim _FilterSecond = " AND A.PROC_BEAMNO  IN " & LotWiseFilter
                        _GetQuery(Filter_Condition_Process, _FilterItemcode, _FilterFirst, _FilterSecond)
                    End If
                End If
            End If
        End If


        TEXT_DISABLE()
    End Sub

    Private Sub _GetQuery(ByVal _ACCOUNTCODE As String, ByVal _ItmCode As String, ByVal FilterStrFirst As String, ByVal FilterStrSecond As String)
        Try
            Dim _OpDate As String = ""

            Dim inputDate As DateTime
            If DateTime.TryParse(Date_frm.Text, inputDate) Then
                Dim previousDate As DateTime = inputDate.AddDays(-1)
                _OpDate = previousDate.ToString("yyyy-MM-dd")

            End If

            Dim _strQuery As New StringBuilder
            With _strQuery
                .Append(" SELECT ")
                .Append(" Z.PACK_SLIP_NO ") 'DisChallanNo
                .Append(" ,Z.F_PACK_SLIP_DATE ") 'DisChallanDate
                '.Append(" ,Z.CASENO") 'BALENO
                If TxtViewShadeNo.Text = "YES" Then
                    .Append(" ,Z.LIA_TYPE") 'DIPSPLRNO
                    .Append(" ,Z.TAXTYPE") 'LotNo
                End If

                .Append(" ,SUM(Z.T_PCS) AS T_PCS ") 'DispThan
                .Append(" ,sum (Z.PMTR) as PMTR ") 'DispMtr
                .Append(" ,Z.BILLNO  ")
                .Append(" ,Z.VAT  ")
                .Append(" ,Z.DISPCHALLANBOOKVNO  ")
                .Append(" ,Z.DESPDATE  ")
                .Append(" ,Z.ENTRYNO ") 'RecEntryNo
                .Append(" ,Z.CHALLANNO  ") 'RecChallanNo
                .Append(" ,CASE WHEN ISNULL(Z.CHALLANNO, '') <> '' THEN FORMAT(Z.CHALLANDATE, 'dd/MM/yyyy') ELSE '' END AS F_OFFERDATE") 'RecChallanDate
                .Append(" ,Z.LotNo") 'LotNo

                .Append(" ,Z.LrNo") 'LrNo
                .Append(" ,SUM (Z.PCS) AS PCS ") 'GreyThan
                .Append(" ,SUM(Z.GMTR) AS GMTR  ") 'GreyMtr
                .Append(" ,SUM(Z.SHK_MTR) AS SHK_MTR  ")
                .Append(" ,SUM(Z.PACKING_CHG) AS PACKING_CHG  ")
                .Append(" ,Z.PROCESSCODE  ")
                .Append(" ,Z.FABRIC_ITEMCODE  ")
                .Append(" ,Z.CHALLANDATE AS GREYCHALLANDATE  ")
                .Append(" ,B.ACCOUNTNAME AS ACCOUNTNAME") 'Party
                .Append(" ,E.ITENNAME as ITEMNAME") 'PartyMarka
                .Append(" ,N.fabric_GroupName AS  ITEMGROUPID") 'QualityName

                .Append(" FROM ( ")
                .Append("  SELECT  ")
                .Append(" 0 AS DisEntryNo ") 'DisEntryNo
                .Append(" ,'' AS PACK_SLIP_NO ") 'DisChallanNo
                .Append(" ,'' AS F_PACK_SLIP_DATE ") 'DisChallanDate
                .Append(" ,'' AS LOOMTYPENAME") 'DispLotNo
                .Append(" ,'' AS CASENO") 'BALENO
                .Append(" ,'' AS LIA_TYPE") 'DIPSPLRNO
                .Append(" ,'' AS BILLNO") 'BILLNO
                .Append(" ,'' AS DESITEMNAME")
                .Append(" ,'' AS DESPGroupName")
                .Append(" ,0.00 AS T_PCS ") 'DispThan
                .Append(" ,0.00 AS PMTR ") 'DispMtr
                .Append(" ,0.00 AS SHK_MTR ") 'ShkMtr
                .Append(" ,0.00 AS PACKING_CHG ") 'FoldShkMtr
                .Append(" ,0.00 AS VAT ") 'FoldShkPer
                .Append(" ,0.00 AS SEND ") 'FOLDMTR
                .Append(" ,0.00 AS RD ") '_TotGreyMtr
                .Append(" ,0.00 AS CD ") '_TotFinishMtr
                .Append(" ,'' AS DISPCHALLANBOOKVNO  ")
                .Append(" ,'' AS DESPDATE  ")
                .Append(" , A.ENTRYNO ") 'RecEntryNo
                .Append(" ,A.CHALLANNO  ") 'RecChallanNo
                .Append(" ,A.CHALLANDATE ") 'RecChallanDate
                .Append(" ,A.BEAMNO AS LotNo") 'LotNo
                .Append(" ,A.OP3 AS LrNo") 'LrNo
                .Append(" ,A.PICK  PCS ") 'GreyThan
                .Append(" ,A.GMTR  ") 'GreyMtr
                .Append(" ,a.PROCESSCODE  ")
                .Append(" ,a.FABRIC_ITEMCODE  ")
                .Append(" ,a.GREY_DESP_PCS_ID  ")
                .Append(" ,'IN' AS  EntryType   ")
                .Append(" ,A.BEAMNO AS  TAXTYPE   ")
                .Append(" FROM Trn_Rayon_GreyDesp_Process AS A  ")
                .Append(" WHERE 1=1 ")
                .Append(Filter_Condition_Date_Vno)
                .Append(_ItmCode)
                .Append(FilterStrFirst)
                .Append(_ACCOUNTCODE)
                .Append("union all")
                .Append("   Select ")
                .Append(" 0 AS DisEntryNo ") 'DisEntryNo
                .Append(" ,'' AS PACK_SLIP_NO ") 'DisChallanNo
                .Append(" ,'' AS F_PACK_SLIP_DATE ") 'DisChallanDate
                .Append(" ,'' AS LOOMTYPENAME") 'DispLotNo
                .Append(" ,'' AS CASENO") 'BALENO
                .Append(" ,'' AS LIA_TYPE") 'DIPSPLRNO
                .Append(" ,'' AS BILLNO") 'BILLNO
                .Append(" ,'' AS DESITEMNAME")
                .Append(" ,'' AS DESPGroupName")
                .Append(" ,0.00 AS T_PCS ") 'DispThan
                .Append(" ,0.00 AS PMTR ") 'DispMtr
                .Append(" ,0.00 AS SHK_MTR ") 'ShkMtr
                .Append(" ,0.00 AS PACKING_CHG ") 'FoldShkMtr
                .Append(" ,0.00 AS VAT ") 'FoldShkPer
                .Append(" ,0.00 AS SEND ") 'FOLDMTR
                .Append(" ,0.00 AS RD ") '_TotGreyMtr
                .Append(" ,0.00 AS CD ") '_TotFinishMtr
                .Append(" ,'' AS DISPCHALLANBOOKVNO  ")
                .Append(" ,'' AS DESPDATE  ")
                .Append(" , 0 As ENTRYNO  ")
                .Append("  ,'Opening' AS CHALLANNO   ")
                .Append(" ,'" & _OpDate & "' AS CHALLANDATE  ")
                .Append("  ,'' AS LotNo ")
                .Append(" ,'' AS LrNo ")
                .Append("  ,sum(A.PICK)  PCS  ")
                .Append("  ,sum(A.GMTR) as GMTR")
                .Append("  ,a.PROCESSCODE   ")
                .Append("  ,a.FABRIC_ITEMCODE   ")
                .Append("  ,'' as GREY_DESP_PCS_ID  ")
                .Append(" ,'OPENING' AS  EntryType   ")
                .Append(" ,'' AS  TAXTYPE   ")
                .Append("  From Trn_Rayon_GreyDesp_Process As A")
                .Append("  Where 1 = 1")
                .Append("  And A.CHALLANDATE < '" & Date_frm.Date_for_Database & "'  ")
                .Append(FilterStrFirst)
                .Append(_ItmCode)
                .Append(_ACCOUNTCODE)
                .Append("  GROUP BY ")
                .Append("   a.PROCESSCODE ")
                .Append("  ,a.FABRIC_ITEMCODE   ")
                .Append(" UNION ALL ")
                .Append(" SELECT ")
                .Append("  A.ENTRYNO  AS DisEntryNo ")
                .Append(" ,A.CHALLANNO  AS PACK_SLIP_NO ")
                .Append(" ,format(A.CHALLANDATE,'dd/MM/yyyy')  AS F_PACK_SLIP_DATE ")
                .Append(" ,A.PROC_BEAMNO AS LOOMTYPENAME")
                .Append(" ,A.OP4 AS CASENO ")
                .Append(" ,A.OP8 AS LIA_TYPE ")
                .Append(" ,'' AS BILLNO ")
                .Append(" ,'' AS DESITEMNAME")
                .Append(" ,'' AS DESPGroupName")
                .Append(" ,SUM(A.DPR_RCPT_MTR)  AS T_PCS ")
                .Append(" ,SUM(A.PMTR) AS PMTR ")
                .Append(" ,SUM(A.SHK_MTR) AS SHK_MTR ")
                .Append(" ,SUM(A.OP14) AS PACKING_CHG ")
                .Append(" ,avg(A.OP13) as VAT ")
                .Append(" ,SUM(A.PMTR) AS SEND ")
                .Append(" ,0.00 AS RD ") '_TotGreyMtr
                .Append(" ,0.00 AS CD ") '_TotFinishMtr
                .Append(" ,A.BOOKVNO AS DISPCHALLANBOOKVNO ")
                .Append(" ,A.CHALLANDATE AS DESPDATE")
                .Append(" ,0 AS ENTRYNO ") 'RecEntryNo
                .Append(" ,'' AS CHALLANNO  ") 'RecChallanNo
                .Append(" ,GETDATE() AS CHALLANDATE ") 'RecChallanDate
                .Append(" ,'' AS LotNo") 'LotNo
                .Append(" ,'' AS LrNo") 'LrNo
                .Append(" ,0.00 AS PCS ") 'GreyThan
                .Append(" ,0.00 AS GMTR  ") 'GreyMtr
                .Append(" ,A.PROCESSCODE  ")
                .Append(" ,a.FABRIC_ITEMCODE  ")
                .Append(" ,''AS GREY_DESP_PCS_ID  ")
                .Append(" ,'OUT' AS  EntryType   ")
                .Append(" ,a.PROC_BEAMNO AS TAXTYPE") 'LotNo
                .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A  ")
                .Append(" WHERE 1=1 ")
                .Append(Filter_Condition_Date_Vno)
                .Append(FilterStrSecond)
                .Append(_ItmCode)
                .Append(_ACCOUNTCODE)
                .Append(" GROUP BY  ")
                .Append("  A.ENTRYNO   ")
                .Append(" ,A.CHALLANNO   ")
                .Append(" ,A.CHALLANDATE  ")
                .Append(" ,A.PROC_BEAMNO ")
                .Append(" ,A.PROCESSCODE ")
                .Append(" ,A.FABRIC_ITEMCODE ")
                .Append(" ,A.OP4 ")
                .Append(" ,A.OP8")
                .Append(" ,A.PROC_BEAMNO")
                .Append(" ,A.GREY_DESP_PCS_ID")
                .Append(" ,A.BOOKVNO")
                .Append(" ) AS Z ")
                .Append(" Left Join MstMasterAccount AS B ON Z.PROCESSCODE=B.ACCOUNTCODE  ")
                .Append(" Left Join MSTFABRICITEM AS E ON  Z.FABRIC_ITEMCODE=E.ID  ")
                .Append(" Left JOIN MstFabricGroup AS N  ON E.GROUPID=N.ID")
                .Append(" GROUP BY  ")
                .Append(" Z.PACK_SLIP_NO ") 'DisChallanNo
                .Append(" ,Z.F_PACK_SLIP_DATE ") 'DisChallanDate

                If TxtViewShadeNo.Text = "YES" Then
                    .Append(" ,Z.LIA_TYPE") 'DIPSPLRNO
                    .Append(" ,Z.TAXTYPE  ")
                End If

                .Append(" ,Z.BILLNO  ")
                .Append(" ,Z.DESPDATE  ")
                .Append(" ,Z.ENTRYNO ") 'RecEntryNo
                .Append(" ,Z.CHALLANNO  ") 'RecChallanNo
                .Append(" ,Z.CHALLANDATE ") 'RecChallanDate
                .Append(" ,B.ACCOUNTNAME ") 'Party
                .Append(" ,E.ITENNAME") 'PartyMarka
                .Append(" ,N.fabric_GroupName") 'QualityName
                .Append(" ,Z.LotNo") 'LotNo
                .Append(" ,Z.LrNo") 'LrNo
                .Append(" ,Z.PROCESSCODE  ")
                .Append(" ,Z.FABRIC_ITEMCODE  ")
                .Append(" ,Z.DISPCHALLANBOOKVNO  ")
                .Append(" ,Z.VAT  ")

                '.Append(" ,Z.EntryType  ")
                .Append(" ORDER BY  Z.CHALLANDATE,Z.DESPDATE , B.ACCOUNTNAME,E.ITENNAME ")
            End With
            sqL = _strQuery.ToString
            sql_connect_slect()
            Dim _GreyInTbl As New DataTable
            _GreyInTbl = DefaltSoftTable.Copy


            If _GreyInTbl.Rows.Count = 0 Then
                MsgBox("No Record Found !", MsgBoxStyle.Information, "Soft-Tex PRO")
                TEXT_DISABLE()
                Exit Sub
            End If

            rptDS = New Report_set
            rptDS.Tables("rptTable").Clear()


            sqL = "SELECT  BILLNO,CHALLANBOOKVNO FROM TRNINVOICEDETAIL WHERE CHALLANBOOKVNO > '' "
            sql_connect_slect()
            Dim CommMap As New Dictionary(Of String, String)

            If DefaltSoftTable.Rows.Count > 0 Then
                For Each row As DataRow In DefaltSoftTable.Rows
                    Dim CHALLANBOOKVNO As String = row("CHALLANBOOKVNO").ToString()
                    Dim BILLNO As String = row("BILLNO").ToString()

                    If Not CommMap.ContainsKey(CHALLANBOOKVNO) Then
                        CommMap.Add(CHALLANBOOKVNO, BILLNO)
                    End If
                Next
            End If



            For Each dr As DataRow In _GreyInTbl.Select()

                Dim oldBookVno As String = dr("DISPCHALLANBOOKVNO").ToString()
                If CommMap.ContainsKey(oldBookVno) Then
                    dr("BILLNO") = CommMap(oldBookVno)
                Else
                    dr("BILLNO") = ""
                End If

                rptDS.Tables("rptTable").ImportRow(dr)
            Next


            Dim RptTitle As String = "Gray In Out Register : " & SELECTION_BUTTON
            Dim strDateRange As String = (Date_frm.Text + " To " + Date_to.Text)
            obj_Party_Selection.DirectReportUsePrint(RptTitle, strDateRange)
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub

    Private Sub _PartyWiseLotIn(ByVal _AccountCode As String)


        Dim _strQuery As New StringBuilder
        With _strQuery
            .Append(" SELECT ")
            .Append(" A.BEAMNO AS LotNo") 'LotNo
            .Append(" ,'' as Remark")
            .Append(" ,A.BEAMNO")
            .Append(" ,A.BEAMNO")
            .Append(" ,A.BEAMNO")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A  ")
            .Append(" WHERE 1=1 ")
            .Append(" AND A.BEAMNO >'' ")
            .Append(_AccountCode)
            .Append("GROUP BY A.BEAMNO ")
            .Append("ORDER BY A.BEAMNO ")
        End With
        sqL = _strQuery.ToString
        obj_Party_Selection.Multy_List_Load_Data()

    End Sub
End Class