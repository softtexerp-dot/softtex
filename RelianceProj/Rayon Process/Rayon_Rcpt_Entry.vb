Imports System.ComponentModel
Imports System.IO
Imports System.Reflection
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Text
Imports DevExpress.XtraGrid
Imports Microsoft.VisualBasic.CompilerServices
Imports Excel = Microsoft.Office.Interop.Excel
Friend Class Rayon_Rcpt_Entry

    Private obj_Party_Selection As New Multi_Selection_Master
    Dim SELECTION_BUTTON As String = ""
    Dim RepetePcsNO As String = ""
    Dim DT_FROM As String = ""
    Dim DT_TO As String = ""
    Private ActFileName As String = ""
    Private _AutoAvgweightToWeight As String = ""
    Private _CheckModifyMtr As Double = 0

    Private Total_Stk_Mtr As Double = 0
    Private Pcs_Select_System As String = "SINGLE"

#Region "GRID STRING BUILDER VARIABLE "
    '###.....GENERAL INFO. START.....###" 
    'For Challan No Generation Use Field Form MstBook Table    Field Name = "Challan_Book_Code_Filter_String"
    'For Factory Name Filteration Use Field Form MstBook Table Field Name = "Group_Code_Filter_String"
    'For Party Name Filteration Use Field Form MstBook Table   Field Name = "Offer_Book_Code_Filter_String"
    '###.....GENERAL INFO. FINISH.....###" 
    Private Offer_Calc_By As String
    Private _GridColNames As New StringBuilder
    Private _GridColType As New StringBuilder
    Private _GridColValidate As New StringBuilder
    Private _GridCol_FocusByPass As New StringBuilder
    Private _FieldDefaultValues As New StringBuilder
    Private _FieldHeader As New StringBuilder
    Private _FieldHeaderAlignment As New StringBuilder
    Private _FieldNotRequiredForSave As New StringBuilder
    Private _FieldNotVisibile As New StringBuilder
    Private _FieldWidthSet As New StringBuilder
    Private _FieldLocked As New StringBuilder
    Private _FieldMasking As New StringBuilder
    Private _FieldAlignMent As New StringBuilder
    Private _ExtraFieldDataTable As New StringBuilder
    Private _ExtraField_Values_DataTable As New StringBuilder
    Private _ExtraFieldOthers As New StringBuilder
    Private _ExtraField_Values_Others As New StringBuilder
    Private _FieldNameSameValueCopy As New StringBuilder
    Private _FieldNameForTotal As New StringBuilder
#End Region
#Region "GRID GENERAL VARIABLE "
    Private WithEvents TxtBox_Name As New TextBox
    Private WithEvents TxtBox_Code As New TextBox
    Private FieldNameAndValues(1) As String
    Private tblFormValues As New DataTable
    Private _headerColNames As New StringBuilder
    Private Grid_Table_ColNames() As String
    Private _FindColIndex As Integer = 0
    Private _ColTotal As Double = 0
    Private _AutoIDField As String = "SRNO"
    Private _RecordsKeyFieldName As String = "ID"
    Private _FocusFields() As String
    Private _DataTableGrid As New DataTable
    Private _DefaultColOfGrid As Integer = 0
    Private _GridRowNo As Integer = 0
    Private _ReturnColNumber As Integer = -1
    Private _ActivatedColName As String = ""
    Private _RowNo As Integer = 0
    Private _ColNo As Integer = 0
    Private _GridLastColNo As Integer = 0
    Private _LastRow As Integer = 0
    Private _Last_Saved_Entry_No As Integer = 0
    Private _isCallerByOther As Boolean = False
    Private _old_Me_text As String = ""
    Private Last_Focused_Btn As String = ""
    Private _AllowMoveFromCell As Boolean = True
    Private WithEvents txt_Name_For_Grid_Selection As New TextBox
    Private WithEvents txt_Code_For_Grid_Selection As New TextBox
    Private WithEvents Txt_Dt As New ctl_TextBox.ctl_TextBox
    Private WithEvents txt_SalesPartyCode As New TextBox
    Private WithEvents txt_AcOfCode As New TextBox
    Private WithEvents txt_PartyCode As New TextBox
    Private WithEvents txt_ProcessCode As New TextBox
    Private WithEvents txt_FactoryCode As New TextBox
    Private WithEvents txt_ItemCode As New TextBox
    Private WithEvents txt_SelvCode As New TextBox
    Private WithEvents txt_FinishRemarkCode As New TextBox
    Private Old_Date As String = ""
#End Region

#Region "GENERAL VARIABLE DECLARE "
    Private Last_Saved_Entry_No As Integer = 0
    Private DispMultiList As Boolean = False
    Private Return_Multi_Selected_Array_Values() As String
    Private strIn As String = ""
    Dim _PiceIssueToDyening As Boolean = False



    Private _FrmLoad As Boolean = True
    Private WithEvents txtBookCode As New TextBox
    Private WithEvents txtFabricItemCode As New TextBox
    Private WithEvents txtLoomCode As New TextBox
    Private WithEvents Txt_TransportCode As New TextBox

    Private DispList As Boolean = False
    Private _ErrorValue As String = ""
    Private ENTRY_MODE As String = ""
    Private _KeyFieldName As String = "BOOKVNO"
    Private _KeyFieldValue As String = ""
    Private Org_Grecy_Desp_Tbl_Name As String = "Trn_Rayon_GreyDesp_Process"

    Private _ErrorMessage As String = ""
    Private _NewAddedRow As Boolean = False
    Private SRNO As Integer = 1
    Private _TransctionNo As Integer = 0
    Private _LastEntryNo As Integer = 0
    Private _TmpDataTable As New DataTable
    Private _BookTrType As String = ""
    Private _BookCode As String = ""
    Private _BookVNo As String = ""
    Private _TmpDataRow As DataRow
    Private Change_Grid_Data As Boolean = True
    Private AcCode_Filter_String As String = ""
    Private Trans_Type As String = ""
    Private Book_Name As String = ""
    Private Book_Code As String = ""
    Private Org_Tbl_Fld_Name1 As String = ""
    Private Org_Tbl_Fld_Name2 As String = ""
    Private Org_Tbl_Fld_Name3 As String = ""
    Private Org_Tbl_Fld_Name4 As String = ""
    Private Rcpt_Issue As String = ""
    Private Old_Col_No As Integer = 0
    Private Old_Col_No_Stk As Integer = 0
    Private FOUND As Boolean = False
    Private On_Line_Print As String = ""
    Private Modify_From_View As Boolean = False
    'Private Pcs_No_Generate_By As String = ""
    Private _LastKeyPressValue As Integer = 0
    Private Challan_Data_Row As DataRow
    Private Stk_Select_By As String = "ITEM"
    Private Item_Master_Avg_Wt As Double = 0
    Private Item_Master_Wt_Variance As Double = 0
    Private Prev_Shade_No As String = ""
    Private Prev_Selv_Name As String = ""
    Private Total_Rcpt_Pcs As Integer = 0
    Private Return_Master_Name As String = ""

    Private Str_In_Factory_Code = ""
    Private Str_In_Grey_Party_Code = ""
    Private Str_In_Sales_Party_Code = ""
    Private Str_In_Process_Code = ""
    Private Tbl_Grey_Chl_Book As New DataTable

    Private Item_Col_Width As Integer = 0
    Private Ask_Weft_AvgWt As String = ""
    Private WeftAvgWt As Double = 0

    Private ExistPkRtPrRtFld As Boolean = True

    Dim Req_Pick_Rate As Boolean = False
    Dim Req_Grey_Rate As Boolean = False
    Dim Req_Proc_Rate As Boolean = False
#End Region

#Region "GRID COL. DEFINE AND FORMATTING "
    Private Sub Define_Grid_Item_ColName()
        _GridColNames = New StringBuilder
        With _GridColNames
            .Append("ID,")
            .Append("IDP,")
            .Append("AVG_WEIGHT,")
            .Append("AVG_WEIGHT_VARIANCE,")
            .Append("BMAVGWT,")
            .Append("ENTRYNO,")
            .Append("BOOKCODE,")
            .Append("BOOKTRTYPE,")
            .Append("BOOKVNO,")
            .Append("CHALLANNO,")
            .Append("CHALLANDATE,")
            .Append("WESTPER,")
            .Append("GREYMODE,")
            .Append("PROCESSCODE,")
            .Append("FACTORYCODE,")
            .Append("ACCOUNTCODE,")
            .Append("ACOFCODE,")
            .Append("SALES_ACCOUNTCODE,")
            .Append("SALES_CHALLAN_NO,")
            .Append("SALES_DATE,")
            .Append("FINISH_REMARK_CODE,")
            .Append("FD_PD,")
            .Append("HEADERREMARK,")
            .Append("FABRIC_ITEMCODE,")
            .Append("SELVCODE,")
            .Append("LOOMCODE,")
            .Append("FABRIC_DESIGNCODE,")
            .Append("FABRIC_SHADECODE,")
            .Append("LOOMNO,")
            .Append("GREY_RCPT_PCS_ID,")
            .Append("GREY_DESP_PCS_ID,")
            .Append("MTR_DESP_TO_PH_BY_OWN_PROD,")
            .Append("MTR_DESP_TO_PH_BY_GREY_PURCHASE,")
            .Append("MTR_DESP_TO_PH_BY_JOB_PROD,")
            .Append("MTR_DESP_TO_PH_BY_GREY_SALE_RETURN,")
            .Append("MTR_DESP_TO_PH_BY_OPENING,")
            .Append("MTR_DESP_TO_JOB_PARTY_OWN_FACTORY,")
            .Append("MTR_GREY_SALES_BY_OWN_PROD,")
            .Append("MTR_GREY_SALES_BY_JOB_PROD,")
            .Append("MTR_GREY_SALES_BY_GREY_PURCHASE,")
            .Append("MTR_DESP_TO_JOB_PARTY_JOB_FACTORY,")
            .Append("MTR_DESP_TO_PH_BY_PH_GREY_RETURN,")
            .Append("MTR_GREY_SALES_BY_GREY_SALES_RETURN,")
            .Append("MTR_GREY_SALES_BY_PH_GREY_RETURN,")
            .Append("WT_DESP_TO_PH_BY_OWN_PROD,")
            .Append("WT_DESP_TO_PH_BY_GREY_PURCHASE,")
            .Append("WT_DESP_TO_PH_BY_JOB_PROD,")
            .Append("WT_DESP_TO_PH_BY_GREY_SALE_RETURN,")
            .Append("WT_DESP_TO_PH_BY_OPENING,")
            .Append("WT_DESP_TO_JOB_PARTY_OWN_FACTORY,")
            .Append("WT_GREY_SALES_BY_OWN_PROD,")
            .Append("WT_GREY_SALES_BY_JOB_PROD,")
            .Append("WT_GREY_SALES_BY_GREY_PURCHASE,")
            .Append("WT_DESP_TO_JOB_PARTY_JOB_FACTORY,")
            .Append("WT_DESP_TO_PH_BY_PH_GREY_RETURN,")
            .Append("WT_GREY_SALES_BY_GREY_SALES_RETURN,")
            .Append("SRNO,")
            'If Stk_Select_By = "ITEM" Then
            .Append("FABRIC_ITEMNAME,") ' PARTY MARKA NAME
            .Append("QUALITYNAME,") ' PROCESS QUALITY NAME
            .Append("Fabric_Design_no,")
            .Append("SELVNAME,")
            .Append("BEAMNO,")
            .Append("FLAG,")
            .Append("PICK,")
            .Append("GMTR,")
            .Append("WEFT_AVGWT,")
            .Append("GREY_RATE,")
            .Append("PROCESSRATE,")
            .Append("Fabric_Shade_no,") ' RATEON
            .Append("OP3,") ' LRNO
            .Append("OP5,") ' BALE NO
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN,") ' BALE

            'ElseIf Stk_Select_By = "SELV" Then
            '    .Append("SELVNAME,")
            '    .Append("FABRIC_ITEMNAME,")
            '    .Append("BEAMNO,")
            'ElseIf Stk_Select_By = "BEAM" Then
            '    .Append("BEAMNO,")
            '    .Append("FABRIC_ITEMNAME,")
            '    .Append("SELVNAME,")
            'End If
            .Append("PIECENO,")
            .Append("PCAVGWT,")
            .Append("WEIGHT,")
            .Append("WEFT_WEIGHT,")
            .Append("FINISH_REMARK_NAME,")
            .Append("FABRIC_DESIGN_NO1,")
            .Append("FABRIC_SHADE_NO1,")
            .Append("PICKRATE,")
            .Append("DETAILREMARK,")
            .Append("OP2")
            .Append(",GODOWNCODE")
            .Append(",OP11")
            .Append(",OP12")
            .Append(",Process_EntryNo")
            .Append(",Process_Entrydate")
            .Append(",Process_DyeingPlnNo")
            .Append(",Process_Dyeing_Bookvno")
            .Append(",Process_Beamlotno")
            .Append(",Process_ShadeType")
            .Append(",Process_HeaderRemark")
            .Append(",Process_DetailRemark")
            .Append(",Process_PcsIdSelect")
            .Append(",FoldingUseTick")
        End With




        _GridColType = New StringBuilder
        With _GridColType
            .Append("MTR_DESP_TO_PH_BY_OWN_PROD:N,")
            .Append("MTR_DESP_TO_PH_BY_GREY_PURCHASE:N,")
            .Append("MTR_DESP_TO_PH_BY_JOB_PROD:N,")
            .Append("MTR_DESP_TO_PH_BY_GREY_SALE_RETURN:N,")
            .Append("MTR_DESP_TO_PH_BY_OPENING:N,")
            .Append("MTR_DESP_TO_JOB_PARTY_OWN_FACTORY:N,")
            .Append("MTR_GREY_SALES_BY_OWN_PROD:N,")
            .Append("MTR_GREY_SALES_BY_JOB_PROD:N,")
            .Append("MTR_GREY_SALES_BY_GREY_PURCHASE:N,")
            .Append("MTR_DESP_TO_JOB_PARTY_JOB_FACTORY:N,")
            .Append("MTR_DESP_TO_PH_BY_PH_GREY_RETURN:N,")
            .Append("MTR_GREY_SALES_BY_GREY_SALES_RETURN:N,")
            .Append("MTR_GREY_SALES_BY_PH_GREY_RETURN:N,")
            .Append("WT_DESP_TO_PH_BY_OWN_PROD:N,")
            .Append("WT_DESP_TO_PH_BY_GREY_PURCHASE:N,")
            .Append("WT_DESP_TO_PH_BY_JOB_PROD:N,")
            .Append("WT_DESP_TO_PH_BY_GREY_SALE_RETURN:N,")
            .Append("WT_DESP_TO_PH_BY_OPENING:N,")
            .Append("WT_DESP_TO_JOB_PARTY_OWN_FACTORY:N,")
            .Append("WT_GREY_SALES_BY_OWN_PROD:N,")
            .Append("WT_GREY_SALES_BY_JOB_PROD:N,")
            .Append("WT_GREY_SALES_BY_GREY_PURCHASE:N,")
            .Append("WT_DESP_TO_JOB_PARTY_JOB_FACTORY:N,")
            .Append("WT_DESP_TO_PH_BY_PH_GREY_RETURN:N,")
            .Append("WT_GREY_SALES_BY_GREY_SALES_RETURN:N,")
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:N,")
            .Append("SRNO:N,")
            .Append("ENTRYNO:N,")
            .Append("GMTR:N,")
            .Append("WESTPER:N,")
            .Append("WEFT_AVGWT:N,")
            .Append("WEFT_WEIGHT:N,")
            .Append("WEIGHT:N,")
            .Append("LOOMNO:N,")
            .Append("PCAVGWT:N,")
            .Append("GREY_RATE:N,")
            .Append("PICKRATE:N,")
            .Append("PROCESSRATE:N,")
            .Append(",OP11:N")
            .Append(",OP12:N")
            .Append(",Process_EntryNo:N")
            .Append("PICK:N")
        End With

        _GridColValidate = New StringBuilder
        With _GridColValidate

        End With

        _GridCol_FocusByPass = New StringBuilder
        With _GridCol_FocusByPass

        End With

        _FieldHeader = New StringBuilder
        With _FieldHeader
            .Append("SRNO:S.No,")
            .Append("FABRIC_ITEMNAME:Party Marka,")
            .Append("QUALITYNAME:Quality,")
            .Append("SELVNAME:Selvedge,")
            .Append("BEAMNO:Lot No,")
            .Append("PIECENO:Piece No,")
            .Append("GMTR:G.Mtrs,")
            .Append("WEFT_AVGWT:Avg Mtrs,")
            .Append("WEIGHT:Weight,")
            .Append("PCAVGWT:Avg Wt,")
            .Append("PICK:Than,")
            .Append("Fabric_Shade_no:RateOn,")
            .Append("FLAG:Flag,")
            .Append("FINISH_REMARK_NAME:Flag Name,")
            .Append("FABRIC_DESIGN_NO1:Dsg-No,")
            .Append("FABRIC_SHADE_NO1:Shd-No,")
            .Append("GREY_RATE:G Rate,")
            .Append("PICKRATE:Pick Rate,")
            .Append("PROCESSRATE:P Rate,")
            .Append("OP3:Lr No,") ' LRNO
            .Append("OP5:Bale No,") ' BALE NO
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:Bales,") ' BALE
            .Append("DETAILREMARK:Remark")
        End With

        _FieldHeaderAlignment = New StringBuilder
        With _FieldHeaderAlignment
            .Append("SRNO:L,")
            .Append("FABRIC_ITEMNAME:L,")
            .Append("SELVNAME:L,")
            .Append("OP3:L,") ' LRNO
            .Append("OP5:L,") ' BALE NO
            .Append("BEAMNO:L,")
            .Append("PIECENO:L,")
            .Append("Fabric_Shade_no:L,")
            .Append("QUALITYNAME:L,")
            .Append("GMTR:R,")
            .Append("WEIGHT:R,")
            .Append("WEFT_AVGWT:R,")
            .Append("PCAVGWT:R,")
            .Append("PICK:R,")
            .Append("PICK:R,")
            .Append("FLAG:L,")
            .Append("FINISH_REMARK_NAME:L,")
            .Append("FABRIC_DESIGN_NO1:L,")
            .Append("FABRIC_SHADE_NO1:L,")
            .Append("GREY_RATE:R,")
            .Append("PICKRATE:R,")
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:R,")
            .Append("PROCESSRATE:R,")
            .Append("DETAILREMARK:L")
        End With

        _FieldAlignMent = New StringBuilder
        With _FieldAlignMent
            .Append("SRNO:L,")
            .Append("FABRIC_ITEMNAME:L,")
            .Append("SELVNAME:L,")
            .Append("BEAMNO:L,")
            .Append("OP3:L,") ' LRNO
            .Append("OP5:L,") ' BALE NO
            .Append("PIECENO:L,")
            .Append("Fabric_Shade_no:L,")
            .Append("GMTR:R,")
            .Append("WEIGHT:R,")
            .Append("PCAVGWT:R,")
            .Append("PICK:R,")
            .Append("FLAG:L,")
            .Append("QUALITYNAME:L,")
            .Append("FINISH_REMARK_NAME:L,")
            .Append("FABRIC_DESIGN_NO1:L,")
            .Append("FABRIC_SHADE_NO1:L,")
            .Append("GREY_RATE:R,")
            .Append("WEFT_AVGWT:R,")
            .Append("PICKRATE:R,")
            .Append("PROCESSRATE:R,")
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:R,")
            .Append("DETAILREMARK:L")
        End With

        _FieldNotVisibile = New StringBuilder
        With _FieldNotVisibile
            .Append("ID:N,")
            .Append("IDP:N,")
            .Append("AVG_WEIGHT:N,")
            .Append("AVG_WEIGHT_VARIANCE:N,")
            .Append("BMAVGWT:N,")
            .Append("ENTRYNO:N,")
            .Append("BOOKCODE:N,")
            .Append("BOOKTRTYPE:N,")
            .Append("BOOKVNO:N,")
            .Append("CHALLANNO:N,")
            .Append("CHALLANDATE:N,")
            .Append("WESTPER:N,")
            .Append("GREYMODE:N,")
            .Append("PROCESSCODE:N,")
            .Append("FACTORYCODE:N,")
            .Append("ACCOUNTCODE:N,")
            .Append("ACOFCODE:N,")
            .Append("SALES_ACCOUNTCODE:N,")
            .Append("SALES_CHALLAN_NO:N,")
            .Append("SALES_DATE:N,")
            .Append("FINISH_REMARK_CODE:N,")
            .Append("FD_PD:N,")
            .Append("HEADERREMARK:N,")
            .Append("FABRIC_ITEMCODE:N,")
            .Append("SELVCODE:N,")
            .Append("LOOMCODE:N,")
            .Append("Fabric_Shade_no:Y,")
            .Append("FABRIC_DESIGNCODE:N,")
            .Append("FABRIC_SHADECODE:N,")
            .Append("LOOMNO:N,")
            .Append("OP11:N,")
            .Append("OP12:N,")
            .Append("GREY_RCPT_PCS_ID:N,")
            .Append("GREY_DESP_PCS_ID:N,")
            .Append("MTR_DESP_TO_PH_BY_OWN_PROD:N,")
            .Append("MTR_DESP_TO_PH_BY_GREY_PURCHASE:N,")
            .Append("MTR_DESP_TO_PH_BY_JOB_PROD:N,")
            .Append("MTR_DESP_TO_PH_BY_GREY_SALE_RETURN:N,")
            .Append("MTR_DESP_TO_PH_BY_OPENING:N,")
            .Append("MTR_DESP_TO_JOB_PARTY_OWN_FACTORY:N,")
            .Append("MTR_GREY_SALES_BY_OWN_PROD:N,")
            .Append("MTR_GREY_SALES_BY_JOB_PROD:N,")
            .Append("MTR_GREY_SALES_BY_GREY_PURCHASE:N,")
            .Append("MTR_DESP_TO_JOB_PARTY_JOB_FACTORY:N,")
            .Append("MTR_DESP_TO_PH_BY_PH_GREY_RETURN:N,")
            .Append("MTR_GREY_SALES_BY_GREY_SALES_RETURN:N,")
            .Append("MTR_GREY_SALES_BY_PH_GREY_RETURN:N,")
            .Append("WT_DESP_TO_PH_BY_OWN_PROD:N,")
            .Append("WT_DESP_TO_PH_BY_GREY_PURCHASE:N,")
            .Append("WT_DESP_TO_PH_BY_JOB_PROD:N,")
            .Append("WT_DESP_TO_PH_BY_GREY_SALE_RETURN:N,")
            .Append("WT_DESP_TO_PH_BY_OPENING:N,")
            .Append("WT_DESP_TO_JOB_PARTY_OWN_FACTORY:N,")
            .Append("WT_GREY_SALES_BY_OWN_PROD:N,")
            .Append("WT_GREY_SALES_BY_JOB_PROD:N,")
            .Append("WT_GREY_SALES_BY_GREY_PURCHASE:N,")
            .Append("WT_DESP_TO_JOB_PARTY_JOB_FACTORY:N,")
            .Append("WT_DESP_TO_PH_BY_PH_GREY_RETURN:N,")
            .Append("WT_GREY_SALES_BY_GREY_SALES_RETURN:N,")
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:Y,")
            .Append("SRNO:Y,")
            .Append("FABRIC_ITEMNAME:Y,")
            .Append("SELVNAME:N,")
            .Append("BEAMNO:Y,")
            .Append("OP3:Y,") ' LRNO
            .Append("OP5:Y,") ' BALE NO
            .Append("PIECENO:N,")
            .Append("GMTR:Y,")
            .Append("QUALITYNAME:Y,")
            .Append("WEIGHT:N,")
            .Append("PCAVGWT:N,")
            .Append("WEFT_AVGWT:Y,")
            .Append("WEFT_WEIGHT:N,")
            .Append("PICK:Y,")
            .Append("FLAG:N,")
            .Append("FABRIC_DESIGN_NO1:N,")
            .Append("FABRIC_SHADE_NO1:N,")
            .Append("FINISH_REMARK_NAME:N,")
            .Append("GREY_RATE:Y,")
            .Append("PICKRATE:N,")
            .Append("PROCESSRATE:Y,")
            .Append("DETAILREMARK:Y,")
            .Append("OP2:N,")
            .Append("Fabric_Design_no:N,")
            .Append("GODOWNCODE:N")
            .Append(",Process_EntryNo:N")
            .Append(",Process_Entrydate:N")
            .Append(",Process_DyeingPlnNo:N")
            .Append(",Process_Dyeing_Bookvno:N")
            .Append(",Process_Beamlotno:N")
            .Append(",Process_ShadeType:N")
            .Append(",Process_HeaderRemark:N")
            .Append(",Process_DetailRemark:N")
            .Append(",Process_PcsIdSelect:N")
            .Append(",FoldingUseTick:N")
        End With

        _FieldNotRequiredForSave = New StringBuilder
        With _FieldNotRequiredForSave
            .Append("ID:N,")
            .Append("AVG_WEIGHT:N,")
            .Append("AVG_WEIGHT_VARIANCE:N,")
            .Append("BMAVGWT:N,")
            .Append("FABRIC_ITEMNAME:N,")
            .Append("FABRIC_SHADE_NO1:N,")
            .Append("FABRIC_DESIGN_NO1:N,")
            .Append("FINISH_REMARK_NAME:N,")
            .Append("FoldingUseTick:N,")
            .Append("QUALITYNAME:N,")
            'If ExistPkRtPrRtFld = False Then
            '    .Append("PICKRATE:N,")
            '    .Append("PROCESSRATE:N,")
            'End If
            .Append("SELVNAME:N")
        End With

        _FieldWidthSet = New StringBuilder
        With _FieldWidthSet
            .Append("SRNO:4,")
            .Append("FABRIC_ITEMNAME:8,")
            .Append("QUALITYNAME:9,")
            .Append("SELVNAME:8,")
            .Append("BEAMNO:9,")
            .Append("PIECENO:10,")
            .Append("GMTR:9,")
            .Append("WEIGHT:10,")
            .Append("PCAVGWT:6,")
            .Append("PICK:6,")
            .Append("Fabric_Shade_no:6,")
            .Append("FLAG:4,")
            .Append("FINISH_REMARK_NAME:8,")
            .Append("FABRIC_DESIGN_NO1:8,")
            .Append("FABRIC_SHADE_NO1:6,")
            .Append("GREY_RATE:6,")
            .Append("PICKRATE:8,")
            .Append("OP3:8,") ' LRNO
            .Append("OP5:8,") ' BALE NO
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:5,")
            .Append("PROCESSRATE:6,")
            .Append("DETAILREMARK:7")
        End With

        _FieldDefaultValues = New StringBuilder
        With _FieldDefaultValues
            .Append("MTR_DESP_TO_PH_BY_OWN_PROD:0,")
            .Append("MTR_DESP_TO_PH_BY_GREY_PURCHASE:0,")
            .Append("MTR_DESP_TO_PH_BY_JOB_PROD:0,")
            .Append("MTR_DESP_TO_PH_BY_GREY_SALE_RETURN:0,")
            .Append("MTR_DESP_TO_PH_BY_OPENING:0,")
            .Append("MTR_DESP_TO_JOB_PARTY_OWN_FACTORY:0,")
            .Append("MTR_GREY_SALES_BY_OWN_PROD:0,")
            .Append("MTR_GREY_SALES_BY_JOB_PROD:0,")
            .Append("MTR_GREY_SALES_BY_GREY_PURCHASE:0,")
            .Append("MTR_DESP_TO_JOB_PARTY_JOB_FACTORY:0,")
            .Append("MTR_DESP_TO_PH_BY_PH_GREY_RETURN:0,")
            .Append("MTR_GREY_SALES_BY_GREY_SALES_RETURN:0,")
            .Append("MTR_GREY_SALES_BY_PH_GREY_RETURN:0,")
            .Append("WT_DESP_TO_PH_BY_OWN_PROD:0,")
            .Append("WT_DESP_TO_PH_BY_GREY_PURCHASE:0,")
            .Append("WT_DESP_TO_PH_BY_JOB_PROD:0,")
            .Append("WT_DESP_TO_PH_BY_GREY_SALE_RETURN:0,")
            .Append("WT_DESP_TO_PH_BY_OPENING:0,")
            .Append("WT_DESP_TO_JOB_PARTY_OWN_FACTORY:0,")
            .Append("WT_GREY_SALES_BY_OWN_PROD:0,")
            .Append("WT_GREY_SALES_BY_JOB_PROD:0,")
            .Append("WT_GREY_SALES_BY_GREY_PURCHASE:0,")
            .Append("WT_DESP_TO_JOB_PARTY_JOB_FACTORY:0,")
            .Append("WT_DESP_TO_PH_BY_PH_GREY_RETURN:0,")
            .Append("WT_GREY_SALES_BY_GREY_SALES_RETURN:0,")
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:0,")
            .Append("SRNO:0,")
            .Append("WESTPER:0,")
            .Append("GMTR:0,")
            .Append("OP11:0,")
            .Append("OP12:0,")
            .Append("GMTR:0,")
            .Append("WEIGHT:0,")
            .Append("LOOMNO:0,")
            .Append("PICK:0,")
            .Append("GREY_RATE:0,")
            .Append("PICKRATE:0,")
            .Append("PROCESSRATE:0,")
            .Append("WEFT_AVGWT:0,")
            .Append("WEFT_WEIGHT:0,")
            .Append("Process_EntryNo:0,")
            .Append("PCAVGWT:0")
        End With

        _FieldLocked = New StringBuilder
        With _FieldLocked
            .Append("SRNO:Y,")
            .Append("LOOMNO:Y,")
            .Append("WEFT_AVGWT:Y,")
            .Append("Fabric_Shade_no:Y,")
            .Append("PCAVGWT:Y")
        End With

        _FieldMasking = New StringBuilder
        With _FieldMasking
            .Append("PICK:NO-0,")
            .Append("WT_GREY_SALES_BY_PH_GREY_RETURN:NO-0,")
            .Append("GMTR:NO-2,")
            .Append("WEIGHT:NO-3,")
            .Append("GREY_RATE:NO-2,")
            .Append("PICKRATE:NO-4,")
            .Append("PROCESSRATE:NO-2,")
            .Append("PCAVGWT:NO-3")
        End With

        With _FieldNameSameValueCopy

        End With

        Grid_Table_ColNames = _GridColNames.ToString.ToUpper.Split(",")
    End Sub

    Private Sub GenerateTable(ByRef gridTable As DataTable, ByRef grdObj As FlexCell.Grid)
        ObjCls_General.CreateDataTable(gridTable, _GridColNames.ToString.ToUpper, "NO", _GridColType.ToString)
        grdObj.ExtendLastCol = True
        _GridLastColNo = gridTable.Columns.Count
        grdObj.Cols = gridTable.Columns.Count + 1
        grdObj.Rows = 7
    End Sub
    Private Sub GridFormatting(ByRef gridTable As DataTable, ByRef grdObj As FlexCell.Grid)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "VISIBLE", _FieldNotVisibile.ToString)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "WIDTH", _FieldWidthSet.ToString)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "HEADER", _FieldHeader.ToString)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "LOCK", _FieldLocked.ToString)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "MASK", _FieldMasking.ToString)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "ALIGNMENT", _FieldAlignMent.ToString)
        Call ObjCls_General._LibGridFormatting(gridTable, grdObj, "HALIGNMENT", _FieldHeaderAlignment.ToString)
        Dim xFont = New Font("Verdana", 9, FontStyle.Bold)
        For i As Integer = 0 To grdObj.Cols - 1
            grdObj.Cell(0, i).Font = xFont
        Next
    End Sub
#End Region

#Region "Form Events "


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

    Private Sub Grey_Challan_Entry_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Dim _STRTRNOBJECT As String = ""
        _STRTRNOBJECT = ActivatedControl(Me)

        If e.KeyCode = Keys.Delete And _FrmLoad = False Then
            Dim Txt_Box_Name As String = _STRTRNOBJECT.ToString.ToUpper
            If Txt_Box_Name = "TXTPARTYNAME" Or Txt_Box_Name = "TXTFACTORYNAME" Or Txt_Box_Name = "TXTSALES_PARTY_NAME" _
                Or Txt_Box_Name = "TXTPROCESSNAME" Or Txt_Box_Name = "TXTSELVNAME" Or Txt_Box_Name = "TXTITEMNAME" _
                Or Txt_Box_Name = "TXTFINISHREMARK" Or Txt_Box_Name = "TXTSALES_ACOF_NAME" Then
                SendKeys.Send("{BKSP}")
            End If
        End If
        If Control.ModifierKeys = Keys.Alt And e.KeyCode = Keys.S Then
            SaveRecord()
            ENTRY_MODE = ""

        ElseIf Control.ModifierKeys = Keys.Control And e.KeyCode = Keys.X Then
            PNL_Import_XLS.Visible = True
            GrdItem.Focus()
            GrdItem.Select()
        ElseIf e.KeyCode = Keys.Escape Then
            If PNL_View.Visible = True Then
                PNL_View.Visible = False
                Command_Button_Visibility("LOAD")
                btnView.Focus()
                Exit Sub
            End If
            If ENTRY_MODE = "" Then
                Me.Close()
                Me.Dispose(True)
                LEDGER_ENTER_DISPLAY_FROM = ""
            Else
                Select Case _STRTRNOBJECT
                    Case "GRD_STK"
                        PNL_Stk.Visible = False
                        GrdItem.Focus()
                        GrdItem.Select()
                    Case "CMBSEEK"
                        PNL_View.Visible = False
                        _FrmLoad = True
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        Label_Value_Nil_Rest()
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                    Case "TXT_FROM"
                        PNL_View.Visible = False
                        _FrmLoad = True
                        ENTRY_MODE = ""
                        ObjCls_General.Blank_Object(Me)
                        'setDatesForReports(txt_From, txt_To)

                        Clear_Grid(GrdItem, 2)
                        Label_Value_Nil_Rest()
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                    Case "TXT_TO"
                        PNL_View.Visible = False
                        _FrmLoad = True
                        ENTRY_MODE = ""
                        ObjCls_General.Blank_Object(Me)
                        'setDatesForReports(txt_From, txt_To)
                        Clear_Grid(GrdItem, 2)
                        Label_Value_Nil_Rest()
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                    Case "BTN_VIEW_OK"
                        PNL_View.Visible = False
                        _FrmLoad = True
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        Label_Value_Nil_Rest()
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                    Case "BTN_VIEW_PRINT"
                        PNL_View.Visible = False
                        _FrmLoad = True
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        Label_Value_Nil_Rest()
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                    Case "GRD_VIEW"
                        'cmbSeek.Focus()
                        'cmbSeek.Select()
                    Case "GRDITEM"
                        GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
                        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                        _FrmLoad = True
                        Total_For_Grid_Item_Fields()
                        txtHeaderRemark.Focus()
                    Case "TXTCHALLANDATE"
                        _FrmLoad = True
                        txtChallanDate.Text = ObjCls_General.GetTodayDate_British
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        _KeyFieldValue = 0
                        Call Command_Button_Visibility("LOAD")
                        Call Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                        Label_Value_Nil_Rest()
                        _FrmLoad = False
                    Case "TXTSALES_DATE"
                        _FrmLoad = True
                        txtSales_Date.Text = ObjCls_General.GetTodayDate_British
                        ENTRY_MODE = ""
                        Old_Date = txtSales_Date.Text
                        ObjCls_General.Blank_Object(Me)
                        txtSales_Date.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        _KeyFieldValue = 0
                        Call Command_Button_Visibility("LOAD")
                        Call Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                        Label_Value_Nil_Rest()
                        _FrmLoad = False
                    Case Else
                        _FrmLoad = True
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        Label_Value_Nil_Rest()
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                End Select
            End If
            'End If
        ElseIf e.KeyCode = Keys.F8 Then
            If _STRTRNOBJECT = "GRDITEM" Then
                'Call Show_Calculator_With_Grid(GrdItem, Me)
            ElseIf _STRTRNOBJECT = "GRDVIEW" Then
                'Call Show_Calculator_With_Grid(GrdItem, Me)
            Else
                'Call Show_Calculator_Without_Grid(Me)
            End If
        ElseIf e.KeyCode = Keys.F4 Then
            For i As Integer = 1 To GrdItem.Rows - 1
                GrdItem.Row(i).Locked = False
            Next

        ElseIf e.KeyCode = Keys.F1 Then
            Select Case _STRTRNOBJECT
                Case "GRDITEM"
                    _FrmLoad = True
                    Total_For_Grid_Item_Fields()
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                    GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
                    If Val(lbl_Gmtr_Total.Text) = 0 Then
                        MsgBox("Blank Piece Detail, Can't Save", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                        Exit Sub
                    Else
                        _FrmLoad = True
                        Total_For_Grid_Item_Fields()
                        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                        GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
                        btnSave.Focus()
                        btnSave.Select()
                    End If
                Case "GRD_STK"
                    Fill_Selected_Pcs()
                    Exit Sub
                Case "BTNSAVE"
                    txtEntryNo.Focus()

                Case Else
                    If Val(txtEntryNo.Text) = 0 Then
                        txtEntryNo.Focus()
                    ElseIf txtBookName.Text = "" Then
                        txtBookName.Focus()
                    ElseIf txtChallanDate.Text = "  /  /    " Then
                        txtChallanDate.Focus()
                    Else
                        _FrmLoad = True
                        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                        GrdItem.Focus()
                        GrdItem.Select()
                        GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
                    End If
            End Select
        ElseIf e.KeyCode = Keys.F3 Then
            Select Case _STRTRNOBJECT
                Case "GRDITEM"
                    Delete_Current_Row()
            End Select
        ElseIf e.KeyCode = Keys.PageUp Then
            Select Case _STRTRNOBJECT
                Case "GRDITEM"
                    Exit Sub
            End Select
            If ENTRY_MODE = "MODIFY" And Val(txtEntryNo.Text) > 1 And Last_Saved_Entry_No > 0 Then
                txtEntryNo.Text = Val(txtEntryNo.Text) - 1
                'Dim Book_Vno As String = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
                Dim Book_Vno As String = _BookVNo

                Call Validate_Entry_No(Book_Vno, Org_Grecy_Desp_Tbl_Name)
            End If
        ElseIf e.KeyCode = Keys.PageDown Then
            Select Case _STRTRNOBJECT
                Case "GRDITEM"
                    Exit Sub
            End Select
            If ENTRY_MODE = "MODIFY" And Last_Saved_Entry_No > 0 And Val(txtEntryNo.Text) < Last_Saved_Entry_No Then
                txtEntryNo.Text = Val(txtEntryNo.Text) + 1
                'Dim Book_Vno As String = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
                Dim Book_Vno As String = _BookVNo
                Call Validate_Entry_No(Book_Vno, Org_Grecy_Desp_Tbl_Name)
            End If
        End If

    End Sub

    Private Sub Delete_Current_Row()
        _FrmLoad = True
        Delete_Row(GrdItem, _DataTableGrid)

        Total_For_Grid_Item_Fields()
        Fill_Sr_No_Item(GrdItem, _DataTableGrid)
        _FrmLoad = False
    End Sub

    Public Sub _TRANSPORTCODEUPDATE()
        'sqL = " UPDATE Trn_Rayon_GreyDesp_Process SET GODOWNCODE='0000-000000001' WHERE (GODOWNCODE IS NULL OR GODOWNCODE='')"
        'sql_Data_Save_Delete_Update()

        'sqL = "update TrnGreyFolding_Process set Fabric_Shade_no=PieceNo  where Fabric_Shade_no is null"
        'sql_Data_Save_Delete_Update()

        'sqL = "update Trn_Rayon_FinishRcpt_Process set OP1=PieceNo  where OP1 is null"
        'sql_Data_Save_Delete_Update()
    End Sub
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            Main_MDI_Frm.RestoreMenuFocus(Me.Tag, Main_MDI_Frm.MenuStrip1)
        End If
    End Sub

    Private Sub Grey_Challan_New_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '_TRANSPORTCODEUPDATE()
        _FrmLoad = True

        Dim x As Integer
        Dim y As Integer
        x = 0
        y = Screen.PrimaryScreen.WorkingArea.Height - 728
        Me.Location = New Point(0, 0)

        'PNL_View.Width = 1134
        'PNL_View.Height = 565
        'PNL_View.Location = New Point(1, 1)


        PNL_View.Width = Me.Width
        PNL_View.Height = Me.Height
        PNL_View.Location = New Point(0, 0)

        GridControl1.Width = PNL_View.Width - 25
        GridControl1.Height = PNL_View.Height - 100
        GridControl1.Location = New Point(3, 53)

        PNL_Stk.Width = 1003
        PNL_Stk.Height = 264
        PNL_Stk.Location = New Point(6, -1)


        PNL_Import_XLS.Width = 663
        PNL_Import_XLS.Height = 230
        PNL_Import_XLS.Location = New Point(219, 137)



        'ExistPkRtPrRtFld = DoesFieldExist("Trn_Rayon_GreyDesp_Process", "PICKRATE")
        'ExistPkRtPrRtFld = DoesFieldExist("Trn_Rayon_GreyDesp_Process", "PROCESSRATE")

        lbl_Rcpt_Pcs_Colour.BackColor = Color.Chartreuse
        lbl_Wt_Diff_Colour.BackColor = Color.Red

        'lbl_Avg_Weight.Text = ""
        'lbl_Avg_Pick.Text = ""
        lbl_Gmtr_Total.Text = ""
        lbl_Pcs_Total.Text = ""
        'lbl_Weight_Total.Text = ""

        Define_Grid_Item_ColName()
        GenerateTable(_DataTableGrid, GrdItem)
        GridFormatting(_DataTableGrid, GrdItem)

        GrdItem.Rows = 2
        GrdItem.Column(0).Visible = False
        GrdItem.DefaultRowHeight = 28
        GrdItem.Row(0).Height = 31
        _old_Me_text = Me.Text

        Label_Position_Setting()

        Item_Col_Width = GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Width
        If _isCallerByOther = True Then
            btnAdd.Visible = False
            btnModify.Visible = False
            btnDelete.Visible = False
            btnView.Visible = False
            btnSave.Visible = True
            Call Alter_Form(_KeyFieldValue)
        Else
            Call Command_Button_Visibility("LOAD")
            Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
            btnAdd.Focus()
            btnAdd.Select()
        End If

        _FrmLoad = False
    End Sub
#End Region

#Region "DELETE ROW "
    Private Sub Delete_Row(ByVal GrdObj As FlexCell.Grid, ByVal DataTable_Name As DataTable)
        _FrmLoad = True

        If GrdObj.Cell(GrdObj.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).BackColor <> Color.LightGreen Then
            GrdObj.Range(GrdObj.ActiveCell.Row, 0, GrdObj.ActiveCell.Row, GrdObj.Cols - 1).DeleteByRow()
            GrdObj.Cell(GrdObj.ActiveCell.Row, DataTable_Name.Columns.IndexOf("SRNO") + 1).Text = GrdObj.ActiveCell.Row
            _FrmLoad = False
        End If

    End Sub
#End Region

#Region "FILL SR NO "
    Private Sub Fill_Sr_No_Item(ByVal GrdObj As FlexCell.Grid, ByVal Data_Table As DataTable)
        Dim i As Integer = 0
        For i = 1 To GrdObj.Rows - 1
            If Val(GrdObj.Cell(i, Data_Table.Columns.IndexOf("AMOUNT") + 1).Text) > 0 Then
                GrdObj.Cell(i, Data_Table.Columns.IndexOf("SRNO") + 1).Text = i
            End If
        Next
    End Sub
#End Region

#Region "ALTER FORM "

    Public Function Grey_Challan_Entry_Alter_Form_Qry(ByVal _BookCode As String, ByVal Book_Vno As String, ByVal EntryNo As Integer) As String
        _strQuery = New StringBuilder
        If EntryNo = Nothing Then EntryNo = Book_Vno
        With _strQuery
            .Append(" SELECT A.*, convert(varchar,  A.CHALLANDATE, 103)  AS F_CHALLANDATE, ")
            .Append(" convert(varchar,  A.SALES_DATE, 103) AS F_SALES_DATE, ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME, C.ACCOUNTNAME AS FACTORYNAME, ")
            .Append(" D.ACCOUNTNAME AS PARTYNAME, E.ITENNAME AS FABRIC_ITEMNAME,E.WTPERMTR AS AVG_WEIGHT,E.WTVERIANCE AS AVG_WEIGHT_VARIANCE, ")
            .Append(" F.Design_Name AS FABRIC_DESIGN_NO1, G.SHADE AS FABRIC_SHADE_NO1, ")
            .Append(" H.REMARKNAME AS FINISHREMARK, I.SELVEDGE_NAME AS SELVNAME, (A.GMTR) AS F_GMTR, ")
            .Append(" (A.WEIGHT) AS F_WEIGHT,(A.PCAVGWT) AS F_PCAVGWT, ")
            .Append(" J.ACCOUNTNAME AS SALES_PARTY_NAME,K.AC_NAME AS SALES_ACOF_NAME ")
            .Append(" ,L.TRANSPORTNAME ")
            .Append(" ,M.Grey_Desp_Pcs_ID AS FoldingUseTick")
            .Append(" ,N.fabric_GroupName AS  QUALITYNAME")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A ")
            .Append(" LEFT JOIN  MstMasterAccount AS B ON A.PROCESSCODE=B.ACCOUNTCODE")
            .Append(" LEFT JOIN  MstMasterAccount AS C ON A.FACTORYCODE=C.ACCOUNTCODE")
            .Append(" LEFT JOIN  MstMasterAccount AS D ON  A.ACCOUNTCODE=D.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MSTFABRICITEM AS E ON A.FABRIC_ITEMCODE=E.ID")
            .Append(" LEFT JOIN  Mst_Fabric_Design AS F ON A.FABRIC_DESIGNCODE=F.Design_code ")
            .Append(" LEFT JOIN  Mst_Fabric_Shade AS G ON A.FABRIC_SHADECODE=G.ID")
            .Append(" LEFT JOIN  MSTREMARK AS H ON A.FINISH_REMARK_CODE=H.REMARKCODE")
            .Append(" LEFT JOIN  Mst_selvedge AS I ON  A.SELVCODE=I.ID ")
            .Append(" LEFT JOIN  MstMasterAccount AS J ON A.SALES_ACCOUNTCODE=J.ACCOUNTCODE ")
            .Append(" Left JOIN  Mst_Acof_Supply AS K  ON A.ACOFCODE=K.ID")
            .Append(" Left JOIN  MstTransport AS L  ON A.GODOWNCODE=L.ID")
            .Append(" LEFT JOIN ( SELECT GREY_DESP_PCS_ID FROM Trn_Rayon_FinishRcpt_Process group by GREY_DESP_PCS_ID ) AS M ON ( A.GREY_DESP_PCS_ID = M.GREY_DESP_PCS_ID  )")
            .Append(" Left JOIN  MstFabricGroup AS N  ON A.Fabric_Design_no=N.ID")

            .Append(" WHERE 1=1")
            .Append(" AND A.BOOKCODE='" & _BookCode & "'" & "  ")
            .Append(" AND A.ENTRYNO=" & EntryNo & "" & "  ")
            .Append(" ORDER BY A.SRNO ")

        End With
        Return _strQuery.ToString
    End Function


    Private Sub Alter_Form(ByVal strKeyID As String)

        Try
            _KeyFieldValue = strKeyID
            _BookVNo = strKeyID  'txtEntryNo.Text
            '_BookVNo = Val(txtEntryNo.Text)
            _FrmLoad = True

            sqL = Grey_Challan_Entry_Alter_Form_Qry(_BookCode, _BookVNo, Val(txtEntryNo.Text))

            Dim tblTmp As New DataTable
            sql_connect_slect()
            tblTmp = DefaltSoftTable.Copy

            If DefaltSoftTable.Rows.Count = 0 Then
                MsgBox("No Record Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtEntryNo.Focus()
                txtEntryNo.SelectAll()
                Exit Sub
            End If


            txtChallanDate.Text = tblTmp.Rows(0)("F_ChallanDate").ToString
            txtSales_Date.Text = tblTmp.Rows(0)("F_SALES_DATE").ToString
            txtEntryNo.Text = tblTmp.Rows(0)("ENTRYNO").ToString
            txtChallanNo.Text = tblTmp.Rows(0)("CHALLANNO").ToString
            txtSales_Challan_No.Text = tblTmp.Rows(0)("SALES_CHALLAN_NO").ToString
            txtGreyMode.Text = tblTmp.Rows(0)("GREYMODE").ToString
            txtFactoryName.Text = tblTmp.Rows(0)("FACTORYNAME").ToString
            txtProcessName.Text = tblTmp.Rows(0)("PROCESSNAME").ToString

            txtPartyName.Text = tblTmp.Rows(0)("PARTYNAME").ToString
            txtItemName.Text = tblTmp.Rows(0)("FABRIC_ITEMNAME").ToString
            txtSelvName.Text = tblTmp.Rows(0)("SELVNAME").ToString
            txtWestPer.Text = FormatNumber(Val(tblTmp.Rows(0)("WESTPER").ToString), 2, TriState.False, TriState.False, TriState.True)
            txtFD_PD.Text = tblTmp.Rows(0)("FD_PD").ToString
            txtFinishRemark.Text = tblTmp.Rows(0)("FINISHREMARK").ToString
            txtHeaderRemark.Text = tblTmp.Rows(0)("HEADERREMARK").ToString
            txtSales_Party_Name.Text = tblTmp.Rows(0)("SALES_PARTY_NAME").ToString
            txtSales_AcOf_Name.Text = tblTmp.Rows(0)("SALES_ACOF_NAME").ToString

            txt_ProcessCode.Text = tblTmp.Rows(0)("PROCESSCODE").ToString
            txt_PartyCode.Text = tblTmp.Rows(0)("ACCOUNTCODE").ToString
            txt_FactoryCode.Text = tblTmp.Rows(0)("FACTORYCODE").ToString
            txt_ItemCode.Text = tblTmp.Rows(0)("FABRIC_ITEMCODE").ToString
            txt_SelvCode.Text = tblTmp.Rows(0)("SELVCODE").ToString
            txtFabricItemCode.Text = tblTmp.Rows(0)("FABRIC_ITEMCODE").ToString
            txt_FinishRemarkCode.Text = tblTmp.Rows(0)("FINISH_REMARK_CODE").ToString
            txt_SalesPartyCode.Text = tblTmp.Rows(0)("SALES_ACCOUNTCODE").ToString
            txt_AcOfCode.Text = tblTmp.Rows(0)("ACOFCODE").ToString
            Txt_TransportName.Text = tblTmp.Rows(0)("TRANSPORTNAME").ToString
            Txt_TransportCode.Text = tblTmp.Rows(0)("GODOWNCODE").ToString

            'Generate_Date_For_DataBase(txtChallanDate)

            GrdItem.Visible = False
            GrdItem.Range(0, 0, GrdItem.Rows - 1, GrdItem.Cols - 1).DeleteByRow()
            Fill_Records(tblTmp, Grid_Table_ColNames, GrdItem, 0, True, "", False)

            If ENTRY_MODE = "MODIFY" Then
                GrdItem.Rows = GrdItem.Rows + 1
            End If

            Ctrl_Visibility_With_One_Grid(True, Me.Controls, GrdItem)

            If Challan_Data_Row("BEHAVIOUR").ToString = "SALES" Then
                Sales_Detail_Visibility_Code(True)
            Else
                Sales_Detail_Visibility_Code(False)
            End If

            Total_For_Grid_Item_Fields(, True)
            GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()

            GrdItem.AutoRedraw = False
            Total_Rcpt_Pcs = 0




            _PiceIssueToDyening = False
            For i As Integer = 1 To GrdItem.Rows - 1

                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FoldingUseTick") + 1).Text) > 0 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).BackColor = Color.LightGreen
                    'For c As Integer = 0 To GrdItem.Cols - 1
                    '    GrdItem.Range(i, c, i, c).Locked = True
                    'Next
                    GrdItem.Row(i).Locked = True
                    _PiceIssueToDyening = True
                Else
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).BackColor = GrdItem.BackColor1
                    GrdItem.Row(i).Locked = False
                End If

            Next

            'For i As Integer = 1 To GrdItem.Rows - 1


            '    If (GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text).ToString > "" Then
            '        sqL = "select count(grey_desp_pcs_id) from Trn_Rayon_FinishRcpt_Process where grey_desp_pcs_id='" & GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text & "' "
            '        sql_connect_slect()
            '        Dim TOT_PCS_NO As String = ""
            '        TOT_PCS_NO = DefaltSoftTable.Rows(0).Item(0)

            '        If Val(TOT_PCS_NO) > 0 Then
            '            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor = Color.Chartreuse
            '            For c As Integer = 0 To GrdItem.Cols - 1
            '                GrdItem.Range(i, c, i, c).Locked = True
            '            Next
            '            GrdItem.Range(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1, i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Locked = False
            '            Total_Rcpt_Pcs = Total_Rcpt_Pcs + 1
            '            _PiceIssueToDyening = True
            '        Else
            '            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("Process_EntryNo") + 1).Text) > 0 Then
            '                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor = Color.LightBlue
            '                For c As Integer = 0 To GrdItem.Cols - 1
            '                    GrdItem.Range(i, c, i, c).Locked = True
            '                Next
            '                _PiceIssueToDyening = True
            '                'GrdItem.Range(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1, i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Locked = False
            '            Else
            '                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor = GrdItem.BackColor1
            '                GrdItem.Row(i).Locked = False
            '            End If
            '        End If

            '    Else

            '        If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("Process_EntryNo") + 1).Text) > 0 Then
            '            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor = Color.LightBlue
            '            For c As Integer = 0 To GrdItem.Cols - 1
            '                GrdItem.Range(i, c, i, c).Locked = True
            '            Next
            '            _PiceIssueToDyening = True
            '            'GrdItem.Range(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1, i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Locked = False
            '        Else
            '            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor = GrdItem.BackColor1
            '            GrdItem.Row(i).Locked = False
            '        End If

            '        'GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor = GrdItem.BackColor1
            '        'GrdItem.Row(i).Locked = False
            '    End If
            'Next



            _CheckModifyMtr = lbl_Gmtr_Total.Text

            GrdItem.AutoRedraw = True
            GrdItem.Refresh()

            If Total_Rcpt_Pcs > 0 Then
                If Challan_Data_Row("sales_group_code_filter_string").ToString() = "YES" Then
                    txtProcessName.Enabled = True
                    txtItemName.Enabled = True
                    txtSales_Party_Name.Enabled = True
                Else
                    txtProcessName.Enabled = False
                    txtItemName.Enabled = False
                    txtSales_Party_Name.Enabled = False
                End If

            Else
                txtProcessName.Enabled = True
                txtItemName.Enabled = True
                txtFactoryName.Enabled = True
                txtPartyName.Enabled = True
                txtSales_Party_Name.Enabled = True
                txtChallanNo.Enabled = True
            End If

            If _BookTrType = "GC-06" And Challan_Data_Row("USE_STOCK").ToString = "YES" Then
                txtPartyName.Enabled = False
            Else
                txtPartyName.Enabled = True
            End If


            If _PiceIssueToDyening = True Then
                txtProcessName.Enabled = False
                txtItemName.Enabled = False
                txtFactoryName.Enabled = False
                txtPartyName.Enabled = False
                txtSales_Party_Name.Enabled = False
                txtChallanNo.Enabled = False
                txtChallanDate.Enabled = False
                txtFD_PD.Enabled = False
                txtSelvName.Enabled = False
            End If





            GrdItem.Refresh()
            GrdItem.Visible = True

            sqL = ("SELECT DISTINCT TOP 1 ENTRYNO ,BILLNO FROM TRNINVOICEDETAIL WHERE CHALLANBOOKVNO='" & _BookVNo & "'").ToString()
            sql_connect_slect()

            If DefaltSoftTable.Rows.Count > 0 Then
                lblBillNo.Text = "Entry No: " & DefaltSoftTable.Rows(0).Item(0)
                lblBillNo2.Text = "Bill No: " & DefaltSoftTable.Rows(0).Item(1)
            Else
                lblBillNo.Text = ""
                lblBillNo2.Text = ""
            End If


        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Sub
#End Region

#Region "COMMAND BUTTON VISIBILITY CODE "
    Private Sub Command_Button_Visibility(ByVal Visibility_Flag As String)
        txtBookName.Enabled = True
        txtEntryNo.Enabled = True
        _PiceIssueToDyening = False

        If Visibility_Flag = "LOAD" Then
            lblBillNo.Text = ""
            lblBillNo2.Text = ""
            GrdItem.Column(_DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = False
            btnSave.Enabled = False
            btnAdd.Enabled = True
            btnModify.Enabled = True
            btnDelete.Enabled = True
            btnView.Enabled = True
            btnModify.Enabled = True
            btnDelete.Enabled = True
            btnView.Enabled = True
            btnPrint.Enabled = True
            Label_Value_Nil_Rest()
        ElseIf Visibility_Flag = "BTNADD" Then
            btnSave.Enabled = True
            btnAdd.Enabled = False
            btnModify.Enabled = False
            btnDelete.Enabled = False
            btnView.Enabled = False
            btnPrint.Enabled = False
        ElseIf Visibility_Flag = "BTNEDIT" Then
            btnSave.Enabled = True
            btnAdd.Enabled = False
            btnModify.Enabled = False
            btnDelete.Enabled = False
            btnSave.Enabled = False
            btnView.Enabled = False
            btnPrint.Enabled = False
        ElseIf Visibility_Flag = "BTNDELETE" Then
            btnSave.Enabled = True
            btnAdd.Enabled = False
            btnModify.Enabled = False
            btnSave.Enabled = False
            btnDelete.Enabled = False
            btnView.Enabled = False
            btnPrint.Enabled = False
        ElseIf Visibility_Flag = "BTNVIEW" Then
            btnSave.Enabled = False
            btnAdd.Enabled = False
            btnModify.Enabled = False
            btnDelete.Enabled = False
            btnView.Enabled = False
            btnPrint.Enabled = False
        End If


    End Sub
#End Region

#Region "SET FOCUS LAST CLICKED BTN "
    Private Sub Set_Focus_Last_Clicked_Btn(ByVal Last_Focused_Name As String)
        If Last_Focused_Btn = "ADD" Then
            btnAdd.Focus()
        ElseIf Last_Focused_Btn = "MODIFY" Then
            btnModify.Focus()
        ElseIf Last_Focused_Btn = "DELETE" Then
            btnDelete.Focus()
        ElseIf Last_Focused_Btn = "VIEW" Then
            btnView.Focus()
        ElseIf Last_Focused_Btn = "SAVE" Then
            btnAdd.Focus()
        End If
    End Sub
#End Region

#Region "Grid Column Visibility According To Book Configuration "
    Private Sub Grid_Column_Visibility_Acc_To_Book_Config()

        'If Challan_Data_Row("USE_GRADING_SHEET").ToString = "NO" Then  'FLAG Column
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FLAG") + 1).Visible = False
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FLAG") + 1).Visible = True
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1).Visible = True
        'End If

        'If Challan_Data_Row("SHOW_RD_CD_IN_ENTRY").ToString = "NO" Then 'SELVEDGE Column
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Visible = True
        'End If

        'If Challan_Data_Row("USEOFFER").ToString = "NO" Then 'DESIGN NO
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Visible = True
        'End If

        'If Challan_Data_Row("NEED_BILL_ADJ").ToString = "NO" Then 'SHADE NO
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Visible = True
        'End If

        'If Challan_Data_Row("OP3").ToString = "NO" Then 'PICK COLOUM
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PICK") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PICK") + 1).Visible = True
        'End If

        'If Challan_Data_Row("OP4").ToString = "NO" Then 'PICK RATE COLOUM
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PICKRATE") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PICKRATE") + 1).Visible = True
        'End If

        'If Challan_Data_Row("OP5").ToString = "NO" Then 'GREY RATE COLOUM
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("GREY_RATE") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("GREY_RATE") + 1).Visible = True
        'End If
        'If Challan_Data_Row("OP6").ToString = "NO" Then 'PROCESS RATE COLOUM
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1).Visible = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1).Visible = True
        'End If



        'Dim Total_Visible_Width As Integer = 0
        'Dim Item_Col_No_Index As Integer = GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Position
        'For i As Integer = 0 To GrdItem.Cols - 1
        '    If i <> Item_Col_No_Index Then
        '        If GrdItem.Column(i).Visible = True Then
        '            Total_Visible_Width = Total_Visible_Width + GrdItem.Column(i).Width
        '        End If
        '    End If
        'Next
        'GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Width = GrdItem.Width - (Total_Visible_Width + Item_Col_Width)

        Label_Position_Setting()
    End Sub
#End Region

#Region "Label Position Setting "
    Private Sub Label_Position_Setting()
        SetTotalObjectPosition("PICK", _DataTableGrid, GrdItem, lbl_Pcs_Total, lbl_Total)
        'SetTotalObjectPosition("WEIGHT", _DataTableGrid, GrdItem, lbl_Weight_Total, lbl_Total)
        'SetTotalObjectPosition("PCAVGWT", _DataTableGrid, GrdItem, lbl_Avg_Weight, lbl_Total)
        SetTotalObjectPosition("GMTR", _DataTableGrid, GrdItem, lbl_Gmtr_Total, lbl_Total)
        'SetTotalObjectPosition("PICK", _DataTableGrid, GrdItem, lbl_Avg_Pick, lbl_Total)
    End Sub
#End Region

#Region "Label Value Setting "
    Private Sub Label_Decimal_Setting()
        'If Val(lbl_Avg_Weight.Text) > 0 Then
        '    lbl_Avg_Weight.Text = FormatNumber(Val(lbl_Avg_Weight.Text), 3, TriState.True, TriState.False, TriState.True)
        'Else
        '    lbl_Avg_Weight.Text = ""
        'End If

        'If Val(lbl_Avg_Pick.Text) > 0 Then
        '    lbl_Avg_Pick.Text = FormatNumber(Val(lbl_Avg_Pick.Text), 0, TriState.False, TriState.False, TriState.True)
        'Else
        '    lbl_Avg_Pick.Text = ""
        'End If

        If Val(lbl_Gmtr_Total.Text) > 0 Then
            lbl_Gmtr_Total.Text = FormatNumber(Val(lbl_Gmtr_Total.Text), 2, TriState.False, TriState.False, TriState.True)
        Else
            lbl_Gmtr_Total.Text = ""
        End If

        'If Val(lbl_Weight_Total.Text) > 0 Then
        '    lbl_Weight_Total.Text = FormatNumber(Val(lbl_Weight_Total.Text), 3, TriState.True, TriState.False, TriState.True)
        'Else
        '    lbl_Weight_Total.Text = ""
        'End If

    End Sub

    Private Sub Label_Value_Nil_Rest()
        lbl_Pcs_Total.Text = ""
        lbl_Gmtr_Total.Text = ""
        'lbl_Weight_Total.Text = ""
        'lbl_Avg_Weight.Text = ""
        'lbl_Avg_Pick.Text = ""
    End Sub
#End Region

#Region "OFFER SAVE CODE "
    Private Sub SaveRecord()
        If ENTRY_MODE = "MODIFY" Then
            Dim _userwrits As String = obj_Party_Selection._userWrits("EDIT")
            If _userwrits = "N" Then
                MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Exit Sub
            End If
        End If

        Generate_Date_For_DataBase(txtChallanDate)




        _BookVNo = Generate_Book_Vno(Val(txtEntryNo.Text), _BookTrType)
        If ENTRY_MODE = "ADD" Then
            _TransctionNo = 0
            _BookVNo = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
            sqL = "SELECT TOP 1 ENTRYNO FROM Trn_Rayon_GreyDesp_Process WHERE BOOKVNO='" + Me._BookVNo + "' AND BOOKCODE='" & txtBookCode.Text & "' ORDER BY ENTRYNO DESC"
            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                _TransctionNo = (DefaltSoftTable.Rows(0).Item(0))
            End If
            If _TransctionNo > 0 Then
                If DefaltSoftTable.Rows.Count > 0 Then

                    sqL = "SELECT TOP 1 ENTRYNO FROM Trn_Rayon_GreyDesp_Process WHERE  BOOKCODE='" & txtBookCode.Text & "' ORDER BY ENTRYNO DESC"
                    sql_connect_slect()
                    If DefaltSoftTable.Rows.Count > 0 Then
                        _TransctionNo = (DefaltSoftTable.Rows(0).Item(0) + 1)
                    End If
                End If
                txtEntryNo.Text = (_TransctionNo)
            End If
        End If

        _BookVNo = Generate_Book_Vno(Val(txtEntryNo.Text), _BookTrType)




        If txt_AcOfCode.Text = "" Then
            txt_AcOfCode.Text = "0000-000000001"
        End If

        If txt_FinishRemarkCode.Text = "" Then
            txt_FinishRemarkCode.Text = "0000-000000001"
        End If

        If txt_SalesPartyCode.Text = "" Then
            txt_SalesPartyCode.Text = "0000-000000001"
        End If

        If txt_SelvCode.Text = "" Then txt_SelvCode.Text = "0000-000000001"
        If Txt_TransportCode.Text = "" Then Txt_TransportCode.Text = "0000-000000001"



        If txtSales_Date.Text = "" Or txtSales_Date.Text = "  /  /    " Then
            txtSales_Date.Text = txtChallanDate.Text
            'Generate_Date_For_DataBase(txtSales_Date)
        End If

        'Generate_Date_For_DataBase(txtSales_Date)

        If Val(txtWestPer.Text) = 0 Then
            txtWestPer.Text = "0.00"
        End If

        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
        Total_For_Grid_Item_Fields(, True)

        'If ENTRY_MODE = "ADD" Then
        _BookVNo = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
        'End If

        '_BookVNo = Generate_Book_Vno(Val(txtEntryNo.Text), _BookTrType)



        Fill_Design_No_And_Shade_No()
        Fill_Pcs_ID()
        Fill_Grid_Records_Into_DataTables()

        Dim _LastID As Integer = -1
        Try

            _LastID = SAVE_INTO_DATABASE_SQLSERVER()

            If _BookTrType = "GC-13" Then
                _SaveProcessHouseDebitNote()
            End If


            'If _LastID > 0 Then
            _FrmLoad = True
            Old_Date = txtChallanDate.Text
            _Last_Saved_Entry_No = Val(txtChallanDate.Text)
            If Challan_Data_Row("USE_STOCK").ToString = "YES" Then
                Pcs_Info_Change_In_Folding()
            End If


#Region "Edit Log Save"
            Dim _EntryType As String = ""
            If ENTRY_MODE = "ADD" Then
                _EntryType = "Add"
            ElseIf ENTRY_MODE = "MODIFY" Then
                _EntryType = "Edit"
            End If
            _EditLog(_EntryType)
#End Region


            MsgBox("Record Successfully Saved", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")

            '**** On Line Printing System Start
            If Challan_Data_Row("ON_LINE_PRINTING").ToString = "YES" And Challan_Data_Row("OFFER_MANAGE_BY").ToString = "YES" Then
                If MsgBox("Print Challan", MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "Print ?") = MsgBoxResult.Yes Then
                    Challan_Printing_After_Save()
                End If
            End If
            '**** On Line Printing System Finish

            Book_Name = txtBookName.Text
            Book_Code = txtBookCode.Text

            txt_AcOfCode.Text = ""
            txt_SalesPartyCode.Text = ""
            txt_FactoryCode.Text = ""
            txt_PartyCode.Text = ""
            txt_ProcessCode.Text = ""
            Txt_TransportCode.Text = ""

            'ObjCls_General.Blank_Object(Me)
            txtChallanDate.Text = Old_Date
            Command_Button_Visibility("LOAD")
            Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
            Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
            Clear_Grid(GrdItem, 2)
            Label_Value_Nil_Rest()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub _EditLog(ByVal _EntryType As String)
        Dim BookType As String = "Rayon Grey Rcpt Entry"
        Dim _Item As String = ""
        Dim _Rate As String = ""
        Dim _qty As String = ""
        Dim _Rateon As String = ""
        Dim _ItemDetail As String = lbl_Pcs_Total.Text
        Dim _BarcodeNo As String = ""

        'For i As Integer = 1 To GrdItem.Rows - 1
        '    If Val(Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("MTR_WEIGHT") + 1).Text) > 0 Then
        '        _Item = Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("ITEMNAME") + 1).Text & "-" & Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("SIZENAME") + 1).Text & "-" & Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("COLORNAME") + 1).Text
        '        Dim Qt As Double = Val(Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("MTR_WEIGHT") + 1).Text)
        '        Dim _Rt As Double = Val(Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("RATE") + 1).Text)
        '        _Rate = Format(_Rt, "0.00")
        '        _qty = Format(Qt, "0.00")
        '        _Rateon = Me.GrdItem.Cell(i, Me._DataTableGrid.Columns.IndexOf("CUTNAME") + 1).Text
        '        If _ItemDetail = "" Then
        '            _ItemDetail = "Quality : " & _Item & " ;Qty " & _qty & " " & _Rateon & " ;Rate " & _Rate
        '        Else
        '            _ItemDetail = _ItemDetail & " ;Quality : " & _Item & " ;Qty " & _qty & " " & _Rateon & " ;Rate " & _Rate
        '        End If
        '    End If
        'Next

        Dim _EditReason As String = ""
        Dim _PartyGstinno As String = ""
        _SaveUserEditLog(txtBookCode.Text,
                         txtBookName.Text,
                         BookType,
                         txtEntryNo.Text,
                         txtChallanNo.Text,
                         CDate(Date.Now).ToString(),
                         txtFactoryName.Text,
                         Txt_TransportName.Text,
                         txtFinishRemark.Text,
                         0.00,
                         _USERNAME,
                         _EntryType,
                         _EditReason,
                         CDate(Date.Now).ToString("yyyy-MM-dd"),
                         _BookVNo,
                         _ItemDetail,
                         txtChallanDate.Text,
                         lbl_Gmtr_Total.Text,
                         _PartyGstinno
                         )
    End Sub


    Private Sub Pcs_Info_Change_In_Folding()
        If Challan_Data_Row("OFFER_MANAGE_BY").ToString = "YES" Then
            Dim Update_Qry As String = ""
            Dim Grey_Mtr As Double = 0
            Dim Grey_Wt As Double = 0
            Dim Pcs_Avg_Wt As Double = 0
            Dim Pick As Double = 0
            Dim Item_Code As String = ""
            Dim Selv_Code As String = ""
            Dim Stk_Accode As String = ""
            Dim Rcpt_Accode As String = ""
            Dim Update_ID As Integer = 0
            Dim Total_Pcs_Updated As Integer = 0
            Dim Grey_Rcpt_Pcs_ID As String = ""
            For i As Int16 = 1 To GrdItem.Rows - 1
                Update_ID = 0
                Grey_Rcpt_Pcs_ID = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_RCPT_PCS_ID") + 1).Text
                Grey_Mtr = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                Grey_Wt = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text)
                Pcs_Avg_Wt = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text)
                Pick = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text)
                Item_Code = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text
                Selv_Code = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text
                Stk_Accode = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("STK_ACCOUNTCODE") + 1).Text
                Stk_Accode = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("STK_ACCOUNTCODE") + 1).Text
                Rcpt_Accode = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_RCPT_ACCOUNT_CODE") + 1).Text

                If Grey_Rcpt_Pcs_ID.ToString.Trim.Length > 0 Then
                    sqL = "UPDATE TRNGREYRCPT SET GMTR=" & Grey_Mtr & ", WEIGHT= " & Grey_Wt & ", PCAVGWT= " & Pcs_Avg_Wt & ",PICK= " & Pick & " WHERE GREY_RCPT_PCS_ID='" & Grey_Rcpt_Pcs_ID & "' "
                    'Update_ID = dbConnect.Fire_Query(Update_Qry.ToString)
                    sql_Data_Save_Delete_Update()

                    If Update_ID > 0 Then
                        Total_Pcs_Updated = Total_Pcs_Updated + 1
                    End If
                End If
            Next
        End If

    End Sub
    Private Sub Fill_Design_No_And_Shade_No()
        Try
            For i As Int16 = 1 To GrdItem.Rows - 1
                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) <> 0 Then
                    If Challan_Data_Row("USE_FOR_FINISH_STOCK").ToString = "WARPING BEAM" And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WESTPER") + 1).Text) = 0 Then
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WESTPER") + 1).Text = Val(txtWestPer.Text)
                    End If
                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = "" Then
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = "0000-000000001"
                    End If

                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "" Then
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
                    End If

                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "" Then
                        sqL = ("select Design_code from Mst_Fabric_Design where Item_Code='" & GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text & "' ").ToString()
                        sql_connect_slect()
                        Dim DESIGN_CODE As String = ""
                        If DefaltSoftTable.Rows.Count > 0 Then
                            DESIGN_CODE = DefaltSoftTable.Rows(0).Item(0)
                        End If
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = DESIGN_CODE
                        If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "" Then
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
                        End If
                    End If

                End If
            Next

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Fill_Pcs_ID()
        Try
            _ComapnyYearCode = COMPANY_TBL.Rows(0).Item("Comp_Year_Code").ToString.Trim.PadLeft(4, "0")
            Dim Pcs_ID As String = ""
            _ComapnyYearCode = _ComapnyYearCode.ToString.Trim.PadLeft(4, "0")

            Dim _strquery As New StringBuilder
            _strquery = New StringBuilder
            With _strquery
                .Append(" SELECT TOP 1 SUBSTRING(Grey_Desp_Pcs_ID,6,15) ")
                .Append(" FROM Trn_Rayon_GreyDesp_Process ")
                .Append(" WHERE 1=1 ")
                .Append(" AND LEFT(Grey_Desp_Pcs_ID,4)='" & _ComapnyYearCode & "' ")
                .Append(" ORDER BY Grey_Desp_Pcs_ID DESC ")
            End With
            sqL = _strquery.ToString

            'sqL = obj_Party_Selection.Last_Grey_Desp_Pcs_ID_From_TrnGreyDesp_Table(_SELECTEDCOMPANYCODE)
            sql_connect_slect()
            Dim Last_ID_Number As Integer = 0
            Dim Str_Qry As String = ""
            If DefaltSoftTable.Rows.Count > 0 Then
                Str_Qry = DefaltSoftTable.Rows(0).Item(0)
                Last_ID_Number = Val(Str_Qry) + 1
            Else
                Last_ID_Number = 1
            End If

            Dim Next_ID As String = ""

            For i As Int16 = 1 To GrdItem.Rows - 1
                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) <> 0 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf(Challan_Data_Row("GREY_MTR_FIELD_NAME").ToString.Trim) + 1).Text = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf(Challan_Data_Row("GREY_WT_FIELD_NAME").ToString.Trim) + 1).Text = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text
                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = "" Then
                        Next_ID = _ComapnyYearCode & "-" & Last_ID_Number.ToString.PadLeft(9, "0")
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = Next_ID
                        Last_ID_Number = Last_ID_Number + 1
                    End If
                End If
            Next

        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Sub

    Private Sub Fill_Grid_Records_Into_DataTables()
        Dim FieldDr As DataRow
        _DataTableGrid.Rows.Clear()
        For i As Int16 = 1 To GrdItem.Rows - 1

            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) > 0 Then
                'If Ask_Weft_AvgWt = "Y" Then
                '    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEFT_AVGWT") + 1).Text = WeftAvgWt
                '    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEFT_WEIGHT") + 1).Text = Math.Round(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) * Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEFT_AVGWT") + 1).Text), 4, MidpointRounding.AwayFromZero)
                'End If

                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "" Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
                End If
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = "" Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = "0000-000000001"
                End If
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "" Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
                End If
                FieldDr = _DataTableGrid.NewRow
                For j As Int16 = 1 To GrdItem.Cols - 1
                    If FieldDr.Table.Columns(j - 1).DataType.ToString <> "System.String" Then
                        FieldDr(j - 1) = Val(GrdItem.Cell(i, j).Text)
                    Else
                        FieldDr(j - 1) = (GrdItem.Cell(i, j).Text)
                    End If
                Next
                _DataTableGrid.Rows.Add(FieldDr)
            End If
        Next
    End Sub

    Private Function GridDetailsSaveQuery(ByRef arr_object(,) As String) As String
        '------------------------ DETAILS Table --------------------------------
        Dim strFilterString As String
        Dim QueryDetailTable As String = ""
        Dim Query_Auto_Grid(_DataTableGrid.Rows.Count, 4) As String

        strFilterString = "GMTR<>0"

        _ExtraFieldDataTable = New StringBuilder
        With _ExtraFieldDataTable
            .Append("ENTRYNO,")
            .Append("BOOKCODE,")
            .Append("BOOKTRTYPE,")
            .Append("BOOKVNO,")
            .Append("CHALLANNO,")
            .Append("CHALLANDATE,")
            .Append("PROCESSCODE,")
            .Append("FACTORYCODE,")
            .Append("ACCOUNTCODE,")
            .Append("ACOFCODE,")
            .Append("SALES_ACCOUNTCODE,")
            .Append("SALES_CHALLAN_NO,")
            .Append("SALES_DATE,")
            .Append("FD_PD,")
            .Append("IDP,")
            If Challan_Data_Row("USE_FOR_FINISH_STOCK").ToString <> "WARPING BEAM" Then
                .Append("WESTPER,")
            End If
            .Append("GREYMODE,")
            .Append("FINISHREMARK,")
            '.Append("WEFT_AVGWT,")
            .Append("GODOWNCODE")
            .Append(",FINISH_REMARK_CODE")
            .Append(",HEADERREMARK")
        End With


        Date_Formate1 = txtChallanDate.Text
        Date_Formate2 = txtSales_Date.Text
        Date_Formate_set()


        _ExtraField_Values_DataTable = New StringBuilder
        With _ExtraField_Values_DataTable
            .Append(txtEntryNo.Text & ",")
            .Append(_BookCode & ",")
            .Append(_BookTrType & ",")
            .Append(_BookVNo & ",")
            .Append(txtChallanNo.Text & ",")
            .Append(Date_1 & ",")
            '.Append(txt_ProcessCode.Text & ",")
            .Append(txt_FactoryCode.Text & ",")
            .Append(txt_FactoryCode.Text & ",")
            '.Append(txt_PartyCode.Text & ",")
            .Append(txt_FactoryCode.Text & ",")
            .Append(txt_AcOfCode.Text & ",")
            '.Append(txt_SalesPartyCode.Text & ",")
            .Append(txt_FactoryCode.Text & ",")
            .Append(txtSales_Challan_No.Text & ",")
            .Append(Date_2 & ",")
            .Append(txtFD_PD.Text & ",")
            .Append(Challan_Data_Row("IDP").ToString & ",")
            If Challan_Data_Row("USE_FOR_FINISH_STOCK").ToString <> "WARPING BEAM" Then
                .Append(Val(txtWestPer.Text) & ",")
            End If
            .Append(txtGreyMode.Text & ",")
            .Append(txtFinishRemark.Text & ",")
            '.Append(WeftAvgWt & ",")
            .Append(Txt_TransportCode.Text & ",")
            .Append(txt_FinishRemarkCode.Text & ",")
            .Append(txtHeaderRemark.Text)
        End With

        QueryDetailTable = ObjCls_General.GetQueryArray(Org_Grecy_Desp_Tbl_Name, "FORCELY_ADDED", strFilterString, Query_Auto_Grid, _DataTableGrid, _FieldNotRequiredForSave.ToString.ToUpper, _RecordsKeyFieldName, "", "", "N", _ExtraFieldDataTable.ToString.ToUpper, _ExtraField_Values_DataTable.ToString.ToUpper, _ExtraFieldOthers.ToString.ToUpper, _ExtraField_Values_Others.ToString.ToUpper, _FieldDefaultValues.ToString.ToUpper)
        GridDetailsSaveQuery = QueryDetailTable & ";"
        arr_object = Query_Auto_Grid


        If _BookTrType = "GC-13" Then
            For Each dr As DataRow In _DataTableGrid.Select
                dr("MTR_GREY_SALES_BY_GREY_PURCHASE") = dr("GMtr")
            Next
        End If

    End Function

    Private Function SAVE_INTO_DATABASE_SQLSERVER() As Integer
        Dim I As Integer = 0
        Try
            '---------------- Delete Previous Bill Sundry ---------------------------------- '
            sqL = " DELETE FROM " & Org_Grecy_Desp_Tbl_Name & " WHERE BOOKCODE='" & _BookCode & "' AND ENTRYNO=" & Val(txtEntryNo.Text) & ""
            sql_Data_Save_Delete_Update()

            Dim Array_Opening(0, 4) As String
            Dim Pcs_Row_No As Integer = 0
            '------ INSERT RECORDS SALES INVOICE -------------------------------
            GridDetailsSaveQuery(Array_Opening)
            For I = 0 To UBound(Array_Opening)
                If Array_Opening(I, 4) <> "" Then
                    strQuery = Array_Opening(I, 4)
                    sqL = strQuery.ToString
                    sql_Data_Save_Delete_Update()
                    'User_Log_Post(Org_Grecy_Desp_Tbl_Name, "GREY_DESP_PCS_ID", _DataTableGrid(Pcs_Row_No)("GREY_DESP_PCS_ID").ToString, _DataTableGrid(Pcs_Row_No)("PIECENO").ToString, _UserID, strQuery.ToString)
                    Pcs_Row_No = Pcs_Row_No + 1
                End If
            Next

        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Function

    Public Function Debit_Note_To_P_H_btn_Add_Modify_Delete_Click_Qry(ByVal Org_Finish_Rcpt_Tbl_Name As String, ByVal Txt_Dt As String, ByVal Book_Code As String) As String
        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT TOP 1 A.ENTRYNO, ")
            .Append(" FORMAT(A.CHALLANDATE,'dd/MM/yyyy') AS F_CHALLANDATE ")
            .Append(" FROM " & Org_Finish_Rcpt_Tbl_Name & "  AS A ")
            .Append(" WHERE 1=1  ")
            .Append(" AND A.CHALLANDATE>='" & Txt_Dt & "' ")
            .Append(" AND A.BOOKCODE='" & Book_Code & "'" & " ")
            .Append(" ORDER BY A.BOOKVNO DESC ")
        End With
        Return _strQuery.ToString
    End Function

    Public Function Last_Lump_ID_of_TrnFinishRcpt_Qry(ByVal Company_Code As String) As String
        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT TOP 1 ")
            .Append(" SUBSTRING(LUMP_ID,6,9) ")
            .Append(" FROM Trn_Rayon_FinishRcpt_Process ")
            .Append(" WHERE 1=1 ")
            .Append(" AND LEFT(LUMP_ID,4)='" & Company_Code & "' ")
            .Append(" ORDER BY LUMP_ID DESC ")
        End With
        Return _strQuery.ToString
    End Function
    Public Function Last_Lump_No_of_TrnFinishRcpt_Qry() As String
        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT TOP 1 LUMP_NO ")
            .Append(" FROM Trn_Rayon_FinishRcpt_Process ")
            .Append(" WHERE 1=1 ")
            .Append(" ORDER BY LUMP_NO DESC ")
        End With
        Return _strQuery.ToString
    End Function


    Private Sub _SaveProcessHouseDebitNote()
        Dim _TrnFinishRcptBookCode As String = "0001-000000118"
        Dim _Finish_Rcpt_Tbl_Name As String = "Trn_Rayon_FinishRcpt_Process"
        Dim _BookTrTypeFinishRcpt As String = "GR-PH"


        sqL = " DELETE FROM Trn_Rayon_FinishRcpt_Process  WHERE ProcessCode_Transfer='" & _BookVNo & "' "
        sql_Data_Save_Delete_Update()



        Dim Str_Qry As String = Debit_Note_To_P_H_btn_Add_Modify_Delete_Click_Qry(_Finish_Rcpt_Tbl_Name, Txt_Dt.Date_for_Database, _TrnFinishRcptBookCode)
        Dim TblTmp As New DataTable


        sqL = Str_Qry
        sql_connect_slect()
        TblTmp = DefaltSoftTable.Copy

        Dim Last_Entry_No As Integer = 0
        If TblTmp.Rows.Count > 0 Then
            Last_Entry_No = Val(TblTmp(0)("ENTRYNO").ToString)
        End If

        If Last_Entry_No > 0 Then
            Last_Entry_No = Last_Entry_No + 1
        Else
            Last_Entry_No = "1"
        End If


        Dim _Finish_RcptBookVNo As String = Generate_Book_Vno(Val(Last_Entry_No), _BookTrTypeFinishRcpt)
        Generate_Date_For_DataBase(txtChallanDate)



        For Each dr As DataRow In _DataTableGrid.Select
            Dim Pcs_ID As String = ""
            sqL = Last_Lump_ID_of_TrnFinishRcpt_Qry(_SELECTEDCOMPANYCODE)
            Dim Last_ID_Number As Integer = 1

            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                Last_ID_Number = Val(DefaltSoftTable.Rows(0).Item(0)) + 1
            End If

            Dim Next_ID As String = ""
            sqL = Last_Lump_No_of_TrnFinishRcpt_Qry()
            Dim Last_Lump_Number As Integer = 1

            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                Last_Lump_Number = Val(DefaltSoftTable.Rows(0).Item(0)) + 1
            End If


            Next_ID = _SELECTEDCOMPANYCODE & "-" & Last_ID_Number.ToString.PadLeft(9, "0")

            _strQuery = New StringBuilder
            With _strQuery
                .Append(" insert into Trn_Rayon_FinishRcpt_Process(  ")
                .Append("  EntryNo  ")
                .Append(" ,BookTrtype  ")
                .Append(" ,BookVno  ")
                .Append(" ,BookCode  ")
                .Append(" ,ProcessCode  ")
                .Append(" ,ChallanNo  ")
                .Append(" ,ChallanDate  ")
                .Append(" ,SrNo  ")
                .Append(" ,PieceNo  ")
                .Append(" ,GMtr  ")
                .Append(" ,PMtr  ")
                .Append(" ,Shk_Mtr  ")
                .Append(" ,Shk_Per  ")
                .Append(" ,Weight  ")
                .Append(" ,Grey_Desp_Pcs_ID  ")
                .Append(" ,Lump_ID  ")
                .Append(" ,Lump_No  ")
                .Append(" ,Fabric_ItemCode  ")
                .Append(" ,Fabric_DesignCode  ")
                .Append(" ,Fabric_ShadeCode  ")
                .Append(" ,Finish_Rcpt_Mtr  ")
                .Append(" ,DPR_Rcpt_Mtr  ")
                .Append(" ,Debit_Note_Mtr  ")
                .Append(" ,ProcessCode_Transfer  ")

                .Append(" ) Values (  ")
                .Append(" '" & Last_Entry_No & "'  ")
                .Append(" ,'" & _BookTrTypeFinishRcpt & "'  ")
                .Append(" ,'" & _Finish_RcptBookVNo & "'  ")
                .Append(" ,'" & _TrnFinishRcptBookCode & "'  ")
                .Append(" ,'" & txt_ProcessCode.Text & "'  ")
                .Append(" ,'" & Last_Entry_No & "'  ")
                .Append(" ,'" & txtChallanDate.Date_for_Database & "'  ")
                .Append(" ,'" & dr("SRNO") & "'  ")
                .Append(" ,'" & dr("PIECENO") & "'  ")
                .Append(" ,'" & dr("GMTR") & "'  ")
                .Append(" ,'" & dr("GMTR") & "'  ")
                .Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & dr("GREY_DESP_PCS_ID") & "'  ")
                .Append(" ,'" & Next_ID & "'  ")
                .Append(" ,'" & Last_Lump_Number & "'  ")
                .Append(" ,'" & dr("FABRIC_ITEMCODE") & "'  ")
                .Append(" ,'" & dr("FABRIC_DESIGNCODE") & "'  ")
                .Append(" ,'" & dr("FABRIC_SHADECODE") & "'  ")
                .Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & dr("GMTR") & "'  ")
                .Append(" ,'" & _BookVNo & "'  ")
                .Append(" ) ")
            End With

            sqL = _strQuery.ToString
            sql_Data_Save_Delete_Update()
        Next


    End Sub
#End Region
#Region "FORM VALIDATION "
    Private Function Validate_Form_Values() As Boolean
        Validate_Form_Values = False

        If _BookCode.Trim = "" Then
            MsgBox("Invalid Book Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtBookName.Focus()
            Exit Function
        ElseIf Val(lbl_Gmtr_Total.Text) = 0 Then
            GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
            GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
            MsgBox("Blank Piece Detail, Can't Save", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            Exit Function
        ElseIf txtChallanDate.Text = "  /  /    " Then
            MsgBox("Invalid Date", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtChallanDate.Focus()
            Exit Function
        ElseIf Val(txtEntryNo.Text) = 0 Then
            MsgBox("Invalid Entry No", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtEntryNo.Focus()
            Exit Function
        ElseIf txtFactoryName.Text = "" Or txt_FactoryCode.Text = "" Then
            MsgBox("Invalid Factory Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtFactoryName.Focus()
            Exit Function
            'ElseIf txtProcessName.Text = "" Or txt_ProcessCode.Text = "" Then
            '    MsgBox("Invalid Process Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            '    txtProcessName.Focus()
            '    Exit Function
            'ElseIf txtPartyName.Text = "" Or txt_PartyCode.Text = "" Then
            '    MsgBox("Invalid Party Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            '    txtPartyName.Focus()
            '    Exit Function
        Else
            Validate_Form_Values = True
        End If
    End Function
#End Region

#Region "Button Click Event "
    Private Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        If ENTRY_MODE = "VIEW" Then
            PNL_View.Visible = False
            _FrmLoad = True
            ENTRY_MODE = ""
            Old_Date = txtChallanDate.Text
            ObjCls_General.Blank_Object(Me)
            txtChallanDate.Text = Old_Date
            Clear_Grid(GrdItem, 2)
            Label_Value_Nil_Rest()
            _KeyFieldValue = 0
            Command_Button_Visibility("LOAD")
            Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
            Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
        Else
            Me.Close()
            Me.Dispose(True)
            LEDGER_ENTER_DISPLAY_FROM = ""
        End If
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If ENTRY_MODE = "MODIFY" Then
            Dim _userwrits As String = obj_Party_Selection._userWrits("EDIT")
            If _userwrits = "N" Then
                MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Exit Sub
            End If
        End If
        If Validate_Form_Values() = True Then
            _FrmLoad = True
            If txtSales_Date.Text = "  /  /    " Then txtSales_Date.Text = txtChallanDate.Text


            If lblBillNo.Text.Trim.Length > 0 Then
                If Challan_Data_Row("sales_group_code_filter_string").ToString() = "YES" Then
                    If ENTRY_MODE = "MODIFY" Then
                        If _CheckModifyMtr <> lbl_Gmtr_Total.Text Then
                            MsgBox("Old & New Mtr Not Match", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                        End If
                    End If
                End If
            End If

            SaveRecord()
            _FrmLoad = False
            If Modify_From_View = True Then
                ENTRY_MODE = "VIEW"
            End If
        End If
    End Sub
    Private Sub _textbox_enabled()
        txtProcessName.Enabled = True
        txtItemName.Enabled = True
        txtFactoryName.Enabled = True
        txtPartyName.Enabled = True
        txtSales_Party_Name.Enabled = True
        txtChallanNo.Enabled = True
        txtChallanDate.Enabled = True
        txtFD_PD.Enabled = True
        txtSelvName.Enabled = True
        Txt_MarkaShow.Enabled = True
        Txt_MarkaShow.Text = "YES"
    End Sub
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        lblBillNo.Text = ""
        lblBillNo2.Text = ""
        Txt_TransportCode.Text = ""

        Dim _userwrits As String = obj_Party_Selection._userWrits("ADD")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        txtPartyName.Enabled = True
        Item_Master_Avg_Wt = 0
        Item_Master_Wt_Variance = 0

        Modify_From_View = False
        _FrmLoad = False

        ENTRY_MODE = "ADD"
        Last_Focused_Btn = "ADD"
        txtBookName.Visible = True
        Command_Button_Visibility("BTNADD")

        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)

        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code

        _textbox_enabled()

        txtBookName.Focus()
        txtBookName.Select()
        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
    End Sub
    Private Sub btnModify_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnModify.Click
        Item_Master_Avg_Wt = 0
        Item_Master_Wt_Variance = 0
        Dim _userwrits As String = obj_Party_Selection._userWrits("EDIT")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        Modify_From_View = False
        _FrmLoad = False
        ENTRY_MODE = "MODIFY"
        Last_Focused_Btn = "MODIFY"
        txtBookName.Visible = True
        Command_Button_Visibility("BTNEDIT")

        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)
        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code

        GrdItem.Enabled = False

        _textbox_enabled()

        txtBookName.Focus()
        txtBookName.Select()
    End Sub
    Private Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Item_Master_Avg_Wt = 0
        Item_Master_Wt_Variance = 0
        Dim _userwrits As String = obj_Party_Selection._userWrits("DELETE")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        Modify_From_View = False
        _FrmLoad = False
        ENTRY_MODE = "DELETE"
        Last_Focused_Btn = "DELETE"
        txtBookName.Visible = True
        Command_Button_Visibility("BTNDELETE")

        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)
        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code

        txtBookName.Focus()
        txtBookName.Select()
    End Sub

    Private Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        _FrmLoad = False
        Dim _userwrits As String = obj_Party_Selection._userWrits("VIEW")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        'cmbSeek.SelectedIndex = 1
        ENTRY_MODE = "VIEW"
        Last_Focused_Btn = "VIEW"
        txtBookName.Visible = True
        Command_Button_Visibility("BTNVIEW")

        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)
        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code


        txt_From.Text = Main_MDI_Frm.FINE_YEAR_START.Text
        txt_To.Text = obj_Party_Selection.GetFinancaleYearDate("")
        Txt_EntryType.Text = "SUMMERY"

        txtBookName.Focus()
        txtBookName.Select()
    End Sub
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim _userwrits As String = obj_Party_Selection._userWrits("PRINT")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        SELECTION_BUTTON = "Print"

        'Process_GreyRecPrinting.FORM_SELECTION_BY.Text = "ENTRY_DATA_FORM"
        'Process_GreyRecPrinting.cmd_No_Wise.Focus()
        'Process_GreyRecPrinting.ShowDialog()

    End Sub
#End Region

#Region "Master Selection Code "
    Private Sub txtBookName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBookName.GotFocus
        'If PNL_Stk.Visible = True Then
        '    Grd_Stk.Focus()
        '    Grd_Stk.Select()
        'End If
    End Sub
    Private Sub txtBookName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBookName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then
            Exit Sub
        End If

        Dim Old_Stk_Select_By As String = Stk_Select_By
        DispList = False
        If Asc(e.KeyChar) = 13 Then
            If Len(Trim(txtBookName.Text)) = 0 Then DispList = True
            'txtEntryNo.Focus()
            'txtEntryNo.SelectAll()
        Else
            DispList = True
        End If

        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            'Call SL1.Selection_list_Single(Me, TypeClass.MASTERTYPE.BOOK, txtBookName, txtBookCode, " AND BOOKCATEGORY='GREY-CHALLAN'", Me.Name, , Tbl_Grey_Chl_Book)
            BOOK_BHEWAR = ""
            'BOOK_CATGER = "GREY-CHALLAN' AND  OP32 IS NULL OR OP32='RAYON"
            BOOK_CATGER = "GREY-CHALLAN' AND OP32='RAYON"
            Party_selection.txtSearch.Text = txtBookName.Text
            obj_Party_Selection.BOOK_SELECTION_FORM_NAME()
            txtBookName.Text = MULTY_SELECTION_COLOUM_1_DATA
            txtBookCode.Text = MULTY_SELECTION_COLOUM_3_DATA

            _BookCode = txtBookCode.Text
            Book_Name = txtBookName.Text
            Book_Code = txtBookCode.Text

            If _BookCode = "" Then
                Exit Sub
            End If

            If _BookCode <> "" Then
                Dim TmpTbl As New DataTable
                sqL = "select * from mstbook where bookcode='" & _BookCode & "' "
                sql_connect_slect()
                TmpTbl = DefaltSoftTable.Copy

                For Each dr As DataRow In TmpTbl.Select
                    If dr.IsNull("sales_group_code_filter_string") Then dr("sales_group_code_filter_string") = ""
                Next

                If TmpTbl.Rows.Count > 0 Then
                    Challan_Data_Row = TmpTbl(0)
                    Stk_Select_By = Challan_Data_Row("STK_LIST_ACC_TO").ToString
                    Txt_StockSelectionBy.Text = Challan_Data_Row("STK_LIST_ACC_TO").ToString

                    AcCode_Filter_String = TmpTbl(0)("group_code_filter_string").ToString
                    _BookTrType = TmpTbl(0)("BOOKTRTYPE").ToString
                    _AutoAvgweightToWeight = TmpTbl(0)("OP7").ToString




                End If
                If ENTRY_MODE <> "VIEW" Then
                    _DefaultColOfGrid = _DataTableGrid.Columns.IndexOf("SRNO") + 1
                    GrdItem.Cell(1, _DefaultColOfGrid).SetFocus()

                    SendKeys.Send("{tab}")
                Else

                    SendKeys.Send("{tab}")
                    Exit Sub
                End If
            End If
        End If

        If Old_Stk_Select_By <> Stk_Select_By Then
            GrdItem.Visible = False
            Define_Grid_Item_ColName()
            GenerateTable(_DataTableGrid, GrdItem)
            GridFormatting(_DataTableGrid, GrdItem)
            GrdItem.Rows = 2
            GrdItem.Visible = True
            GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
        End If

        'If Challan_Data_Row("USE_STOCK").ToString <> "YES" Then
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PIECENO") + 1).Locked = False
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Locked = False
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Locked = False
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Locked = False
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PICK") + 1).Locked = False
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PIECENO") + 1).Locked = True
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Locked = True
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Locked = True
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Locked = True
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("PICK") + 1).Locked = False
        'End If

        Str_In_Factory_Code = Replace(Challan_Data_Row("FACTORY_FILTER_STRING").ToString, "#", "'")
        Str_In_Grey_Party_Code = Replace(Challan_Data_Row("GREY_PARTY_FILTER_STRING").ToString, "#", "'")
        Str_In_Sales_Party_Code = Replace(Challan_Data_Row("SALES_PARTY_FILTER_STRING").ToString, "#", "'")
        Str_In_Process_Code = Replace(Challan_Data_Row("PROCESS_FILTER_STRING").ToString, "#", "'")
        'SendKeys.Send("{tab}")
        e.Handled = True
    End Sub
    Private Sub txtItemName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtItemName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True

        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            Party_selection.Label4.Text = "Fabric_Item_Master_Frm"
            Party_selection.txtSearch.Text = txtItemName.Text
            'obj_Party_Selection.SINGLE_ITEM_SELECTION()
            Dim _FilterMillcode As String = " AND ( A.OP7='" & txt_FactoryCode.Text & "'  OR A.ID='0000-000000001' )"
            obj_Party_Selection.MillWiseQualitySelection(_FilterMillcode, "SINGLE")

            txtItemName.Text = MULTY_SELECTION_COLOUM_1_DATA
            txtFabricItemCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            Return_Master_Name = txtItemName.Text
            If ENTRY_MODE = "ADD" Then
                If txtItemName.Text <> "" Then
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = txtItemName.Text
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text = txtFabricItemCode.Text
                    If Challan_Data_Row("DATA_IMPORT").ToString.Length > 0 And ENTRY_MODE = "ADD" And Mid(Challan_Data_Row("DATA_IMPORT").ToString, 1, 3) = "YES" Then
                        For i As Int16 = 1 To GrdItem.Rows - 1
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = txtItemName.Text
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text = txtFabricItemCode.Text
                        Next
                    End If
                End If
            End If
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub txtItemName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemName.LostFocus
        If ENTRY_MODE = "ADD" Then

            If txtFabricItemCode.Text <> "" Then
                Dim Tmp_Tb As New DataTable
                sqL = "SELECT TOP 1 PICK,YARNWEST AS YARN_WESTAGE_PER,FABRICTYP AS fd_pd_td,WTPERMTR AS Avg_Weight,WTVERIANCE AS avg_weight_variance from mstfabricitem where ID='" & txtFabricItemCode.Text & "' "
                sql_connect_slect()
                Tmp_Tb = DefaltSoftTable.Copy
                If Tmp_Tb.Rows.Count > 0 Then
                    Item_Master_Avg_Wt = Val(Tmp_Tb(0)("avg_weight").ToString)
                    Item_Master_Wt_Variance = Val(Tmp_Tb(0)("avg_weight_variance").ToString)
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("AVG_WEIGHT") + 1).Text = Item_Master_Avg_Wt
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("AVG_WEIGHT_VARIANCE") + 1).Text = Item_Master_Wt_Variance
                    If Challan_Data_Row("USE_STOCK").ToString <> "YES" Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text = Val(Tmp_Tb(0)("PICK").ToString)
                    End If

                    If Val(txtWestPer.Text) = 0 Then
                        txtWestPer.Text = Tmp_Tb(0)("YARN_WESTAGE_PER").ToString
                    End If
                    txtFD_PD.Text = IIf(Tmp_Tb(0)("FD_PD_TD").ToString <> "0", Tmp_Tb(0)("FD_PD_TD").ToString, txtFD_PD.Text)
                End If
            End If
        End If


    End Sub
    Private Sub txtItemName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemName.Validated
        If _FrmLoad = True Then Exit Sub

        If txtItemName.Text = "" Or txt_ItemCode.Text <> "" Then
            If Return_Master_Name <> "" Then
                txtItemName.Text = Return_Master_Name
                Return_Master_Name = ""
            End If
        End If
        Return_Master_Name = ""

        If Trim(txtItemName.Text) = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtItemName.Focus()
            txtItemName.Select()
        End If
    End Sub
    Private Sub txtPartyName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPartyName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = False
        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            Party_selection.Label4.Text = "Master_frm"
            Party_selection.txtSearch.Text = txtPartyName.Text
            Dim Factroy_Code As String = ""
            sqL = "SELECT * FROM MstBook WHERE BookCode='" & Book_Code & "'"
            sql_connect_slect()
            Factroy_Code = DefaltSoftTable.Rows(0).Item("GREY_PARTY_FILTER_STRING")
            GROUP_WISE_MULTY_PARTY_SELECT = ""
            If Factroy_Code > "" Then
                Factroy_Code = Replace(Factroy_Code, "#", "'")
                GROUP_WISE_MULTY_PARTY_SELECT = " AND A.GROUPCODE IN " & Factroy_Code
            End If
            obj_Party_Selection.Invoice_Party_Selection()
            txtPartyName.Text = MULTY_SELECTION_COLOUM_1_DATA
            txt_PartyCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            Return_Master_Name = txtPartyName.Text
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub txtPartyName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPartyName.Validated
        If _FrmLoad = True Then Exit Sub

        If txtPartyName.Text = "" Or txt_PartyCode.Text <> "" Then
            If Return_Master_Name <> "" Then
                txtPartyName.Text = Return_Master_Name
                Return_Master_Name = ""
            End If
        End If
        Return_Master_Name = ""

        If Trim(txtPartyName.Text) = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtPartyName.Focus()
            txtPartyName.Select()
        End If
    End Sub
    Private Sub txtSales_Party_Name_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSales_Party_Name.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True
        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            e.KeyChar = ""
            Party_selection.Label4.Text = "Master_frm"
            Party_selection.txtSearch.Text = txtSales_Party_Name.Text
            Dim Factroy_Code As String = ""
            sqL = "SELECT * FROM MstBook WHERE BookCode='" & Book_Code & "'"
            sql_connect_slect()
            Factroy_Code = DefaltSoftTable.Rows(0).Item("SALES_PARTY_FILTER_STRING")
            Factroy_Code = Replace(Factroy_Code, "#", "'")
            GROUP_WISE_MULTY_PARTY_SELECT = " AND A.GROUPCODE IN " & Factroy_Code
            obj_Party_Selection.Invoice_Party_Selection()
            txtSales_Party_Name.Text = MULTY_SELECTION_COLOUM_1_DATA
            txt_SalesPartyCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            Return_Master_Name = txtSales_Party_Name.Text
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub txtSales_Party_Name_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSales_Party_Name.Validated
        If _FrmLoad = True Then Exit Sub

        If txtSales_Party_Name.Text = "" Or txt_SalesPartyCode.Text <> "" Then
            If Return_Master_Name <> "" Then
                txtSales_Party_Name.Text = Return_Master_Name
                Return_Master_Name = ""
            End If
        End If
        Return_Master_Name = ""

        If Trim(txtSales_Party_Name.Text) = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtSales_Party_Name.Focus()
            txtSales_Party_Name.Select()
        End If
    End Sub
    Private Sub txtFactoryName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFactoryName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True

        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            Party_selection.Label4.Text = "Master_frm"
            Party_selection.txtSearch.Text = txtFactoryName.Text
            Party_selection.txtSearch.SelectAll()
            'FACTORY_SELECTION()
            obj_Party_Selection.Invoice_Party_Selection()
            If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                txtFactoryName.Text = MULTY_SELECTION_COLOUM_1_DATA
                txt_FactoryCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            End If
            Return_Master_Name = txtFactoryName.Text
            SendKeys.Send("{tab}")
            End If
    End Sub
    Public Sub FACTORY_SELECTION()
        Try
            Dim Factroy_Code As String = ""
            sqL = "SELECT * FROM MstBook WHERE BookCode='" & Book_Code & "'"
            sql_connect_slect()
            Factroy_Code = DefaltSoftTable.Rows(0).Item("FACTORY_FILTER_STRING")
            Factroy_Code = Replace(Factroy_Code, "#", "'")
            GROUP_WISE_MULTY_PARTY_SELECT = " AND A.GROUPCODE IN " & Factroy_Code
            obj_Party_Selection.Invoice_Party_Selection()
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Sub

    Private Sub txtFactoryName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFactoryName.Validated
        If _FrmLoad = True Then Exit Sub

        If txtFactoryName.Text = "" Or txt_FactoryCode.Text <> "" Then
            If Return_Master_Name <> "" Then
                txtFactoryName.Text = Return_Master_Name
                Return_Master_Name = ""
            End If
        End If
        Return_Master_Name = ""

        If Trim(txtFactoryName.Text) = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtFactoryName.Focus()
            txtFactoryName.Select()
        End If
    End Sub
    Private Sub txtProcessName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtProcessName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True

        'If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
        '    Party_selection.Label4.Text = "Master_frm"
        '    Party_selection.TextBox1.Text = txtProcessName.Text
        '    Dim Factroy_Code As String = ""
        '    sqL = "SELECT * FROM MstBook WHERE BookCode='" & Book_Code & "'"
        '    sql_connect_slect()
        '    Factroy_Code = DefaltSoftTable.Rows(0).Item("PROCESS_FILTER_STRING")
        '    Factroy_Code = Replace(Factroy_Code, "#", "'")
        '    GROUP_WISE_MULTY_PARTY_SELECT = " AND A.GROUPCODE IN " & Factroy_Code
        '    obj_Party_Selection.Invoice_Party_Selection()
        '    txtProcessName.Text = MULTY_SELECTION_COLOUM_1_DATA
        '    txt_ProcessCode.Text = MULTY_SELECTION_COLOUM_3_DATA
        '    Return_Master_Name = txtProcessName.Text
        '    SendKeys.Send("{tab}")
        'End If

        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            Party_selection.Label4.Text = "Master_frm"
            Party_selection.txtSearch.Text = txtPartyName.Text
            Dim Factroy_Code As String = ""
            'sqL = "SELECT * FROM MstBook WHERE BookCode='" & Book_Code & "'"
            'sql_connect_slect()
            'Factroy_Code = DefaltSoftTable.Rows(0).Item("GREY_PARTY_FILTER_STRING")
            'GROUP_WISE_MULTY_PARTY_SELECT = ""
            'If Factroy_Code > "" Then
            '    Factroy_Code = Replace(Factroy_Code, "#", "'")
            '    GROUP_WISE_MULTY_PARTY_SELECT = " AND A.GROUPCODE IN " & Factroy_Code
            'End If
            obj_Party_Selection.Invoice_Party_Selection()
            txtPartyName.Text = MULTY_SELECTION_COLOUM_1_DATA
            txt_PartyCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            txtProcessName.Text = MULTY_SELECTION_COLOUM_1_DATA
            txt_ProcessCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            Return_Master_Name = txtPartyName.Text
            SendKeys.Send("{tab}")
        End If

    End Sub

    Private Sub txtProcessName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProcessName.Validated
        If _FrmLoad = True Then Exit Sub

        If txtProcessName.Text = "" Or txt_ProcessCode.Text <> "" Then
            If Return_Master_Name <> "" Then
                txtProcessName.Text = Return_Master_Name
                Return_Master_Name = ""
            End If
        End If
        Return_Master_Name = ""

        If Trim(txtProcessName.Text) = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtProcessName.Focus()
            txtProcessName.Select()
        End If
    End Sub
    Private Sub txtSelvName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSelvName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True

        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            Party_selection.Label4.Text = "Selvedge"
            Party_selection.txtSearch.Text = txtSelvName.Text
            obj_Party_Selection.Single_Selvedge_Selection()
            txtSelvName.Text = MULTY_SELECTION_COLOUM_1_DATA
            txt_SelvCode.Text = MULTY_SELECTION_COLOUM_3_DATA

            Return_Master_Name = txtSelvName.Text
            SendKeys.Send("{tab}")
            If ENTRY_MODE = "ADD" Then
                If txtSelvName.Text <> "" Then
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Text = txtSelvName.Text
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = txt_SelvCode.Text
                    If Challan_Data_Row("DATA_IMPORT").ToString.Length > 0 And ENTRY_MODE = "ADD" And Mid(Challan_Data_Row("DATA_IMPORT").ToString, 1, 3) = "YES" Then
                        For i As Int16 = 1 To GrdItem.Rows - 1
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Text = txtSelvName.Text
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = txt_SelvCode.Text
                        Next
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub txtSelvName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSelvName.Validated
        If _FrmLoad = True Then Exit Sub

        If txtSelvName.Text = "" Or txt_SelvCode.Text <> "" Then
            If Return_Master_Name <> "" Then
                txtSelvName.Text = Return_Master_Name
                Return_Master_Name = ""
            End If
        End If
        Return_Master_Name = ""

        If Trim(txtSelvName.Text) = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtSelvName.Focus()
            txtSelvName.Select()
        End If
    End Sub

    Private Sub txtFinishRemark_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFinishRemark.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True

        If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
            Party_selection.Label4.Text = "Remaek_frm"
            Party_selection.txtSearch.Text = txtFinishRemark.Text
            obj_Party_Selection.SINGLE_Finish_Remark_SELECTION()
            If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                txtFinishRemark.Text = MULTY_SELECTION_COLOUM_1_DATA
                txt_FinishRemarkCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            End If

            'If ENTRY_MODE = "ADD" Then
            '    If txtFinishRemark.Text <> "" Then
            '        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("FLAG") + 1).Text = "1"
            '        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1).Text = txtFinishRemark.Text
            '        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = txt_FinishRemarkCode.Text
            '        If Challan_Data_Row("DATA_IMPORT").ToString.Length > 0 And ENTRY_MODE = "ADD" And Mid(Challan_Data_Row("DATA_IMPORT").ToString, 1, 3) = "YES" Then
            '            For i As Int16 = 1 To GrdItem.Rows - 1
            '                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1).Text = txtFinishRemark.Text
            '                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = txt_FinishRemarkCode.Text
            '            Next
            '        End If
            '    End If
            'End If
            SendKeys.Send("{TAB}")
        End If

    End Sub
    Private Sub txtFinishRemark_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinishRemark.Validated
        If _FrmLoad = True Then Exit Sub

        If txtFinishRemark.Text = "" Or txt_FinishRemarkCode.Text = "" Then
            MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtFinishRemark.Focus()
            txtFinishRemark.Select()
        End If
    End Sub
#End Region

#Region "Book Name Validated "

    Public Function Last_Transaction_Data_From_TrnGreyDesp_Table_According_To_BookCode(ByVal Book_Code As String) As String
        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT TOP 1 A.*, convert(varchar,  A.CHALLANDATE, 103) AS F_CHALLANDATE, ")
            .Append(" convert(varchar,  A.SALES_DATE, 103)  AS F_SALES_DATE, ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME, C.ACCOUNTNAME AS FACTORYNAME, ")
            .Append(" D.ACCOUNTNAME AS PARTYNAME, E.ITENNAME AS FABRIC_ITEMNAME,E.WTPERMTR AS AVG_WEIGHT,E.WTVERIANCE AS AVG_WEIGHT_VARIANCE, ")
            .Append(" F.Design_Name AS FABRIC_DESIGN_NO, G.SHADE AS FABRIC_SHADE_NO, ")
            .Append(" H.REMARKNAME AS FINISHREMARK, I.SELVEDGE_NAME AS SELVNAME , (A.GMTR) AS F_GMTR, ")
            .Append(" (A.WEIGHT) AS F_WEIGHT,(A.PCAVGWT) AS F_PCAVGWT, ")
            .Append(" J.ACCOUNTNAME AS SALES_PARTY_NAME,K.AC_NAME AS SALES_ACOF_NAME ")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A, MstMasterAccount AS B, MstMasterAccount AS C, MstMasterAccount AS D, ")
            .Append(" MSTFABRICITEM AS E, Mst_Fabric_Design AS F, Mst_Fabric_Shade AS G, MSTREMARK AS H, Mst_selvedge AS I, ")
            .Append(" MstMasterAccount AS J,Mst_Acof_Supply AS K ")
            .Append(" WHERE 1=1 And A.PROCESSCODE=B.ACCOUNTCODE And A.FACTORYCODE=C.ACCOUNTCODE ")
            .Append(" And A.SALES_ACCOUNTCODE=J.ACCOUNTCODE AND A.ACOFCODE=K.ID ")
            .Append(" And A.ACCOUNTCODE=D.ACCOUNTCODE And ")
            .Append(" A.FABRIC_ITEMCODE=E.ID And A.FABRIC_DESIGNCODE=F.Design_code ")
            .Append(" And A.FABRIC_SHADECODE=G.ID And  A.FINISH_REMARK_CODE=H.REMARKCODE ")
            .Append(" And A.SELVCODE=I.ID ")
            .Append(" AND A.BOOKCODE='" & Book_Code & "'" & "  ")
            .Append(" ORDER BY ENTRYNO DESC ")

            '.Append(" SELECT TOP 1 A.* FROM Trn_Rayon_GreyDesp_Process AS A  WHERE 1=1  AND A.BOOKCODE='" & Book_Code & "'" & "  ORDER BY ENTRYNO DESC  ")

        End With
        Return _strQuery.ToString
    End Function


    Private Sub txtBookName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBookName.Validated
        If _FrmLoad = True Then Exit Sub

        If txtBookCode.Text = "" Or _BookCode = "" Then
            txtBookName.Focus()
            txtBookName.Select()
            Exit Sub
        Else
            If ENTRY_MODE = "VIEW" Then
                Get_View_Query()
            Else
                Dim TmpTbl As New DataTable
                sqL = "select * from mstbook where bookcode='" & _BookCode & "' "
                sql_connect_slect()
                TmpTbl = DefaltSoftTable.Copy

                If TmpTbl.Rows.Count > 0 Then
                    AcCode_Filter_String = TmpTbl(0)("group_code_filter_string").ToString
                    _BookTrType = TmpTbl(0)("BOOKTRTYPE").ToString
                End If

                Str_In_Factory_Code = Replace(Challan_Data_Row("FACTORY_FILTER_STRING").ToString, "#", "'")
                Str_In_Grey_Party_Code = Replace(Challan_Data_Row("GREY_PARTY_FILTER_STRING").ToString, "#", "'")
                Str_In_Sales_Party_Code = Replace(Challan_Data_Row("SALES_PARTY_FILTER_STRING").ToString, "#", "'")
                Str_In_Process_Code = Replace(Challan_Data_Row("PROCESS_FILTER_STRING").ToString, "#", "'")

                If Challan_Data_Row("BEHAVIOUR").ToString = "JOB" Then
                    lbl_Grey_Party_Name.Text = "Job Party Name"
                ElseIf Challan_Data_Row("BEHAVIOUR").ToString = "SALE" Then
                    lbl_Grey_Party_Name.Text = "Sales Party Name"
                ElseIf Challan_Data_Row("BEHAVIOUR").ToString = "PURC" Then
                    lbl_Grey_Party_Name.Text = "Purchase Party Name"
                ElseIf Challan_Data_Row("BEHAVIOUR").ToString = "OWN" Then
                    lbl_Grey_Party_Name.Text = "Own Account Name"
                End If

                GrdItem.AutoRedraw = False
                Grid_Column_Visibility_Acc_To_Book_Config()
                GrdItem.Refresh()
                GrdItem.AutoRedraw = True

                Ctrl_Visibility_With_One_Grid(True, Me.Controls, GrdItem)

                If Challan_Data_Row("BEHAVIOUR").ToString = "SALES" Then
                    Sales_Detail_Visibility_Code(True)
                Else
                    Sales_Detail_Visibility_Code(False)
                End If

                If _BookCode = "0001-000000106" Then
                    txtChallanDate.Check_Start_Date_Value_FY = "NO"
                End If

                sqL = Last_Transaction_Data_From_TrnGreyDesp_Table_According_To_BookCode(_BookCode)
                sql_connect_slect()
                Dim tblTmp As New DataTable
                tblTmp = DefaltSoftTable.Copy

                Dim Last_Entry_No As Integer = 0
                If tblTmp.Rows.Count > 0 Then
                    Last_Entry_No = Val(tblTmp(0)("ENTRYNO").ToString)
                End If

                If ENTRY_MODE = "ADD" Then
                    txtEntryNo.Text = Last_Entry_No + 1
                    If Last_Entry_No > 0 Then
                        txtChallanDate.Text = tblTmp(0)("F_CHALLANDATE").ToString
                        txtEntryNo.Text = Last_Entry_No + 1
                        txtGreyMode.Text = "DEEMED"
                        txtChallanNo.Text = Val(tblTmp.Rows(0)("CHALLANNO").ToString) + 1
                        txtSales_Challan_No.Text = tblTmp.Rows(0)("SALES_CHALLAN_NO").ToString
                        txtGreyMode.Text = tblTmp.Rows(0)("GREYMODE").ToString
                        txt_FactoryCode.Text = tblTmp.Rows(0)("FACTORYCODE").ToString
                        txtFactoryName.Text = tblTmp.Rows(0)("FACTORYNAME").ToString
                        txt_ProcessCode.Text = tblTmp.Rows(0)("PROCESSCODE").ToString
                        txtProcessName.Text = tblTmp.Rows(0)("PROCESSNAME").ToString
                        txt_PartyCode.Text = tblTmp.Rows(0)("ACCOUNTCODE").ToString
                        txtPartyName.Text = tblTmp.Rows(0)("PARTYNAME").ToString
                        txtItemName.Text = tblTmp.Rows(0)("FABRIC_ITEMNAME").ToString
                        txtSelvName.Text = tblTmp.Rows(0)("SELVNAME").ToString
                        txtWestPer.Text = Format(Val(tblTmp.Rows(0)("WESTPER").ToString), "0.00")
                        txtFD_PD.Text = tblTmp.Rows(0)("FD_PD").ToString
                        txtFinishRemark.Text = tblTmp.Rows(0)("FINISHREMARK").ToString
                        txtHeaderRemark.Text = tblTmp.Rows(0)("HEADERREMARK").ToString
                        txt_ItemCode.Text = tblTmp.Rows(0)("FABRIC_ITEMCODE").ToString
                        txt_SelvCode.Text = tblTmp.Rows(0)("SELVCODE").ToString
                        txtFabricItemCode.Text = tblTmp.Rows(0)("FABRIC_ITEMCODE").ToString
                        txt_FinishRemarkCode.Text = tblTmp.Rows(0)("FINISH_REMARK_CODE").ToString
                        txtSales_Party_Name.Text = tblTmp.Rows(0)("SALES_PARTY_NAME").ToString
                        txt_SalesPartyCode.Text = tblTmp.Rows(0)("SALES_ACCOUNTCODE").ToString
                        txtSales_AcOf_Name.Text = tblTmp.Rows(0)("SALES_ACOF_NAME").ToString
                        'MsgBox(txtWestPer.Text)
                    Else
                        txtChallanDate.Text = ObjCls_General.GetTodayDate_British
                        txtEntryNo.Text = "1"
                        txtFD_PD.Text = "FD"
                        txtGreyMode.Text = "DEEMED"
                    End If
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                    If Challan_Data_Row("BEHAVIOUR").ToString = "SALES" Then
                        sqL = " select max(cast((CASE WHEN SALES_CHALLAN_NO NOT LIKE '%[^0-9]%' THEN SALES_CHALLAN_NO END) as int)) AS max_int_no  FROM Trn_Rayon_GreyDesp_Process"
                        sql_connect_slect()
                        If DefaltSoftTable.Rows.Count > 0 Then
                            For Each dr As DataRow In DefaltSoftTable.Select
                                If dr.IsNull("max_int_no") Then dr("max_int_no") = 0
                            Next
                            txtSales_Challan_No.Text = DefaltSoftTable.Rows(0).Item(0) + 1
                        Else
                            txtSales_Challan_No.Text = 1
                        End If
                        txtSales_Date.Text = txtChallanDate.Text
                    End If
                    txtProcessName.Visible = True
                    txtItemName.Visible = True
                    txtEntryNo.Focus()
                    txtEntryNo.Select()
                ElseIf ENTRY_MODE = "MODIFY" Or ENTRY_MODE = "DELETE" Then
                    If Last_Entry_No = 0 Then
                        _FrmLoad = True
                        txtChallanDate.Text = ObjCls_General.GetTodayDate_British
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        _KeyFieldValue = 0
                        Command_Button_Visibility("LOAD")
                        Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                        Label_Value_Nil_Rest()
                        _FrmLoad = False
                        MsgBox("No Record Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                        Exit Sub
                    Else
                        txtEntryNo.Text = Last_Entry_No
                        Last_Saved_Entry_No = Last_Entry_No
                        'Generate_Date_For_DataBase(txtChallanDate)
                        txtEntryNo.Focus()
                        txtEntryNo.Select()
                    End If
                End If
            End If
        End If

        If Challan_Data_Row.Item("USE_STOCK").ToString = "YES" Then
            Label41.Visible = True
            Label43.Visible = True
            Txt_StockSelectionBy.Visible = True
        Else
            Label41.Visible = False
            Label43.Visible = False
            Txt_StockSelectionBy.Visible = False
        End If

    End Sub
#End Region

#Region "GRID ITEM EVENTS "
    Private Sub Fill_Current_Row_Sr_No(ByRef Data_Table_Obj As DataTable, ByRef grdObj As FlexCell.Grid)
        If grdObj.Cell(GrdItem.ActiveCell.Row, Data_Table_Obj.Columns.IndexOf("SRNO") + 1).Text = "" Then
            grdObj.Cell(GrdItem.ActiveCell.Row, Data_Table_Obj.Columns.IndexOf("SRNO") + 1).Text = grdObj.ActiveCell.Row
        End If

        If grdObj.Cell(grdObj.ActiveCell.Row, Data_Table_Obj.Columns.IndexOf("SRNO") + 1).Text = "" Then
            grdObj.Cell(grdObj.ActiveCell.Row, Data_Table_Obj.Columns.IndexOf("SRNO") + 1).Text = grdObj.ActiveCell.Row
        End If
    End Sub
    Private Sub grditem_Click(ByVal Sender As Object, ByVal e As System.EventArgs) Handles GrdItem.Click
        _ActivatedColName = Trim(UCase(Sender.Cell(0, Sender.ActiveCell.Col).TAG))
        _FrmLoad = False
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        End If
    End Sub
    Private Sub grdItem_RowColChange(ByVal Sender As Object, ByVal e As FlexCell.Grid.RowColChangeEventArgs) Handles GrdItem.RowColChange
        If _FrmLoad = True Then Exit Sub

        Dim Piece_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
        Dim Grey_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
        Dim Grey_Wt As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text)
        Dim Beam_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text
        Dim Selv_Name As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Text
        Dim Shade_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Text

        _RowNo = e.Row
        _ColNo = e.Col
        _ActivatedColName = Trim(UCase(Sender.Cell(0, Sender.ActiveCell.Col).TAG))


        'If lblBillNo.Text.Trim.Length > 0 Then


        'End If


        If _ActivatedColName = "GMTR" Then
            If ENTRY_MODE = "MODIFY" Then

                'If lblBillNo.Text.Trim.Length > 0 Then

                '    If Challan_Data_Row("sales_group_code_filter_string").ToString = "YES" Then
                '        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = False
                '    Else
                '        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = True
                '    End If
                'Else
                '    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = False
                'End If


            End If
        ElseIf _ActivatedColName = "LOOMNO" Then
            If _LastKeyPressValue = 37 Then
                SendKeys.Send("+{TAB}")
            Else
                SendKeys.Send("{TAB}")
            End If
        ElseIf _ActivatedColName = "PCAVGWT" Then
            If _LastKeyPressValue = 37 Then
                SendKeys.Send("+{TAB}")
            Else
                SendKeys.Send("{TAB}")
            End If
        ElseIf _ActivatedColName = "BMAVGWT" Then
            If _LastKeyPressValue = 37 Then
                SendKeys.Send("+{TAB}")
            Else
                SendKeys.Send("{TAB}")
            End If
        ElseIf _ActivatedColName = "PIECENO" Then
            If Grey_Mtr = 0 Then
                SendKeys.Send("{F2}")
                SendKeys.Send("+{LEFT}")
            End If
        ElseIf _ActivatedColName = "FABRIC_ITEMNAME" Then
            If Challan_Data_Row("USE_STOCK").ToString = "YES" Then
                If Grey_Mtr <> 0 Then
                    GrdItem.ActiveCell.Locked = True
                Else
                    GrdItem.ActiveCell.Locked = False
                End If
            End If
        ElseIf _ActivatedColName = "SELVNAME" Then
            Prev_Selv_Name = Selv_Name
            If Challan_Data_Row("USE_STOCK").ToString = "YES" Then
                If Grey_Mtr <> 0 Then
                    GrdItem.ActiveCell.Locked = True
                Else
                    GrdItem.ActiveCell.Locked = False
                End If
            End If
        ElseIf _ActivatedColName = "FABRIC_SHADE_NO1" Then
            Prev_Shade_No = Shade_No
        End If
    End Sub
    Private Sub GrdItem_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles GrdItem.Leave
        If _ActivatedColName = "GMTR" Or _ActivatedColName = "WEIGHT" Or _ActivatedColName = "PICK" Then
            Total_For_Grid_Item_Fields()
        End If
    End Sub

    Private Sub grdItem_LeaveCell(ByVal Sender As Object, ByVal e As FlexCell.Grid.LeaveCellEventArgs) Handles GrdItem.LeaveCell
        If _FrmLoad = True Then Exit Sub

        If _AllowMoveFromCell = False Then e.Cancel = True

        If _ActivatedColName = "GMTR" Or _ActivatedColName = "WEIGHT" Or _ActivatedColName = "PICK" Then
            Total_For_Grid_Item_Fields()
        End If
    End Sub
    Private Sub grdItem_EnterRow(ByVal Sender As Object, ByVal e As FlexCell.Grid.EnterRowEventArgs) Handles GrdItem.EnterRow
        If _FrmLoad = True Then Exit Sub

        _FrmLoad = True


        Fill_Current_Row_Sr_No(_DataTableGrid, GrdItem)
        Prev_Shade_No = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Text
        _FrmLoad = False
    End Sub
    Private Sub grdItem_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles GrdItem.GotFocus
        _ActivatedColName = UCase(sender.Cell(0, sender.ActiveCell.Col).Tag)
        _FrmLoad = False
    End Sub
    Private Sub grdItem_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles GrdItem.LostFocus
        If _FrmLoad = True Then Exit Sub

        _LastRow = sender.ActiveCell.Row
    End Sub
    Private Sub grdItem_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles GrdItem.Validated
        If _FrmLoad = True Then Exit Sub

        GrdItem.Refresh()
    End Sub

    Private Sub grdItem_LeaveRow(ByVal Sender As Object, ByVal e As FlexCell.Grid.LeaveRowEventArgs) Handles GrdItem.LeaveRow
        If Not Me._FrmLoad Then
            Dim text As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).Text
            Dim num As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GMTR") + 1)).Text)
            Dim num2 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("WEIGHT") + 1)).Text)
            Dim str As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).Text
            Dim str3 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text
            If (((([text] = "") Or (num = 0)) Or (str = "")) Or (str3 = "")) Then
                If (Me._ActivatedColName = "DETAILREMARK") Then
                    e.Cancel = True
                    If ([text] = "") Then
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).SetFocus()
                    End If
                    If (num = 0) Then
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GMTR") + 1)).SetFocus()
                    End If
                    If (str = "") Then
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).SetFocus()
                    End If
                    If (str3 = "") Then
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).SetFocus()
                    End If
                ElseIf Me.Piece_Exist_Already([text], Me.Org_Grecy_Desp_Tbl_Name, ("BOOKVNO<>'" & Me._BookVNo & "'"), Me.GrdItem, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1), Me.GrdItem.ActiveCell.Row, Me.txt_FactoryCode.Text) Then
                    Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).SetFocus()
                End If
            End If
        End If
    End Sub

    Private Sub Get_Next_Beam_No_Piece(ByVal Str_Beam_No As String, ByRef grdObj As FlexCell.Grid, Optional ByVal Factory_Code As String = "")
        Try
            Dim LastPkRT As Double = 0
            Dim FieldDr As DataRow
            Dim Tmp_Tbl As New DataTable
            Dim Tmp_TblBM As New DataTable
            Dim Item_Code As String = GrdItem.Cell(grdObj.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("fabric_itemcode") + 1).Text
            sqL = "select top 1 WTPERMTR AS  avg_weight from mstfabricitem where ID='" & Item_Code & "' "
            sql_connect_slect()
            Dim Bm_Avg_Wt As Double = DefaltSoftTable.Rows(0).Item(0)

            GrdItem.Cell(grdObj.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("BMAVGWT") + 1).Text = Bm_Avg_Wt
            Dim Factory_Filter_Condition As String = ""

            If Factory_Code <> "" Then
                Factory_Filter_Condition = " AND FACTORYCODE='" & txt_FactoryCode.Text & "' "
            End If

            sqL = obj_Party_Selection.Last_Piece_No_Accoring_To_Factory_Beam_No(Org_Grecy_Desp_Tbl_Name, Str_Beam_No, _BookCode, Val(txtEntryNo.Text), Factory_Filter_Condition)
            sql_connect_slect()
            Tmp_Tbl = DefaltSoftTable.Copy
            Dim Last_Piece_No As String = ""



            'If Tmp_Tbl.Rows.Count > 0 Then
            For i As Int16 = 1 To GrdItem.Rows - 1
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text = Str_Beam_No And GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text <> "" And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) <> 0 Then
                    FieldDr = Tmp_Tbl.NewRow
                    FieldDr("PIECENO") = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
                    Tmp_Tbl.Rows.Add(FieldDr)
                End If
            Next
            If Tmp_Tbl.Rows.Count > 0 Then
                Last_Piece_No = Tmp_Tbl.Compute("MAX(PIECENO)", "").ToString
                LastPkRT = Val(Tmp_Tbl(0)("PICKRATE").ToString)
            End If


            Dim Pcs_Len As Double = Len(Trim(Last_Piece_No))
            Dim Right_One_Char As String = ""
            Dim Right_Two_Char As String = ""
            If Pcs_Len > 1 Then
                Right_One_Char = Mid(Last_Piece_No, Pcs_Len, 1)
            End If
            If Pcs_Len > 2 Then
                Right_Two_Char = Mid(Last_Piece_No, Pcs_Len - 1, 2)
            End If
            Dim Last_Row_No As Integer = Tmp_Tbl.Rows.Count - 1
            Dim Next_Pcs_No As String = ""

            If Pcs_Len = 0 Then
                Next_Pcs_No = Str_Beam_No & "A"
            Else
                If Mid(Right_Two_Char, 1, 1) = "Z" Then
                    Next_Pcs_No = Mid(Last_Piece_No, 1, Last_Piece_No.Trim.Length - 1) & Chr(Asc(Right_One_Char) + 1)
                Else
                    Next_Pcs_No = Str_Beam_No & Chr(Asc(Right_One_Char) + 1)
                End If
                If Right_One_Char = "Z" Then
                    Next_Pcs_No = Last_Piece_No & "A"
                End If
            End If

            GrdItem.Cell(grdObj.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = Next_Pcs_No
            If LastPkRT > 0 Then
                GrdItem.Cell(grdObj.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PICKRATE") + 1).Text = LastPkRT
            End If



        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally

        End Try
    End Sub

    Private Sub grditem_KeyDown(ByVal Sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles GrdItem.KeyDown


        If Not Me._FrmLoad Then
            _LastKeyPressValue = e.KeyValue

            'If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = txt_SelvCode.Text
            If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = "0000-000000001"
            If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text = "0000-000000001"
            If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "MTR"



            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Locked = True
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Locked = True
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1).Locked = True
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Locked = True
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Locked = True


            Me._LastKeyPressValue = e.KeyValue
            Dim text As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text
            Dim str10 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1)).Text
            Dim str11 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text
            Dim str2 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text
            Dim str3 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1)).Text
            Dim str14 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text
            Dim str15 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1)).Text
            Dim str5 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text
            Dim str6 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text
            Dim str12 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text
            Dim str13 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text
            Dim num As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GMTR") + 1)).Text)
            Dim num2 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("WEIGHT") + 1)).Text)
            Dim str As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).Text
            Dim str7 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GREY_RCPT_PCS_ID") + 1)).Text
            Dim str8 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).Text
            Dim num4 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("AVG_WEIGHT") + 1)).Text)
            Dim num5 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("AVG_WEIGHT_VARIANCE") + 1)).Text)
            Dim str9 As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PICK") + 1)).Text
            Dim num3 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GREY_RATE") + 1)).Text)
            Dim num6 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PICKRATE") + 1)).Text)
            Dim num7 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1)).Text)
            Dim _AVGWT As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PCAVGWT") + 1)).Text)
            Dim QUALITYNAME As String = GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("QUALITYNAME") + 1)).Text
            Dim QUALITYNAMECODE As String = GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("Fabric_Design_no") + 1)).Text


            If (Me._ActivatedColName = "SRNO") Then
                If ((Me.GrdItem.ActiveCell.Row = 1) AndAlso (Me.ENTRY_MODE = "ADD")) Then
                    If (str5 = "") Then
                        'Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = Me.txt_ItemCode.Text
                        'Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = Me.txtItemName.Text
                    End If
                    If (str12 = "") Then
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = Me.txt_SelvCode.Text
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text = Me.txtSelvName.Text
                    End If
                    If (str10 = "") Then
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text = "1"
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1)).Text = Me.txt_FinishRemarkCode.Text
                        Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text = Me.txtFinishRemark.Text
                    End If
                End If
            ElseIf _ActivatedColName = "FABRIC_SHADE_NO" Then
                If e.KeyCode = Keys.Space Then
                    If GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "" Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "MTR"
                    ElseIf GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "MTR" Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "PCS"
                    ElseIf GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "PCS" Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("Fabric_Shade_no") + 1)).Text = "MTR"
                    End If
                End If
            ElseIf _ActivatedColName = "BEAMNO" Then
                '    If e.KeyCode = Keys.Enter Then

                '        sqL = "SELECT TOP 1 BEAMNO,ENTRYNO FROM Trn_Rayon_GreyDesp_Process where 1=1 AND BOOKCODE='" & _BookCode & "' and BEAMNO ='" & str & "' and factorycode='" & txt_FactoryCode.Text & "' and bookvno<>'" & _BookVNo & "' "
                '        sql_connect_slect()
                '    Dim EntryInExistChlNo As Integer = 0
                '    If DefaltSoftTable.Rows.Count > 0 Then
                '            EntryInExistChlNo = DefaltSoftTable.Rows(0).Item("ENTRYNO")
                '        End If
                '        If EntryInExistChlNo <> 0 Then
                '            MsgBox("Lot No Already Exist, In Entry No " & EntryInExistChlNo.ToString, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                '            GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).Text = ""
                '            SendKeys.Send("{LEFT}")
                '        End If
                '    End If


            ElseIf _ActivatedColName = "QUALITYNAME" Then
                If (e.KeyCode = Keys.Enter) And (Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).BackColor <> Color.LightGreen) Then
                    Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("QUALITYNAME") + 1)).Text
                    Me.txt_Code_For_Grid_Selection.Text = ""
                    'Party_selection.Label4.Text = "Fabric_Item_Master_Frm"
                    Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                    obj_Party_Selection.Single_Fabric_Item_Group_Selection()

                    If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                        txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                        txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                        GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("QUALITYNAME") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                        GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("Fabric_Design_no") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text
                    End If
                End If

            ElseIf (Me._ActivatedColName = "FLAG") Then
                If (e.KeyCode = Keys.Enter) Then
                    Dim num8 As Double = Conversion.Val(Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text)
                    If (Me._BookCode = "0001-000000301") Then
                        Dim dTable As New DataTable
                        sqL = "SELECT TOP 1 SETNO,SIZING_BEAM_NO,EMPTY_PIPE_NO FROM trndenimsizedbeam WHERE SIZING_BEAM_NO=" & (num8) & ""
                        sql_connect_slect()
                        dTable = DefaltSoftTable.Copy

                        If (dTable.Rows.Count > 0) Then
                            Dim str16 As String = String.Concat(New String() {Enumerable.ElementAtOrDefault(Of DataRow)(DataTableExtensions.AsEnumerable(dTable), 0).Item("SETNO").ToString.Trim, "/", Enumerable.ElementAtOrDefault(Of DataRow)(DataTableExtensions.AsEnumerable(dTable), 0).Item("SIZING_BEAM_NO").ToString.Trim, "/", Enumerable.ElementAtOrDefault(Of DataRow)(DataTableExtensions.AsEnumerable(dTable), 0).Item("EMPTY_PIPE_NO").ToString.Trim})
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1)).Text = str16.ToString.Trim
                        Else
                            Interaction.MsgBox("Sized Beam No Not Found", MsgBoxStyle.Information, "Soft-Tex PRO")
                        End If
                    End If
                End If
            Else
                Dim form As Form
                Dim control As Control
                Dim table2 As DataTable
                If (Me._ActivatedColName = "FABRIC_ITEMNAME") Then
                    If (e.KeyCode = Keys.Enter) And (Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).BackColor <> Color.LightGreen) Then
                        Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text
                        Me.txt_Code_For_Grid_Selection.Text = ""
                        form = Me
                        control = Me.txt_Name_For_Grid_Selection
                        table2 = Nothing
                        Dim OldItemCode As String = GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text


                        Party_selection.Label4.Text = "Fabric_Item_Master_Frm"
                        Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text


                        If Txt_MarkaShow.Text = "NO" Then
                            obj_Party_Selection.SINGLE_ITEM_SELECTION()
                        Else
                            Dim _FilterMillcode As String = " AND ( A.OP7='" & txt_FactoryCode.Text & "'  OR A.ID='0000-000000001' )"
                            obj_Party_Selection.MillWiseQualitySelection(_FilterMillcode, "SINGLE")
                        End If

                        If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                            txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                            txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                            Me.txt_Name_For_Grid_Selection = DirectCast(control, TextBox)
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text

                            If OldItemCode <> txt_Code_For_Grid_Selection.Text Or Val(GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_RATE") + 1)).Text) = 0 Then
                                sqL = "SELECT A.*,B.fabric_GroupName FROM MstFabricItem as A ,MstFabricGroup AS B WHERE A.ID='" & txt_Code_For_Grid_Selection.Text & "' AND A.GROUPID=B.ID"
                                sql_connect_slect()
                                If DefaltSoftTable.Rows.Count > 0 Then
                                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("QUALITYNAME") + 1)).Text = DefaltSoftTable.Rows(0).Item("fabric_GroupName").ToString
                                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("Fabric_Design_no") + 1)).Text = DefaltSoftTable.Rows(0).Item("GROUPID").ToString
                                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GREY_RATE") + 1)).Text = DefaltSoftTable.Rows(0).Item("GREYRET").ToString
                                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1)).Text = DefaltSoftTable.Rows(0).Item("OP211").ToString
                                End If
                            End If

                        End If

                    End If


                ElseIf (Me._ActivatedColName = "FABRIC_DESIGN_NO1") Then
                    If (((e.KeyCode = Keys.Enter) AndAlso (Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).BackColor = GrdItem.BackColor1)) AndAlso (num > 0)) Then
                        Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1)).Text
                        Me.txt_Code_For_Grid_Selection.Text = ""
                        form = Me
                        control = Me.txt_Name_For_Grid_Selection
                        table2 = Nothing
                        Party_selection.Label4.Text = "Fabric_design"
                        Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                        obj_Party_Selection.SINGLE_DESIGN_SELECTION(" AND A.Item_Code='" & Trim(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text) & "'")

                        If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                            txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                            txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                            Me.txt_Name_For_Grid_Selection = DirectCast(control, TextBox)
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                        End If
                        Me.txt_Name_For_Grid_Selection.Text = ""
                        Me.txt_Code_For_Grid_Selection.Text = ""
                    End If
                ElseIf (Me._ActivatedColName = "FABRIC_SHADE_NO1") Then
                    If (((e.KeyCode = Keys.Enter) AndAlso (Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).BackColor = GrdItem.BackColor1)) AndAlso (num > 0)) Then
                        Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1)).Text
                        Me.txt_Code_For_Grid_Selection.Text = ""
                        form = Me
                        control = Me.txt_Name_For_Grid_Selection
                        table2 = Nothing
                        Party_selection.Label4.Text = "Fabric_shade"
                        Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                        obj_Party_Selection.SINGLE_SHADE_SELECTION()

                        If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                            txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                            txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                            Me.txt_Name_For_Grid_Selection = DirectCast(control, TextBox)
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                        End If
                        Me.txt_Name_For_Grid_Selection.Text = ""
                        Me.txt_Code_For_Grid_Selection.Text = ""
                    End If
                ElseIf (Me._ActivatedColName = "FINISH_REMARK_NAME") Then
                    If (e.KeyCode = Keys.Enter) Then
                        Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text
                        Me.txt_Code_For_Grid_Selection.Text = ""
                        form = Me
                        control = Me.txt_Name_For_Grid_Selection
                        table2 = Nothing
                        Party_selection.Label4.Text = "Remaek_frm"
                        Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                        obj_Party_Selection.SINGLE_Finish_Remark_SELECTION()

                        If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                            txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                            txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                            Me.txt_Name_For_Grid_Selection = DirectCast(control, TextBox)
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                            Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text
                        End If

                        Me.txt_Name_For_Grid_Selection.Text = ""
                        Me.txt_Code_For_Grid_Selection.Text = ""
                    End If
                ElseIf (Me._ActivatedColName = "SELVNAME") Then
                    If ((e.KeyCode = Keys.Enter) AndAlso (Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).BackColor <> Color.Chartreuse)) Then
                        Dim flag2 As Boolean = True

                        If _BookTrType <> "GC-13" Then
                            If ((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") AndAlso Not (num = 0)) Then
                                flag2 = False
                            End If
                        End If


                        If flag2 Then
                            Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text
                            form = Me
                            control = Me.txt_Name_For_Grid_Selection
                            table2 = Nothing
                            Party_selection.Label4.Text = "Selvedge"
                            Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                            obj_Party_Selection.Single_Selvedge_Selection()

                            If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                                txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                                txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                                Me.txt_Name_For_Grid_Selection = DirectCast(control, TextBox)
                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text
                            End If


                            'If ((((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") And (num = 0)) And (Me.Challan_Data_Row.Item("STK_LIST_ACC_TO").ToString = "SELV")) AndAlso (Me.txt_Name_For_Grid_Selection.Text <> "")) Then
                            If ((((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") And (num = 0)) And (Txt_StockSelectionBy.Text = "SELV")) AndAlso (Me.txt_Name_For_Grid_Selection.Text <> "")) Then
                                e.Handled = True
                                Me.Grey_Stk_Disp()
                                Me.Grd_Stk.Range(1, 2, 1, 2).SelectCells()
                                Me.Grd_Stk.Focus()
                                Me.Grd_Stk.Select()
                            End If
                            Me.txt_Name_For_Grid_Selection.Text = ""
                            Me.txt_Code_For_Grid_Selection.Text = ""
                        End If
                    End If
                Else
                    Dim grdItem As FlexCell.Grid
                    If (Me._ActivatedColName = "BEAMNO") Then
                        If ((num = 0) And (e.KeyCode = Keys.Enter)) Then
                            If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = "" Then

                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = txtItemName.Text
                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = txtFabricItemCode.Text

                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text = Me.txtSelvName.Text
                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = Me.txt_SelvCode.Text

                            End If

                            grdItem = Me.GrdItem
                            Me.Get_Next_Beam_No_Piece(str, grdItem, Me.txt_FactoryCode.Text)
                            Me.GrdItem = grdItem
                        End If
                    ElseIf (Me._ActivatedColName = "PIECENO") Then
                        If (Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") Then
                            If ((num <> 0) AndAlso ((((((((((e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right)) And (e.KeyCode <> Keys.Up)) And (e.KeyCode <> Keys.Down)) And (e.KeyCode <> Keys.PageUp)) And (e.KeyCode <> Keys.Next)) And (e.KeyCode <> Keys.Home)) And (e.KeyCode <> Keys.End)) And (e.KeyCode <> Keys.Enter)) And (e.KeyCode <> Keys.Tab))) Then
                                e.Handled = True
                            End If
                        ElseIf ((e.KeyCode = Keys.Enter) AndAlso (str8 = "")) Then
                            e.Handled = True
                        ElseIf (((((e.KeyCode = Keys.Enter) Or (e.KeyCode = Keys.Tab)) Or (e.KeyCode = Keys.Up)) Or (e.KeyCode = Keys.Down)) AndAlso Me.Piece_Exist_Already(str8, Me.Org_Grecy_Desp_Tbl_Name, ("BOOKVNO<>'" & Me._BookVNo & "'"), Me.GrdItem, (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1), Me.GrdItem.ActiveCell.Row, Me.txt_FactoryCode.Text)) Then
                            e.Handled = True
                        End If
                    ElseIf (Me._ActivatedColName = "GMTR") Then
                        'If (((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") AndAlso (((((e.KeyCode = Keys.Enter) Or (e.KeyCode = Keys.Up)) Or (e.KeyCode = Keys.Down)) Or (e.KeyCode = Keys.Left)) Or (e.KeyCode = Keys.Right))) AndAlso (num = 0)) Then
                        '    Me.Delete_Current_Row()
                        'End If
                        'If (((((e.KeyCode = Keys.Enter) Or (e.KeyCode = Keys.Left)) Or (e.KeyCode = Keys.Right)) Or (e.KeyCode = Keys.Up)) Or (e.KeyCode = Keys.Down)) Then
                        'End If
                        'If (((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") AndAlso (str7 = "")) AndAlso ((((((((((e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right)) And (e.KeyCode <> Keys.Up)) And (e.KeyCode <> Keys.Down)) And (e.KeyCode <> Keys.PageUp)) And (e.KeyCode <> Keys.Next)) And (e.KeyCode <> Keys.Home)) And (e.KeyCode <> Keys.End)) And (e.KeyCode <> Keys.Enter)) And (e.KeyCode <> Keys.Tab))) Then
                        '    e.Handled = True
                        'End If
                    ElseIf (Me._ActivatedColName = "WEIGHT") Then
                        If (((((e.KeyCode = Keys.Enter) Or (e.KeyCode = Keys.Left)) Or (e.KeyCode = Keys.Right)) Or (e.KeyCode = Keys.Up)) Or (e.KeyCode = Keys.Down)) Then
                        End If
                        If (((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") AndAlso (str7 = "")) AndAlso ((((((((((e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right)) And (e.KeyCode <> Keys.Up)) And (e.KeyCode <> Keys.Down)) And (e.KeyCode <> Keys.PageUp)) And (e.KeyCode <> Keys.Next)) And (e.KeyCode <> Keys.Home)) And (e.KeyCode <> Keys.End)) And (e.KeyCode <> Keys.Enter)) And (e.KeyCode <> Keys.Tab))) Then
                        End If
                        If ((e.KeyCode = Keys.Enter) AndAlso (Me.Challan_Data_Row.Item("OFFER_LESS_BY").ToString = "YES")) Then
                            If ((((str8 = "") Or (num = 0)) Or (str6 = "")) Or (str5 = "")) Then
                                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("SRNO") + 1)).SetFocus()
                                e.Handled = True
                            Else
                                Dim row As Integer = Me.GrdItem.ActiveCell.Row
                                If ((row > 1) And (Me.Challan_Data_Row.Item("USE_STOCK").ToString <> "YES")) Then
                                    If ((Me.GrdItem.Rows - 1) = Me.GrdItem.ActiveCell.Row) Then
                                        Me.GrdItem.Rows += 1
                                        grdItem = Me.GrdItem
                                        Me.Fill_Current_Row_Sr_No(Me._DataTableGrid, grdItem)
                                        Me.GrdItem = grdItem
                                        If (Conversion.Val(Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("GMTR") + 1)).Text) = 0) Then
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text = [text]
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1)).Text = str10
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text = str11
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = str5
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = str6
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = str12
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text = str13
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).Text = str

                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("AVG_WEIGHT") + 1)).Text = (num4)

                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("AVG_WEIGHT_VARIANCE") + 1)).Text = (num5)
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text = str2
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1)).Text = str3
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = str14
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1)).Text = str15
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PICK") + 1)).Text = str9
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("GREY_RATE") + 1)).Text = (num3)
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PICKRATE") + 1)).Text = (num6)
                                            Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1)).Text = (num7)

                                            If _AutoAvgweightToWeight = "YES" Then
                                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PCAVGWT") + 1)).Text = _AVGWT
                                            End If
                                        End If
                                    End If
                                    Me.GrdItem.Range((row + 1), (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1), (row + 1), (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).SelectCells()
                                    e.Handled = True
                                End If
                            End If
                        End If
                    ElseIf (Me._ActivatedColName = "PICK") Then
                        If (Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") Then
                            If ((((((((((e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right)) And (e.KeyCode <> Keys.Up)) And (e.KeyCode <> Keys.Down)) And (e.KeyCode <> Keys.PageUp)) And (e.KeyCode <> Keys.Next)) And (e.KeyCode <> Keys.Home)) And (e.KeyCode <> Keys.End)) And (e.KeyCode <> Keys.Enter)) And (e.KeyCode <> Keys.Tab)) Then
                            End If
                        ElseIf (((((e.KeyCode = Keys.Enter) Or (e.KeyCode = Keys.Left)) Or (e.KeyCode = Keys.Right)) Or (e.KeyCode = Keys.Up)) Or (e.KeyCode = Keys.Down)) Then
                        End If
                    ElseIf (Me._ActivatedColName = "FABRIC_DESIGN_NO1") Then
                        If ((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") AndAlso ((((((((((e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right)) And (e.KeyCode <> Keys.Up)) And (e.KeyCode <> Keys.Down)) And (e.KeyCode <> Keys.PageUp)) And (e.KeyCode <> Keys.Next)) And (e.KeyCode <> Keys.Home)) And (e.KeyCode <> Keys.End)) And (e.KeyCode <> Keys.Enter)) And (e.KeyCode <> Keys.Tab))) Then
                            e.Handled = True
                        End If
                    ElseIf (Me._ActivatedColName = "FABRIC_SHADE_NO1") Then
                        If ((Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") AndAlso ((((((((((e.KeyCode <> Keys.Left) And (e.KeyCode <> Keys.Right)) And (e.KeyCode <> Keys.Up)) And (e.KeyCode <> Keys.Down)) And (e.KeyCode <> Keys.PageUp)) And (e.KeyCode <> Keys.Next)) And (e.KeyCode <> Keys.Home)) And (e.KeyCode <> Keys.End)) And (e.KeyCode <> Keys.Enter)) And (e.KeyCode <> Keys.Tab))) Then
                            e.Handled = True
                        End If
                    ElseIf (Me._ActivatedColName = "DETAILREMARK") Then
                        If e.KeyCode = Keys.Enter Then
                            If ((Me.GrdItem.Rows - 1) = Me.GrdItem.ActiveCell.Row) Then
                                Me.GrdItem.Rows += 1
                                grdItem = Me.GrdItem
                                Me.Fill_Current_Row_Sr_No(Me._DataTableGrid, grdItem)
                                Me.GrdItem = grdItem
                                'If ((Me.Challan_Data_Row.Item("USE_STOCK").ToString <> "YES") AndAlso (Conversion.Val(Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("GMTR") + 1)).Text) = 0)) Then
                                'Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text = [text]
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1)).Text = str10
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text = str11
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = str5
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = str6
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = str12
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text = str13
                                'Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).Text = str
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("AVG_WEIGHT") + 1)).Text = (num4)
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("AVG_WEIGHT_VARIANCE") + 1)).Text = (num5)
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text = str2
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1)).Text = str3
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = str14
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1)).Text = str15
                                'Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PICK") + 1)).Text = str9
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("GREY_RATE") + 1)).Text = (num3)
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PICKRATE") + 1)).Text = (num6)
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1)).Text = (num7)
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("QUALITYNAME") + 1)).Text = QUALITYNAME
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("Fabric_Design_no") + 1)).Text = QUALITYNAMECODE
                                Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row + 1), (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text = Me.GrdItem.Cell((Me.GrdItem.ActiveCell.Row), (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text
                            End If
                            SendKeys.Send("{HOME}")
                            SendKeys.Send("{DOWN}")
                        End If
                    End If
                End If
            End If
        End If
        Total_For_Grid_Item_Fields()
    End Sub

    Private Sub Total_For_Grid_Item_Fields(Optional ByVal Wt_Msg_Show As Boolean = False, Optional ByVal Format_Fld As Boolean = False, Optional ByVal Replace_DsgNo_ShadeNo As Boolean = False)
        'If _FrmLoad = True Then Exit Sub,
        'lbl_Avg_Weight.Text = ""
        'lbl_Avg_Pick.Text = ""
        Dim Total_Pk_Mtr As Double = 0
        lbl_Gmtr_Total.Text = ""
        'lbl_Weight_Total.Text = ""
        Dim Total_Pcs As Integer = 0
        lbl_Pcs_Total.Text = ""
        Dim pc_avgwt As Double = 0
        Dim bm_avgwt As Double = 0
        Dim avg_wt1 As Double = 0
        Dim avg_wt2 As Double = 0
        Dim Tmp_Tb As New DataTable
        Dim Wt_Variance_Value As Double = 0
        Dim Item_Code As String = ""
        Dim _srno As Integer = 1
        For i As Int16 = 1 To GrdItem.Rows - 1
            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = _srno

            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) > 0 And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text) > 0 Then
                Dim roundedValue As Double = Math.Round(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) / Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text), 2)
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEFT_AVGWT") + 1).Text = roundedValue
                Total_Pcs = Total_Pcs + GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text

                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEFT_AVGWT") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEFT_AVGWT") + 1).Text), "0.00")

            End If

            'If Replace_DsgNo_ShadeNo = True Then
            '    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "" Then

            '        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
            '    End If
            '    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = "" Then
            '        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = "0000-000000001"

            '    End If
            'If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "" Then
            '    sqL = "select designcode from mstdesign where itemcode='" & GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text & "' "
            '    sql_connect_slect()
            '    Dim DESIGN_CODE As String = DefaltSoftTable.Rows(0).Item(0)
            '    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = DESIGN_CODE
            '    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "" Then
            '        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
            '    End If
            'End If
            'End If

            If Format_Fld = True Then
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text), "0.00")
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text), "0.000")
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text), "0.000")
                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text) = 0 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text = ""
                End If
            End If

            pc_avgwt = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text)
            bm_avgwt = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("AVG_WEIGHT") + 1).Text)
            Wt_Variance_Value = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("AVG_WEIGHT_VARIANCE") + 1).Text)

            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_RCPT_ACCOUNT_CODE") + 1).Text = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("STK_ACCOUNTCODE") + 1).Text
            Total_Pk_Mtr = Total_Pk_Mtr + (Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text) * Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text))

            'If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text) > 0 And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) > 0 Then
            '    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = Math.Round(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text) / Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text), 3, MidpointRounding.AwayFromZero)
            'Else
            '    If _AutoAvgweightToWeight <> "YES" Then
            '        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = ""
            '    End If
            'End If


            lbl_Gmtr_Total.Text = Val(lbl_Gmtr_Total.Text) + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
            'lbl_Weight_Total.Text = Val(lbl_Weight_Total.Text) + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text)
            'lbl_Avg_Pick.Text = Val(lbl_Avg_Pick.Text) + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text)

            'If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text <> "" And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) <> 0 And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) <> 0 Then
            '    Total_Pcs = Total_Pcs + 1
            'End If

            If pc_avgwt <> 0 And bm_avgwt <> 0 Then
                avg_wt1 = bm_avgwt + Wt_Variance_Value
                avg_wt2 = bm_avgwt - Wt_Variance_Value
                If pc_avgwt > avg_wt1 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = Color.Red
                ElseIf pc_avgwt < avg_wt2 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = Color.Red
                ElseIf pc_avgwt = avg_wt2 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = GrdItem.BackColor1
                End If
            Else
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = GrdItem.BackColor1
            End If

            _srno += 1
        Next

        'lbl_Avg_Weight.Text = Math.Round(Val(lbl_Weight_Total.Text) / Val(lbl_Gmtr_Total.Text), 3, MidpointRounding.AwayFromZero)
        'lbl_Avg_Pick.Text = Math.Round(Total_Pk_Mtr / Val(lbl_Gmtr_Total.Text), 0, MidpointRounding.AwayFromZero)
        lbl_Pcs_Total.Text = Total_Pcs.ToString + " Pcs"
        Label_Decimal_Setting()

        If Wt_Msg_Show = True Then
            pc_avgwt = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text)
            If pc_avgwt <> 0 And bm_avgwt <> 0 Then
                avg_wt1 = bm_avgwt + 0.005
                avg_wt2 = bm_avgwt - 0.005
                If pc_avgwt > avg_wt1 Then
                    If Wt_Msg_Show = True Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = Color.Red
                        'MsgBox("Piece Avg. Weight Variance Is Greater Than Range", MsgBoxStyle.Information + MsgBoxStyle.OkOnly,"Soft-Tex PRO")
                    End If
                ElseIf pc_avgwt < avg_wt2 Then
                    If Wt_Msg_Show = True Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = Color.Red
                        'MsgBox("Piece Avg. Weight Variance Is Lesser Than Range", MsgBoxStyle.Information + MsgBoxStyle.OkOnly,"Soft-Tex PRO")
                    End If
                Else
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).BackColor = GrdItem.BackColor1
                End If
            End If
        End If

    End Sub
#End Region


#Region "Grey Process Stock Display"

    Public Function Sales_Get_Process_Stock_Qry_For_Data_Entry(ByVal Book_Code_Filter_String As String, ByVal Process_Code As String, ByVal Book_Vno As String, ByVal As_On_Dated As String) As String
        Dim _ItemCode As String = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text



        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT ")
            .Append(" Z.GREY_DESP_PCS_ID1 AS Final_Grey_ID ,")
            .Append(" CASE WHEN Z.TOTAL_TP>0 THEN Z.PIECENO+'-TP'+CAST((Z.TOTAL_TP+1) AS VARCHAR) ELSE Z.PIECENO END  AS [Piece No], ")
            .Append(" ROUND(Z.BALMTR,3) AS [G-Mtrs (Balance)], ")
            .Append(" Space(1) as [Flag], ")
            .Append(" E.ITENNAME AS Quality, ")
            .Append(" Z.CHALLANNO AS [Chl-No], ")
            .Append(" (Z.CHALLANDATE) AS [Chl-Date], ")
            .Append(" C.ACCOUNTNAME AS Factory, ")
            .Append(" D.ACCOUNTNAME AS Party, ")
            .Append(" F.Design_Name AS [Design No], ")
            .Append(" G.SHADE AS [Shade No], ")
            .Append(" I.SELVEDGE_NAME AS Selvedge, ")
            .Append(" B.ACCOUNTNAME AS Process,  ")
            .Append(" ROUND(Z.BALMTR,3) AS ORG_BALMTR,")
            .Append(" CASE WHEN Z.TOTAL_TP>0 THEN Z.PIECENO+'-TP'+CAST((Z.TOTAL_TP+1) AS VARCHAR) ELSE Z.PIECENO END  AS ORG_PIECENO, ")
            .Append(" Z.TOTAL_TP AS PREV_TP_TOTAL,")
            .Append(" 0 AS CURRENT_TP_TOTAL,")
            .Append(" Z.FABRIC_ITEMCODE AS GREY_FABRIC_ITEMCODE,")
            .Append(" ROUND(Z.GMTR,3) AS ORG_GMTR,")
            .Append(" E.MAXSHRINK as MAX_SHRINK_PER,")
            .Append(" Z.FABRIC_DESIGNCODE AS DESIGNCODE,")
            .Append(" Z.FABRIC_SHADECODE AS SHADECODE,")
            .Append(" (Z.CHALLANDATE) AS F_CHALLANDATE,  ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME, C.ACCOUNTNAME AS FACTORYNAME, ")
            .Append(" D.ACCOUNTNAME AS PARTYNAME, E.ITENNAME AS FABRIC_ITEMNAME, E.WTPERMTR AS AVG_WEIGHT,  ")
            .Append(" E.WTVERIANCE AS AVG_WEIGHT_VARIANCE, F.Design_Name AS F_FABRIC_DESIGN_NO,  ")
            .Append(" G.SHADE AS F_FABRIC_SHADE_NO, H.REMARKNAME AS FINISHREMARK, I.SELVEDGE_NAME, ")
            .Append(" CASE WHEN Z.TOTAL_TP>0 THEN round(Z.BALMTR*Z.PCAVGWT,3) ELSE Z.WEIGHT END AS WEIGHT,Z.PCAVGWT,Z.BEAMNO ")
            .Append(" FROM ")

            .Append(" ( ")

            .Append(" SELECT A.GREY_DESP_PCS_ID AS GREY_DESP_PCS_ID1, ")
            .Append("A.PIECENO AS PIECENO,A.CHALLANNO,A.CHALLANDATE, ")
            .Append(" A.GMTR,A.GMTR-ROUND(ISNULL(SUM(B.GMTR),0),3) AS BALMTR, ")
            .Append(" ROUND(SUM(B.GMTR),3) AS USED_GMTR, ")
            .Append(" COUNT(B.PIECENO) AS TOTAL_TP,A.FABRIC_ITEMCODE, ")
            .Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.PROCESSCODE, ")
            .Append(" A.FACTORYCODE,A.ACCOUNTCODE,A.FINISH_REMARK_CODE, ")
            .Append(" A.SELVCODE,A.WEIGHT,A.PCAVGWT, A.BEAMNO ")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A ")
            .Append(" left JOIN Trn_Rayon_FinishRcpt_Process AS B ")
            .Append(" ON (A.GREY_DESP_PCS_ID=B.GREY_DESP_PCS_ID ")
            '.Append(" AND A.ProcessCode=B.ProcessCode ")
            .Append(" AND B.BOOKVNO<>'" & Book_Vno & "' ")
            .Append(" )")
            .Append(" WHERE 1=1 ")
            '.Append(" AND ( A.PROCESSCODE='" & Process_Code & "' ")
            .Append(Book_Code_Filter_String)
            .Append("AND  A.FABRIC_ITEMCODE = '" & _ItemCode & "'")
            .Append(" AND A.IDP='YES'  ")
            .Append(" GROUP BY A.GREY_DESP_PCS_ID,A.PIECENO, A.GMTR, ")
            .Append(" A.CHALLANNO,A.CHALLANDATE,A.FABRIC_ITEMCODE, ")
            .Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.PROCESSCODE, ")
            .Append(" A.FACTORYCODE,A.ACCOUNTCODE,A.FINISH_REMARK_CODE, ")
            .Append(" A.SELVCODE,A.WEIGHT,A.PCAVGWT , A.BEAMNO")
            .Append(" HAVING A.GMTR-ROUND(ISNULL(SUM(B.GMTR),0),3)>0 ")

            .Append(" ) ")
            .Append("AS Z ")
            .Append(" LEFT JOIN  MstMasterAccount AS B ON Z.PROCESSCODE=B.ACCOUNTCODE ")
            .Append(" LEFT JOIN   MstMasterAccount AS C ON Z.FACTORYCODE=C.ACCOUNTCODE")
            .Append(" LEFT JOIN   MstMasterAccount AS D ON  Z.ACCOUNTCODE=D.ACCOUNTCODE ")
            .Append(" LEFT JOIN    MSTFABRICITEM AS E ON Z.FABRIC_ITEMCODE=E.ID")
            .Append(" LEFT JOIN   Mst_Fabric_Design AS F ON Z.FABRIC_DESIGNCODE=F.Design_code ")
            .Append(" LEFT JOIN   Mst_Fabric_Shade AS G ON Z.FABRIC_SHADECODE=G.ID ")
            .Append(" LEFT JOIN   MSTREMARK AS H ON  Z.FINISH_REMARK_CODE=H.REMARKCODE ")
            .Append(" LEFT JOIN   Mst_selvedge AS I ON Z.SELVCODE=I.ID")
            .Append(" WHERE 1=1 AND Z.BALMTR>0")


            .Append(" AND Z.FABRIC_ITEMCODE='" & _ItemCode & "'")
            .Append(" ORDER BY Z.PIECENO")

        End With
        Return _strQuery.ToString
    End Function
    Private Sub Stk_Calculate()
        If txt_ProcessCode.Text = "" Then Exit Sub
        If Grd_Stk.Rows > 1 Then Clear_Grid(Grd_Stk, 2)

        Dim Book_Code_Filter_String As String = ""
        Book_Code_Filter_String = " AND A.BOOKCODE<>'0001-000000135' AND A.BOOKCODE<>'0001-000000095' AND A.BOOKCODE<>'0001-000000654' "

        'If _BookCode = "0001-000000116" Then
        '    Book_Code_Filter_String = " AND A.BOOKCODE='0001-000000135' "
        'Else
        '    Book_Code_Filter_String = " AND A.BOOKCODE<>'0001-000000135' "
        'End If

        strQuery = Sales_Get_Process_Stock_Qry_For_Data_Entry(Book_Code_Filter_String, txt_ProcessCode.Text, _BookVNo, txtChallanDate.Date_for_Database)
        Dim Tbl_Stk As New DataTable
        sqL = strQuery
        sql_connect_slect()
        Tbl_Stk = DefaltSoftTable.Copy


        lbl_Seek_Stk.Visible = True
        lbl_Seek_Stk.Text = ""
        lbl_T_Pcs_Stk.Text = ""
        lbl_T_Gmtr_Stk.Text = ""

        If Tbl_Stk.Rows.Count > 0 Then
            Fill_Grid_With_DataTable(Grd_Stk, Tbl_Stk)
        Else
            Grd_Stk.Rows = 2
        End If

        Total_Stk_Mtr = 0

        For j As Int16 = 1 To Grd_Stk.Rows - 1
            If j = 1 Then
                For k As Int16 = 0 To Grd_Stk.Cols - 1
                    If k < 2 Or k > 12 Then
                        Grd_Stk.Column(k).Visible = False
                    End If
                Next
            End If
            lbl_T_Pcs_Stk.Text = Val(lbl_T_Pcs_Stk.Text) + 1
            lbl_T_Gmtr_Stk.Text = Val(lbl_T_Gmtr_Stk.Text) + Val(Grd_Stk.Cell(j, 3).Text)
            Total_Stk_Mtr = Total_Stk_Mtr + Val(Grd_Stk.Cell(j, 3).Text)
        Next

        lbl_T_Pcs_Stk.Text = FormatNumber(Val(lbl_T_Pcs_Stk.Text), 0, TriState.False, TriState.False, TriState.True).ToString & " Pcs"
        lbl_T_Gmtr_Stk.Text = FormatNumber(Val(lbl_T_Gmtr_Stk.Text), 2, TriState.False, TriState.False, TriState.True)

        Grd_Stk.Column(1).Width = 120
        Grd_Stk.Column(1).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(2).Width = 110
        Grd_Stk.Column(2).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(3).Width = 120
        Grd_Stk.Column(3).Alignment = FlexCell.AlignmentEnum.RightCenter

        Grd_Stk.Column(4).Width = 35
        Grd_Stk.Column(4).CellType = FlexCell.CellTypeEnum.CheckBox
        Grd_Stk.Column(4).Alignment = FlexCell.AlignmentEnum.CenterCenter

        Grd_Stk.Column(5).Width = 130
        Grd_Stk.Column(5).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(6).Width = 100
        Grd_Stk.Column(6).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(7).Width = 100
        Grd_Stk.Column(7).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(8).Width = 100
        Grd_Stk.Column(8).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(9).Width = 100
        Grd_Stk.Column(9).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(10).Width = 100
        Grd_Stk.Column(10).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(11).Width = 100
        Grd_Stk.Column(11).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(12).Width = 100
        Grd_Stk.Column(12).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(13).Width = 100
        Grd_Stk.Column(13).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Row(0).Height = 30

        Grd_Stk.Column(3).Mask = FlexCell.MaskEnum.Numeric
        Grd_Stk.Column(3).DecimalLength = 2

        Grd_Stk.Locked = True
        lbl_Grd_View_Title_Stk.Text = "Due Piece Report : " & txtProcessName.Text
    End Sub
    Private Sub Disp_Grd_Stk(Optional ByVal Grd_Stk_Display As Boolean = True)
        If Total_Stk_Mtr = 0 Then
            MsgBox("Due Pcs Stock Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            Exit Sub
        End If

        Dim Total_Rcpt_Gmtr As Double = 0
        Dim Total_Pcs As Integer = 0
        Dim Entered_Pcs_No_Of_Tp As Integer = 0
        Dim Total_Gmtr As Double = 0

        For j As Int16 = 1 To Grd_Stk.Rows - 1
            Total_Rcpt_Gmtr = 0
            Entered_Pcs_No_Of_Tp = 0

            For i As Int16 = 1 To GrdItem.Rows - 1
                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text) <> 0 Then
                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = Grd_Stk.Cell(j, 1).Text Then
                        Total_Rcpt_Gmtr = Total_Rcpt_Gmtr + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                        Entered_Pcs_No_Of_Tp = Entered_Pcs_No_Of_Tp + 1
                    End If
                End If
            Next

            Grd_Stk.Cell(j, 3).Text = Val(Grd_Stk.Cell(j, 14).Text) - Total_Rcpt_Gmtr
            Grd_Stk.Cell(j, 17).Text = Entered_Pcs_No_Of_Tp

            If Entered_Pcs_No_Of_Tp > 0 Then
                If Val(Grd_Stk.Cell(j, 16).Text) = 0 And Val(Grd_Stk.Cell(j, 17).Text) = 1 Then
                    Grd_Stk.Cell(j, 2).Text = Grd_Stk.Cell(j, 15).Text & "-TP" & (Entered_Pcs_No_Of_Tp + 1).ToString
                Else
                    Grd_Stk.Cell(j, 2).Text = Mid(Grd_Stk.Cell(j, 2).Text, 1, Len(Grd_Stk.Cell(j, 2).Text) - 1) & (Val(Mid(Grd_Stk.Cell(j, 2).Text, Len(Grd_Stk.Cell(j, 2).Text), 1)) + 1).ToString
                End If
            Else
                Grd_Stk.Cell(j, 2).Text = Grd_Stk.Cell(j, 15).Text
            End If

            If Val(Grd_Stk.Cell(j, 3).Text) = 0 Then
                Grd_Stk.Row(j).Visible = False
            Else
                Grd_Stk.Row(j).Visible = True
                Total_Pcs = Total_Pcs + 1
                Total_Gmtr = Total_Gmtr + Val(Grd_Stk.Cell(j, 3).Text)
            End If

        Next

        lbl_T_Pcs_Stk.Text = Total_Pcs.ToString & " Pcs"
        lbl_T_Gmtr_Stk.Text = FormatNumber(Total_Gmtr, 2, TriState.False, TriState.False, TriState.True)
        Total_Stk_Mtr = Total_Gmtr

        If Total_Gmtr > 0 Then
            If Grd_Stk_Display = True Then
                lbl_Seek_Stk.Text = ""
                PNL_Stk.Visible = True
                Grd_Stk.Visible = True
                Grd_Stk.Select()
                Grd_Stk.Focus()
                Grd_Stk.Cell(1, 2).SetFocus()
                SendKeys.Send("{DOWN}")
                SendKeys.Send("{UP}")
            End If
        Else
            MsgBox("Due Pcs Stock Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
        End If
    End Sub




#End Region
#Region "Entry No Validated "
    Private Sub txtEntryNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEntryNo.Validated
        If _FrmLoad = True Then Exit Sub
        txtEntryNo.Enabled = False
        txtBookName.Enabled = False

        Dim Book_Vno As String = Generate_Book_Vno(Val(txtEntryNo.Text), _BookTrType)
        _BookVNo = Book_Vno

        If ENTRY_MODE = "ADD" Then
            If Val(txtEntryNo.Text) <= 0 Or txtEntryNo.Text = "" Then
                MsgBox("Invalid Entry No", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtEntryNo.Focus()
                txtEntryNo.Select()
            Else
                Validate_Entry_No(Book_Vno, Org_Grecy_Desp_Tbl_Name)
            End If
        ElseIf ENTRY_MODE = "MODIFY" Then
            If txtEntryNo.Text = "" Then
                MsgBox("Invalid Entry No", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            ElseIf txtEntryNo.Text = "0" Then
                Entry_Help()
                Exit Sub
            ElseIf Val(txtEntryNo.Text) <> 0 Then
                Validate_Entry_No(Book_Vno, Org_Grecy_Desp_Tbl_Name)
            End If
        ElseIf ENTRY_MODE = "DELETE" Then
            If Val(txtEntryNo.Text) <= 0 Or txtEntryNo.Text = "" Then
                MsgBox("Invalid Entry No", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            ElseIf Val(txtEntryNo.Text) <> 0 Then
                Validate_Entry_No(Book_Vno, Org_Grecy_Desp_Tbl_Name)
            End If
        End If

    End Sub
#End Region
#Region "Validate Entry No "
    Private Sub Validate_Entry_No(ByVal Book_Vno As String, ByVal Table_Name As String)
        Dim _TransctionNo As Integer = 0
        sqL = "SELECT TOP 1 ENTRYNO,BookVno  FROM " & Table_Name & " WHERE BOOKCODE='" & _BookCode & "' AND ENTRYNO=" & Val(txtEntryNo.Text) & ""
        sql_connect_slect()

        If DefaltSoftTable.Rows.Count > 0 Then
            _TransctionNo = DefaltSoftTable.Rows(0).Item(0)

            If ENTRY_MODE <> "ADD" Then
                Book_Vno = DefaltSoftTable.Rows(0).Item(1)
                _BookVNo = DefaltSoftTable.Rows(0).Item(1)
            End If
        End If

        If _TransctionNo > 0 Then
            If ENTRY_MODE = "ADD" Then
                MsgBox("Entry No Already Exist", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtEntryNo.Focus()
                txtEntryNo.Select()
            ElseIf ENTRY_MODE = "MODIFY" Then
                _FrmLoad = True
                Call Alter_Form(Book_Vno)
                btnSave.Enabled = True
                txtChallanDate.Focus()

                If lblBillNo.Text.Trim.Length > 0 Then
                    'lblBillNo.Text = "Bill No: " & lblBillNo.Text
                    MsgBox("Invoice Created,Can't Change", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")

                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = False

                    If Challan_Data_Row("sales_group_code_filter_string").ToString = "YES" Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = False
                    Else
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = True
                    End If

                    Exit Sub
                End If

                _DefaultColOfGrid = _DataTableGrid.Columns.IndexOf("SRNO") + 1
                Ctrl_Visibility_With_One_Grid(True, Me.Controls, GrdItem)

                If Challan_Data_Row("BEHAVIOUR").ToString = "SALES" Then
                    Sales_Detail_Visibility_Code(True)
                Else
                    Sales_Detail_Visibility_Code(False)
                End If

                If Is_Adjusted_Yarn() = True Then
                    MsgBox("This Entry Is Consumed In Beam/Warping", MsgBoxStyle.Information, "Soft-Tex PRO")
                    Change_Grid_Data = False
                    GrdItem.Cell(1, _DefaultColOfGrid).SetFocus()
                    _FrmLoad = False
                    txtFactoryName.Focus()
                    txtFactoryName.Select()
                Else
                    Change_Grid_Data = True
                    GrdItem.Cell(1, _DefaultColOfGrid).SetFocus()
                    _FrmLoad = False
                    txtFactoryName.Focus()
                    txtFactoryName.Select()
                End If
            ElseIf ENTRY_MODE = "DELETE" Then
                _FrmLoad = True
                Call Alter_Form(Book_Vno)

                If lblBillNo.Text.Trim.Length > 0 Then
                    'lblBillNo.Text = "Bill No: " & lblBillNo.Text
                    MsgBox("Invoice Created,Can't Delete", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                    If Challan_Data_Row("sales_group_code_filter_string").ToString() = "YES" Then
                        GrdItem.Column(_DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = False
                    Else
                        GrdItem.Column(_DataTableGrid.Columns.IndexOf("GMTR") + 1).Locked = True
                    End If
                    Exit Sub
                End If


                If _BookTrType = "GC-13" Then
                    Total_Rcpt_Pcs = 0
                End If

                If _PiceIssueToDyening = True Then
                    MsgBox("Pieces Issue For Dyening Can't Delete Challan", MsgBoxStyle.Critical, "Soft-Tex PRO")
                    Clear_Grid(GrdItem, 2)
                    Label_Value_Nil_Rest()
                    Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                    Command_Button_Visibility("LOAD")
                    If Val(txtEntryNo.Text) > 0 Then
                        Call Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                    Else
                        btnAdd.Focus()
                    End If
                    ENTRY_MODE = ""
                    _FrmLoad = False
                    Exit Sub
                End If


                If Total_Rcpt_Pcs > 0 Then
                    MsgBox(Total_Rcpt_Pcs.ToString & " Pieces Rcpt. From Process House, Can't Delete", MsgBoxStyle.Information, "Soft-Tex PRO")
                Else
                    If MsgBox("Do You Want To Delete(Y/N)", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "Delete ?") = MsgBoxResult.Yes Then
                        Call Delete_Entry_SQLSERVER()
                    End If
                End If
                Clear_Grid(GrdItem, 2)
                Label_Value_Nil_Rest()
                Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                Command_Button_Visibility("LOAD")
                If Val(txtEntryNo.Text) > 0 Then
                    Call Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
                Else
                    btnAdd.Focus()
                End If
                ENTRY_MODE = ""
                _FrmLoad = False
            End If
        Else
            If ENTRY_MODE = "MODIFY" Or ENTRY_MODE = "DELETE" Then
                Clear_Grid(GrdItem, 2)
                Label_Value_Nil_Rest()
                Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                txtEntryNo.Visible = True
                MsgBox("Entry No " + Trim(txtEntryNo.Text) + " Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtEntryNo.Focus()
                txtEntryNo.Select()
            ElseIf ENTRY_MODE = "ADD" Then
                Generate_Challan_No()
            End If
        End If
    End Sub
#End Region
#Region "Grey Challan No Utilities "
    Private Sub Generate_Challan_No()
        Dim Nxt_Chl_No As Integer = 0
        If _BookCode = "0001-000000102" Or _BookCode = "0001-000000107" Or _BookCode = "0001-000000108" Then
            sqL = "select top 1 entryno from Trn_Rayon_GreyDesp_Process where 1=1 and bookcode='" & _BookCode & "' order by entryno desc "
            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                Nxt_Chl_No = DefaltSoftTable.Rows(0).Item(0)
                txtChallanNo.Text = Nxt_Chl_No + 1
            End If
        Else
            txtChallanNo.Text = ""
        End If
    End Sub
    Private Sub txtChallanNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChallanNo.Validated
        If _FrmLoad = True Then Exit Sub

        If txtEntryNo.Text <> "" Then

            If ENTRY_MODE = "ADD" Then
                _BookVNo = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
            End If

            If txtChallanNo.Text = "" Or txtChallanNo.Text = "0" Then
                MsgBox("Invalid Challan No.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtChallanNo.Focus()
                Exit Sub
            End If

            Dim Cnt_Chl_No As Integer = 0
            Dim Str_Qry As String = ""
            sqL = "SELECT TOP 1 ENTRYNO FROM Trn_Rayon_GreyDesp_Process where 1=1 AND BOOKCODE='" & _BookCode & "' and challanno='" & txtChallanNo.Text & "' and factorycode='" & txt_FactoryCode.Text & "' and bookvno<>'" & _BookVNo & "' "
            sql_connect_slect()
            Dim EntryInExistChlNo As Integer = 0
            If DefaltSoftTable.Rows.Count > 0 Then
                EntryInExistChlNo = DefaltSoftTable.Rows(0).Item(0)
            End If
            If EntryInExistChlNo <> 0 Then
                MsgBox("Challan No Already Exist, In Entry No " & EntryInExistChlNo.ToString, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtChallanNo.Focus()
                Exit Sub
            End If
        End If
    End Sub
    Private Sub GreyChallanImportFromACCESS(PathString As String, ImpBookCode As String)

        Dim _Password As String = Challan_Data_Row("STK_FILTER_STRING").ToString()
        Dim dataTable As DataTable = New DataTable()
        Dim num As Integer = 0
        import_CONN.ConnectionString = String.Concat(New String() {"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=", PathString, ";Persist Security Info=False;User Id=admin;Jet OLEDB:database password=", _Password, ";"})
        import_CONN.Open()
        RS = String.Concat(New String() {"SELECT A.*,FORMAT(A.CHALLANDATE,'dd/MM/yyyy') AS F_CHALLANDATE,B.ACCOUNTNAME AS PROCESSNAME,C.FABRIC_ITEMNAME AS ITEMNAME,D.SHADENAME AS SHADENO FROM Trn_Rayon_GreyDesp_Process A,MSTFINACCOUNT B,MSTFABRICITEM C,MSTSHADE D WHERE A.PROCESSCODE=B.ACCOUNTCODE AND A.FABRIC_ITEMCODE=C.FABRIC_ITEMCODE AND A.FABRIC_SHADECODE=D.SHADECODE AND A.CHALLANNO='", Me.txtChallanNo.Text, "' AND A.BOOKTRTYPE='", ImpBookCode, "' ORDER BY A.SRNO "})
        MSA_CMD = New OleDb.OleDbCommand(RS, import_CONN)
        MSA_CMD.CommandType = CommandType.Text
        Dim ADP As New OleDb.OleDbDataAdapter(MSA_CMD)
        ADP.Fill(dataTable)
        MSA_CMD.Dispose()

        If dataTable.Rows.Count > 0 Then
            Me.txtProcessName.Text = dataTable.AsEnumerable().ElementAtOrDefault(0)("PROCESSNAME").ToString()
            Me.txtItemName.Text = dataTable.AsEnumerable().ElementAtOrDefault(0)("ITEMNAME").ToString()
            Me.txtChallanDate.Text = dataTable.AsEnumerable().ElementAtOrDefault(0)("F_CHALLANDATE").ToString()
            Dim flag = (Me.GrdItem.Rows > 1)
            If flag Then
                Dim grdItem As FlexCell.Grid = Me.GrdItem
                Genral.Clear_Grid(grdItem, 2)
                Me.GrdItem = grdItem
            End If
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.GrdItem.Rows = Me.GrdItem.Rows + 1
                    num += 1
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = dataRow("PIECENO").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text = dataRow("BEAMNO").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = dataRow("GMTR").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text = dataRow("WEIGHT").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = dataRow("PCAVGWT").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PICK") + 1).Text = dataRow("PICK").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = dataRow("PCAVGWT").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = dataRow("SRNO").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FLAG") + 1).Text = "1"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("SHADENO") + 1).Text = dataRow("SHADENO").ToString()

                    RS = "SELECT TOP 1  SHADECODE FROM MSTSHADE WHERE SHADENAME='" + dataRow("SHADENO").ToString() + "'"
                    Dim text3 As String = ""
                    MSA_CMD = New OleDb.OleDbCommand(RS, import_CONN)
                    MSA_CMD.CommandType = CommandType.Text
                    Dim ADP1 As New OleDb.OleDbDataAdapter(MSA_CMD)
                    Dim TAB As New DataTable
                    ADP1.Fill(TAB)
                    MSA_CMD.Dispose()
                    If TAB.Rows.Count > 0 Then
                        text3 = (TAB.Rows(0).Item(0))
                    End If

                    flag = (text3.Trim().Length = 14)
                    If flag Then
                        Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = text3
                    Else
                        Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("SHADENO") + 1).Text = ""
                    End If
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("LOOMCODE") + 1).Text = "0000-000000001"
                Next
            Finally
                Dim enumerator As IEnumerator
                flag = (TypeOf enumerator Is IDisposable)
                If flag Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.GrdItem.Rows = Me.GrdItem.Rows + 1
            Me.Total_For_Grid_Item_Fields(False, False, False)
            import_CONN.Close()
        Else
            Interaction.MsgBox("Challan No Not Found", MsgBoxStyle.Information, "Soft-Tex PRO")
            Me.txtChallanNo.Focus()
            import_CONN.Close()
        End If
        'Else
        '    Interaction.MsgBox("Data Import Path Not Found", MsgBoxStyle.Information, "Soft-Tex PRO")
        'End If
    End Sub
    Private Sub GreyChallanImportFromSQL(DBName As String, ImpBookCode As String)
        Dim text As String = String.Concat(New String() {"SELECT A.*,FORMAT(A.CHALLANDATE,'dd/MM/yyyy') AS F_CHALLANDATE,B.ACCOUNTNAME AS PROCESSNAME,C.ITENNAME AS ITEMNAME ,D.SHADE AS SHADENO FROM ", DBName, ".DBO.Trn_Rayon_GreyDesp_Process A,", DBName, ".DBO.MstMasterAccount B,", DBName, ".DBO.MSTFABRICITEM C ,", DBName, ".DBO.Mst_Fabric_Shade D   WHERE A.PROCESSCODE=B.ACCOUNTCODE AND A.FABRIC_ITEMCODE=C.ID AND A.FABRIC_SHADECODE=D.ID  AND A.CHALLANNO='", Me.txtChallanNo.Text, "' AND A.BOOKTRTYPE='", ImpBookCode, "' ORDER BY A.SRNO "})
        Dim dataTable As DataTable = New DataTable()
        Dim num As Integer = 0
        sqL = text
        sql_connect_slect()
        dataTable = DefaltSoftTable.Copy

        Dim flag As Boolean = dataTable.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Me.GrdItem.Rows > 1
            If flag2 Then
                Dim grdItem As FlexCell.Grid = Me.GrdItem
                Genral.Clear_Grid(grdItem, 2)
                Me.GrdItem = grdItem
            End If
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.GrdItem.Rows = Me.GrdItem.Rows + 1
                    num += 1
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = dataRow("PIECENO").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text = dataRow("BEAMNO").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = dataRow("GMTR").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text = dataRow("WEIGHT").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = dataRow("PCAVGWT").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PICK") + 1).Text = dataRow("PICK").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = dataRow("PCAVGWT").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = dataRow("SRNO").ToString()
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FLAG") + 1).Text = "1"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("LOOMCODE") + 1).Text = "0000-000000001"
                    Me.GrdItem.Cell(num, Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = dataRow("ITEMNAME").ToString()
                    txtItemName.Text = dataRow("ITEMNAME").ToString()
                Next
            Finally
                Dim enumerator As IEnumerator
                flag2 = (TypeOf enumerator Is IDisposable)
                If flag2 Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.GrdItem.Rows = Me.GrdItem.Rows + 1
            Me.Total_For_Grid_Item_Fields(False, False, False)
        Else
            Interaction.MsgBox("Challan No Not Found", MsgBoxStyle.Information, "Soft-Tex PRO")
            Me.txtChallanNo.Focus()
        End If
    End Sub
#End Region
#Region "Check Adjustment Agnst Offer"
    Private Function Is_Adjusted_Yarn() As Boolean
        Dim Return_Value As Boolean = False
        Return Return_Value
    End Function
#End Region
#Region "Entry Delete System "
    Private Sub Delete_Entry_SQLSERVER()
        _FrmLoad = True
        Try
            sqL = " DELETE FROM " & Org_Grecy_Desp_Tbl_Name & " WHERE BOOKCODE='" & _BookCode & "' AND ENTRYNO=" & Val(txtEntryNo.Text) & ""
            sql_Data_Save_Delete_Update()

            If _BookTrType = "GC-13" Then

                sqL = " DELETE FROM Trn_Rayon_FinishRcpt_Process  WHERE ProcessCode_Transfer='" & _BookVNo & "' "
                sql_Data_Save_Delete_Update()
            End If


#Region "Edit Log Save"
            Dim _EntryType As String = "Delete"
            _EditLog(_EntryType)
#End Region
            _KeyFieldValue = 0
            ENTRY_MODE = ""
            _LastEntryNo = 0
            MsgBox("Entry Successfully Deleted", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            Old_Date = txtChallanDate.Text
            ObjCls_General.Blank_Object(Me)
            txtChallanDate.Text = Old_Date
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
        _FrmLoad = False
    End Sub

#End Region
#Region "View Code "
    Private Sub btn_View_Ok_Click(sender As Object, e As EventArgs) Handles btn_View_Ok.Click
        Get_View_Query()
    End Sub
    Private Sub Get_View_Query()

        Dim View_Filter_Condition As String = ""
        Dim View_Order_By As String = ""

        Generate_Date_For_DataBase(txt_From)
        Generate_Date_For_DataBase(txt_To)

        View_Filter_Condition = " AND A.CHALLANDATE>='" & txt_From.Date_for_Database & "' AND A.CHALLANDATE<='" & txt_To.Date_for_Database & "'  "
        View_Order_By = " ORDER BY A.ENTRYNO,A.CHALLANDATE "


        sqL = Grey_Challan_Entry_View_Qry(_BookCode, View_Filter_Condition, View_Order_By, Challan_Data_Row("BEHAVIOUR").ToString)
        sql_connect_slect()

        Dim tblTmp As New DataTable
        tblTmp = DefaltSoftTable.Copy
        If tblTmp.Rows.Count > 0 Then


            Dim Qty As String = ""

            For Each dr As DataRow In tblTmp.Select
                Qty = Format(dr("Grey Mtrs"), "0.00")
                dr("Grey Mtrs") = Qty

                Qty = Format(dr("Weight"), "0.000")
                dr("Weight") = Qty

                Qty = Format(dr("Avg-Wt"), "0.000")
                dr("Avg-Wt") = Qty

                Qty = Format(dr("West%"), "0.00")
                dr("West%") = Qty


                If Val(dr("Pcs")) = 0 Then dr("Pcs") = DBNull.Value
                If Val(dr("Grey Mtrs")) = 0 Then dr("Grey Mtrs") = DBNull.Value
                If Val(dr("Weight")) = 0 Then dr("Weight") = DBNull.Value
                If Val(dr("Avg-Wt")) = 0 Then dr("Avg-Wt") = DBNull.Value
                If Val(dr("West%")) = 0 Then dr("West%") = DBNull.Value
            Next


            FirstStage.Columns.Clear()
            GridControl1.DataSource = tblTmp

            FirstStage.Appearance.Row.Font = New Font("Tahoma", 8, FontStyle.Bold)
            FirstStage.Appearance.HeaderPanel.Font = New Font("Tahoma", 8, FontStyle.Bold)

            FirstStage.GroupRowHeight = 30
            FirstStage.Columns("Entry No").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            FirstStage.Columns("Entry No").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near


            FirstStage.Columns("Pcs").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("Grey Mtrs").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("Weight").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far

            FirstStage.Columns("Pcs").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Pcs", "{0}"))
            FirstStage.Columns("Grey Mtrs").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Grey Mtrs", "{0}"))
            FirstStage.Columns("Weight").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Weight", "{0}"))

            FirstStage.Columns(0).Visible = False
            AlignGroupSummaryInGroupRow(GridControl1, FirstStage)
            PNL_View.Visible = True
            FirstStage.BestFitColumns()
            FirstStage.Focus()
            PNL_View.BringToFront()
            GridControl1.BringToFront()
        Else
            MsgBox("Record Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
        End If
    End Sub
    Public Sub AlignGroupSummaryInGroupRow(ByVal gridControl As DevExpress.XtraGrid.GridControl, ByVal gridView As DevExpress.XtraGrid.Views.Grid.GridView)
        'gridView.Columns(CStr(("Bale No"))).Group()

        'Enable this option to move group footer summaries to group rows under corresponding column headers
        gridView.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.[True]
        'Create group summary
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Pcs", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Pcs")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Grey Mtrs", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Grey Mtrs")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Weight", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Weight")})

        gridView.Appearance.GroupRow.BackColor = Color.LightGreen

    End Sub
    Private Sub btn_View_Print_Click(sender As Object, e As EventArgs) Handles btn_View_Print.Click
        Dim _RptTiltle = " Report From :" & txt_From.Text & " To : " & txt_To.Text
        _DevExpressPrintPrivew(_RptTiltle, FirstStage)
    End Sub
    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click
        _DevExpressExcelExport(GridControl1)
    End Sub

    Public Function Grey_Challan_Entry_View_Qry(ByVal _BookCode As String, ByVal View_Filter_Condition As String, ByVal View_Order_By As String, ByVal BookBehave As String) As String
        _strQuery = New StringBuilder

        If Txt_EntryType.Text = "SUMMERY" Then

            With _strQuery
                .Append(" SELECT A.BOOKVNO, ")
                .Append(" A.ENTRYNO AS [Entry No],")
                .Append(" A.CHALLANNO as [Challan No],")
                .Append(" (A.CHALLANDATE) AS [Chl-Date],")
                .Append(" D.ACCOUNTNAME AS [Party],")
                .Append(" C.ACCOUNTNAME AS [Factory],")
                .Append(" B.ACCOUNTNAME AS [Process],")
                .Append(" A.WESTPER as [West%],")
                .Append(" SUM(A.PICK) AS [Pcs], ")
                .Append(" SUM(A.GMTR) AS [Grey Mtrs],")
                .Append(" SUM(A.WEFT_AVGWT) AS [Avg Than Mtrs],")
                .Append(" SUM(A.WEIGHT) AS [Weight],")
                .Append(" ROUND(SUM(A.WEIGHT)/SUM(A.GMTR),3) AS [Avg-Wt]")
                .Append(" FROM ")
                .Append("  Trn_Rayon_GreyDesp_Process AS A  ")
                .Append(" Left Join MstMasterAccount AS B ON A.PROCESSCODE=B.ACCOUNTCODE   ")
                .Append(" Left Join MstMasterAccount AS C ON A.FACTORYCODE=C.ACCOUNTCODE  ")

                If BookBehave = "SALES" Then
                    .Append(" Left Join MstMasterAccount AS D ON A.SALES_ACCOUNTCODE=D.ACCOUNTCODE   ")
                Else
                    .Append(" Left Join MstMasterAccount AS D ON A.ACCOUNTCODE=D.ACCOUNTCODE   ")
                End If
                .Append(" WHERE 1=1  ")
                .Append(" AND A.BOOKCODE='" & _BookCode & "' ")
                .Append(View_Filter_Condition)
                .Append(" GROUP BY A.BOOKVNO, A.ENTRYNO, A.CHALLANNO, A.CHALLANDATE, ")
                .Append(" C.ACCOUNTNAME, B.ACCOUNTNAME, D.ACCOUNTNAME ")
                .Append(" , A.WESTPER  ")
                .Append(View_Order_By)
            End With
        Else

            With _strQuery
                .Append(" SELECT A.BOOKVNO, ")
                .Append(" A.ENTRYNO AS [Entry No],")
                .Append(" A.CHALLANNO as [Challan No],")
                .Append(" (A.CHALLANDATE) AS [Chl-Date],")
                .Append(" D.ACCOUNTNAME AS [Party],")
                .Append(" C.ACCOUNTNAME AS [Factory],")
                .Append(" B.ACCOUNTNAME AS [Process],")
                .Append(" A.BEAMNO AS LotNo,")
                .Append(" E.ITENNAME as PartyMarka,")
                .Append(" N.fabric_GroupName AS  QualityName,")
                .Append(" A.OP3 AS LrNo,") ' LRNO
                .Append(" A.OP5 AS BaleNo,") ' BALE NO
                .Append(" A.WT_GREY_SALES_BY_PH_GREY_RETURN AS Bales,") ' BALE

                '.Append(" F.Design_Name AS [Design No],")
                '.Append(" I.SELVEDGE_NAME AS [Selvedge Name], ")
                .Append(" A.WESTPER as [West%],")
                .Append(" A.SRNO  SrNo, ")
                .Append(" (A.PICK) AS [Pcs], ")
                .Append(" (A.GMTR) AS [Grey Mtrs],")
                .Append(" (A.WEFT_AVGWT) AS [Avg Than Mtrs],")
                .Append(" (A.WEIGHT) AS [Weight],")
                .Append(" ROUND((A.WEIGHT)/(A.GMTR),3) AS [Avg-Wt]")

                .Append(" FROM ")
                .Append("  Trn_Rayon_GreyDesp_Process AS A  ")
                .Append(" Left Join MstMasterAccount AS B ON A.PROCESSCODE=B.ACCOUNTCODE   ")
                .Append(" Left Join MstMasterAccount AS C ON A.FACTORYCODE=C.ACCOUNTCODE  ")

                If BookBehave = "SALES" Then
                    .Append(" Left Join MstMasterAccount AS D ON A.SALES_ACCOUNTCODE=D.ACCOUNTCODE   ")
                Else
                    .Append(" Left Join MstMasterAccount AS D ON A.ACCOUNTCODE=D.ACCOUNTCODE   ")
                End If

                .Append(" Left Join MSTFABRICITEM AS E ON  A.FABRIC_ITEMCODE=E.ID  ")
                .Append(" Left Join Mst_Fabric_Design AS F ON  A.FABRIC_DESIGNCODE =F.Design_code    ")
                .Append(" Left Join MSTREMARK AS H ON  A.FINISH_REMARK_CODE=H.REMARKCODE   ")
                .Append(" Left Join Mst_selvedge I   ON a.SelvCode=i.ID   ")
                .Append(" Left JOIN  MstFabricGroup AS N  ON A.Fabric_Design_no=N.ID")
                .Append(" WHERE 1=1  ")
                .Append(" AND A.BOOKCODE='" & _BookCode & "' ")
                .Append(View_Filter_Condition)
                '.Append(" GROUP BY A.BOOKVNO, A.ENTRYNO, A.CHALLANNO, A.CHALLANDATE, ")
                '.Append(" C.ACCOUNTNAME, B.ACCOUNTNAME, D.ACCOUNTNAME, E.ITENNAME, ")
                '.Append(" F.Design_Name, H.REMARKNAME, A.WESTPER,I.SELVEDGE_NAME, A.PIECENO ")
                '.Append(" ,a.SRNO ")
                '.Append(" ,a.BEAMNO ")
                '.Append(" ,a.BEAMNO ")
                .Append(" ORDER BY A.ENTRYNO,A.CHALLANDATE,A.SRNO ")
            End With
        End If
        Return _strQuery.ToString
    End Function


#End Region
#Region "Pick Rate Events "
    Private Sub txtPick_Rate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = "1" Or e.KeyChar = "2" Or e.KeyChar = "3" Or e.KeyChar = "4" Or e.KeyChar = "5" Or e.KeyChar = "6" Or e.KeyChar = "7" Or e.KeyChar = "8" Or e.KeyChar = "9" Or e.KeyChar = "0" Or e.KeyChar = "." Then

        Else
            e.Handled = True
        End If
    End Sub
#End Region
#Region "Extra Code "
    Private Sub txtChallanDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChallanDate.Validated
        If _FrmLoad = True Then Exit Sub
        Dim FIN_DT_FORM As Date
        Dim FIN_DT_TO As Date
        Dim FIN_DT_TO1 As String = ""
        Dim FIN_DT_FORM1 As String = ""

        If txtChallanDate.Text = "  /  /    " Then
            MsgBox("Blank Date Not Allowed", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtChallanDate.Focus()
            txtChallanDate.Select()
            Exit Sub
        End If
        FIN_DT_FORM = Main_MDI_Frm.FINE_YEAR_START.Text
        FIN_DT_TO = obj_Party_Selection.GetFinancaleYearDate("")

        Dim dateTime As String = txtChallanDate.Text
        Dim dt As DateTime = Convert.ToDateTime(dateTime)
        Dim format As String = "yyyy-MM-dd"

        Dim BILL_DATE As String = dt.ToString(format)
        Dim dateTime1 As String = FIN_DT_FORM
        Dim dt1 As DateTime = Convert.ToDateTime(dateTime1)
        Dim format1 As String = "dd-MM-yyyy"
        FIN_DT_FORM1 = dt1.ToString(format1)

        Dim dateTime2 As String = FIN_DT_TO
        Dim dt2 As DateTime = Convert.ToDateTime(dateTime2)
        Dim format2 As String = "dd-MM-yyyy"
        FIN_DT_TO1 = dt2.ToString(format2)


        'If Book_Code = "0001-000000106" Or Book_Code = "0001-000000095" Or Book_Code = "0001-000000650" Then

        '    If BILL_DATE < FIN_DT_FORM Then

        '    Else
        '        MsgBox("Date Range Before ( " + FIN_DT_FORM1 + " TO " + FIN_DT_TO1 + " )", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
        '        txtChallanDate.Focus()
        '        txtChallanDate.Select()
        '        Exit Sub
        '    End If
        'Else

        '    If BILL_DATE >= FIN_DT_FORM And BILL_DATE <= FIN_DT_TO Then

        '    Else
        '        MsgBox("Date Range Between ( " + FIN_DT_FORM1 + " TO " + FIN_DT_TO1 + " )", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
        '        txtChallanDate.Focus()
        '        txtChallanDate.Select()
        '        Exit Sub
        '    End If
        'End If

        'If _BookCode = "0001-000000106" Then
        If Book_Code = "0001-000000106" Or Book_Code = "0001-000000095" Or Book_Code = "0001-000000650" Then
            If Date_Is_Less_Than_Financial_Year_Start_Date(txtChallanDate, _FrmLoad) = False Then
                MsgBox("Date Should Be Less Than " & USERDATE_FinYearStartDate, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtChallanDate.Focus()
                txtChallanDate.Select()
            End If
        Else
            If Date_Check_According_To_Financial_Year(txtChallanDate, _FrmLoad) = False Then
                txtChallanDate.Focus()
                txtChallanDate.Select()
            End If
        End If
    End Sub
    Function Get_Last_Folding_Pcs_No_Acc_To_Number() As Integer
        Get_Last_Folding_Pcs_No_Acc_To_Number = 0
        sqL = "SELECT MAX(PIECENO) FROM Trn_Rayon_GreyDesp_Process WHERE BOOKCODE='" & _BookCode & "' "
        sql_connect_slect()
        Get_Last_Folding_Pcs_No_Acc_To_Number = DefaltSoftTable.Rows(0).Item(0) + 1
        Return Get_Last_Folding_Pcs_No_Acc_To_Number
    End Function

    Private Function Piece_Exist_Already(ByVal Pcs_No As String, ByVal Tbl_Name As String, ByVal Filter_String As String, ByVal Grd_Obj As FlexCell.Grid, ByVal Grd_Col_No_Check As Integer, ByVal Grd_Active_Row_No As Integer, Optional ByVal Factory_Code As String = "") As Boolean
        Dim flag As Boolean
        If Not Me._FrmLoad Then
            If Not Grd_Obj.Enabled Then
                Return flag
            End If
            If (Pcs_No = "") Then
                Return flag
            End If
            If (Me.Challan_Data_Row.Item("USE_STOCK").ToString = "YES") Then
                Return flag
            End If
            flag = False
            Dim str As String = ""
            If (Factory_Code <> "") Then
                str = (" AND FACTORYCODE='" & Factory_Code & "' ")
            End If
            Dim dTable As New DataTable
            sqL = obj_Party_Selection.Grey_Challan_Entry_Piece_Exist_Already_Qry(Tbl_Name, Pcs_No, Filter_String, str)
            sql_connect_slect()
            dTable = DefaltSoftTable.Copy
            If (dTable.Rows.Count > 0) Then
                flag = True
            Else
                Dim num2 As Short = CShort((Grd_Obj.Rows - 1))
                Dim i As Short = 1
                Do While (i <= num2)
                    If ((i <> Grd_Active_Row_No) AndAlso (Grd_Obj.Cell(i, Grd_Col_No_Check).Text = Pcs_No)) Then
                        flag = True
                    End If
                    i = CShort((i + 1))
                Loop
            End If
            If flag Then
                Interaction.MsgBox(("Piece No " & Pcs_No & " Already Exist"), MsgBoxStyle.Information, "Soft-Tex PRO")
                Grd_Obj.Cell(Grd_Obj.ActiveCell.Row, Grd_Col_No_Check).Text = ""
            End If
        End If
        Return flag
    End Function


#End Region
#Region "Grey Stock Display System And Related Code "
    Public Function Grey_Challan_Entry_Grey_Stock_At_Factory_Qry(ByVal Book_Row_Filter_String As String, ByVal Filter_Condition As String, ByVal DsgShdFrom As String) As String
        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT Z.* ")
            .Append(" FROM ")
            .Append(" ( ")
            .Append(" SELECT ")
            .Append(" space(1) as [Flag], ")
            .Append(" a.pieceno AS [Piece No], ")
            .Append(" a.gmtr AS Mtrs,  ")
            .Append(" a.weight AS Weight, ")
            .Append(" a.pcavgwt AS [Avg-Wt], ")
            .Append(" A.pick AS Pick, ")
            .Append(" b.loomno AS [Lm-No], ")
            .Append(" C.Design_Name AS [Dsg-No], ")
            .Append(" a.beamno AS [Beam No], ")
            .Append(" D.SHADE AS [Shade], ")
            .Append(" a.Grey_Rcpt_Pcs_ID, ")
            .Append(" a.pieceno as pcs_no, ")
            .Append(" a.gmtr as g_mtr, ")
            .Append(" a.weight as g_weight, ")
            .Append(" a.fabric_itemcode, ")
            .Append(" a.selvcode, ")
            .Append(" a.beamno, ")
            .Append(" F.ITENNAME as Quality, ")
            .Append(" G.SELVEDGE_NAME as Selvedge, ")
            If DsgShdFrom = "FOLDING" Then
                .Append(" A.FABRIC_DESIGNCODE, ")
                .Append(" A.FABRIC_SHADECODE, ")
            Else
                .Append(" E.FABRIC_DESIGNCODE, ")
                .Append(" E.FABRIC_SHADECODE, ")
            End If
            .Append(" A.LOOMCODE,  ")
            .Append(" F.WTPERMTR AS avg_weight, ")
            .Append(" F.WTVERIANCE AS  avg_weight_variance, ")
            .Append(" E.YARN_WEST_PER, ")
            .Append(" A.PROCESS_REMARK as [Mending Remark] ")
            .Append(" FROM trngreyrcpt AS a, mstloomno AS b, Mst_Fabric_Design AS c,  ")
            .Append(" Mst_Fabric_Shade AS d, trnbeamheader AS e,mstfabricitem AS F,Mst_selvedge AS G ")
            .Append(" WHERE 1=1 and a.loomcode=b.loomnocode And a.beamno=e.beamno ")
            .Append(" AND A.FABRIC_ITEMCODE=F.ID AND A.SELVCODE=G.ID ")
            .Append(" AND SUBSTRING(A.BOOKTRTYPE,1,2)='BM' ")
            If DsgShdFrom = "FOLDING" Then
                .Append(" And A.fabric_designCode=C.Design_code And A.fabric_shadeCode=d.ID ")
            Else
                .Append(" And e.fabric_designCode=C.Design_code And e.fabric_shadeCode=d.ID ")
            End If
            .Append(Book_Row_Filter_String)
            .Append(Filter_Condition)

            .Append(" UNION ALL ")

            .Append(" SELECT ")
            .Append(" space(1) as [Flag], ")
            .Append(" a.pieceno AS [Piece No], ")
            .Append(" a.gmtr AS Mtrs,  ")
            .Append(" a.weight AS Weight, ")
            .Append(" a.pcavgwt AS [Avg-Wt], ")
            .Append(" A.pick AS Pick,  ")
            .Append(" 0 AS [Lm-No], ")
            .Append(" C.Design_Name AS [Dsg-No], ")
            .Append(" a.beamno AS [Beam No], ")
            .Append(" D.SHADE AS [Shade], ")
            .Append(" a.Grey_Rcpt_Pcs_ID, ")
            .Append(" a.pieceno as pcs_no, ")
            .Append(" a.gmtr as g_mtr, ")
            .Append(" a.weight as g_weight, ")
            .Append(" a.fabric_itemcode, ")
            .Append(" a.selvcode, ")
            .Append(" a.beamno, ")
            .Append(" F.ITENNAME as Quality, ")
            .Append(" G.SELVEDGE_NAME as Selvedge, ")
            .Append(" A.FABRIC_DESIGNCODE, ")
            .Append(" A.FABRIC_SHADECODE, ")
            .Append(" '0000-000000001' AS LOOMCODE, ")
            .Append(" F.WTPERMTR AS avg_weight, ")
            .Append(" F.WTVERIANCE AS  avg_weight_variance, ")
            .Append(" (0) AS YARN_WEST_PER, ")
            .Append(" A.PROCESS_REMARK AS [Mending Remark] ")
            .Append(" FROM trngreyrcpt AS a,Mst_Fabric_Design AS c,Mst_Fabric_Shade AS d, ")
            .Append(" mstfabricitem AS F,Mst_selvedge AS G ")
            .Append(" WHERE 1=1 And a.fabric_designCode=C.Design_code ")
            .Append(" AND A.FABRIC_ITEMCODE=F.ID AND A.SELVCODE=G.ID ")
            .Append(" And a.fabric_shadeCode=d.Id AND SUBSTRING(A.BOOKTRTYPE,1,2)<>'BM' ")
            .Append(Book_Row_Filter_String)
            .Append(Filter_Condition)
            .Append(" )  AS Z ")

            .Append(" LEFT JOIN Trn_Rayon_GreyDesp_Process X ON X.Grey_Rcpt_Pcs_ID=Z.Grey_Rcpt_Pcs_ID ")
            .Append(" WHERE X.Grey_Rcpt_Pcs_ID IS NULL ")
            .Append(" ORDER BY (Z.BEAMNO),Z.[Piece No] ")

        End With
        Return _strQuery.ToString
    End Function





    Private Sub Grey_Stk_Disp()
        If Challan_Data_Row("USE_STOCK").ToString <> "YES" Then
            Exit Sub
        End If

        If Grd_Stk.Rows > 1 Then Clear_Grid(Grd_Stk, 2)

        lblSELMtr.Text = ""
        lblSELPcs.Text = ""
        lblSelectCNT.Text = ""

        Dim Filter_Condition As String = ""
        Dim Beam_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text
        Dim Fab_Item_Code As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text

        If _BookTrType = "GC-06" Then
            If Txt_StockSelectionBy.Text.ToString = "ITEM" Then
                Filter_Condition = " and a.fabric_itemcode='" & Fab_Item_Code & "' and a.stk_accountcode='" & txt_PartyCode.Text & "' "
                lbl_Grd_View_Title_Stk.Text = "Grey Stock For Item : " & txtItemName.Text
            ElseIf Txt_StockSelectionBy.Text.ToString = "SELV" Then
                Filter_Condition = " and a.selvcode='" & txt_SelvCode.Text & "' and a.stk_accountcode='" & txt_PartyCode.Text & "' "
                lbl_Grd_View_Title_Stk.Text = "Grey Stock For Selvedge : " & txtSelvName.Text
            ElseIf Txt_StockSelectionBy.Text.ToString = "BEAM" Then
                If Beam_No > "" Then
                    Filter_Condition = " and a.beamno='" & Beam_No & "' and a.stk_accountcode='" & txt_PartyCode.Text & "' "
                Else
                    Filter_Condition = " and a.stk_accountcode='" & txt_PartyCode.Text & "' "
                End If
                lbl_Grd_View_Title_Stk.Text = "Grey Stock For Beam No : " & Beam_No
            End If
        Else
            If Txt_StockSelectionBy.Text.ToString = "ITEM" Then
                Filter_Condition = " and a.fabric_itemcode='" & Fab_Item_Code & "' "
                lbl_Grd_View_Title_Stk.Text = "Grey Stock For Item : " & txtItemName.Text
            ElseIf Txt_StockSelectionBy.Text.ToString = "SELV" Then
                Filter_Condition = " and a.selvcode='" & txt_SelvCode.Text & "' "
                lbl_Grd_View_Title_Stk.Text = "Grey Stock For Selvedge : " & txtSelvName.Text
            ElseIf Txt_StockSelectionBy.Text.ToString = "BEAM" Then
                If Beam_No > "" Then
                    Filter_Condition = " and a.beamno='" & Beam_No & "' "
                Else
                    Filter_Condition = ""
                End If
                lbl_Grd_View_Title_Stk.Text = "Grey Stock For Beam No : " & Beam_No
            End If
        End If

        strQuery = ""

        If Challan_Data_Row("STK_FILTER_STRING").ToString = "SALES" Or Challan_Data_Row("STK_FILTER_STRING").ToString = "OWN" Then
            sqL = Grey_Challan_Entry_Grey_Stock_At_Factory_Qry("", Filter_Condition, Challan_Data_Row("Y_LOAN").ToString)
        Else
            sqL = Grey_Challan_Entry_Grey_Stock_At_Factory_Qry("", Filter_Condition, "FOLDING")
        End If

        Dim Tbl_Stk As New DataTable
        sql_connect_slect()
        Tbl_Stk = DefaltSoftTable.Copy




        If Tbl_Stk.Rows.Count = 0 Then
            MsgBox("No Record Found In Grey Stock", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            GrdItem.ActiveCell.Text = ""
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
            Exit Sub
        End If

        Dim Tbl_Stk_1 As New DataTable
        Tbl_Stk_1 = Tbl_Stk.Clone

        Dim ID_Found As Boolean = False
        For Each dr As DataRow In Tbl_Stk.Rows
            For i As Int16 = 1 To GrdItem.Rows - 1
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_RCPT_PCS_ID") + 1).Text = dr("GREY_RCPT_PCS_ID").ToString Then
                    ID_Found = True
                    Exit For
                End If
            Next
            If ID_Found = False Then
                Tbl_Stk_1.ImportRow(dr)
            End If
            ID_Found = False
        Next

        lbl_Seek_Stk.Visible = True
        lbl_Seek_Stk.Text = ""
        lbl_T_Pcs_Stk.Text = ""
        lbl_T_Gmtr_Stk.Text = ""
        lbl_T_Weight_Stk.Text = ""

        If Tbl_Stk_1.Rows.Count > 0 Then
            Fill_Grid_With_DataTable(Grd_Stk, Tbl_Stk_1, True)
        Else
            Grd_Stk.Rows = 2
            Grd_Stk.Cols = 24
            PNL_Stk.Visible = False
            MsgBox("No Record Found In Grey Stock", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            GrdItem.ActiveCell.Text = ""
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
            Exit Sub
        End If

        'For j As Int16 = 1 To Grd_Stk.Rows - 1
        '    lbl_T_Pcs_Stk.Text = Val(lbl_T_Pcs_Stk.Text) + 1
        '    lbl_T_Gmtr_Stk.Text = Val(lbl_T_Gmtr_Stk.Text) + Val(Grd_Stk.Cell(j, 12).Text)
        '    lbl_T_Weight_Stk.Text = Val(lbl_T_Weight_Stk.Text) + Val(Grd_Stk.Cell(j, 13).Text)
        'Next

        lbl_T_Gmtr_Stk.Text = Val(Tbl_Stk_1.Compute("SUM(MTRS)", "").ToString)
        lbl_T_Weight_Stk.Text = Val(Tbl_Stk_1.Compute("SUM(WEIGHT)", "").ToString)
        lbl_T_Pcs_Stk.Text = Val(Tbl_Stk_1.Compute("COUNT([Piece No])", "").ToString)

        lbl_T_Pcs_Stk.Text = FormatNumber(Val(lbl_T_Pcs_Stk.Text), 0, TriState.False, TriState.False, TriState.True).ToString & " Pcs"
        lbl_T_Gmtr_Stk.Text = FormatNumber(Val(lbl_T_Gmtr_Stk.Text), 2, TriState.False, TriState.False, TriState.True)
        lbl_T_Weight_Stk.Text = FormatNumber(Val(lbl_T_Weight_Stk.Text), 3, TriState.True, TriState.False, TriState.True)

        Grd_Stk.Column(1).Width = 40
        Grd_Stk.Column(1).CellType = FlexCell.CellTypeEnum.CheckBox
        Grd_Stk.Column(1).Alignment = FlexCell.AlignmentEnum.CenterCenter

        Grd_Stk.Column(2).Width = 110
        Grd_Stk.Column(2).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(3).Width = 90
        Grd_Stk.Column(3).Alignment = FlexCell.AlignmentEnum.RightCenter

        Grd_Stk.Column(4).Width = 90
        Grd_Stk.Column(4).Alignment = FlexCell.AlignmentEnum.RightCenter

        Grd_Stk.Column(5).Width = 80
        Grd_Stk.Column(5).Alignment = FlexCell.AlignmentEnum.RightCenter

        Grd_Stk.Column(6).Width = 50
        Grd_Stk.Column(6).Alignment = FlexCell.AlignmentEnum.RightCenter

        Grd_Stk.Column(7).Width = 50
        Grd_Stk.Column(7).Alignment = FlexCell.AlignmentEnum.RightCenter

        Grd_Stk.Column(8).Width = 100
        Grd_Stk.Column(8).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(9).Width = 80
        Grd_Stk.Column(9).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(10).Width = 60
        Grd_Stk.Column(0).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(18).Width = 100
        Grd_Stk.Column(18).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(19).Width = 100
        Grd_Stk.Column(19).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Column(26).Width = 120
        Grd_Stk.Column(26).Alignment = FlexCell.AlignmentEnum.LeftCenter

        Grd_Stk.Row(0).Height = 30

        'Grd_Stk.Column(10).Visible = False  ' Grey_Rcpt_Pcs_ID
        Grd_Stk.Column(11).Visible = False  ' pcs_no 
        Grd_Stk.Column(12).Visible = False  ' g_mtr
        Grd_Stk.Column(13).Visible = False  ' g_weight
        Grd_Stk.Column(14).Visible = False  ' fabric_itemcode
        Grd_Stk.Column(15).Visible = False  ' selvcode
        Grd_Stk.Column(16).Visible = False  ' beamno
        Grd_Stk.Column(17).Visible = False  ' fabric_itemname
        Grd_Stk.Column(20).Visible = False  ' fabric_ShadeCode
        Grd_Stk.Column(21).Visible = False  ' LoomCode
        Grd_Stk.Column(22).Visible = False  ' Fabric Item Avg Wt
        Grd_Stk.Column(23).Visible = False  ' Fabric Item Avg Wt Variance
        Grd_Stk.Column(24).Visible = False  ' Fabric Item Avg Wt Variance
        Grd_Stk.Column(25).Visible = False  ' Fabric Item Avg Wt Variance

        Grd_Stk.Column(3).Mask = FlexCell.MaskEnum.Numeric
        Grd_Stk.Column(3).DecimalLength = 2

        Grd_Stk.Column(4).Mask = FlexCell.MaskEnum.Numeric
        Grd_Stk.Column(4).DecimalLength = 3

        Grd_Stk.Column(5).Mask = FlexCell.MaskEnum.Numeric
        Grd_Stk.Column(5).DecimalLength = 3

        Grd_Stk.Column(6).Mask = FlexCell.MaskEnum.Numeric
        Grd_Stk.Column(6).DecimalLength = 0

        Grd_Stk.Locked = True
        PNL_Stk.Visible = True
        Grd_Stk.Visible = True

    End Sub
    Private Sub Grd_Stk_KeyDown(ByVal Sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Grd_Stk.KeyDown
        If e.KeyCode = Keys.Enter Then
            If _BookTrType = "GC-13" Then
                'If Pcs_Select_System = "SINGLE" Or Pcs_Select_System.Length = 0 Then
                '    Stk_Piece_Value_Feed_In_Grid_Item(Grd_Stk.ActiveCell.Row, GrdItem.ActiveCell.Row)
                '    PNL_Stk.Visible = False
                '    GrdItem.Select()
                '    GrdItem.Focus()
                '    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).SetFocus()
                '    Exit Sub
                'End If
                Dim i As Integer = Grd_Stk.ActiveCell.Row
                If Val(Grd_Stk.Cell(Grd_Stk.ActiveCell.Row, 4).Text) = 0 Then
                    Grd_Stk.Cell(Grd_Stk.ActiveCell.Row, 4).Text = 1
                    lblSELPcs.Text = Val(lblSELPcs.Text) + 1
                    lblSELMtr.Text = Val(lblSELMtr.Text) + Val(Grd_Stk.Cell(i, 3).Text)
                Else
                    Grd_Stk.Cell(Grd_Stk.ActiveCell.Row, 4).Text = 0
                    lblSELPcs.Text = Val(lblSELPcs.Text) - 1
                    lblSELMtr.Text = Val(lblSELMtr.Text) - Val(Grd_Stk.Cell(i, 3).Text)
                End If
                'lblSelectCNT.Text = "Total " & lblSELPcs.Text & " Pcs And " & lblSELMtr.Text & " Mtrs Seleted"
                lblSelectCNT.Text = "Total " & lblSELMtr.Text & " Mtrs Seleted"
                Exit Sub
            Else
                Dim i As Integer = Grd_Stk.ActiveCell.Row
                If Val(Grd_Stk.Cell(Grd_Stk.ActiveCell.Row, 1).Text) = 0 Then
                    Grd_Stk.Cell(Grd_Stk.ActiveCell.Row, 1).Text = 1
                    lblSELPcs.Text = Val(lblSELPcs.Text) + 1
                    lblSELMtr.Text = Val(lblSELMtr.Text) + Val(Grd_Stk.Cell(i, 13).Text)
                Else
                    Grd_Stk.Cell(Grd_Stk.ActiveCell.Row, 1).Text = 0
                    lblSELPcs.Text = Val(lblSELPcs.Text) - 1
                    lblSELMtr.Text = Val(lblSELMtr.Text) - Val(Grd_Stk.Cell(i, 13).Text)
                End If
                lblSelectCNT.Text = "Total " & lblSELPcs.Text & " Pcs And " & lblSELMtr.Text & " Mtrs Seleted"
                Exit Sub
            End If
        ElseIf e.KeyCode = Keys.F11 Then
            For i As Int16 = 1 To Grd_Stk.Rows - 1
                If Val(Grd_Stk.Cell(i, 1).Text) = 0 Then
                    Grd_Stk.Cell(i, 1).Text = 1
                Else
                    Grd_Stk.Cell(i, 1).Text = 0
                End If
            Next
            Exit Sub
        ElseIf e.KeyCode = Keys.F12 Then

            If _BookTrType = "GC-13" Then
                If Pcs_Select_System = "SINGLE" Or Pcs_Select_System.Length = 0 Then
                    Stk_Piece_Value_Feed_In_Grid_Item()
                    PNL_Stk.Visible = False
                    GrdItem.Select()
                    GrdItem.Focus()
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).SetFocus()
                    Exit Sub
                End If
            Else
                Fill_Selected_Pcs()
                Exit Sub
            End If

        Else
            Dim Col_No As Integer = Grd_Stk.ActiveCell.Col
            Dim oldValue As String = Trim(lbl_Seek_Stk.Text)
            Dim billnovalue As String = Trim(lbl_Seek_Stk.Text)
            Dim keytyped As Integer
            Dim typevalue As String = ""
            keytyped = e.KeyCode
            If e.KeyCode = 48 Then
                keytyped = "0"
                typevalue = "0"
            End If
            If e.KeyCode >= 49 And e.KeyCode <= 57 Then
                keytyped = keytyped - 48
                typevalue = keytyped
            End If
            If keytyped >= 96 And keytyped <= 105 Then
                keytyped = keytyped - 48
                typevalue = Chr(keytyped)
            ElseIf keytyped = 110 Or keytyped = 190 Then
                typevalue = "."
            ElseIf keytyped = 191 Or keytyped = 111 Then
                typevalue = "/"
            ElseIf keytyped = 109 Or keytyped = 189 Then
                typevalue = "-"
            ElseIf keytyped >= 65 And keytyped <= 90 Then
                keytyped = e.KeyCode
                typevalue = Chr(keytyped)
            ElseIf keytyped = 46 Then
                billnovalue = ""
                typevalue = ""
                lbl_Seek_Stk.Text = billnovalue
                If Grd_Stk.Rows > 1 Then Grd_Stk.Range(1, Col_No, 1, Col_No).SelectCells()
                Grd_Stk.Focus()
                Grd_Stk.Select()
                SendKeys.Send("{UP}")
            ElseIf keytyped = 8 Then
                If Len(Trim(billnovalue)) > 1 Then
                    billnovalue = Mid(billnovalue, 1, Len(billnovalue) - 1)
                    typevalue = ""
                    lbl_Seek_Stk.Text = billnovalue
                Else
                    billnovalue = ""
                    typevalue = ""
                    lbl_Seek_Stk.Text = billnovalue
                    If Grd_Stk.Rows > 1 Then Grd_Stk.Range(1, Col_No, 1, Col_No).SelectCells()
                    Grd_Stk.Focus()
                    Grd_Stk.Select()
                    SendKeys.Send("{UP}")
                End If
            End If

            If typevalue <> "" Then
                lbl_Seek_Stk.Text = Trim(billnovalue) + typevalue
                billnovalue = lbl_Seek_Stk.Text
                SeekOutsBills_Stk(billnovalue)
                If FOUND = False Then
                    lbl_Seek_Stk.Text = oldValue
                    billnovalue = oldValue
                Else
                    oldValue = billnovalue
                End If
            End If
        End If
    End Sub

    Private Sub Stk_Piece_Value_Feed_In_Grid_Item()


        Dim Blnk_Row_No As Integer = 0
        Dim GreyRt As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_RATE") + 1).Text)
        Dim SRNO As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SRNO") + 1).Text)
        For i As Int16 = 1 To Grd_Stk.Rows - 1
            If Val(Grd_Stk.Cell(i, 4).Text) = 1 And Val(Grd_Stk.Cell(i, 3).Text) <> 0 Then
                For J As Int16 = 1 To GrdItem.Rows - 1
                    If Val(GrdItem.Cell(J, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) = 0 Then
                        Blnk_Row_No = J
                    End If
                Next
                If Blnk_Row_No = 0 Then
                    GrdItem.Rows = GrdItem.Rows + 1
                    Blnk_Row_No = GrdItem.Rows - 1
                End If


                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = SRNO
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = Grd_Stk.Cell(i, 1).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = Grd_Stk.Cell(i, 2).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = Grd_Stk.Cell(i, 3).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = Grd_Stk.Cell(i, 5).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Text = Grd_Stk.Cell(i, 10).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Text = Grd_Stk.Cell(i, 11).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text = Grd_Stk.Cell(i, 18).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("ORG_GMTR") + 1).Text = Val(Grd_Stk.Cell(i, 19).Text)
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text = Val(Grd_Stk.Cell(i, 20).Text)
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = Grd_Stk.Cell(i, 21).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = Grd_Stk.Cell(i, 22).Text


                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text = Grd_Stk.Cell(i, 36).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = Grd_Stk.Cell(i, 28).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text = Grd_Stk.Cell(i, 34).Text
                SRNO = SRNO + 1
                Blnk_Row_No = 0
            End If
        Next



        PNL_Stk.Visible = False
        Grd_Stk.Focus()
        Grd_Stk.Select()
        SendKeys.Send("{tab}")
        'SendKeys.Send("{f1}")
        'SendKeys.Send("{pgdn}")

        Total_For_Grid_Item_Fields()
        GrdItem.Rows = GrdItem.Rows + 1
        GrdItem.Focus()


        'If Pcs_Select_System = "MULTI" Then
        '            GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = Grd_Item_Row_No
        '        End If
    End Sub


    Private Sub Fill_Selected_Pcs()
        Dim Blnk_Row_No As Integer = 0
        Dim GreyRt As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_RATE") + 1).Text)
        For i As Int16 = 1 To Grd_Stk.Rows - 1
            If Val(Grd_Stk.Cell(i, 1).Text) = 1 And Val(Grd_Stk.Cell(i, 13).Text) <> 0 Then
                For J As Int16 = 1 To GrdItem.Rows - 1
                    If Val(GrdItem.Cell(J, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) = 0 Then
                        Blnk_Row_No = J
                    End If
                Next
                If Blnk_Row_No = 0 Then
                    GrdItem.Rows = GrdItem.Rows + 1
                    Blnk_Row_No = GrdItem.Rows - 1
                End If
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = Grd_Stk.Cell(i, 2).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("PCAVGWT") + 1).Text = Format(Val(Grd_Stk.Cell(i, 5).Text), "0.000")
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("PICK") + 1).Text = Grd_Stk.Cell(i, 6).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("LOOMNO") + 1).Text = Grd_Stk.Cell(i, 7).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1).Text = Grd_Stk.Cell(i, 8).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1).Text = Grd_Stk.Cell(i, 10).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("GREY_RCPT_PCS_ID") + 1).Text = Grd_Stk.Cell(i, 11).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = Format(Val(Grd_Stk.Cell(i, 13).Text), "0.00")
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text = Format(Val(Grd_Stk.Cell(i, 14).Text), "0.000")
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text = Grd_Stk.Cell(i, 15).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("SELVCODE") + 1).Text = Grd_Stk.Cell(i, 16).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("BEAMNO") + 1).Text = Grd_Stk.Cell(i, 17).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = Grd_Stk.Cell(i, 18).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Text = Grd_Stk.Cell(i, 19).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = Grd_Stk.Cell(i, 20).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = Grd_Stk.Cell(i, 21).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("LOOMCODE") + 1).Text = Grd_Stk.Cell(i, 22).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("AVG_WEIGHT") + 1).Text = Grd_Stk.Cell(i, 23).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("AVG_WEIGHT_VARIANCE") + 1).Text = Grd_Stk.Cell(i, 24).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("WESTPER") + 1).Text = Grd_Stk.Cell(i, 25).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1).Text = Grd_Stk.Cell(i, 26).Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("GREY_RATE") + 1).Text = GreyRt

                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = Blnk_Row_No
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FLAG") + 1).Text = "1"
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1).Text = txt_FinishRemarkCode.Text
                GrdItem.Cell(Blnk_Row_No, _DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1).Text = txtFinishRemark.Text

                Blnk_Row_No = 0
            End If
        Next

        PNL_Stk.Visible = False
        Grd_Stk.Focus()
        Grd_Stk.Select()
        SendKeys.Send("{tab}")
        'SendKeys.Send("{f1}")
        'SendKeys.Send("{pgdn}")

        Total_For_Grid_Item_Fields()
        GrdItem.Rows = GrdItem.Rows + 1
        GrdItem.Focus()

        If Val(lbl_Pcs_Total.Text) > 0 Then
            If _BookTrType = "GC-06" And Challan_Data_Row("USE_STOCK").ToString = "YES" Then
                txtPartyName.Enabled = False
            End If
        End If
    End Sub
    Private Sub SeekOutsBills_Stk(ByVal seekvalue As String)
        Dim pname As String, ln As Integer, rws As Integer, cnt As Integer
        Dim Col_No As Integer = Grd_Stk.ActiveCell.Col
        pname = Trim(seekvalue)
        ln = Len(pname)
        rws = Grd_Stk.Rows
        FOUND = False
        'Try

        For cnt = 1 To rws - 1
            If Grd_Stk.Row(cnt).Visible = True Then
                If Mid(Grd_Stk.Cell(cnt, Col_No).Text, 1, ln) = pname Then
                    Grd_Stk.Range(cnt, Grd_Stk.ActiveCell.Col, cnt, Grd_Stk.ActiveCell.Col).SelectCells()
                    'grd_Disp.Cell(cnt, grd_Disp.ActiveCell.Col).SetFocus()
                    FOUND = True
                    Exit For
                End If
            End If
        Next

        If FOUND = False Then
            Beep()
            seekvalue = Mid(pname, 1, ln - 1)
        End If

        'Catch ex As Exception
        '    MsgBox(ex.ToString)
        'End Try
    End Sub
    Private Sub Grd_Stk_Focus_Set()
        If PNL_Stk.Visible = True Then
            Grd_Stk.Focus()
            Grd_Stk.Select()
        End If
    End Sub
    Private Sub Grd_Stk_RowColChange(ByVal Sender As Object, ByVal e As FlexCell.Grid.RowColChangeEventArgs) Handles Grd_Stk.RowColChange
        If Old_Col_No_Stk <> Grd_Stk.ActiveCell.Col Then
            lbl_Seek_Stk.Text = ""
            Old_Col_No_Stk = Grd_Stk.ActiveCell.Col
        End If
    End Sub
    Private Sub txtEntryNo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEntryNo.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub txtFactoryName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFactoryName.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub txtChallanNo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChallanNo.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub txtChallanDate_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChallanDate.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub txtProcessName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProcessName.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub txtPartyName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPartyName.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub txtSales_Party_Name_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSales_Party_Name.GotFocus
        If PNL_Stk.Visible = True Then
            Grd_Stk_Focus_Set()
        Else
            _FrmLoad = False
        End If
    End Sub
    Private Sub GrdItem_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles GrdItem.MouseClick
        If PNL_Stk.Visible = True Then
            PNL_Stk.Visible = False
            Grd_Stk.Focus()
            Grd_Stk.Select()
            SendKeys.Send("{tab}")
            SendKeys.Send("{f1}")
        End If
    End Sub
#End Region

#Region "Challan Printing (After Save) "
    Private Sub Challan_Printing_After_Save()
        Dim ObjectFinder As New frmOpener.ObjectFinder
        Dim frmMenu As New Form
        Dim strParameterValues As String
        Dim FrmName As String = Grey_Challan_Printing.Name
        Dim Call_Yes As String = "YES"
        strParameterValues = FrmName & "/" & Call_Yes & "," & _BookCode & "," & _BookVNo & "," & _BookCode & "," & txtBookName.Text & "," & txtChallanNo.Text
        frmMenu = ObjectFinder.CreateForm(strParameterValues)
        frmMenu.Owner = Me
        frmMenu.ShowDialog()
    End Sub
#End Region

#Region "Ac Of Code "
    Private Sub txtSales_AcOf_Name_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSales_AcOf_Name.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = True

        If DispList = True Then
            Party_selection.Label4.Text = "Ac_master_info_frm"
            Party_selection.txtSearch.Text = txtSales_AcOf_Name.Text
            obj_Party_Selection.SINGLE_ACC_OF_SELECTION()
            txtSales_AcOf_Name.Text = MULTY_SELECTION_COLOUM_1_DATA
            txt_AcOfCode.Text = MULTY_SELECTION_COLOUM_3_DATA

            SendKeys.Send("{tab}")
        End If

    End Sub

    Private Sub txtSales_AcOf_Name_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSales_AcOf_Name.Validated
        If _FrmLoad = True Then Exit Sub

        'If Trim(txtSales_AcOf_Name.Text) = "" Or Trim(txt_AcOfCode.Text) = "" Then
        '    MsgBox("Invalid Input", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
        '    txtSales_AcOf_Name.Focus()
        '    txtSales_AcOf_Name.Select()
        'Else
        'If txtSales_Challan_No.Visible = True And txtSales_Challan_No.Enabled = True Then
        '    txtSales_Challan_No.Focus()
        '    txtSales_Challan_No.Select()
        'Else
        '    GrdItem.Focus()
        '    GrdItem.Select()
        'End If
        'End If
    End Sub
#End Region

#Region "SALES LBL/TXT BOX VISIBILITY CODE "
    Private Sub Sales_Detail_Visibility_Code(ByVal Vis_Flag As Boolean)
        lbl_Sales_1.Visible = Vis_Flag
        lbl_Sales_2.Visible = Vis_Flag
        lbl_Sales_3.Visible = Vis_Flag
        lbl_Sales_4.Visible = Vis_Flag
        lbl_Sales_5.Visible = Vis_Flag

        lbl_Sales_6.Visible = Vis_Flag

        txtSales_Party_Name.Visible = Vis_Flag
        txtSales_Challan_No.Visible = Vis_Flag
        txtSales_Date.Visible = Vis_Flag
    End Sub
#End Region

#Region "Entry Help "
    Public Function Get_Help_Qry_Grey_Challan_Entry(ByVal _BookCode As String, ByVal BkCate As String) As String
        Dim strQuery = New StringBuilder
        With strQuery
            .Append(" SELECT a.bookvno, ")
            .Append(" a.cHALLANNO as [Challan No], ")
            .Append(" a.entryno as [Entry No], ")
            .Append(" (a.challandate) as [Bill Date], ")
            .Append(" b.accountname as [Party Name], ")
            .Append(" sum(a.gmtr) as [Total Mtrs] ")
            .Append(" FROM Trn_Rayon_GreyDesp_Process a,MstMasterAccount b ")
            .Append(" WHERE 1=1 ")
            If BkCate = "OWN" Then
                .Append(" and a.accountcode=b.accountcode ")
            ElseIf BkCate = "JOB" Then
                If _BookCode = "0001-000000104" Then
                    .Append(" and a.factorycode=b.accountcode ")
                Else
                    .Append(" and a.accountcode=b.accountcode ")
                End If
            ElseIf BkCate = "SALES" Then
                .Append(" and a.sales_accountcode=b.accountcode ")
            ElseIf BkCate = "PURC" Then
                .Append(" and a.sales_accountcode=b.accountcode ")
            Else
                .Append(" and a.sales_accountcode=b.accountcode ")
            End If
            .Append(" AND a.bookcode='" & _BookCode & "' ")
            .Append(" group by a.bookvno,a.entryno,a.challanno, ")
            .Append(" a.challandate,b.accountname ")
            .Append(" ORDER BY a.entryno ")
        End With
        Return strQuery.ToString
    End Function

    Private Sub Entry_Help()
        If _FrmLoad = True Then Exit Sub

        Clear_Grid(GrdItem, 2)
        Label_Value_Nil_Rest()
        ObjCls_General.Blank_Object(Me)
        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code
        txtBookName.Visible = True
        txtEntryNo.Visible = True

        Dim Help_Qry As String = ""
        Dim BookCate As String = Challan_Data_Row("BOOKCATEGORY").ToString
        Help_Qry = Get_Help_Qry_Grey_Challan_Entry(_BookCode, BookCate)
        If Help_Qry <> "" Then
            Show_Help_Selection_list(Help_Qry, Me, TxtBox_Name, TxtBox_Code, "", "INVOICE")
            If TxtBox_Code.Text <> "" Then
                Alter_Form(Trim(TxtBox_Code.Text))
                btnSave.Enabled = True
                txtFactoryName.Focus()
                txtFactoryName.Select()
            Else
                txtEntryNo.Focus()
            End If
        End If
    End Sub
    Private Function Get_Help_Qry(ByVal Book_Code As String) As String
        Get_Help_Qry = obj_Party_Selection.EntryData_Get_Help_Qry(_BookCode)
        Return Get_Help_Qry
    End Function
#End Region

    Private Sub txtSales_Date_Validating(sender As Object, e As CancelEventArgs) Handles txtSales_Date.Validating
        If txtSales_Date.Text = "  /  /    " Then
            MsgBox("Blank Date Not Allowed", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtSales_Date.Focus()
            txtSales_Date.Select()
            Exit Sub
        End If

    End Sub

#Region "XLS CHALLAN IMPORT"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PNL_Import_XLS.Visible = False
    End Sub

    Private Sub But_ok_Click_1(sender As Object, e As EventArgs) Handles But_ok.Click
        If txtFileName.Text = "" Then
            Interaction.MsgBox("Select XLS File", MsgBoxStyle.Information, "Soft-Tex PRO")
            txtFileName.Focus()
            Exit Sub
        End If

        If File.Exists(Me.txtFileName.Text.Trim) Then
            Dim info As New FileInfo(Me.txtFileName.Text.Trim)
            Dim extension As String = info.Extension
            If ((extension.ToString.ToUpper = ".XLS") Or (extension.ToString.ToUpper = ".XLSX")) Then
                Dim objdt As New DataTable
                Me.ReadExcelFile(objdt, Me.txtFileName.Text.Trim)
            Else
                Interaction.MsgBox("The Source File Format Is Non Excel", MsgBoxStyle.Information, "Soft-Tex PRO")
            End If
        Else
            Interaction.MsgBox("The Source File Does Not Exist", MsgBoxStyle.Information, "Soft-Tex PRO")
            Me.txtFileName.Focus()
        End If
    End Sub
    Private Sub ReadExcelFile(ByRef objdt As DataTable, ByVal StrFilePath As String)

        Try
            Dim current As Excel.Worksheet
            Dim enumerator As IEnumerator
            Dim application As New Excel.Application
            Dim workbook As Excel.Workbook = application.Workbooks.Open(StrFilePath, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value)
            Dim list As New List(Of String)
            Try
                enumerator = application.Sheets.GetEnumerator
                Do While enumerator.MoveNext
                    current = DirectCast(enumerator.Current, Excel.Worksheet)
                    list.Add(current.Name)
                Loop
            Finally
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim str As String = ""
            If (list.Count > 0) Then
                str = list.Item(0).ToString.Trim
            End If
            If (str <> "") Then
                Dim X As Integer = 1

                Dim num4 As Integer = (current.Cells.SpecialCells(Excel.XlCellType.xlCellTypeLastCell, Missing.Value).Row + 1)
                Dim i As Integer
                For i = 2 To num4 - 1
                    Dim str2 As String = ""
                    Dim str3 As String = ""
                    Dim str4 As String = ""
                    Dim str5 As String = ""
                    Dim str6 As String = ""
                    Dim str7 As String = ""
                    Dim str8 As String = ""
                    Dim str9 As String = ""
                    Dim str10 As String = ""
                    Dim DesignName As String = ""
                    Dim DesignCode As String = ""
                    Dim ShadeName As String = ""
                    Dim Shadecode As String = ""

                    If String.IsNullOrEmpty(current.Cells._Default(i, 1).value) = Nothing Then str2 = NewLateBinding.LateGet(current.Cells._Default(i, 1), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 2).value) = Nothing Then str3 = NewLateBinding.LateGet(current.Cells._Default(i, 2), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 3).value) = Nothing Then str4 = NewLateBinding.LateGet(current.Cells._Default(i, 3), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 4).value) = Nothing Then str5 = NewLateBinding.LateGet(current.Cells._Default(i, 4), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 5).value) = Nothing Then str6 = NewLateBinding.LateGet(current.Cells._Default(i, 5), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 6).value) = Nothing Then str7 = NewLateBinding.LateGet(current.Cells._Default(i, 6), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 7).value) = Nothing Then str8 = NewLateBinding.LateGet(current.Cells._Default(i, 7), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 8).value) = Nothing Then str9 = NewLateBinding.LateGet(current.Cells._Default(i, 8), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 9).value) = Nothing Then str10 = NewLateBinding.LateGet(current.Cells._Default(i, 9), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 10).value) = Nothing Then DesignName = NewLateBinding.LateGet(current.Cells._Default(i, 10), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim
                    If String.IsNullOrEmpty(current.Cells._Default(i, 11).value) = Nothing Then ShadeName = NewLateBinding.LateGet(current.Cells._Default(i, 11), Nothing, "value", New Object(0 - 1) {}, Nothing, Nothing, Nothing).ToString.Trim


                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("SRNO") + 1)).Text = X
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = Me.txtFabricItemCode.Text
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = Me.txtItemName.Text
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("SELVCODE") + 1)).Text = Me.txt_SelvCode.Text
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("SELVNAME") + 1)).Text = Me.txtSelvName.Text
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FLAG") + 1)).Text = "1"
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_CODE") + 1)).Text = Me.txt_FinishRemarkCode.Text
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FINISH_REMARK_NAME") + 1)).Text = Me.txtFinishRemark.Text




                    If DesignName > "" Then
                        Dim MaxId As Int32 = 0
                        Dim MaxCode As String = ""
                        strQuery = GetMaxCode("Design_code", "Mst_Fabric_Design", _ComapnyYearCode)
                        sqL = strQuery
                        sql_connect_slect()
                        If DefaltSoftTable.Rows.Count > 0 Then
                            MaxId = Val(DefaltSoftTable.Rows(0).Item(0)) + 1
                        End If

                        sqL = "SELECT * FROM    Mst_Fabric_Design where Design_Name='" & DesignName & "'"
                        sql_connect_slect()
                        Dim _DesTable As New DataTable
                        _DesTable = DefaltSoftTable.Copy
                        If _DesTable.Rows.Count > 0 Then
                            DesignCode = DefaltSoftTable.Rows(0).Item("Design_code")
                        End If

                        If DesignCode = "" Then
                            MaxCode = MaxId.ToString.PadLeft((9), "0")
                            MaxCode = _ComapnyYearCode + "-" + MaxCode
                            MaxId = MaxId + 1
                            sqL = "INSERT INTO Mst_Fabric_Design(Design_code,Design_Name,Item_Code,Quality_Name) VALUES('" & (MaxCode) & "','" & (DesignName) & "','" & (Me.txtFabricItemCode.Text) & "','" & (Me.txtItemName.Text) & "' )"
                            sql_Data_Save_Delete_Update()
                            DesignCode = MaxCode
                        End If

                        Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1)).Text = DesignCode
                        Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO1") + 1)).Text = DesignName
                    End If




                    If ShadeName > "" Then
                        Dim MaxId As Int32 = 0
                        Dim MaxCode As String = ""
                        strQuery = GetMaxCode("ID", "Mst_Fabric_Shade", _ComapnyYearCode)
                        sqL = strQuery
                        sql_connect_slect()
                        If DefaltSoftTable.Rows.Count > 0 Then
                            MaxId = Val(DefaltSoftTable.Rows(0).Item(0)) + 1
                        End If

                        sqL = "SELECT * FROM    Mst_Fabric_Shade where SHADE='" & ShadeName & "'"
                        sql_connect_slect()
                        Dim _Table As New DataTable
                        _Table = DefaltSoftTable.Copy
                        If _Table.Rows.Count > 0 Then
                            Shadecode = _Table.Rows(0).Item("ID")
                        End If

                        If Shadecode = "" Then
                            MaxCode = MaxId.ToString.PadLeft((9), "0")
                            MaxCode = _ComapnyYearCode + "-" + MaxCode
                            MaxId = MaxId + 1

                            sqL = "INSERT INTO Mst_Fabric_Shade(ID,SHADE) VALUES('" & MaxCode & "','" & ShadeName & "')"
                            sql_Data_Save_Delete_Update()
                            Shadecode = MaxCode
                        End If
                        Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = Shadecode
                        Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO1") + 1)).Text = ShadeName
                    End If

                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("BEAMNO") + 1)).Text = str2
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("PIECENO") + 1)).Text = str3
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("GMTR") + 1)).Text = str4
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("WEIGHT") + 1)).Text = str5
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("PICK") + 1)).Text = str6
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("GREY_RATE") + 1)).Text = str7
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("PICKRATE") + 1)).Text = str8
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("PROCESSRATE") + 1)).Text = str9
                    Me.GrdItem.Cell((X), (Me._DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1)).Text = str10
                    Me.GrdItem.Rows += 1

                    X = X + 1

                Next i
                workbook.Close(Missing.Value, Missing.Value, Missing.Value)

                Me.releaseObject(application)
                Me.releaseObject(workbook)
                Me.releaseObject(current)
                Total_For_Grid_Item_Fields()
                PNL_Import_XLS.Visible = False

            Else
                Interaction.MsgBox("Excel Sheet Not Found", MsgBoxStyle.Information, "Soft-Tex PRO")
            End If

        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try

    End Sub
    Public Function GetMaxCode(ByVal _Id As String, ByVal _table As String, ByVal _ComapnyYearCode As String) As String
        _ComapnyYearCode = COMPANY_TBL.Rows(0).Item("Comp_Year_Code").ToString.Trim.PadLeft(4, "0")
        GetMaxCode = obj_Party_Selection.Master_GetMaxCode(_Id, _table, _ComapnyYearCode)
    End Function
    Private Sub releaseObject(ByVal obj As Object)
        Try
            Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj))
            obj = Nothing
        Catch exception1 As Exception
            ProjectData.SetProjectError(exception1)
            Dim exception As Exception = exception1
            obj = Nothing
            ProjectData.ClearProjectError()
        Finally
            GC.Collect()
        End Try
    End Sub
    Private Sub btn_exclsfile_Click(sender As Object, e As EventArgs) Handles btn_exclsfile.Click
        xlsFileSelection()
    End Sub
    Private Sub xlsFileSelection()
        Me.OpenFileDialog1.Title = "Please Select a File"
        'Me.OpenFileDialog1.Filter = "Excel File|*.xls,|*.XLSX"
        If (Me.OpenFileDialog1.ShowDialog = DialogResult.OK) Then
            Me.txtFileName.Text = Me.OpenFileDialog1.FileName
            Me.ActFileName = Me.OpenFileDialog1.SafeFileName
            Me.But_ok.Focus()
        End If
    End Sub

    Private Sub Txt_TransportName_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_TransportName.KeyDown

        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Space Then
            Party_selection.txtSearch.Text = Txt_TransportName.Text
            obj_Party_Selection.SINGLE_TRANSPORT_SELECTION()
            If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                Txt_TransportName.Text = MULTY_SELECTION_COLOUM_1_DATA
                Txt_TransportCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            End If
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub txtSales_Date_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSales_Date.LostFocus
        If _FrmLoad = True Then Exit Sub
        If Challan_Data_Row("BEHAVIOUR").ToString = "SALES" Then
            If Txt_StockSelectionBy.Visible = True Then
                Txt_StockSelectionBy.Focus()
                Txt_StockSelectionBy.SelectAll()
            Else
                GrdItem.Focus()
                GrdItem.Select()
            End If
        End If
    End Sub
    Private Sub Txt_TransportName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_TransportName.LostFocus
        'If _FrmLoad = True Then Exit Sub

        'If Challan_Data_Row("BEHAVIOUR").ToString <> "SALES" Then
        '    If Txt_StockSelectionBy.Visible = True Then
        '        Txt_StockSelectionBy.Focus()
        '        Txt_StockSelectionBy.SelectAll()
        '    Else
        '        GrdItem.Focus()
        '        GrdItem.Select()
        '    End If
        'End If
    End Sub
    Private Sub Txt_StockSelectionBy_Validating(sender As Object, e As CancelEventArgs) Handles Txt_StockSelectionBy.Validating
        Stk_Select_By = Txt_StockSelectionBy.Text.ToString

    End Sub

    Private Sub Txt_StockSelectionBy_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_StockSelectionBy.KeyDown
        If e.KeyCode = Keys.Enter Then
            GrdItem.Focus()
            GrdItem.Select()

        End If
    End Sub

#End Region
#Region "Save Grid Layout"
    Private Sub BtnLayOutSave_Click(sender As Object, e As EventArgs) Handles BtnLayOutSave.Click
        SaveLayout(FirstStage, Me.Name)
    End Sub
    Private Sub Btn_LayoutLoad_Click(sender As Object, e As EventArgs) Handles Btn_LayoutLoad.Click
        Load_GridLayout(FirstStage, Me.Name)
    End Sub
#End Region
End Class