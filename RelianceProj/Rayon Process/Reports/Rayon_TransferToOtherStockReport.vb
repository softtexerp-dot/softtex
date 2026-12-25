Imports System.Text
Imports DevExpress.XtraGrid

Public Class Rayon_TransferToOtherStockReport
    Dim _StockDisplayBy As String = ""
    Dim _AcyiveEditMode As Boolean = False
    Dim _AllStkTbl As DataTable
    Private Display_Stage_No As Integer = 0
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            Main_MDI_Frm.RestoreMenuFocus(Me.Tag, Main_MDI_Frm.MenuStrip1)
        End If
    End Sub
    Private Sub Rayon_TransferToOtherStockReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Location = New Point(0, 0)
        txt_Date_To.Text = CDate(Date.Now).ToString("dd/MM/yyyy")



        GridControl1.Width = Me.Width - 20
        GridControl1.Height = 598
        GridControl1.Location = New Point(0, 40)



        Secondstage.Width = GridControl1.Width
        Secondstage.Height = GridControl1.Height
        Secondstage.Location = New Point(0, 40)


        btnView.Focus()
    End Sub

    Private Sub Rayon_TransferToOtherStockReport_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            If Display_Stage_No = 1 Or Display_Stage_No = 0 Then
                Me.Close()
                Me.Dispose(True)
                LEDGER_ENTER_DISPLAY_FROM = ""
            ElseIf Display_Stage_No = 2 Then
                GridControl1.Visible = True
                Secondstage.Visible = False
                Display_Stage_No = 1
                'Display_Stage_No = 21
                GridControl1.Focus()
                GridControl1.Select()
            End If

        End If
    End Sub
    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Btn_View.Click
    '    _AcyiveEditMode = False
    '    FirstStage.OptionsBehavior.Editable = False

    '    Generate_Date_For_DataBase(txt_Date_To)

    '    Wait_Window_Show(Me, "Stock Generate Please Wait...")
    '    Display_Stage_No = 1
    '    _accountloadquery()

    '    GridControl1.Visible = True
    '    Secondstage.Visible = False
    '    Wait_Window_Hide()

    'End Sub

    Private Sub _accountloadquery()


        _FirstDetailQuery()

        If _AllStkTbl.Rows.Count = 0 Then
            MsgBox("No Record Found !", MsgBoxStyle.Information, "Soft-Tex PRO")
            Exit Sub
        Else

            'Dim _TmpTbl As New DataTable
            'Dim query_2 = From row In _AllStkTbl
            '              Order By row.Field(Of String)("Party Name")
            '              Group row By
            'ACCOUNTCODE = row.Field(Of String)("ACCOUNTCODE"),
            'PartyName = row.Field(Of String)("Party Name")
            'Into AgentNameGroup = Group
            '              Select New With
            '{
            'Key ACCOUNTCODE, PartyName,
            '.Pcs = AgentNameGroup.Sum(Function(r) CDec(r("PCS"))),
            '.GreyMtr = AgentNameGroup.Sum(Function(r) CDec(r("Grey Mtr"))),
            '.DynPlanMtr = AgentNameGroup.Sum(Function(r) CDec(r("Dyn Plan Mtr"))),
            '.FinishMtr = AgentNameGroup.Sum(Function(r) CDec(r("Finish Mtr"))),
            '.Balance = AgentNameGroup.Sum(Function(r) CDec(r("Balance"))),
            '.StkValue = AgentNameGroup.Sum(Function(r) CDec(r("Stk Value")))
            '}
            '_TmpTbl = LINQToDataTable(query_2)


            For Each dr As DataRow In _AllStkTbl.Select

                Dim _GreyMtr As String = Format(dr("RecThan"), "0.00")
                dr("RecThan") = _GreyMtr

                Dim _DynPlanMtr As String = Format(dr("RecMtr"), "0.00")
                dr("RecMtr") = _DynPlanMtr

                Dim _FinishMtr As String = Format(dr("DispatchThan"), "0.00")
                dr("DispatchThan") = _FinishMtr

                Dim _Balance As String = Format(dr("DispatchMtr"), "0.00")
                dr("DispatchMtr") = _Balance

                Dim _StkValue As String = Format(dr("BalanceThan"), "0.00")
                dr("BalanceThan") = _StkValue
                Dim _pcs As String = Format(dr("BalanceMtr"), "0.00")
                dr("BalanceMtr") = _pcs


                If Val(dr("RecThan")) = 0 Then dr("RecThan") = DBNull.Value
                If Val(dr("RecMtr")) = 0 Then dr("RecMtr") = DBNull.Value
                If Val(dr("DispatchThan")) = 0 Then dr("DispatchThan") = DBNull.Value
                If Val(dr("DispatchMtr")) = 0 Then dr("DispatchMtr") = DBNull.Value
                If Val(dr("BalanceThan")) = 0 Then dr("BalanceThan") = DBNull.Value
                If Val(dr("BalanceMtr")) = 0 Then dr("BalanceMtr") = DBNull.Value
            Next

            FirstStage.Columns.Clear()
            GridControl1.DataSource = _AllStkTbl


#Region "Grid Colum Auto Adject Grid Size Wise"
            FirstStage.Appearance.Row.Font = New Font("Tahoma", 9, FontStyle.Bold)
            FirstStage.Appearance.HeaderPanel.Font = New Font("Tahoma", 9, FontStyle.Bold)
            FirstStage.RowHeight = 25

            FirstStage.GroupRowHeight = 30
            FirstStage.OptionsView.ColumnAutoWidth = False
            'FirstStage.BestFitColumns()

            ' Step 3: Calculate total best-fit width for only visible columns
            Dim totalBestWidth As Integer = 0
            Dim visibleCols As New List(Of DevExpress.XtraGrid.Columns.GridColumn)

            For Each col In FirstStage.Columns
                col.AppearanceHeader.BackColor = Color.Khaki
                col.AppearanceHeader.BackColor2 = Color.Khaki
                col.AppearanceHeader.Options.UseForeColor = True
                col.AppearanceHeader.Options.UseBackColor = True

                If col.Visible Then
                    totalBestWidth += col.Width
                    visibleCols.Add(col)
                End If
            Next

            ' Step 4: Available width (adjusted for scrollbar/indicator)
            Dim usableWidth As Integer = GridControl1.ClientSize.Width - FirstStage.IndicatorWidth + 170

            ' Step 5: Resize only visible columns proportionally
            If totalBestWidth > 0 Then
                For Each col In visibleCols
                    col.Width = CInt((col.Width / totalBestWidth) * usableWidth)
                Next
            End If

            For Each col In FirstStage.Columns
                ' Check if column field type is numeric
                If col.ColumnType Is GetType(Integer) OrElse
                       col.ColumnType Is GetType(Decimal) OrElse
                       col.ColumnType Is GetType(Double) OrElse
                       col.ColumnType Is GetType(Single) OrElse
                       col.ColumnType Is GetType(Long) Then
                    ' Align header text to the right
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far

                    ' Optionally: also align cell text to right
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
                End If
            Next
#End Region
            FirstStage.ExpandAllGroups()

            FirstStage.Columns("fabric_ItemCode").Visible = False
            FirstStage.Columns("ACCOUNTCODE").Visible = False
            FirstStage.Columns("GODOWNCODE").Visible = False

            FirstStage.Columns("RecThan").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("RecMtr").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("DispatchThan").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("DispatchMtr").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("BalanceThan").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("BalanceMtr").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far

            FirstStage.Columns("RecThan").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "RecThan", "{0}"))
            FirstStage.Columns("RecMtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "RecMtr", "{0}"))
            FirstStage.Columns("DispatchThan").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DispatchThan", "{0}"))
            FirstStage.Columns("DispatchMtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DispatchMtr", "{0}"))
            FirstStage.Columns("BalanceThan").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BalanceThan", "{0}"))
            FirstStage.Columns("BalanceMtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BalanceMtr", "{0}"))


            AlignGroupSummaryInGroupRow_Firststage(GridControl1, FirstStage)

            'FirstStage.BestFitColumns()
            FirstStage.Focus()
        End If

    End Sub
    Public Sub AlignGroupSummaryInGroupRow_Firststage(ByVal gridControl As DevExpress.XtraGrid.GridControl, ByVal gridView As DevExpress.XtraGrid.Views.Grid.GridView)
        'gridView.Columns(CStr(("PartyName"))).Group()

        'Enable this option to move group footer summaries to group rows under corresponding column headers
        gridView.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.[True]

        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "RecThan", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("RecThan")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "RecMtr", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("RecMtr")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "DispatchThan", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("DispatchThan")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "DispatchMtr", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("DispatchMtr")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "BalanceThan", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("BalanceThan")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "BalanceMtr", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("BalanceMtr")})

        gridView.Appearance.GroupRow.BackColor = gridView.Appearance.GroupRow.BackColor.LightGreen

    End Sub


    Public Function _FirstDetailQuery()

        Dim _strQuery As New StringBuilder
        With _strQuery
            .Append(" SELECT ")
            .Append("  Z.fabric_ItemCode ")
            .Append(" ,Z.GODOWNCODE  ")
            .Append(" ,Z.ACCOUNTCODE  ")
            .Append(" ,A.ACCOUNTNAME  AS ProcessName  ")
            .Append(" ,C.ACCOUNTNAME  AS PartyName  ")
            .Append(" ,B.ITENNAME  as ItemName  ")
            .Append(" ,SUM(Z.DispThan) AS  DispatchThan ")
            .Append(" ,SUM(Z.DispMtr) AS DispatchMtr ")
            .Append(" ,SUM(Z.GreyThan) AS RecThan ")
            .Append(" ,SUM(Z.GreyMtr) AS RecMtr ")
            .Append(" ,SUM(Z.DispThan)-SUM(Z.GreyThan) AS  BalanceThan ")
            .Append(" ,(SUM(Z.DispMtr))-SUM(Z.GreyMtr) AS  BalanceMtr ")
            .Append(" FROM ( ")

            .Append(" SELECT  ")
            .Append(" A.Grey_Desp_Pcs_ID ")
            .Append(" ,A.fabric_ItemCode ")
            .Append(" ,A.Fabric_DesignCode ")
            .Append(" ,A.Fabric_ShadeCode ")
            .Append(" ,A.PICK  AS GREY_Than  ")
            .Append(" ,A.GMTR AS GREY_GMTR  ")
            .Append(" ,0.00  as DispThan ")
            .Append(" ,0.00 as DispMtr  ")
            .Append(" ,a.PICK as GreyThan ")
            .Append(" ,a.GMTR as GreyMtr ")
            .Append(" ,0.00 as ShkMtr  ")
            .Append(" ,a.GODOWNCODE ")
            .Append(" ,a.Accountcode ")
            .Append(" ,A.ProcessCode ")
            .Append(" ,A.Grey_Rate  ")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A ")
            .Append(" WHERE 1=1  ")
            .Append("And A.Bookcode in ('0001-000000901') ")
            .Append(" AND A.ChallanDate <= '" & txt_Date_To.Date_for_Database & "'  ")
            .Append(" UNION ALL ")
            .Append(" SELECT  ")
            .Append(" A.Grey_Desp_Pcs_ID ")
            .Append(" ,A.fabric_ItemCode ")
            .Append(" ,A.Fabric_DesignCode ")
            .Append(" ,A.Fabric_ShadeCode ")
            .Append(" ,0.00 AS GREY_Than  ")
            .Append(" ,0.00 AS GREY_GMTR  ")
            .Append(" ,ISNULL((B.DPR_RCPT_MTR),0) as DispThan ")
            .Append(" ,ISNULL((B.GMTR),0) as DispMtr  ")
            .Append(" ,0.00 as GreyThan ")
            .Append(" ,0.00 as GreyMtr ")
            '.Append(" ,ISNULL((B.PMTR),0) as DispMtr  ")
            .Append(" ,(B.SHK_MTR) AS ShkMtr ")

            .Append(" ,a.GODOWNCODE ")
            .Append(" ,a.Accountcode ")
            .Append(" ,A.ProcessCode ")
            .Append(" ,A.Grey_Rate  ")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A ")
            .Append(" LEFT JOIN Trn_Rayon_FinishRcpt_Process AS B ON ")
            .Append(" (A.Grey_Rcpt_Pcs_ID = B.GREY_DESP_PCS_ID    ) ")
            .Append(" WHERE 1=1  ")
            .Append(" AND B.Bookcode in ('0001-000000900','0001-000000901') ")
            .Append(" AND A.ChallanDate <= '" & txt_Date_To.Date_for_Database & "' ")

            .Append(" ) AS Z  ")
            .Append(" LEFT JOIN MstMasterAccount AS A ON  Z.ProcessCode =A.ACCOUNTCODE ")
            .Append(" LEFT JOIN MstFabricItem AS B ON  Z.fabric_ItemCode =B.ID  ")
            .Append(" LEFT JOIN MstMasterAccount AS C ON  Z.GODOWNCODE =C.ACCOUNTCODE ")
            .Append(" GROUP BY  ")
            .Append(" Z.fabric_ItemCode ")
            .Append(" ,Z.GODOWNCODE ")
            .Append(" ,Z.Accountcode ")
            .Append(" ,A.ACCOUNTNAME  ")
            .Append(" ,C.ACCOUNTNAME  ")
            .Append(" ,B.ITENNAME  ")
            If txt_NilStock.Text = "NO" Then
                .Append(" HAVING SUM(Z.DispThan)-SUM(Z.GreyThan)>0 ")
            End If
            .Append(" ORDER BY  A.ACCOUNTNAME,B.ITENNAME  ")
        End With
        sqL = _strQuery.ToString
        sql_connect_slect()

        _AllStkTbl = DefaltSoftTable.Clone
        _AllStkTbl.Clear()
        _AllStkTbl = DefaltSoftTable.Copy
        Return _AllStkTbl
    End Function
    Private Sub FirstStage_KeyDown(sender As Object, e As KeyEventArgs) Handles FirstStage.KeyDown
        Dim _ItmCode As String = ""

        If e.KeyCode = Keys.Enter Then
            _ItmCode = FirstStage.GetRowCellValue(FirstStage.FocusedRowHandle, "fabric_ItemCode").ToString()
            Dim _ACCOUNTCODE = FirstStage.GetRowCellValue(FirstStage.FocusedRowHandle, "ACCOUNTCODE").ToString()

            Display_Stage_No = 2
            _SecondDisplay(_ItmCode, _ACCOUNTCODE)
            GridControl1.Visible = False

            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub _SecondDisplay(ByVal _ItmCode As String, ByVal _ACCOUNTCODE As String)
        Dim y As String = Mid(Main_MDI_Frm.FINE_YEAR_END.Text, 7) + 1
        Date_Formate1 = y & "-03-31"
        Date_Formate_set()

        Dim _strQuery As New StringBuilder
        With _strQuery
            .Append(" SELECT * FROM (")
            .Append(" SELECT ")
            .Append("  A.ENTRYNO  AS RecEntryNo ")
            .Append(" ,A.CHALLANNO  AS RecChallanNo ")
            .Append(" ,A.CHALLANDATE  AS RecChallanDate ")
            .Append(" ,B.ACCOUNTNAME AS ProcessName")
            .Append(" ,C.ACCOUNTNAME AS Party")
            .Append(" ,E.ITENNAME as PartyMarka")
            .Append(" ,N.fabric_GroupName AS  QualityName")
            .Append(" ,A.BEAMNO AS LotNo")
            .Append(" ,A.OP3 AS LrNo")
            .Append(" ,A.PICK  AS GreyThan ")
            .Append(" ,A.GMTR AS GreyMtr ")
            .Append(" ,0 AS DisEntryNo ")
            .Append(" ,'' AS DisChallanNo ")
            .Append(" ,'' AS DisChallanDate ")
            .Append(" ,'' AS DispLotNo")
            .Append(" ,0.00 AS DispThan ")
            .Append(" ,0.00 AS DispMtr ")
            '.Append(" ,0.00 AS ShkMtr ")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A  ")
            .Append(" Left Join MstMasterAccount AS B ON A.Processcode=B.ACCOUNTCODE   ")
            .Append(" Left Join MstMasterAccount AS C ON A.GODOWNCODE=C.ACCOUNTCODE   ")
            .Append(" Left Join MSTFABRICITEM AS E ON  A.FABRIC_ITEMCODE=E.ID  ")
            .Append(" Left JOIN  MstFabricGroup AS N  ON A.Fabric_Design_no=N.ID")
            .Append(" WHERE 1=1 ")
            .Append(" AND A.FABRIC_ITEMCODE = '" & _ItmCode & "' ")
            .Append(" AND A.FactoryCode = '" & _ACCOUNTCODE & "' ")
            .Append(" AND A.BookCode = '0001-000000901' ")

            .Append(" UNION ALL ")

            .Append(" SELECT ")
            .Append(" 0  AS RecEntryNo ")
            .Append(" ,'' AS RecChallanNo ")
            '.Append(" ,'1900-01-01 00:00:00' AS RecChallanDate ")
            .Append(" ,'" & Date_1 & "' AS RecChallanDate ")
            .Append(" ,'' as ProcessName ")
            .Append(" ,'' AS Party ")
            .Append(" ,'' AS PartyMarka ")
            .Append(" ,'' AS QualityName ")
            .Append(" ,'' AS LotNo ")
            .Append(" ,'' AS LrNo ")
            .Append(" ,0.00 AS GreyThan ")
            .Append(" ,0.00 AS GreyMtr ")
            .Append(" ,A.ENTRYNO  AS DisEntryNo ")
            .Append(" ,A.CHALLANNO  AS DisChallanNo ")
            .Append(" ,A.CHALLANDATE  AS DisChallanDate ")
            .Append(" ,A.PROC_BEAMNO AS DispLotNo")
            .Append(" ,A.DPR_RCPT_MTR  AS DispThan ")
            .Append(" ,A.GMTR AS DispMtr ")
            '.Append(" ,A.SHK_MTR AS ShkMtr ")
            .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A  ")
            .Append(" WHERE 1=1 ")
            .Append(" AND A.FABRIC_ITEMCODE = '" & _ItmCode & "' ")
            .Append(" AND A.ProcessCode = '" & _ACCOUNTCODE & "' ")
            .Append(" AND A.BookCode in ('0001-000000900') ")
            .Append(" ) AS Z ")
            .Append(" ORDER BY Z.RecChallanDate,Z.DisChallanDate")

        End With
        sqL = _strQuery.ToString
        sql_connect_slect()
        Dim _secondTbl As New DataTable
        _secondTbl = DefaltSoftTable.Copy

        If _secondTbl.Rows.Count > 0 Then
            GridView1.Columns.Clear()


            For Each dr As DataRow In _secondTbl.Select
                If dr("RecEntryNo") = 0 Then
                    dr("RecChallanDate") = "1900-01-01 00:00:00"
                End If

                Dim _Value As String = Format(dr("GreyThan"), "0.00")
                dr("GreyThan") = _Value
                _Value = Format(dr("GreyMtr"), "0.00")
                dr("GreyMtr") = _Value
                _Value = Format(dr("DispThan"), "0.00")
                dr("DispThan") = _Value
                _Value = Format(dr("DispMtr"), "0.00")
                dr("DispMtr") = _Value
                '_Value = Format(dr("ShkMtr"), "0.00")
                'dr("ShkMtr") = _Value


                'If Val(dr("ShkMtr")) = 0 Then dr("ShkMtr") = DBNull.Value
                If Val(dr("RecEntryNo")) = 0 Then dr("RecEntryNo") = DBNull.Value
                If Val(dr("DisEntryNo")) = 0 Then dr("DisEntryNo") = DBNull.Value
                If Val(dr("GreyThan")) = 0 Then dr("GreyThan") = DBNull.Value
                If Val(dr("GreyMtr")) = 0 Then dr("GreyMtr") = DBNull.Value
                If Val(dr("DispThan")) = 0 Then dr("DispThan") = DBNull.Value
                If Val(dr("DispMtr")) = 0 Then dr("DispMtr") = DBNull.Value
                If (dr("RecChallanDate")) = "01/01/1900 00:00:00" Then dr("RecChallanDate") = DBNull.Value
                If (dr("DisChallanDate")) = "01/01/1900 00:00:00" Then dr("DisChallanDate") = DBNull.Value

            Next
            Secondstage.DataSource = _secondTbl


#Region "Grid Colum Auto Adject Grid Size Wise"
            GridView1.Appearance.Row.Font = New Font("Tahoma", 8, FontStyle.Bold)
            GridView1.Appearance.HeaderPanel.Font = New Font("Tahoma", 8, FontStyle.Bold)
            GridView1.RowHeight = 25

            GridView1.GroupRowHeight = 30
            GridView1.OptionsView.ColumnAutoWidth = False
            GridView1.BestFitColumns()

            ' Step 3: Calculate total best-fit width for only visible columns
            Dim totalBestWidth As Integer = 0
            Dim visibleCols As New List(Of DevExpress.XtraGrid.Columns.GridColumn)

            For Each col In GridView1.Columns
                col.AppearanceHeader.BackColor = Color.Khaki
                col.AppearanceHeader.BackColor2 = Color.Khaki
                col.AppearanceHeader.Options.UseForeColor = True
                col.AppearanceHeader.Options.UseBackColor = True

                If col.Visible Then
                    totalBestWidth += col.Width
                    visibleCols.Add(col)
                End If
            Next

            ' Step 4: Available width (adjusted for scrollbar/indicator)
            Dim usableWidth As Integer = GridControl1.ClientSize.Width - GridView1.IndicatorWidth - 50

            ' Step 5: Resize only visible columns proportionally
            If totalBestWidth > 0 Then
                For Each col In visibleCols
                    col.Width = CInt((col.Width / totalBestWidth) * usableWidth)
                Next
            End If

            For Each col In GridView1.Columns
                ' Check if column field type is numeric
                If col.ColumnType Is GetType(Integer) OrElse
                       col.ColumnType Is GetType(Decimal) OrElse
                       col.ColumnType Is GetType(Double) OrElse
                       col.ColumnType Is GetType(Single) OrElse
                       col.ColumnType Is GetType(Long) Then
                    ' Align header text to the right
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far

                    ' Optionally: also align cell text to right
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
                End If
            Next
#End Region

            GridView1.ExpandAllGroups()

            GridView1.Columns("GreyThan").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "GreyThan", "{0}"))
            GridView1.Columns("GreyMtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "GreyMtr", "{0}"))
            GridView1.Columns("DispThan").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DispThan", "{0}"))
            GridView1.Columns("DispMtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DispMtr", "{0}"))
            'GridView1.Columns("ShkMtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ShkMtr", "{0}"))
            Secondstage.Visible = True
            GridView1.Focus()
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        Dim _RptTiltle = "Transfer To Other Process Stock Report As On Dated :" & txt_Date_To.Text
        If GridControl1.Visible = True Then
            _DevExpressPrintPrivew(_RptTiltle, FirstStage)
        Else
            _DevExpressPrintPrivew(_RptTiltle, GridView1)
        End If
    End Sub

    Private Sub Btn_View_FocusChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim focusType As String = If(TypeOf e Is EventArgs AndAlso sender.Focused, "GOT_FOCUS", "LOST_FOCUS")
        Color_Change(sender, focusType, Me, Color.Coral, Color.GhostWhite)
    End Sub

    Private Sub Btn_Print_FocusChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim focusType As String = If(TypeOf e Is EventArgs AndAlso sender.Focused, "GOT_FOCUS", "LOST_FOCUS")
        Color_Change(sender, focusType, Me, Color.Coral, Color.GhostWhite)
    End Sub

    Private Sub Btn_Exl_FocusChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim focusType As String = If(TypeOf e Is EventArgs AndAlso sender.Focused, "GOT_FOCUS", "LOST_FOCUS")
        Color_Change(sender, focusType, Me, Color.Coral, Color.GhostWhite)
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        _AcyiveEditMode = False
        FirstStage.OptionsBehavior.Editable = False
        Generate_Date_For_DataBase(txt_Date_To)
        Wait_Window_Show(Me, "Transfer To Other Process Stock Generate Please Wait...")
        Display_Stage_No = 1
        _accountloadquery()
        GridControl1.Visible = True
        Secondstage.Visible = False
        Wait_Window_Hide()
    End Sub

    Private Sub BtnExport_Click(sender As Object, e As EventArgs) Handles BtnExport.Click
        If GridControl1.Visible = True Then
            _DevExpressExcelExport(GridControl1)
        Else
            _DevExpressExcelExport(Secondstage)
        End If
    End Sub
End Class