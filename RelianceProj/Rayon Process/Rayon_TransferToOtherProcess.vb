Imports System.Data.SqlClient
Imports System.Text
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid

Public Class Rayon_TransferToOtherProcess

    Private obj_Party_Selection As New Multi_Selection_Master
    Dim SELECTION_BUTTON As String = ""
    Dim DT_FROM As String = ""
    Dim DT_TO As String = ""
    Dim RepetePcsNO As String = ""
    Private Item_Col_Width As Integer = 0
    Dim Tbl_Stk As New DataTable
#Region "GRID STRING BUILDER VARIABLE "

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
    Private WithEvents txt_PartyCode As New TextBox
    Private WithEvents txt_ProcessCode As New TextBox
    Private WithEvents txt_FactoryCode As New TextBox
    Private WithEvents txt_ItemCode As New TextBox
    Private WithEvents txt_SelvCode As New TextBox
    Private WithEvents txt_FinishRemarkCode As New TextBox
    Private WithEvents txt_FolderCode As New TextBox
    Private WithEvents txt_FoldingContractorCode As New TextBox
    Private WithEvents txt_PackingContractorCode As New TextBox
    Private WithEvents txt_LoadingContractorCode As New TextBox
    Private WithEvents txt_Acofcode As New TextBox
    Private WithEvents txt_TransportCode As New TextBox
    Private Old_Date As String = ""
#End Region

#Region "GENERAL VARIABLE DECLARE "
    Private WithEvents TxtBox_Name As New TextBox
    Private WithEvents TxtBox_Code As New TextBox

    Private Last_Saved_Entry_No As Integer = 0
    Private DispMultiList As Boolean = False
    Private Return_Multi_Selected_Array_Values() As String
    Private strIn As String = ""

    Private _FrmLoad As Boolean = True
    Private WithEvents txtBookCode As New TextBox
    Private WithEvents txtFabricItemCode As New TextBox
    Private WithEvents txtLoomCode As New TextBox

    Private DispList As Boolean = False
    Private _ErrorValue As String = ""
    Private ENTRY_MODE As String = ""
    Private _KeyFieldName As String = "BOOKVNO"
    Private _KeyFieldValue As String = ""
    Private Org_Finish_Rcpt_Tbl_Name As String = "Trn_Rayon_FinishRcpt_Process"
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
    Private Pcs_No_Generate_By As String = ""
    Private _LastKeyPressValue As Integer = 0
    Private Challan_Data_Row As DataRow
    Private Item_Master_Shk_From As Double = 0
    Private Item_Master_Shk_To As Double = 0
    Private Pcs_Select_System As String = "SINGLE"
    Private Prev_Pmtr As Double = 0
    Private Prev_Gmtr As Double = 0
    Private Prev_Piece_No As String = ""
    Private Prev_Shade_No As String = ""
    Private Old_Process_Name As String = ""
    Private Old_Procoess_Code As String = ""
    Private Return_Master_Name As String = ""
#End Region

#Region "GRID COL. DEFINE AND FORMATTING "
    Private Sub Define_Grid_Item_ColName()

        _GridColNames = New StringBuilder
        With _GridColNames
            .Append("ID,")
            .Append("LUMP_ID,")
            .Append("LUMP_NO,")
            .Append("FABRIC_ITEMCODE,")
            .Append("ORG_GMTR,")
            .Append("MAX_SHRINK_PER,")
            .Append("ENTRYNO,")
            .Append("BOOKCODE,")
            .Append("BOOKTRTYPE,")
            .Append("BOOKVNO,")
            .Append("PROCESSCODE,")
            .Append("PROCESSNAME,")
            .Append("CHALLANNO,")
            .Append("CHALLANDATE,")
            .Append("GPNO,")
            .Append("GPDATE,")
            .Append("FINISH_RCPT_MTR,")

            .Append("HEADERREMARK,")
            .Append("FABRIC_DESIGNCODE,")
            .Append("FABRIC_SHADECODE,")
            .Append("GREY_DESP_PCS_ID,")
            .Append("SRNO,")
            .Append("OP4,") 'BALENO
            .Append("OP5,") 'LRNO
            .Append("GODOWNNAME,") 'Party Name
            .Append("FABRIC_ITEMNAME,")
            .Append("QUALITYNAME,") ' PROCESS QUALITY NAME
            .Append("PROC_BEAMNO,")
            .Append("OP8,") ' SHADE
            .Append("PIECENO,")
            .Append("OP6,") 'ger challn no
            .Append("OP7,") 'ger challn date
            .Append("Process_OT4,") 'SHRINKEGE BY
            .Append("SHK_PER,")
            .Append("DPR_RCPT_MTR,")
            .Append("GMTR,")
            .Append("OP11,") ' DISPATCH MTR
            .Append("OP12,") 'FOLD
            .Append("OP13,") 'FOLD SHK PER 
            .Append("OP14,") 'FOLD SHK MTR
            .Append("OP15,") 'GREY RATE
            .Append("PMTR,")
            .Append("Grey_Transfer_Paid_Mtr,")
            .Append("OP3,") ' TP PCS
            .Append("SHK_MTR,")

            .Append("OP16,") 'PROCESS RATE
            .Append("Grey_Fold_Pcs_ID,") 'RATEON
            .Append("OP19,") ' CD
            .Append("WEIGHT,")
            .Append("Debit_Note_Mtr,") ' avg wt

            .Append("FABRIC_DESIGN_NO,")
            .Append("ProcessCode_Transfer,")
            .Append("LRNO,")
            .Append("Grey_Return_Mtr,")
            .Append("Grey_Transfer_Rcpt_Mtr,")
            .Append("DETAILREMARK")
            .Append(",OP1") '  'PCS SR NO
            .Append(",OP2") ''ORIGINAL PC NO
            .Append(",EWAYBILLNO") 'FDPD
            .Append(",OP17") 'selected grey mtr
            .Append(",OP18") 'selected THAN
            .Append(",GODOWNCODE") ' PartyCode
            .Append(",OP9") ' ACOF
            .Append(",OP10") 'TRANSPORT
            .Append(",Process_OT1") 'VECHNO
            .Append(",Process_OT2") 'EWAYBILLNO
            .Append(",Process_OT3") 'PROCESS TYPE
            .Append(",SYNSTATUS") 'FOLDER NAME
            .Append(",OP24") 'Folding Contractor
            .Append(",OP25") 'Packing Contractor
            .Append(",OP26") 'Loading Contractor
        End With

        _GridColType = New StringBuilder
        With _GridColType
            .Append("SRNO:N,")
            .Append("FINISH_RCPT_MTR:N,")
            .Append("DPR_RCPT_MTR:N,")
            .Append("OP19:N,") ' CD
            .Append("ENTRYNO:N,")
            .Append("ORG_GMTR:N,")
            .Append("MAX_SHRINK_PER:N,")
            .Append("OP11:N,") ' DISPATCH MTR
            .Append("OP12:N,") 'FOLD
            .Append("OP13:N,") 'FOLD SHK PER 
            .Append("OP14:N,") 'FOLD SHK MTR
            .Append("GMTR:N,")
            .Append("PMTR:N,")
            .Append("OP15:N,") 'GREY RATE
            .Append("OP16:N,") 'PROCESS RATE
            .Append("Grey_Transfer_Paid_Mtr:N,")
            .Append("SHK_MTR:N,")
            .Append("SHK_PER:N,")
            .Append("Grey_Return_Mtr:N,")
            .Append("Grey_Transfer_Rcpt_Mtr:N,")
            .Append("Debit_Note_Mtr:N,")
            .Append("OP17:N,")
            .Append("OP18:N,")
            .Append("WEIGHT:N")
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
            .Append("OP6:G ChlNo,")
            .Append("PIECENO:Piece No,")
            .Append("OP16:P Rate,")
            .Append("OP19:Cd%,") ' CD
            .Append("Grey_Fold_Pcs_ID:RateOn,")
            .Append("Process_OT4:Shk By,")
            .Append("GMTR:Grey Mtr,")
            .Append("PMTR:Disp Mtr,")
            .Append("shk_mtr:Shk-Mtr,")
            .Append("DPR_RCPT_MTR:Than,")
            .Append("Grey_Transfer_Paid_Mtr:Avg Mtr,")
            .Append("OP3:TpPcs,")
            .Append("shk_per:Shk.%,")
            .Append("PROC_BEAMNO:Lot No,")
            .Append("OP11:Finish Mtr,") ' DISPATCH MTR
            .Append("OP12:Fold,") 'FOLD
            .Append("OP13:FShk%,") 'FOLD SHK PER 
            .Append("OP14:FshkMtr,") 'FOLD SHK MTR
            .Append("FABRIC_ITEMNAME:Party Marka,")
            .Append("QUALITYNAME:Quality,")
            .Append("FABRIC_DESIGN_NO:Design No,")
            .Append("OP8:Shade,")
            .Append("OP4:Bale No,") 'BALENO
            .Append("OP5:Lr No,") 'LRNO
            .Append("DETAILREMARK:Remark,")
            .Append("GODOWNNAME:Party Name") ' PartName
        End With

        _FieldHeaderAlignment = New StringBuilder
        With _FieldHeaderAlignment
            .Append("SRNO:L,")
            .Append("OP6:L,")
            .Append("PIECENO:L,")
            .Append("OP19:R,") ' CD
            .Append("OP3:L,")
            .Append("Process_OT4:L,")
            .Append("Grey_Fold_Pcs_ID:L,")
            .Append("QUALITYNAME:L,")
            .Append("OP4:L,") 'BALENO
            .Append("OP5:L,") 'LRNO
            .Append("GMTR:R,")
            .Append("PMTR:R,")
            .Append("OP16:R,")
            .Append("DPR_RCPT_MTR:R,")
            .Append("Grey_Transfer_Paid_Mtr:R,")
            .Append("SHK_MTR:R,")
            .Append("OP11:R,") ' DISPATCH MTR
            .Append("OP12:R,") 'FOLD
            .Append("OP13:R,") 'FOLD SHK PER 
            .Append("OP14:R,") 'FOLD SHK MTR
            .Append("SHK_PER:R,")
            .Append("PROC_BEAMNO:L,")
            .Append("FABRIC_ITEMNAME:L,")
            .Append("FABRIC_DESIGN_NO:L,")
            .Append("OP8:L,")
            .Append("DETAILREMARK:L,")
            .Append("GODOWNCODE:L,")
            .Append("GODOWNNAME:L")
        End With

        _FieldAlignMent = New StringBuilder
        With _FieldAlignMent
            .Append("SRNO:L,")
            .Append("OP6:L,")
            .Append("PIECENO:L,")
            .Append("OP19:R,") ' CD
            .Append("OP3:L,")
            .Append("Process_OT4:L,")
            .Append("Grey_Fold_Pcs_ID:L,")
            .Append("OP4:L,") 'BALENO
            .Append("OP5:L,") 'LRNO
            .Append("OP11:R,") ' DISPATCH MTR
            .Append("OP12:R,") 'FOLD
            .Append("OP13:R,") 'FOLD SHK PER 
            .Append("OP14:R,") 'FOLD SHK MTR
            .Append("QUALITYNAME:L,")
            .Append("GMTR:R,")
            .Append("OP16:R,")
            .Append("PMTR:R,")
            .Append("DPR_RCPT_MTR:R,")
            .Append("Grey_Transfer_Paid_Mtr:R,")
            .Append("SHK_MTR:R,")
            .Append("SHK_PER:R,")
            .Append("PROC_BEAMNO:L,")
            .Append("FABRIC_ITEMNAME:L,")
            .Append("FABRIC_DESIGN_NO:L,")
            .Append("OP8:L,")
            .Append("DETAILREMARK:L,")
            .Append("GODOWNCODE:L,")
            .Append("GODOWNNAME:L")
        End With

        _FieldNotVisibile = New StringBuilder
        With _FieldNotVisibile
            .Append("ID:N,")
            .Append("FINISH_RCPT_MTR:N,")
            .Append("DPR_RCPT_MTR:Y,")
            .Append("LUMP_ID:N,")
            .Append("LUMP_NO:N,")
            .Append("MAX_SHRINK_PER:N,")
            .Append("FABRIC_ITEMCODE:N,")
            .Append("ORG_GMTR:N,")
            .Append("ENTRYNO:N,")
            .Append("Process_OT4:N,")
            .Append("BOOKCODE:N,")
            .Append("BOOKTRTYPE:N,")
            .Append("BOOKVNO:N,")
            .Append("PROCESSCODE:N,")
            .Append("OP19:N,") ' CD
            .Append("PROCESSNAME:N,")
            .Append("OP4:N,") 'BALENO
            .Append("OP5:N,") 'LRNO
            .Append("OP7:N,")
            .Append("CHALLANNO:N,")
            .Append("Grey_Fold_Pcs_ID:N,")
            .Append("CHALLANDATE:N,")
            .Append("GPNO:N,")
            .Append("OP15:N,") 'GREY RATE
            .Append("OP16:N,") 'PROCESS RATE
            .Append("GPDATE:N,")
            .Append("OP11:Y,") ' DISPATCH MTR
            .Append("OP12:N,") 'FOLD
            .Append("OP13:N,") 'FOLD SHK PER 
            .Append("OP14:N,") 'FOLD SHK MTR
            .Append("HEADERREMARK:N,")
            .Append("FABRIC_DESIGNCODE:N,")
            .Append("FABRIC_SHADECODE:N,")
            .Append("GREY_DESP_PCS_ID:N,")
            .Append("SRNO:Y,")
            .Append("OP6:N,")
            .Append("PIECENO:N,")
            .Append("GMTR:Y,")
            .Append("QUALITYNAME:N,")
            .Append("PMTR:Y,")
            .Append("Grey_Transfer_Paid_Mtr:N,")
            .Append("OP3:N,")
            .Append("SHK_MTR:N,")
            .Append("SHK_PER:N,")
            .Append("WEIGHT:N,")
            .Append("EWAYBILLNO:N,")
            .Append("Debit_Note_Mtr:N,")
            .Append("LRNO:N,")
            .Append("OP17:N,")
            .Append("OP18:N,")
            .Append("SYNSTATUS:N,")
            .Append("ProcessCode_Transfer:N,")
            .Append("PROC_BEAMNO:Y,")
            .Append("FABRIC_ITEMNAME:Y,")
            .Append("FABRIC_DESIGN_NO:N,")
            .Append("OP8:N")
            .Append(",OP1:N") '  'PCS SR NO
            .Append(",OP2:N") ''ORIGINAL PC NO
            .Append(",DETAILREMARK:Y")
            .Append(",Grey_Transfer_Rcpt_Mtr:N")
            .Append(",GODOWNNAME:Y")
            .Append(",GODOWNCODE:N")
            .Append(",OP9:N") ' ACOF
            .Append(",OP10:N") 'TRANSPORT
            .Append(",Process_OT1:N") 'VECHNO
            .Append(",Process_OT2:N") 'EWAYBILLNO
            .Append(",Grey_Return_Mtr:N")
            .Append(",Process_OT3:N")
            .Append(",OP24:N") 'Folding Contractor
            .Append(",OP25:N") 'Packing Contractor
            .Append(",OP26:N") 'Loading Contractor
        End With

        _FieldNotRequiredForSave = New StringBuilder
        With _FieldNotRequiredForSave
            .Append("ID:N,")
            .Append("MAX_SHRINK_PER:N,")
            .Append("PROCESSNAME:N,")
            .Append("ORG_GMTR:N,")
            .Append("FABRIC_ITEMNAME:N,")
            .Append("FABRIC_DESIGN_NO:N,")
            '.Append("FABRIC_SHADE_NO:N,")
            .Append("QUALITYNAME:N,")
            .Append("GODOWNNAME:N")
        End With

        _FieldWidthSet = New StringBuilder
        With _FieldWidthSet
            .Append("SRNO:4,")
            .Append("OP6:5,")
            .Append("PIECENO:5,")
            .Append("GMTR:10,")
            .Append("PMTR:10,")
            .Append("DPR_RCPT_MTR:8,")
            .Append("Process_OT4:5,")
            .Append("Grey_Transfer_Paid_Mtr:5,")
            .Append("OP3:5,")
            .Append("SHK_MTR:5,")
            .Append("OP4:5,") 'BALENO
            .Append("OP5:5,") 'LRNO
            .Append("OP19:5,") ' CD
            .Append("SHK_PER:4,")
            .Append("PROC_BEAMNO:5,")
            .Append("FABRIC_ITEMNAME:10,")
            .Append("QUALITYNAME:7,")
            .Append("FABRIC_DESIGN_NO:5,")
            .Append("OP8:4,")
            .Append("OP11:10,") ' DISPATCH MTR
            .Append("OP12:4,") 'FOLD
            .Append("OP16:5,")
            .Append("OP19:5,")
            .Append("Grey_Fold_Pcs_ID:5,")
            .Append("OP13:4,") 'FOLD SHK PER 
            .Append("OP14:5,") 'FOLD SHK MTR
            .Append("GODOWNNAME:15,")
            .Append("DETAILREMARK:25")
        End With

        _FieldDefaultValues = New StringBuilder
        With _FieldDefaultValues
            .Append("GMTR:0,")
            .Append("PMTR:0,")
            .Append("SHK_MTR:0,")
            .Append("DPR_RCPT_MTR:0,")
            .Append("Grey_Transfer_Paid_Mtr:0,")
            .Append("SHK_PER:0,")
            .Append("OP19:0,") ' CD
            .Append("OP11:0,") ' DISPATCH MTR
            .Append("OP12:0,") 'FOLD
            .Append("OP13:0,") 'FOLD SHK PER 
            .Append("OP14:0,") 'FOLD SHK MTR
            .Append("OP15:0,") 'GREY RATE
            .Append("OP16:0,") 'PROCESS RATE
            .Append("OP17:0,") 'selected grey mtr
            .Append("OP18:0,") 'selected THAN
            .Append("Debit_Note_Mtr:0,")
            .Append("Grey_Return_Mtr:0,")
            .Append("Grey_Transfer_Rcpt_Mtr:0,")
            .Append("WEIGHT:0")
        End With

        _FieldLocked = New StringBuilder
        With _FieldLocked
            .Append("SRNO:Y,")
            .Append("SHK_MTR:Y,")
            .Append("OP3:Y,")
            .Append("Process_OT4:Y,")
            .Append("QUALITYNAME:Y,")
            .Append("Grey_Fold_Pcs_ID:Y,")
            .Append("Grey_Transfer_Paid_Mtr:Y,")
            .Append("PMTR:Y,")
            .Append("OP6:Y")
            '.Append("GMTR:Y,")
            '.Append(",SHK_PER:Y")
        End With

        _FieldMasking = New StringBuilder
        With _FieldMasking
            .Append("GMTR:NO-2,")
            .Append("PMTR:NO-2,")
            .Append("OP19:NO-2,") ' CD
            .Append("OP11:NO-2,") ' DISPATCH MTR
            .Append("OP12:NO-0,") 'FOLD
            .Append("OP13:NO-2,") 'FOLD SHK PER 
            .Append("OP14:NO-2,") 'FOLD SHK MTR
            .Append("DPR_RCPT_MTR:NO-2,")
            .Append("SHK_MTR:NO-2,")
            .Append("SHK_PER:NO-2,")
            .Append("Debit_Note_Mtr:NO-2,")
            .Append("WEIGHT:NO-3")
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
#Region " FORM LOAD"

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
    Private Sub Process_Challan_New_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Dim _STRTRNOBJECT As String = ""
        _STRTRNOBJECT = ActivatedControl(Me)

        If e.KeyCode = Keys.Delete And _FrmLoad = False Then
            Dim Txt_Box_Name As String = _STRTRNOBJECT.ToString.ToUpper
            If Txt_Box_Name = "TXTPROCESSNAME" Then
                SendKeys.Send("{BKSP}")
            End If
        End If
        If Control.ModifierKeys = Keys.Alt And e.KeyCode = Keys.S Then

            SaveRecord()
            ENTRY_MODE = ""
        ElseIf e.KeyCode = Keys.Escape Then
            _FrmLoad = True

            If PNL_View.Visible = True Then
                PNL_View.Visible = False
                'btnView.Focus()
                UC_Buttons1._ButtonEnableDisable("LOAD")
                UC_Buttons1.Set_Focus_Last_Clicked_Btn(ENTRY_MODE)
                Exit Sub
            End If

            If PNL_Stk.Visible = True Then
                PNL_Stk.Visible = False
                GrdItem.Focus()
                GrdItem.Select()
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                        Label_Value_Nil_Rest()
                        _FrmLoad = False
                    Case "TXTGPDATE"
                        _FrmLoad = True
                        txtGPDate.Text = ObjCls_General.GetTodayDate_British
                        ENTRY_MODE = ""
                        Old_Date = txtGPDate.Text
                        ObjCls_General.Blank_Object(Me)
                        txtGPDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        _KeyFieldValue = 0
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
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
                        UC_Buttons1._ButtonEnableDisable("LOAD")
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn("LOAD")
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                End Select
            End If
            'ElseIf e.KeyCode = Keys.F10 Then
            '    If _STRTRNOBJECT = "GRDITEM" Then
            '        Pcs_Select_System = "MULTI"
            '        Disp_Grd_Stk()
            '    End If
        ElseIf e.KeyCode = Keys.F8 Then
            If _STRTRNOBJECT = "GRDITEM" Then
                'Call Show_Calculator_With_Grid(GrdItem, Me)
            ElseIf _STRTRNOBJECT = "GRDVIEW" Then
                'Call Show_Calculator_With_Grid(GrdItem, Me)
            Else
                'Call Show_Calculator_Without_Grid(Me)
            End If
        ElseIf e.KeyCode = Keys.F1 Then
            Select Case _STRTRNOBJECT
                Case "GRDITEM"
                    _FrmLoad = True
                    Total_For_Grid_Item_Fields()
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                    GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
                    If Val(lbl_Pmtr_Total.Text) = 0 Then
                        MsgBox("Blank Piece Detail, Can't Save", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                        Exit Sub
                    Else
                        _FrmLoad = True
                        Total_For_Grid_Item_Fields()
                        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                        GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
                        UC_Buttons1.BtnSave.Focus()
                    End If
                Case "BTNSAVE"
                    txtEntryNo.Focus()
                Case Else
                    If txtEntryNo.Text = 0 Then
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
                Case "GRD_STK"
                    Exit Sub
            End Select

            If ENTRY_MODE = "EDIT" And Val(txtEntryNo.Text) > 1 And Last_Saved_Entry_No > 0 Then
                txtEntryNo.Text = Val(txtEntryNo.Text) - 1
                'Dim Book_Vno As String = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
                Dim Book_Vno As String = _BookVNo
                Call Validate_Entry_No(Book_Vno, Org_Finish_Rcpt_Tbl_Name)
            End If
        ElseIf e.KeyCode = Keys.PageDown Then
            Select Case _STRTRNOBJECT
                Case "GRDITEM"
                    Exit Sub
                Case "GRD_STK"
                    Exit Sub
            End Select
            If ENTRY_MODE = "EDIT" And Last_Saved_Entry_No > 0 And Val(txtEntryNo.Text) < Last_Saved_Entry_No Then
                txtEntryNo.Text = Val(txtEntryNo.Text) + 1
                'Dim Book_Vno As String = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
                Dim Book_Vno As String = _BookVNo
                Call Validate_Entry_No(Book_Vno, Org_Finish_Rcpt_Tbl_Name)
            End If
        End If

    End Sub
    Private Sub Delete_Current_Row()
        Dim Pcs_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
        Dim Grey_ID As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text
        Dim Delete_Flag As Boolean = True
        Dim Current_Row_No As Integer = GrdItem.ActiveCell.Row
        Dim Row_Pcs_No As String = ""
        If Pcs_No = "" Then Pcs_No = 0
        Dim Pcs_TP_No As Integer = Val(Mid(Trim(Pcs_No), Len(Trim(Pcs_No)), 1))
        Dim Tmp_Tbl As New DataTable

        If Len(Pcs_No) > 4 Then
            If Mid(Trim(Pcs_No), Len(Trim(Pcs_No)) - 2, 2) = "TP" Then

                For i As Int16 = 1 To GrdItem.Rows - 1
                    If i <> Current_Row_No Then
                        Row_Pcs_No = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
                        If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = Grey_ID Then
                            If Val(Mid(Trim(Row_Pcs_No), Len(Trim(Row_Pcs_No)), 1)) > Pcs_TP_No Then
                                Delete_Flag = False
                                Exit For
                            End If
                        End If
                    End If
                Next

                If Delete_Flag = True Then
                    sqL = "select pieceno from Trn_Rayon_FinishRcpt_Process where grey_desp_pcs_id='" & Grey_ID & "'  "
                    sql_connect_slect()
                    Tmp_Tbl = DefaltSoftTable.Copy
                    If Tmp_Tbl.Rows.Count > 0 Then
                        For Each dr As DataRow In Tmp_Tbl.Rows
                            Row_Pcs_No = dr("PIECENO").ToString
                            If Mid(Trim(Row_Pcs_No), Len(Trim(Row_Pcs_No)) - 2, 2) = "TP" Then
                                If Val(Mid(Trim(Row_Pcs_No), Len(Trim(Row_Pcs_No)), 1)) > Pcs_TP_No Then
                                    Delete_Flag = False
                                    Exit For
                                End If
                            End If
                        Next
                    End If
                End If

            End If
        End If


        If Delete_Flag = True Then
            _FrmLoad = True
            Delete_Row(GrdItem, _DataTableGrid)
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("LUMP_ID") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = ""
            'GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text = ""


            Total_For_Grid_Item_Fields()
            Fill_Sr_No_Item(GrdItem, _DataTableGrid)
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
            _FrmLoad = False
        Else
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = Prev_Gmtr
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = Prev_Piece_No
            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text = Prev_Pmtr
            Total_For_Grid_Item_Fields()
            MsgBox("Delete Next TP Of This Piece, Than You Can Delete This TP", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
        End If
    End Sub
    Private Sub _creatNewFiled()
        Dim CHKCOLUM As Boolean = False
        Dim COLOUM As String = ""

        CHKCOLUM = EDP_Utility._CheckColumnInTable("Trn_Rayon_FinishRcpt_Process", "OP35")
        If CHKCOLUM = False Then
            _strQuery = New System.Text.StringBuilder
            With _strQuery
                .Append("  ALTER TABLE Trn_Rayon_FinishRcpt_Process add   ")
                .Append("   OP24  nvarchar(max)  ")
                .Append(" , OP25  nvarchar(max)  ")
                .Append(" , OP26  nvarchar(max)  ")
                .Append(" , OP27  nvarchar(max)  ")
                .Append(" , OP28  nvarchar(max)  ")
                .Append(" , OP29  nvarchar(max)  ")
                .Append(" , OP30  nvarchar(max)  ")
                .Append(" , OP31  nvarchar(max)  ")
                .Append(" , OP32  nvarchar(max)  ")
                .Append(" , OP33  nvarchar(max)  ")
                .Append(" , OP34  nvarchar(max)  ")
                .Append(" , OP35  nvarchar(max)  ")
                .Append(" , OP36  nvarchar(max)  ")
                .Append(" , OP37  nvarchar(max)  ")
                .Append(" , OP38  nvarchar(max)  ")
                .Append(" , OP39  nvarchar(max)  ")
                .Append(" , OP40  nvarchar(max)  ")
                .Append(" , OP41  nvarchar(max)  ")
                .Append(" , OP42  nvarchar(max)  ")
                .Append(" , OP43  nvarchar(max)  ")
                .Append(" , OP44  nvarchar(max)  ")
                .Append(" , OP45  nvarchar(max)  ")
                .Append(" , OP46  nvarchar(max)  ")
                .Append(" , OP47  nvarchar(max)  ")
                .Append(" , OP48  nvarchar(max)  ")
                .Append(" , OP49  nvarchar(max)  ")
                .Append(" , OP50  nvarchar(max)  ")
            End With
            sqL = _strQuery.ToString
            sql_Data_Save_Delete_Update()
        End If

    End Sub
    Private Sub Packing_JobCard_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        If Not String.IsNullOrWhiteSpace(Me.Tag) Then
            Main_MDI_Frm.RestoreMenuFocus(Me.Tag, Main_MDI_Frm.MenuStrip1)
        End If
    End Sub

    Private Sub Rayon_TransferToOtherProcess_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        _FrmLoad = True
        _creatNewFiled()
        Process_Challan_New._UPDATEDATA()
        lbl_Avg_Shk.Text = ""
        lbl_Gmtr_Total.Text = ""
        lbl_Pcs_Total.Text = ""
        lbl_Pmtr_Total.Text = ""

        Dim x As Integer
        Dim y As Integer
        x = 0
        y = Screen.PrimaryScreen.WorkingArea.Height - 728
        Me.Location = New Point(0, 0)


        PNL_Stk.Width = 705
        PNL_Stk.Height = 355
        PNL_Stk.Location = New Point(298, 3)



        PNL_View.Width = Me.Width
        PNL_View.Height = Me.Height
        PNL_View.Location = New Point(0, 0)

        GridControl1.Width = PNL_View.Width - 25
        GridControl1.Height = PNL_View.Height - 100
        GridControl1.Location = New Point(3, 53)
        Define_Grid_Item_ColName()
        GenerateTable(_DataTableGrid, GrdItem)
        GridFormatting(_DataTableGrid, GrdItem)
        GrdItem.Rows = 2
        GrdItem.Column(0).Visible = False
        GrdItem.DefaultRowHeight = 28
        GrdItem.Row(0).Height = 31
        _old_Me_text = Me.Text

        If _isCallerByOther = True Then
            Call Alter_Form(_KeyFieldValue)
        Else
            'Call Command_Button_Visibility("LOAD")
            UC_Buttons1._ButtonEnableDisable("LOAD")
            UC_Buttons1.Set_Focus_Last_Clicked_Btn(ENTRY_MODE)
            Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
            'btnAdd.Focus()
            'btnAdd.Select()
        End If

        _FrmLoad = False
        SetTotalObjectPosition("DPR_RCPT_MTR", _DataTableGrid, GrdItem, lbl_Pcs_Total, Label22)
        SetTotalObjectPosition("GMTR", _DataTableGrid, GrdItem, lbl_Gmtr_Total, Label22)
        SetTotalObjectPosition("PMTR", _DataTableGrid, GrdItem, lbl_Pmtr_Total, Label22)
        SetTotalObjectPosition("shk_mtr", _DataTableGrid, GrdItem, lbl_Shk_Mtr_Total, Label22)
        SetTotalObjectPosition("shk_per", _DataTableGrid, GrdItem, lbl_Avg_Shk, Label22)
        SetTotalObjectPosition("OP11", _DataTableGrid, GrdItem, Lbl_FinishMtr, Label22)

        AttachButtonFocusEvents(Me)
        UC_Buttons1._ButtonEnableDisable("LOAD")
    End Sub
    Private Sub SamplerRateContract_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        UC_Buttons1.HideButtons("BtnBack", "BtnNext", "BtnReports")
    End Sub

#End Region
#Region "DELETE ROW "
    Private Sub Delete_Row(ByVal GrdObj As FlexCell.Grid, ByVal DataTable_Name As DataTable)
        _FrmLoad = True
        GrdObj.Range(GrdObj.ActiveCell.Row, 0, GrdObj.ActiveCell.Row, GrdObj.Cols - 1).DeleteByRow()
        GrdObj.Cell(GrdObj.ActiveCell.Row, DataTable_Name.Columns.IndexOf("SRNO") + 1).Text = GrdObj.ActiveCell.Row
        _FrmLoad = False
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
    Public Function Process_Challan_Entry_Alter_Form_Qry(ByVal _BookCode As String, ByVal strKeyID As String, ByVal entry_no As String) As String
        _strQuery = New StringBuilder
        If entry_no = 0 Then entry_no = strKeyID
        With _strQuery
            .Append(" SELECT A.*, ")
            .Append(" convert(varchar,  A.GPDATE, 103) AS F_GPDATE, ")
            .Append(" convert(varchar,  A.CHALLANDATE, 103) AS F_CHALLANDATE, ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME,E.ITENNAME AS FABRIC_ITEMNAME, ")
            .Append(" E.MAXSHRINK AS MAX_SHRINK_PER,H.CHALLANNO AS GREY_CHALLAN_NO, ")
            .Append(" F.Design_Name AS FABRIC_DESIGN_NO, G.SHADE AS FABRIC_SHADE_NO,I.ACCOUNTNAME AS GODOWNNAME ")
            .Append(" ,J.SELVEDGE_NAME AS SELVEDGENAME ")
            .Append(" ,K.fabric_GroupName AS QUALITYNAME ")
            .Append(" ,L.AC_NAME AS ACOFNAME ")
            .Append(" ,M.TRANSPORTNAME   ")
            .Append(" ,O.RemarkName AS PROCESSTYPE   ")
            .Append(" ,P.GraderName AS FOLDERNAME   ")
            .Append(" ,Q.ACCOUNTNAME AS FoldingContractor   ")
            .Append(" ,R.ACCOUNTNAME AS PackingContractor   ")
            .Append(" ,S.ACCOUNTNAME AS LoadingContractor   ")

            .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A ")
            .Append(" LEFT JOIN MstMasterAccount AS B ON  A.PROCESSCODE=B.ACCOUNTCODE ")
            .Append(" LEFT JOIN MSTFABRICITEM AS E ON  A.FABRIC_ITEMCODE=E.ID ")
            .Append(" LEFT JOIN Mst_Fabric_Design AS F ON A.FABRIC_DESIGNCODE=F.Design_code ")
            .Append(" LEFT JOIN Mst_Fabric_Shade AS G ON  A.FABRIC_SHADECODE=G.ID  ")
            .Append(" LEFT JOIN ( SELECT GREY_DESP_PCS_ID,CHALLANNO,PieceNo FROM Trn_Rayon_GreyDesp_Process 	 group by GREY_DESP_PCS_ID,CHALLANNO,PieceNo ) AS H ON ( A.GREY_DESP_PCS_ID = H.GREY_DESP_PCS_ID AND A.PieceNo =H.PieceNo )")
            .Append(" Left JOIN MstMasterAccount AS I ON  A.GODOWNCODE=I.ACCOUNTCODE ")
            .Append(" LEFT JOIN Mst_selvedge AS J ON  A.LRNO=J.ID ")
            .Append(" LEFT JOIN MstFabricGroup AS K ON  A.ProcessCode_Transfer=K.ID ")
            .Append(" LEFT JOIN Mst_Acof_Supply AS L ON A.OP9=L.ID")
            .Append(" LEFT JOIN MstTransport AS M ON A.OP10=M.ID")
            .Append(" LEFT JOIN MSTCITY AS N  ON  L.CITY_CODE=N.CITYCODE ")
            .Append(" LEFT JOIN MstRemark AS O ON  A.Process_OT3=O.RemarkCode ")
            .Append(" LEFT JOIN MstGrader AS P ON  A.SYNSTATUS=P.GraderCode ")

            .Append(" Left JOIN MstMasterAccount AS Q ON  A.OP24=Q.ACCOUNTCODE ")
            .Append(" Left JOIN MstMasterAccount AS R ON  A.OP25=R.ACCOUNTCODE ")
            .Append(" Left JOIN MstMasterAccount AS S ON  A.OP26=S.ACCOUNTCODE ")

            .Append(" WHERE 1=1  ")
            .Append(" AND A.BOOKCODE='" & _BookCode & "'" & "  ")
            .Append(" AND A.Bookcode<>'0001-000000114' ") 'SALES - BY GREY RETURN FROM P.H.
            .Append(" AND A.ENTRYNO='" & entry_no & "'" & "  ")
            .Append(" ORDER BY A.SRNO ")
        End With
        Return _strQuery.ToString
    End Function
    Private Sub Alter_Form(ByVal strKeyID As String)
        Try
            _KeyFieldValue = strKeyID
            _BookVNo = strKeyID ' entryno 
            _FrmLoad = True
            sqL = Process_Challan_Entry_Alter_Form_Qry(_BookCode, _BookVNo, Val(txtEntryNo.Text))
            Dim tblTmp As New DataTable
            sql_connect_slect()
            tblTmp = DefaltSoftTable.Copy


            txtChallanNo.Text = tblTmp.Rows(0)("CHALLANNO").ToString
            txtChallanDate.Text = tblTmp.Rows(0)("F_CHALLANDATE").ToString
            txtEntryNo.Text = tblTmp.Rows(0)("ENTRYNO").ToString
            txt_ProcessCode.Text = tblTmp.Rows(0)("PROCESSCODE").ToString
            txtProcessName.Text = tblTmp.Rows(0)("PROCESSNAME").ToString
            txtHeaderRemark.Text = tblTmp.Rows(0)("HEADERREMARK").ToString
            txtGPNo.Text = tblTmp.Rows(0)("GPNO").ToString
            txtGPDate.Text = tblTmp.Rows(0)("F_GPDATE").ToString

            txt_Acofcode.Text = tblTmp.Rows(0)("OP9").ToString
            Txt_TransportName.Text = tblTmp.Rows(0)("TRANSPORTNAME").ToString
            txt_TransportCode.Text = tblTmp.Rows(0)("OP10").ToString
            Txt_VechNo.Text = tblTmp.Rows(0)("Process_OT1").ToString
            Txt_EwayBillNo.Text = tblTmp.Rows(0)("Process_OT2").ToString
            txt_FinishRemarkCode.Text = tblTmp.Rows(0)("Process_OT3").ToString
            txt_FolderCode.Text = tblTmp.Rows(0)("SYNSTATUS").ToString


            txt_FoldingContractorCode.Text = tblTmp.Rows(0)("OP24").ToString
            txt_PackingContractorCode.Text = tblTmp.Rows(0)("OP25").ToString
            txt_LoadingContractorCode.Text = tblTmp.Rows(0)("OP26").ToString

            If txtGPDate.Text = "" Then
                txtGPDate.Text = "  /  /    "
            End If
            Generate_Date_For_DataBase(txtChallanDate)
            GrdItem.Visible = False
            GrdItem.Range(0, 0, GrdItem.Rows - 1, GrdItem.Cols - 1).DeleteByRow()
            Fill_Records(tblTmp, Grid_Table_ColNames, GrdItem, 0, True, "", False)
            If ENTRY_MODE = "EDIT" Then
                GrdItem.Rows = GrdItem.Rows + 1
            End If
            GrdItem.Refresh()
            GrdItem.Visible = True
            Ctrl_Visibility_With_One_Grid(True, Me.Controls, GrdItem)
            Total_For_Grid_Item_Fields(, True)
            GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
            txtProcessName.Enabled = False
            txtChallanNo.Enabled = True
            txtChallanDate.Enabled = True
            txtGPDate.Enabled = True
            txtGPNo.Enabled = True
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
        End Try
    End Sub
#End Region

#Region "Label Value Setting "
    Private Sub Label_Decimal_Setting()
        If Val(lbl_Gmtr_Total.Text) > 0 Then
            lbl_Gmtr_Total.Text = FormatNumber(Val(lbl_Gmtr_Total.Text), 2, TriState.False, TriState.False, TriState.True)
        Else
            lbl_Gmtr_Total.Text = ""
        End If

        If Val(lbl_Pmtr_Total.Text) > 0 Then
            lbl_Pmtr_Total.Text = FormatNumber(Val(lbl_Pmtr_Total.Text), 2, TriState.True, TriState.False, TriState.True)
        Else
            lbl_Pmtr_Total.Text = ""
        End If

        If Val(lbl_Shk_Mtr_Total.Text) > 0 Then
            lbl_Shk_Mtr_Total.Text = FormatNumber(Val(lbl_Shk_Mtr_Total.Text), 2, TriState.False, TriState.False, TriState.True)
        Else
            lbl_Shk_Mtr_Total.Text = ""
        End If

        If Val(lbl_Avg_Shk.Text) > 0 Then
            lbl_Avg_Shk.Text = FormatNumber(Val(lbl_Avg_Shk.Text), 2, TriState.True, TriState.False, TriState.True)
        Else
            lbl_Avg_Shk.Text = ""
        End If

        If Val(Lbl_FinishMtr.Text) > 0 Then
            Lbl_FinishMtr.Text = FormatNumber(Val(Lbl_FinishMtr.Text), 2, TriState.True, TriState.False, TriState.True)
        Else
            Lbl_FinishMtr.Text = ""
        End If


    End Sub

    Private Sub Label_Value_Nil_Rest()
        lbl_Pcs_Total.Text = ""
        lbl_Gmtr_Total.Text = ""
        lbl_Pmtr_Total.Text = ""
        lbl_Shk_Mtr_Total.Text = ""
        lbl_Avg_Shk.Text = ""
        Lbl_FinishMtr.Text = ""
    End Sub
#End Region

#Region "SAVE CODE "
    Private Sub SaveRecord()

        If ENTRY_MODE = "EDIT" Then
            Dim _userwrits As String = obj_Party_Selection._userWrits("EDIT")
            If _userwrits = "N" Then
                MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Exit Sub
            End If
        End If

        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
        Total_For_Grid_Item_Fields(, True)



        _BookVNo = Generate_Book_Vno(Val(txtEntryNo.Text), _BookTrType)
        If ENTRY_MODE = "ADD" Then
            _TransctionNo = 0
            _BookVNo = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
            sqL = "SELECT TOP 1 ENTRYNO FROM Trn_Rayon_FinishRcpt_Process WHERE BOOKVNO='" + Me._BookVNo + "' AND BOOKCODE='" & txtBookCode.Text & "' ORDER BY ENTRYNO DESC"
            sql_connect_slect()
            If DefaltSoftTable.Rows.Count > 0 Then
                _TransctionNo = (DefaltSoftTable.Rows(0).Item(0))
            End If
            If _TransctionNo > 0 Then
                If DefaltSoftTable.Rows.Count > 0 Then

                    sqL = "SELECT TOP 1 ENTRYNO FROM Trn_Rayon_FinishRcpt_Process WHERE  BOOKCODE='" & txtBookCode.Text & "' ORDER BY ENTRYNO DESC"
                    sql_connect_slect()
                    If DefaltSoftTable.Rows.Count > 0 Then
                        _TransctionNo = (DefaltSoftTable.Rows(0).Item(0) + 1)
                    End If
                End If
                txtEntryNo.Text = (_TransctionNo)
            End If
        End If

        _BookVNo = Generate_Book_Vno(Val(txtEntryNo.Text), _BookTrType)






        If txt_Acofcode.Text = "" Then txt_Acofcode.Text = "0000-000000001"
        If txt_TransportCode.Text = "" Then txt_TransportCode.Text = "0000-000000001"
        If txt_FinishRemarkCode.Text = "" Then txt_FinishRemarkCode.Text = "0000-000000001"

        If txt_FoldingContractorCode.Text = "" Then txt_FoldingContractorCode.Text = "0000-000000001"
        If txt_PackingContractorCode.Text = "" Then txt_PackingContractorCode.Text = "0000-000000001"
        If txt_LoadingContractorCode.Text = "" Then txt_LoadingContractorCode.Text = "0000-000000001"




        If txtGPDate.Text = "" Or txtGPDate.Text = "  /  /    " Then
            txtGPDate.Text = txtChallanDate.Text
        End If

        Generate_Date_For_DataBase(txtGPDate)
        Generate_Date_For_DataBase(txtChallanDate)

        Fill_Lump_ID()


        Fill_Grid_Records_Into_DataTables()

        Dim _LastID As Integer = -1
        Try

            _LastID = SAVE_INTO_DATABASE_SQLSERVER()

            If txtBookName.Text = "RECIEVED FROM JOB WORK" AndAlso _BookCode = "0001-000000901" Then
                Fill_Pcs_ID()
                _SaveProcessHouseDebitNote()
            End If
#Region "Edit Log Save"
            Dim _EntryType As String = ""
            If ENTRY_MODE = "ADD" Then
                _EntryType = "Add"
            ElseIf ENTRY_MODE = "EDIT" Then
                _EntryType = "Edit"
            End If
            _EditLog(_EntryType)
#End Region



            Old_Date = txtChallanDate.Text
            _Last_Saved_Entry_No = Val(txtChallanDate.Text)
            MsgBox("Record Successfully Saved", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")

            Book_Name = txtBookName.Text
            Book_Code = txtBookCode.Text
            ObjCls_General.Blank_Object(Me)
            txtBookName.Text = ""
            txtBookCode.Text = ""
            txtChallanDate.Text = Old_Date
            Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
            Clear_Grid(GrdItem, 2)
            Label_Value_Nil_Rest()
            'ENTRY_MODE = ""
            ObjCls_General.Blank_Object(Me)
            Ctrl_Visible_False(Me.Controls)
            AttachButtonFocusEvents(Me)
            UC_Buttons1._ButtonEnableDisable("LOAD")
            UC_Buttons1.Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub _SaveProcessHouseDebitNote()
        'Dim _TrnFinishRcptBookCode As String = "0001-000000118"
        'Dim _Finish_Rcpt_Tbl_Name As String = "Trn_Rayon_FinishRcpt_Process"
        'Dim _BookTrTypeFinishRcpt As String = "GR-PH"


        'sqL = " DELETE FROM Trn_Rayon_FinishRcpt_Process  WHERE ProcessCode_Transfer='" & _BookVNo & "' "
        'sql_Data_Save_Delete_Update()



        'Dim Str_Qry As String = Debit_Note_To_P_H_btn_Add_Modify_Delete_Click_Qry(_Finish_Rcpt_Tbl_Name, Txt_Dt.Date_for_Database, _TrnFinishRcptBookCode)
        'Dim TblTmp As New DataTable


        'sqL = Str_Qry
        'sql_connect_slect()
        'TblTmp = DefaltSoftTable.Copy

        Dim Last_Entry_No As Integer = 0
        'If TblTmp.Rows.Count > 0 Then
        '    Last_Entry_No = Val(TblTmp(0)("ENTRYNO").ToString)
        'End If

        'If Last_Entry_No > 0 Then
        '    Last_Entry_No = Last_Entry_No + 1
        'Else
        '    Last_Entry_No = "1"
        'End If


        'Dim _Finish_RcptBookVNo As String = Generate_Book_Vno(Val(Last_Entry_No), _BookTrTypeFinishRcpt)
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
            txtChallanDate.Text = Old_Date

            Next_ID = _SELECTEDCOMPANYCODE & "-" & Last_ID_Number.ToString.PadLeft(9, "0")

            _strQuery = New StringBuilder
            With _strQuery
                .Append(" insert into Trn_Rayon_GreyDesp_Process(  ")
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
                '.Append(" ,PMtr  ")
                '.Append(" ,Shk_Mtr  ")
                '.Append(" ,Shk_Per  ")
                .Append(" ,Weight  ")
                .Append(" ,Grey_Desp_Pcs_ID  ")
                '.Append(" ,Lump_ID  ")
                '.Append(" ,Lump_No  ")
                .Append(" ,Fabric_ItemCode  ")
                .Append(" ,Fabric_DesignCode  ")
                .Append(" ,Fabric_ShadeCode  ")
                '.Append(" ,FactoryCode  ")
                .Append(" ,ProcessCode  ")
                .Append(" ,GODOWNCODE  ")
                '.Append(" ,Finish_Rcpt_Mtr  ")
                '.Append(" ,DPR_Rcpt_Mtr  ")
                '.Append(" ,Debit_Note_Mtr  ")
                '.Append(" ,ProcessCode_Transfer  ")

                .Append(" ) Values (  ")
                .Append(" " & dr("EntryNo") & "  ")
                .Append(" ,'" & _BookTrType & "'  ")
                .Append(" ,'" & _BookVNo & "'  ")
                .Append(" ,'" & _BookCode & "'  ")
                .Append(" ,'" & txt_ProcessCode.Text & "'  ")
                .Append(" ,'" & Last_Entry_No & "'  ")
                .Append(" ,'" & txtChallanDate.Date_for_Database & "'  ")
                .Append(" ,'" & dr("SRNO") & "'  ")
                .Append(" ,'" & dr("PIECENO") & "'  ")
                .Append(" ,'" & dr("GMTR") & "'  ")
                '.Append(" ,'" & dr("GMTR") & "'  ")
                '.Append(" ,'" & 0 & "'  ")
                '.Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & 0 & "'  ")
                .Append(" ,'" & dr("GREY_DESP_PCS_ID") & "'  ")
                '.Append(" ,'" & Next_ID & "'  ")
                '.Append(" ,'" & Last_Lump_Number & "'  ")
                .Append(" ,'" & dr("FABRIC_ITEMCODE") & "'  ")
                .Append(" ,'" & dr("FABRIC_DESIGNCODE") & "'  ")
                .Append(" ,'" & dr("FABRIC_SHADECODE") & "'  ")
                '.Append(" ,'" & dr("FactoryCode") & "'  ")
                .Append(" ,'" & dr("ProcessCode") & "'  ")
                .Append(" ,'" & dr("GODOWNCODE") & "'  ")
                '.Append(" ,'" & 0 & "'  ")
                '.Append(" ,'" & 0 & "'  ")
                '.Append(" ,'" & dr("GMTR") & "'  ")
                '.Append(" ,'" & _BookVNo & "'  ")
                .Append(" ) ")
            End With

            sqL = _strQuery.ToString
            sql_Data_Save_Delete_Update()
        Next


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

    Private Sub _EditLog(ByVal _EntryType As String)
        Dim BookType As String = "Rayon Despatch Entry"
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
        Dim _PartyGstinno As String = Lbl_FinishMtr.Text
        _SaveUserEditLog(txtBookCode.Text,
                         txtBookName.Text,
                         BookType,
                         txtEntryNo.Text,
                         txtChallanNo.Text,
                         CDate(Date.Now).ToString(),
                         txtProcessName.Text,
                         Txt_TransportName.Text,
                         lbl_Shk_Mtr_Total.Text,
                         lbl_Gmtr_Total.Text,
                         _USERNAME,
                         _EntryType,
                         _EditReason,
                         CDate(Date.Now).ToString("yyyy-MM-dd"),
                         _BookVNo,
                         _ItemDetail,
                         txtChallanDate.Text,
                         lbl_Pmtr_Total.Text,
                         _PartyGstinno
                         )
    End Sub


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
    Private Sub Fill_Lump_ID()

        Try
            Dim Pcs_ID As String = ""
            _SELECTEDCOMPANYCODE = _SELECTEDCOMPANYCODE.ToString.Trim.PadLeft(4, "0")

            sqL = Last_Lump_ID_of_TrnFinishRcpt_Qry(_SELECTEDCOMPANYCODE)
            sql_connect_slect()
            Dim Last_ID_Number As String = 0
            If DefaltSoftTable.Rows.Count > 0 Then
                Last_ID_Number = DefaltSoftTable.Rows(0).Item(0) + 1
            Else
                Last_ID_Number = 1
            End If

            Dim Next_ID As String = ""

            sqL = Last_Lump_No_of_TrnFinishRcpt_Qry()
            sql_connect_slect()
            Dim Last_Lump_Number As String = 0
            If DefaltSoftTable.Rows.Count > 0 Then
                Last_Lump_Number = DefaltSoftTable.Rows(0).Item(0) + 1
            Else
                Last_Lump_Number = 1
            End If


            'Dim Last_Lump_Number As Integer = Val(dbConnect.ExecuteScaller(Str_Qry)) + 1

            For i As Int16 = 1 To GrdItem.Rows - 1
                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text) <> 0 Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf(Challan_Data_Row("GREY_MTR_FIELD_NAME").ToString.Trim) + 1).Text = GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text
                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("LUMP_ID") + 1).Text = "" Then
                        Next_ID = _SELECTEDCOMPANYCODE & "-" & Last_ID_Number.ToString.PadLeft(9, "0")
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("LUMP_ID") + 1).Text = Next_ID
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("LUMP_NO") + 1).Text = Last_Lump_Number
                        Last_ID_Number = Last_ID_Number + 1
                        Last_Lump_Number = Last_Lump_Number + 1
                    End If
                End If
            Next
            'End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Fill_Grid_Records_Into_DataTables()
        Dim FieldDr As DataRow
        '--- Fill Items Grid Records -----------
        _DataTableGrid.Rows.Clear()
        For i As Int16 = 1 To GrdItem.Rows - 1
            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text) <> 0 Then
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "" Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
                End If
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "" Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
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
        '----------------------------------------
    End Sub
    Private Function GridDetailsSaveQuery(ByRef arr_object(,) As String) As String
        '------------------------ DETAILS Table --------------------------------
        Dim strFilterString As String
        Dim QueryDetailTable As String = ""
        Dim Query_Auto_Grid(_DataTableGrid.Rows.Count, 4) As String

        strFilterString = "PMTR<>0"

        _ExtraFieldDataTable = New StringBuilder
        With _ExtraFieldDataTable
            .Append("ENTRYNO,")
            .Append("BOOKCODE,")
            .Append("BOOKTRTYPE,")
            .Append("BOOKVNO,")
            .Append("CHALLANNO,")
            .Append("CHALLANDATE,")
            .Append("GPNO,")
            .Append("GPDATE,")
            .Append("PROCESSCODE,")
            '.Append("GODOWNCODE,")
            .Append("OP9,") ' ACOF
            .Append("OP10,") 'TRANSPORT
            .Append("Process_OT1,") 'VECHNO
            .Append("Process_OT2,") 'EWAYBILLNO
            .Append("Process_OT3,")
            .Append("SYNSTATUS,")
            .Append("OP24,")
            .Append("OP25,")
            .Append("OP26,")
            .Append("HEADERREMARK")
        End With
        Date_Formate1 = txtChallanDate.Text
        Date_Formate2 = txtGPDate.Text
        Date_Formate_set()

        _ExtraField_Values_DataTable = New StringBuilder
        With _ExtraField_Values_DataTable
            .Append(txtEntryNo.Text & ",")
            .Append(_BookCode & ",")
            .Append(_BookTrType & ",")
            .Append(_BookVNo & ",")
            .Append(txtChallanNo.Text & ",")
            .Append(Date_1 & ",")
            '.Append(txtChallanDate.Date_for_Database & ",")
            .Append(txtGPNo.Text & ",")
            .Append(Date_2 & ",")
            .Append(txt_ProcessCode.Text & ",")
            '.Append(txt_PartyCode.Text & ",")
            .Append(txt_Acofcode.Text & ",")
            .Append(txt_TransportCode.Text & ",")
            .Append(Txt_VechNo.Text & ",")
            .Append(Txt_EwayBillNo.Text & ",")
            .Append(txt_FinishRemarkCode.Text & ",")
            .Append(txt_FolderCode.Text & ",")
            .Append(txt_FoldingContractorCode.Text & ",")
            .Append(txt_PackingContractorCode.Text & ",")
            .Append(txt_LoadingContractorCode.Text & ",")
            .Append(txtHeaderRemark.Text)
        End With

        QueryDetailTable = ObjCls_General.GetQueryArray(Org_Finish_Rcpt_Tbl_Name, "FORCELY_ADDED", strFilterString, Query_Auto_Grid, _DataTableGrid, _FieldNotRequiredForSave.ToString.ToUpper, _RecordsKeyFieldName, "", "", "N", _ExtraFieldDataTable.ToString.ToUpper, _ExtraField_Values_DataTable.ToString.ToUpper, _ExtraFieldOthers.ToString.ToUpper, _ExtraField_Values_Others.ToString.ToUpper, _FieldDefaultValues.ToString.ToUpper)
        GridDetailsSaveQuery = QueryDetailTable & ";"
        arr_object = Query_Auto_Grid

    End Function
    Private Function GridDetailsSaveQueryRCPT(ByRef arr_object(,) As String) As String
        '------------------------ DETAILS Table --------------------------------
        Dim strFilterString As String
        Dim QueryDetailTable As String = ""
        Dim Query_Auto_Grid(_DataTableGrid.Rows.Count, 4) As String

        strFilterString = "PMTR<>0"

        _ExtraFieldDataTable = New StringBuilder
        With _ExtraFieldDataTable
            .Append("ENTRYNO,")
            .Append("BOOKCODE,")
            .Append("BOOKTRTYPE,")
            .Append("BOOKVNO,")
            .Append("CHALLANNO,")
            .Append("CHALLANDATE,")
            .Append("GPNO,")
            .Append("GPDATE,")
            .Append("PROCESSCODE,")
            '.Append("ACCOUNTCODE,")
            .Append("OP9,") ' ACOF
            .Append("OP10,") 'TRANSPORT
            .Append("Process_OT1,") 'VECHNO
            .Append("Process_OT2,") 'EWAYBILLNO
            .Append("Process_OT3,")
            .Append("SYNSTATUS,")
            .Append("OP24,")
            .Append("OP25,")
            .Append("OP26,")
            .Append("HEADERREMARK")
        End With
        Date_Formate1 = txtChallanDate.Text
        Date_Formate2 = txtGPDate.Text
        Date_Formate_set()

        _ExtraField_Values_DataTable = New StringBuilder
        With _ExtraField_Values_DataTable
            .Append(txtEntryNo.Text & ",")
            .Append(_BookCode & ",")
            .Append(_BookTrType & ",")
            .Append(_BookVNo & ",")
            .Append(txtChallanNo.Text & ",")
            .Append(Date_1 & ",")
            '.Append(txtChallanDate.Date_for_Database & ",")
            .Append(txtGPNo.Text & ",")
            .Append(Date_2 & ",")
            .Append(txt_ProcessCode.Text & ",")
            '.Append(txt_PartyCode.Text & ",")
            .Append(txt_Acofcode.Text & ",")
            .Append(txt_TransportCode.Text & ",")
            .Append(Txt_VechNo.Text & ",")
            .Append(Txt_EwayBillNo.Text & ",")
            .Append(txt_FinishRemarkCode.Text & ",")
            .Append(txt_FolderCode.Text & ",")
            .Append(txt_FoldingContractorCode.Text & ",")
            .Append(txt_PackingContractorCode.Text & ",")
            .Append(txt_LoadingContractorCode.Text & ",")
            .Append(txtHeaderRemark.Text)
        End With

        QueryDetailTable = ObjCls_General.GetQueryArray(Org_Grecy_Desp_Tbl_Name, "FORCELY_ADDED", strFilterString, Query_Auto_Grid, _DataTableGrid, _FieldNotRequiredForSave.ToString.ToUpper, _RecordsKeyFieldName, "", "", "N", _ExtraFieldDataTable.ToString.ToUpper, _ExtraField_Values_DataTable.ToString.ToUpper, _ExtraFieldOthers.ToString.ToUpper, _ExtraField_Values_Others.ToString.ToUpper, _FieldDefaultValues.ToString.ToUpper)
        GridDetailsSaveQueryRCPT = QueryDetailTable & ";"
        arr_object = Query_Auto_Grid

    End Function
    Private Function SAVE_INTO_DATABASE_SQLSERVER() As Integer


        Dim I As Integer = 0
        Try
            '---------------- Delete Previous Bill Sundry ---------------------------------- '
            sqL = " DELETE FROM " & Org_Finish_Rcpt_Tbl_Name & " WHERE BOOKCODE='" & _BookCode & "' AND ENTRYNO=" & Val(txtEntryNo.Text) & ""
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



        'Dim strQuery As String = ""
        'Dim affected As Integer = 0
        'Dim I As Integer = 0

        'Dim tran As SqlClient.SqlTransaction   'OleDb.OleDbTransaction
        'tran = dbConnect.cnnObject_SQL.BeginTransaction
        'Try

        '    '---------------- Delete Previous Bill Sundry ---------------------------------- '
        '    strQuery = "DELETE FROM " & Org_Finish_Rcpt_Tbl_Name & " WHERE BOOKVNO ='" & _BookVNo & "' "
        '    affected += dbConnect.Fire_Query_With_Transction_SQL(tran, strQuery.ToString)
        '    Dim Array_Opening(0, 4) As String
        '    Dim Pcs_Row_No As Integer = 0
        '    '------ INSERT RECORDS SALES INVOICE -------------------------------
        '    GridDetailsSaveQuery(Array_Opening)
        '    For I = 0 To UBound(Array_Opening)
        '        If Array_Opening(I, 4) <> "" Then
        '            strQuery = Array_Opening(I, 4)
        '            affected += dbConnect.Fire_Query_With_Transction_SQL(tran, strQuery.ToString)
        '            User_Log_Post(Org_Finish_Rcpt_Tbl_Name, "LUMP_ID", _DataTableGrid(Pcs_Row_No)("LUMP_ID").ToString, _DataTableGrid(Pcs_Row_No)("PIECENO").ToString, _UserID, strQuery.ToString)
        '            Pcs_Row_No = Pcs_Row_No + 1
        '        End If
        '    Next
        '    tran.Commit()
        '    Return affected
        'Catch ex As Exception
        '    tran.Rollback()
        '    MsgBox("new error comes :" & ex.Message & "-" & strQuery)
        '    Throw ex
        'Finally
        '    'cmd = Nothing
        '    'tran = Nothing
        'End Try
    End Function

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
        ElseIf Val(lbl_Pmtr_Total.Text) = 0 Then
            GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
            GrdItem.Range(0, 0, 0, GrdItem.Cols - 1).BackColor = Color.Khaki
            MsgBox("Blank Piece Detail, Can't Save", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            Exit Function
        ElseIf txtChallanDate.Text = "  /  /    " Then
            MsgBox("Invalid Warping Date", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtChallanDate.Focus()
            Exit Function
        ElseIf Val(txtEntryNo.Text) = 0 Then
            MsgBox("Invalid Entry No", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtEntryNo.Focus()
            Exit Function
            'ElseIf txtFactoryName.Text = "" Or txt_FactoryCode.Text = "" Then
            '    MsgBox("Invalid Factory Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly,  "Soft-Tex PRO")
            '    txtFactoryName.Focus()
            '    Exit Function
        ElseIf txtProcessName.Text = "" Or txt_ProcessCode.Text = "" Then
            MsgBox("Invalid Process Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtProcessName.Focus()
            Exit Function
            'ElseIf txtPartyName.Text = "" Or txt_PartyCode.Text = "" Then
            '    MsgBox("Invalid Party Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly,  "Soft-Tex PRO")
            '    txtPartyName.Focus()
            '    Exit Function
        Else
            Validate_Form_Values = True
        End If
    End Function
#End Region

#Region "Button Click Event "
    Private Sub UC_Buttons1_AddClick() Handles UC_Buttons1.AddClick
        Dim _userwrits As String = obj_Party_Selection._userWrits("ADD")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        'If Grd_Stk.Rows > 1 Then Clear_Grid(Grd_Stk, 2)

        Item_Master_Shk_From = 0
        Item_Master_Shk_To = 0

        Modify_From_View = False
        _FrmLoad = False

        ENTRY_MODE = "ADD"
        Last_Focused_Btn = "ADD"
        txtBookName.Visible = True
        AttachButtonFocusEvents(Me)
        UC_Buttons1._ButtonEnableDisable(Last_Focused_Btn)
        Call Ctrl_Visible_True(Me.Controls)
        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)
        Clear_Grid(GrdItem, 2)

        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code
        txtEntryNo.Visible = True
        txtProcessName.Enabled = True

        txtBookName.Focus()
        txtBookName.Select()
        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
    End Sub
    Private Sub UC_Buttons1_EditClick() Handles UC_Buttons1.EditClick
        'If Grd_Stk.Rows > 1 Then Clear_Grid(Grd_Stk, 2)

        Dim _userwrits As String = obj_Party_Selection._userWrits("EDIT")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        Item_Master_Shk_From = 0
        Item_Master_Shk_To = 0

        Modify_From_View = True
        _FrmLoad = False
        ENTRY_MODE = "EDIT"
        Last_Focused_Btn = "EDIT"
        txtBookName.Visible = True
        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)
        'txtBookName.Text = Book_Name
        'txtBookCode.Text = Book_Code
        GrdItem.Enabled = False

        txtBookName.Focus()
        txtBookName.Select()
        '_FORMMODE = "EDIT"
        '_FrmLoad = False
        UC_Buttons1._ButtonEnableDisable(ENTRY_MODE)
        'Call Ctrl_Visible_True(Me.Controls)
    End Sub
    Private Sub UC_Buttons1_DeleteClick() Handles UC_Buttons1.DeleteClick

        Dim _userwrits As String = obj_Party_Selection._userWrits("DELETE")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        Item_Master_Shk_From = 0
        Item_Master_Shk_To = 0

        Modify_From_View = False
        _FrmLoad = False
        ENTRY_MODE = "DELETE"
        Last_Focused_Btn = "DELETE"
        txtBookName.Visible = True

        ObjCls_General.Blank_Object(Me)
        Clear_Grid(GrdItem, 2)
        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code

        txtBookName.Focus()
        txtBookName.Select()
        UC_Buttons1._ButtonEnableDisable(ENTRY_MODE)
        ObjCls_General.Blank_Object(Me)
    End Sub
    Private Sub UC_Buttons1_BackClick() Handles UC_Buttons1.BackClick
        _FrmLoad = False
    End Sub

    Private Sub UC_Buttons1_NextClick() Handles UC_Buttons1.NextClick
        _FrmLoad = False
    End Sub

    Private Sub UC_Buttons1_SaveClick() Handles UC_Buttons1.SaveClick
        '_FrmLoad = True
        'SaveRecord()
        '_FrmLoad = False
        If ENTRY_MODE = "EDIT" Then
            Dim _userwrits As String = obj_Party_Selection._userWrits("EDIT")
            If _userwrits = "N" Then
                MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Exit Sub
            End If
        End If
        If Last_Focused_Btn = "VIEW" Then
            MsgBox("View Mode Don't Save", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            Exit Sub
        Else
            If Validate_Form_Values() = True Then
                _FrmLoad = True
                SaveRecord()
                _FrmLoad = False
                If Modify_From_View = True Then
                    ENTRY_MODE = "VIEW"
                End If
            End If
        End If
    End Sub

    Private Sub UC_Buttons1_CloseClick() Handles UC_Buttons1.CloseClick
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
            UC_Buttons1._ButtonEnableDisable(ENTRY_MODE)
            UC_Buttons1.Set_Focus_Last_Clicked_Btn(ENTRY_MODE)
            Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
        Else
            Me.Close()
            Me.Dispose(True)
            LEDGER_ENTER_DISPLAY_FROM = ""
        End If
    End Sub

    Private Sub UC_Buttons1_ViewClick() Handles UC_Buttons1.ViewClick
        _FrmLoad = False
        Dim _userwrits As String = obj_Party_Selection._userWrits("VIEW")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        ENTRY_MODE = "VIEW"
        Last_Focused_Btn = "VIEW"
        txtBookName.Visible = True
        txtBookName.Text = Book_Name
        txtBookCode.Text = Book_Code
        ObjCls_General.Blank_Object(Me)
        'setDatesForReports(txt_From, txt_To)
        'Generate_Date_For_DataBase(txt_From)
        'Generate_Date_For_DataBase(txt_To)

        txt_From.Text = Main_MDI_Frm.FINE_YEAR_START.Text
        txt_To.Text = obj_Party_Selection.GetFinancaleYearDate("")
        Txt_EntryType.Text = "SUMMERY"
        txtBookName.Focus()
        txtBookName.Select()
        UC_Buttons1._ButtonEnableDisable(ENTRY_MODE)
        UC_Buttons1.Set_Focus_Last_Clicked_Btn(Last_Focused_Btn)

    End Sub

    Private Sub UC_Buttons1_PrintClick() Handles UC_Buttons1.PrintClick
        Dim _userwrits As String = obj_Party_Selection._userWrits("PRINT")
        If _userwrits = "N" Then
            MsgBox("Function Not Allow This User", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        SELECTION_BUTTON = "Print"
        Rayon_TranferToOtherChallanPrint.FORM_SELECTION_BY.Text = "ENTRY_DATA_FORM"
        Rayon_TranferToOtherChallanPrint.cmd_No_Wise.Focus()
        Rayon_TranferToOtherChallanPrint.ShowDialog()
    End Sub

    Private Sub UC_Buttons1_ReportsClick() Handles UC_Buttons1.ReportsClick
        ENTRY_MODE = "REPORTS"
    End Sub
#End Region

#Region "Master Selection Code "
    Private Sub txtBookName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBookName.GotFocus
        If PNL_Stk.Visible = True Then
            'Grd_Stk.Focus()
            'Grd_Stk.Select()
        End If
    End Sub
    Private Sub txtBookName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBookName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        DispList = False
        If Asc(e.KeyChar) = 13 Then
            If Len(Trim(txtBookName.Text)) = 0 Then DispList = True
        Else
            DispList = True
        End If

        If DispList = True Then
            BOOK_TRTYPE = ""
            BOOK_BHEWAR = "ACTIVE_STATUS_YES"
            BOOK_CATGER = "RAYON JOB PROCESS"
            BOOK_BHEWAR = "RAYON"
            'BOOK_TRTYPE = "OR  BOOKTRTYPE='DN-PH' "

            'obj_Party_Selection.BOOK_SELECTION_FORM_NAME()
            'txtBookName.Text = MULTY_SELECTION_COLOUM_1_DATA
            'txtBookCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            Dim _FilterAccountcode As String = "And A.BOOKCATEGORY='RAYON JOB PROCESS' and A.BEHAVIOUR='RAYON'"
            Dim _LoadQuery = NewSelectionList.MstBookSelection(_FilterAccountcode)
            Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), txtBookName.Text, "SINGLE")
            If selected IsNot Nothing Then
                If selected.ContainsKey("ACCOUNTCODE") Then txtBookCode.Text = selected("ACCOUNTCODE").ToString()
                If selected.ContainsKey("BookName") Then txtBookName.Text = selected("BookName").ToString()
            End If
            _BookCode = txtBookCode.Text
            Book_Name = txtBookName.Text
            Book_Code = txtBookCode.Text


            If _BookCode <> "" Then
                Dim TmpTbl As New DataTable
                sqL = "select * from mstbook where bookcode='" & _BookCode & "' "
                sql_connect_slect()
                TmpTbl = DefaltSoftTable.Copy

                If TmpTbl.Rows.Count > 0 Then
                    Challan_Data_Row = TmpTbl(0)
                    _BookTrType = TmpTbl(0)("BOOKTRTYPE").ToString
                    RepetePcsNO = Challan_Data_Row("GREY_STOCK_GD_PAID_TITLE").ToString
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

        e.Handled = True
    End Sub

    Private Sub txtProcessName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProcessName.KeyDown
        If _FrmLoad = True Then Exit Sub

        Dim Total_Pcs_Entered As Integer = 0
        For i As Int16 = 1 To GrdItem.Rows - 1
            If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text <> "" Then
                Total_Pcs_Entered = Total_Pcs_Entered + 1
            End If
        Next

        If Total_Pcs_Entered >= 0 Then
            If e.KeyCode = Keys.Delete Then
                e.Handled = True
            End If
        End If

    End Sub

    Private Sub txtProcessName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtProcessName.KeyPress
        If _FrmLoad = True Or Asc(e.KeyChar) = 27 Then Exit Sub

        Dim Total_Pcs_Entered As Integer = 0
        For i As Int16 = 1 To GrdItem.Rows - 1
            If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text <> "" Then
                Total_Pcs_Entered = Total_Pcs_Entered + 1
            End If
        Next
        If Total_Pcs_Entered = 0 Then
            DispList = False
            If Asc(e.KeyChar) = 13 Or Asc(e.KeyChar) = 32 Then
                Party_selection.Label4.Text = "Master_frm"
                Party_selection.txtSearch.Text = txtProcessName.Text
                'obj_Party_Selection.Invoice_Party_Selection()

                'If MULTY_SELECTION_COLOUM_3_DATA > "" Then
                '    txtProcessName.Text = MULTY_SELECTION_COLOUM_1_DATA
                '    txt_ProcessCode.Text = MULTY_SELECTION_COLOUM_3_DATA

                '    Return_Master_Name = txtProcessName.Text
                'End If
                Dim _FilterAccountcode As String = ""
                Dim _LoadQuery = NewSelectionList.MstMasterAccount_Select(_FilterAccountcode)
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), txtProcessName.Text, "SINGLE")
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ACCOUNTCODE") Then txt_ProcessCode.Text = selected("ACCOUNTCODE").ToString()
                    If selected.ContainsKey("AccountName") Then txtProcessName.Text = selected("AccountName").ToString()
                End If
                Return_Master_Name = txtProcessName.Text
                SendKeys.Send("{tab}")
            End If
        Else
            e.KeyChar = ""
            e.Handled = True
            txtProcessName.Text = Old_Process_Name
            txt_ProcessCode.Text = Old_Procoess_Code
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

        'Stk_Calculate()
    End Sub
#End Region

#Region "Book Name Validated "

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
                    _BookTrType = TmpTbl(0)("BOOKTRTYPE").ToString
                End If

                sqL = " SELECT * FROM    Trn_Rayon_FinishRcpt_Process WHERE   ENTRYNO = (SELECT MAX(ENTRYNO)  FROM Trn_Rayon_FinishRcpt_Process WHERE  BookCode='" & _BookCode & "')"
                sql_connect_slect()
                Dim TblTmp As New DataTable
                TblTmp = DefaltSoftTable.Copy
                Dim Last_Entry_No As Integer = 0
                If TblTmp.Rows.Count > 0 Then
                    Last_Entry_No = Val(TblTmp(0)("ENTRYNO").ToString)
                End If

                GrdItem.AutoRedraw = False
                Grid_Column_Visibility_Acc_To_Book_Config()
                GrdItem.Refresh()
                GrdItem.AutoRedraw = True

                Ctrl_Visibility_With_One_Grid(True, Me.Controls, GrdItem)



                _strQuery = New StringBuilder
                With _strQuery
                    .Append(" SELECT TOP 1 A.ENTRYNO,A.PROCESSCODE, ")
                    .Append(" B.ACCOUNTNAME AS PROCESSNAME, ")
                    '.Append(" convert(varchar,  A.CHALLANDATE, 103) AS F_CHALLANDATE ")
                    .Append(" CONVERT(VARCHAR, GETDATE(), 103) AS F_CHALLANDATE ")
                    .Append(" ,ISNULL(a.OP4,'0') as BaleNo ")
                    .Append(" FROM " & Org_Finish_Rcpt_Tbl_Name & "  AS A,MstMasterAccount B ")
                    .Append(" WHERE 1=1  AND A.PROCESSCODE=B.ACCOUNTCODE ")
                    .Append(" AND A.BOOKCODE='" & _BookCode & "'" & " ")
                    .Append(" AND A.ENTRYNO='" & Last_Entry_No & "'" & " ")
                    .Append(" ORDER BY A.BOOKVNO DESC ")
                End With
                sqL = _strQuery.ToString
                sql_connect_slect()
                TblTmp.Clear()
                TblTmp = DefaltSoftTable.Copy

                If ENTRY_MODE = "ADD" Then
                    txtEntryNo.Text = Last_Entry_No + 1
                    If Last_Entry_No > 0 Then
                        GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("OP4") + 1).Text = Val(TblTmp(0)("BaleNo")) + 1

                        txtChallanDate.Text = TblTmp(0)("F_CHALLANDATE").ToString
                        txt_ProcessCode.Text = TblTmp(0)("PROCESSCODE").ToString
                        txtProcessName.Text = TblTmp(0)("PROCESSNAME").ToString
                        txtEntryNo.Text = Last_Entry_No + 1
                        Generate_Date_For_DataBase(txtChallanDate)
                    Else
                        txtChallanDate.Text = ObjCls_General.GetTodayDate_British
                        txtEntryNo.Text = "1"
                        Generate_Date_For_DataBase(txtChallanDate)
                    End If
                    Generate_Date_For_DataBase(txtChallanDate)
                    GrdItem.Cell(1, _DataTableGrid.Columns.IndexOf("SRNO") + 1).SetFocus()
                    txtEntryNo.Focus()
                    txtEntryNo.Select()
                ElseIf ENTRY_MODE = "EDIT" Or ENTRY_MODE = "DELETE" Then
                    If Last_Entry_No = 0 Then
                        _FrmLoad = True
                        txtChallanDate.Text = ObjCls_General.GetTodayDate_British
                        Generate_Date_For_DataBase(txtChallanDate)
                        ENTRY_MODE = ""
                        Old_Date = txtChallanDate.Text
                        ObjCls_General.Blank_Object(Me)
                        Clear_Grid(GrdItem, 2)
                        txtChallanDate.Text = Old_Date
                        Clear_Grid(GrdItem, 2)
                        _KeyFieldValue = 0
                        UC_Buttons1._ButtonEnableDisable(ENTRY_MODE)
                        UC_Buttons1.Set_Focus_Last_Clicked_Btn(ENTRY_MODE)
                        Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                        Label_Value_Nil_Rest()
                        _FrmLoad = False
                        MsgBox("No Record Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                        Exit Sub
                    Else
                        txtEntryNo.Text = Last_Entry_No
                        Last_Saved_Entry_No = Last_Entry_No
                        Generate_Date_For_DataBase(txtChallanDate)
                        txtEntryNo.Focus()
                        txtEntryNo.Select()
                    End If
                End If
            End If
        End If
    End Sub
#Region "Grid Column Visibility According To Book Configuration "
    Private Sub Grid_Column_Visibility_Acc_To_Book_Config()
        'Dim Total_Visible_Width As Integer = 0
        'Dim Remark_Width As Integer = 0
        'GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Width = 100
        'GrdItem.Column(_DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1).Width = 100

        'If Challan_Data_Row("DESIGN_SHADE_REQUIRED").ToString = "NO" Then  'SHADE Column
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Visible = False
        '    Total_Visible_Width = Total_Visible_Width + GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Width
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Visible = True
        'End If

        'If Challan_Data_Row("UseChallan").ToString = "NO" Or Challan_Data_Row("UseChallan").ToString = "" Then  'GODWON Column
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1).Visible = False
        '    Remark_Width = Remark_Width + GrdItem.Column(_DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1).Width
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1).Visible = True
        'End If

        'If Challan_Data_Row("Y_OWN_STK").ToString = "NO" Then 'DESIGN Column
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Visible = False
        '    Total_Visible_Width = Total_Visible_Width + GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Width
        'Else
        '    GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Visible = True
        'End If

        'Remark_Width = Remark_Width + GrdItem.Column(_DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1).Width
        'GrdItem.Column(_DataTableGrid.Columns.IndexOf("DETAILREMARK") + 1).Width = Remark_Width


        'Total_Visible_Width = Total_Visible_Width + GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Width
        'GrdItem.Column(_DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Width = Total_Visible_Width
    End Sub

#End Region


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
            'Grd_Stk_Focus_Set()
        End If
    End Sub
    Private Sub grdItem_RowColChange(ByVal Sender As Object, ByVal e As FlexCell.Grid.RowColChangeEventArgs) Handles GrdItem.RowColChange
        If _FrmLoad = True Then Exit Sub

        Dim Piece_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
        Dim Grey_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
        Dim Proc_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
        Dim Selv_Name As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SELVNAME") + 1).Text
        Dim Shade_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text

        _RowNo = e.Row
        _ColNo = e.Col
        _ActivatedColName = Trim(UCase(Sender.Cell(0, Sender.ActiveCell.Col).TAG))


        If _ActivatedColName = "OP6" Then
            If _LastKeyPressValue = 37 Then
                SendKeys.Send("+{TAB}")
            Else
                SendKeys.Send("{RIGHT}")
            End If
        ElseIf _ActivatedColName = "SHK_MTR" Then
            If _LastKeyPressValue = 37 Then
                SendKeys.Send("+{TAB}")
            Else
                SendKeys.Send("{RIGHT}")
            End If
        ElseIf _ActivatedColName = "SHK_PER" Then
            If GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "MANUAL" Then
            Else
                'If _LastKeyPressValue = 37 Then
                '    SendKeys.Send("+{TAB}")
                'Else
                SendKeys.Send("{RIGHT}")
                'End If
            End If


        ElseIf _ActivatedColName = "PMTR" Then
            Prev_Pmtr = Proc_Mtr
            'If Challan_Data_Row("SHOW_RD_CD_IN_ENTRY").ToString = "YES" Then ' SKIP ALL ROW AND INSERT NEW ROW
            '    Dim PBeam_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PROC_BEAMNO") + 1).Text
            '    Dim G_Chl_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_CHALLAN_NO") + 1).Text.Trim

            '    If GrdItem.Rows - 1 = GrdItem.ActiveCell.Row Then
            '        GrdItem.Rows = GrdItem.Rows + 1
            '        Fill_Current_Row_Sr_No(_DataTableGrid, GrdItem)
            '        If Val(GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) = 0 Then
            '            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("PROC_BEAMNO") + 1).Text = PBeam_No
            '            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("GREY_CHALLAN_NO") + 1).Text = G_Chl_No
            '        End If
            '    End If
            'End If

        ElseIf _ActivatedColName = "GMTR" Then
            Prev_Gmtr = Grey_Mtr
        ElseIf _ActivatedColName = "PIECENO" Then
            Prev_Piece_No = Piece_No

            If RepetePcsNO = "YES" Then
                If Piece_No > "" Then
                    SendKeys.Send("{F2}")
                    SendKeys.Send("+{LEFT}")
                End If
            End If

        ElseIf _ActivatedColName = "FABRIC_SHADE_NO" Then
            Prev_Shade_No = Shade_No
            If GrdItem.ActiveCell.Row > 1 And Challan_Data_Row.Item("DESIGN_SHADE_REQUIRED").ToString = "YES" Then
                If GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text = "" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = GrdItem.Cell(GrdItem.ActiveCell.Row - 1, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text = GrdItem.Cell(GrdItem.ActiveCell.Row - 1, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text
                End If
            End If
        ElseIf _ActivatedColName = "FABRIC_DESIGN_NO" Then
            If GrdItem.ActiveCell.Row > 1 And Challan_Data_Row.Item("Y_OWN_STK").ToString = "YES" Then
                If GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Text = "" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = GrdItem.Cell(GrdItem.ActiveCell.Row - 1, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Text = GrdItem.Cell(GrdItem.ActiveCell.Row - 1, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Text
                End If
            End If
        End If

        Total_For_Grid_Item_Fields()

    End Sub
    Private Sub grdItem_LeaveCell(ByVal Sender As Object, ByVal e As FlexCell.Grid.LeaveCellEventArgs) Handles GrdItem.LeaveCell
        If _FrmLoad = True Then Exit Sub

        If _AllowMoveFromCell = False Then e.Cancel = True
    End Sub
    Private Sub grdItem_EnterRow(ByVal Sender As Object, ByVal e As FlexCell.Grid.EnterRowEventArgs) Handles GrdItem.EnterRow
        If _FrmLoad = True Then Exit Sub

        _FrmLoad = True
        Fill_Current_Row_Sr_No(_DataTableGrid, GrdItem)

        Prev_Piece_No = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
        Prev_Gmtr = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
        Prev_Pmtr = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
        Prev_Shade_No = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text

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
        If _FrmLoad = True Then Exit Sub

        _LastRow = Sender.ActiveCell.Row

        Dim Piece_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
        Dim Grey_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
        Dim Proc_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)

        If Grey_Mtr = 0 Or Proc_Mtr = 0 Then
            If _ActivatedColName = "DETAILREMARK" Then
                e.Cancel = True
                'If Piece_No = "" Then
                '    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).SetFocus()
                '    Exit Sub
                'End If
                If Grey_Mtr = 0 Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).SetFocus()
                    Exit Sub
                End If
                If Proc_Mtr = 0 Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).SetFocus()
                    Exit Sub
                End If
            End If
        End If
    End Sub
    Private Sub grditem_KeyPress(ByVal Sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles GrdItem.KeyPress
        If _FrmLoad = True Then Exit Sub

        Dim Grey_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
        Dim Proc_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
        Dim PShk_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text)
        Dim PShk_Per As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
        Dim Pcs_ID As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text
        Dim Lmp_ID As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("LUMP_ID") + 1).Text
        Dim Item_Code As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text

        If _ActivatedColName = "PIECENO" Then

        ElseIf _ActivatedColName = "FABRIC_DESIGN_NO" Then
            If GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).BackColor <> Color.Red Then
                If Proc_Mtr > 0 Then
                    txt_Name_For_Grid_Selection.Text = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Text
                    txt_Code_For_Grid_Selection.Text = ""
                    e.KeyChar = ""
                    'If Challan_Data_Row("USEOFFER").ToString = "YES" Then
                    '    SL1.Selection_list_Single(Me, TypeClass.MASTERTYPE.DESIGN_NO, txt_Name_For_Grid_Selection, txt_Code_For_Grid_Selection, " and (fabric_itemcode='" & Item_Code & "' or designcode='0000-000000001')", Me.Name)
                    'Else
                    '    SL1.Selection_list_Single(Me, TypeClass.MASTERTYPE.DESIGN_NO, txt_Name_For_Grid_Selection, txt_Code_For_Grid_Selection, , Me.Name)
                    'End If
                    Party_selection.Label4.Text = "Fabric_design"
                    Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                    obj_Party_Selection.SINGLE_DESIGN_SELECTION("")
                    txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                    txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA

                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = txt_Code_For_Grid_Selection.Text
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGN_NO") + 1).Text = txt_Name_For_Grid_Selection.Text
                    If txt_Name_For_Grid_Selection.Text <> "" Then
                        SendKeys.Send("{RIGHT}")
                        SendKeys.Send("{ENTER}")
                    End If
                    txt_Name_For_Grid_Selection.Text = ""
                End If
            End If
        End If
    End Sub
    Private Sub grditem_KeyDown(ByVal Sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles GrdItem.KeyDown
        If _FrmLoad = True Then Exit Sub

        _LastKeyPressValue = e.KeyValue

        Dim Pcs_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text
        Dim Grey_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
        Dim Proc_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
        Dim PShk_Mtr As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text)
        Dim PShk_Per As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
        Dim Pcs_ID As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text
        Dim Lmp_ID As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("LUMP_ID") + 1).Text
        Dim PBeam_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PROC_BEAMNO") + 1).Text
        Dim Master_Shk_Per As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text)
        Dim G_Chl_No As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("OP6") + 1).Text.Trim

        Dim FabShadeCode As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text
        Dim FabShadeName As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("FABRIC_SHADE_NO") + 1).Text

        Dim GodwonName As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1).Text
        Dim GodwonCode As String = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1).Text


        If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1)).Text = GodwonCode
        If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1)).Text = "0000-000000001"
        If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP3") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP3") + 1)).Text = "NO"
        If Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "" Then Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "MTR"
        If GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "" Then GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "AUTO"


        If _ActivatedColName = "PIECENO" Then
            If Proc_Mtr = 0 And e.KeyCode = Keys.Enter Then
                '_displayStkList()
            Else
                If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                    e.Handled = True
                    Exit Sub
                End If
            End If
        ElseIf _ActivatedColName = "PROCESS_OT4" Then
            If e.KeyCode = Keys.Space Then
                If GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "AUTO"
                ElseIf GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "AUTO" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "MANUAL"
                ElseIf GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "MANUAL" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1)).Text = "AUTO"

                End If
            End If
        ElseIf _ActivatedColName = "QUALITYNAME" Then

        ElseIf _ActivatedColName = "GODOWNNAME" Then
            If (e.KeyCode = Keys.Enter) Then
                '
                If txtBookName.Text = "RECIEVED FROM JOB WORK" AndAlso _BookCode = "0001-000000901" Then
                    If Proc_Mtr = 0 Then
                        Dim _ItemCode As String = " AND A.FABRIC_ITEMCODE ='" & GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text & "'"
                        Stk_Calculate(_ItemCode)
                        _displayStkList()
                    End If
                Else
                    '
                    Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1)).Text
                    Me.txt_Code_For_Grid_Selection.Text = ""

                    'Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text
                    'obj_Party_Selection.Invoice_Party_Selection()
                    'txt_Name_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_1_DATA
                    'txt_Code_For_Grid_Selection.Text = MULTY_SELECTION_COLOUM_3_DATA
                    'txt_PartyCode.Text = MULTY_SELECTION_COLOUM_3_DATA
                    Dim _FilterAccountcode As String = ""
                    Dim _LoadQuery = NewSelectionList.MstMasterAccount_Select(_FilterAccountcode)
                    Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), txt_Name_For_Grid_Selection.Text, "SINGLE")
                    If selected IsNot Nothing Then
                        If selected.ContainsKey("ACCOUNTCODE") Then txt_Code_For_Grid_Selection.Text = selected("ACCOUNTCODE").ToString()
                        If selected.ContainsKey("AccountName") Then txt_Name_For_Grid_Selection.Text = selected("AccountName").ToString()
                    End If
                    txt_PartyCode.Text = txt_Code_For_Grid_Selection.Text
                    Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                    Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text

                    Me.txt_Name_For_Grid_Selection.Text = ""
                    Me.txt_Code_For_Grid_Selection.Text = ""
                End If
            End If
        ElseIf _ActivatedColName = "FABRIC_ITEMNAME" Then
            If (e.KeyCode = Keys.Enter) Then
                Me.txt_Name_For_Grid_Selection.Text = Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text
                Me.txt_Code_For_Grid_Selection.Text = ""
                Party_selection.Label4.Text = "Fabric_Item_Master_Frm"
                Party_selection.txtSearch.Text = txt_Name_For_Grid_Selection.Text

                'Dim _FilterMillcode As String = " AND ( A.OP7='" & txt_ProcessCode.Text & "'  OR A.ID='0000-000000001' )"
                Dim _FilterMillcode As String = " AND ( A.OP7='" & txt_PartyCode.Text & "'  OR A.ID='0000-000000001' )"


                Dim ExtracolumnsToHide = {"GROUPID"}
                'Dim _LoadQuery = NewSelectionList.SINGLE_ITEM_SELECTION(_FilterMillcode)
                'Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), txt_Name_For_Grid_Selection.Text, "SINGLE")
                Dim _LoadQuery As String = NewSelectionList.SINGLE_ITEM_SELECTION(_FilterMillcode)
                sqL = _LoadQuery
                sql_connect_slect()
                Dim dt As New DataTable
                dt = DefaltSoftTable.Copy
                Dim selected = SingleAccountSelectionFormsingledatatable(dt, Nothing, txt_Name_For_Grid_Selection.Text, "SINGLE", "YES", ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ACCOUNTCODE") Then txt_Code_For_Grid_Selection.Text = selected("ACCOUNTCODE").ToString()
                    If selected.ContainsKey("ITENNAME") Then txt_Name_For_Grid_Selection.Text = selected("ITENNAME").ToString()
                End If
                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1)).Text = Me.txt_Name_For_Grid_Selection.Text
                Me.GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text = Me.txt_Code_For_Grid_Selection.Text
                If Proc_Mtr = 0 Then
                    Dim _ItemCode As String = " AND A.FABRIC_ITEMCODE ='" & GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1)).Text & "'"
                    Stk_Calculate(_ItemCode)
                    _displayStkList()
                End If
            End If
        ElseIf _ActivatedColName = "GREY_FOLD_PCS_ID" Then
            If e.KeyCode = Keys.Space Then
                If GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "MTR"
                ElseIf GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "MTR" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "PCS"
                ElseIf GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "PCS" Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, (_DataTableGrid.Columns.IndexOf("GREY_FOLD_PCS_ID") + 1)).Text = "MTR"
                End If
            End If
        ElseIf _ActivatedColName = "PROC_BEAMNO" Then
            If e.KeyCode = Keys.Enter And Proc_Mtr = 0 Then
            End If
        ElseIf _ActivatedColName = "OP6" Then
            If Proc_Mtr = 0 Then
                If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Or e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Or e.KeyCode = Keys.PageUp Or e.KeyCode = Keys.PageDown Or e.KeyCode = Keys.Home Or e.KeyCode = Keys.End Or e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                    If Pcs_No <> "" Then
                        If e.KeyCode = Keys.Enter And Pcs_ID = "" Then
                            'Pcs_Seek()
                        End If
                    Else
                        Pcs_Select_System = "SINGLE"
                        If e.KeyCode = Keys.Enter And GrdItem.ActiveCell.Text.Trim.Length > 0 Then
                            'Disp_Grd_Stk(, True)
                        End If
                    End If
                End If
            Else
                If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                    e.Handled = True
                    Exit Sub
                End If
            End If
        ElseIf _ActivatedColName = "GMTR" Then
            If Pcs_ID = "" Then
                If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                    e.Handled = True
                    Exit Sub
                End If
            Else
                If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Or e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Or e.KeyCode = Keys.PageUp Or e.KeyCode = Keys.PageDown Or e.KeyCode = Keys.Home Or e.KeyCode = Keys.End Or e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                    If Grey_Mtr = 0 Then
                        If e.KeyCode = Keys.Enter Then
                            Delete_Current_Row()
                        End If
                    Else
                        If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Or e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Or e.KeyCode = Keys.PageUp Or e.KeyCode = Keys.PageDown Or e.KeyCode = Keys.Home Or e.KeyCode = Keys.End Or e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                            Dim Org_Grey_Mtr_Bal As Double = 0
                            Dim Total_Grey_Mtr_Rcpt As Double = 0
                            Dim Org_Mtr As Double = 0
                            For j As Int16 = 1 To GrdItem.Rows - 1
                                If GrdItem.Cell(j, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = Pcs_ID And GrdItem.Cell(j, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = Pcs_No Then
                                    If j <> GrdItem.ActiveCell.Row Then
                                        Total_Grey_Mtr_Rcpt = Total_Grey_Mtr_Rcpt + Val(GrdItem.Cell(j, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                                    End If
                                End If
                            Next
                            Org_Grey_Mtr_Bal = Math.Round(Org_Mtr - Total_Grey_Mtr_Rcpt, 2)
                            If Grey_Mtr > 0 And Proc_Mtr > 0 Then
                                PShk_Per = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
                                If Master_Shk_Per > 0 Then
                                    If PShk_Per > Master_Shk_Per Then
                                        MsgBox("Shrinkage % Is More Than Master Value : " & Format(Master_Shk_Per, "0.00") & "%", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                                    End If
                                Else
                                    If PShk_Per > 20 Then
                                        MsgBox("Please Check Piece,Shrinkage % Is Above Than " & Format(PShk_Per, "0.00") & "%", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
                Total_For_Grid_Item_Fields()
            End If
        ElseIf _ActivatedColName = "PMTR" Or _ActivatedColName = "OP3" Then
            Total_For_Grid_Item_Fields()
            If e.KeyCode = Keys.Space And _ActivatedColName = "OP3" Then
                If GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP3") + 1)).Text = "NO" Then
                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP3") + 1)).Text = "YES"
                ElseIf GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP3") + 1)).Text = "YES" Then
                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP3") + 1)).Text = "NO"
                End If
            End If
            If e.KeyCode = Keys.Enter And GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("OP3") + 1).Text = "YES" Then
                Dim OrginalPMTR = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("Grey_Transfer_Rcpt_Mtr") + 1).Text)
                Dim OrginalGMTR = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("Grey_Return_Mtr") + 1).Text)

                Dim RuningShk_Per = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
                Dim RuningPMTR = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)

                Dim RuningGMTR = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                RuningShk_Per = Math.Round(((OrginalGMTR - OrginalPMTR) * 100) / OrginalPMTR, 2)
                Dim RunFinlGreyMtr As Double = 0
                RunFinlGreyMtr = Math.Round(((RuningPMTR * RuningShk_Per) / 100), 2)
                RunFinlGreyMtr = RunFinlGreyMtr + RuningPMTR
                GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = RunFinlGreyMtr
                Total_For_Grid_Item_Fields()
            End If
            If Pcs_ID = "" Then
                If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                    e.Handled = True
                    Exit Sub
                End If
            Else
                If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Or e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Or e.KeyCode = Keys.PageUp Or e.KeyCode = Keys.PageDown Or e.KeyCode = Keys.Home Or e.KeyCode = Keys.End Or e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                    If Proc_Mtr = 0 Then
                        If e.KeyCode = Keys.Enter Then
                            Delete_Current_Row()
                        End If
                    Else
                        If Grey_Mtr > 0 And Proc_Mtr > 0 Then
                            PShk_Per = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
                            If Master_Shk_Per > 0 Then
                                If PShk_Per > Master_Shk_Per Then
                                    MsgBox("Shrinkage % Is More Than Master Value : " & Format(Master_Shk_Per, "0.00") & "%", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                                End If
                            Else
                                If PShk_Per > 20 Then
                                    MsgBox("Please Check Piece,Shrinkage % Is Above Than " & Format(PShk_Per, "0.00") & "%", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                                End If
                            End If
                        End If


                        If Grey_Mtr = 0 Or Proc_Mtr = 0 Then
                            e.Handled = True
                            'If Pcs_No = "" Then
                            '    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).SetFocus()
                            '    Exit Sub
                            'End If
                            If Grey_Mtr = 0 Then
                                GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).SetFocus()
                                Exit Sub
                            End If
                            If Proc_Mtr = 0 Then
                                GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).SetFocus()
                                Exit Sub
                            End If
                        Else
                            If Challan_Data_Row("SHOW_RD_CD_IN_ENTRY").ToString = "YES" Then ' SKIP ALL ROW AND INSERT NEW ROW
                                If GrdItem.Rows - 1 = GrdItem.ActiveCell.Row Then
                                    GrdItem.Rows = GrdItem.Rows + 1
                                    Fill_Current_Row_Sr_No(_DataTableGrid, GrdItem)
                                    If Val(GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) = 0 Then
                                        GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("PROC_BEAMNO") + 1).Text = PBeam_No
                                        GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("OP6") + 1).Text = G_Chl_No
                                    End If
                                    SendKeys.Send("{HOME}")
                                    SendKeys.Send("{DOWN}")
                                Else
                                    'SendKeys.Send("{HOME}")
                                    'SendKeys.Send("{DOWN}")
                                    'Exit Sub
                                End If
                            End If
                        End If


                    End If
                End If

            End If
        ElseIf _ActivatedColName = "FABRIC_DESIGN_NO" Then
            If Pcs_ID = "" Then
                If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                    e.Handled = True
                    Exit Sub
                End If
            End If
        ElseIf _ActivatedColName = "DETAILREMARK" Then
            If Grey_Mtr = 0 Then
                If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                    e.Handled = True
                    Exit Sub
                End If
            End If
            If e.KeyCode = 13 Then
                If GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1).Text = Nothing Then GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1).Text = "0000-000000001"
                If Grey_Mtr = 0 Or Proc_Mtr = 0 Then
                    e.Handled = True


                    If Grey_Mtr = 0 Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("GMTR") + 1).SetFocus()
                        Exit Sub
                    End If
                    If Proc_Mtr = 0 Then
                        GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).SetFocus()
                        Exit Sub
                    End If
                Else
                    If GrdItem.Rows - 1 = GrdItem.ActiveCell.Row Then
                        GrdItem.Rows = GrdItem.Rows + 1
                        Fill_Current_Row_Sr_No(_DataTableGrid, GrdItem)
                        If Val(GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) = 0 Then
                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("PROC_BEAMNO") + 1).Text = PBeam_No
                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("OP6") + 1).Text = G_Chl_No
                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("OP8") + 1).Text = GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("OP8") + 1).Text
                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("OP4") + 1).Text = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("OP4") + 1).Text) + 1
                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("Process_OT4") + 1).Text = (GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("Process_OT4") + 1).Text)

                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("GODOWNNAME") + 1).Text = GodwonName
                            GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1).Text = GodwonCode
                            If RepetePcsNO = "YES" Then
                                GrdItem.Cell(GrdItem.ActiveCell.Row + 1, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = Pcs_No
                            End If

                        End If
                    End If
                End If

            End If
        ElseIf _ActivatedColName = "PROC_BEAMNO" Then
            If Pcs_ID = "" Then
                If e.KeyCode = Keys.Left Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).SetFocus()
                    SendKeys.Send("{RIGHT}")
                Else
                    If e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Up And e.KeyCode <> Keys.Down And e.KeyCode <> Keys.PageUp And e.KeyCode <> Keys.PageDown And e.KeyCode <> Keys.Home And e.KeyCode <> Keys.End And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Tab Then
                        e.Handled = True
                        Exit Sub
                    End If
                End If
            Else
                If e.KeyCode = Keys.Left Then
                    GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("PMTR") + 1).SetFocus()
                    SendKeys.Send("{RIGHT}")
                End If
            End If
        ElseIf _ActivatedColName = "OP11" Or _ActivatedColName = "OP12" Or _ActivatedColName = "OP13" Or _ActivatedColName = "OP14" Then
            If e.KeyCode = Keys.Enter Then
                Dim _FoldType As Double = Val(GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP12") + 1)).Text)
                If _FoldType > 0 Then
                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP13") + 1)).Text = 100 - _FoldType
                Else
                    GrdItem.Cell(Me.GrdItem.ActiveCell.Row, (Me._DataTableGrid.Columns.IndexOf("OP13") + 1)).Text = 0
                End If

                Total_For_Grid_Item_Fields()
            End If

        End If


    End Sub

    Private Sub Total_For_Grid_Item_Fields(Optional ByVal Wt_Msg_Show As Boolean = False, Optional ByVal Format_Fld As Boolean = False, Optional ByVal Replace_DsgNo_ShadeNo As Boolean = False)
        lbl_Gmtr_Total.Text = ""
        lbl_Pmtr_Total.Text = ""
        lbl_Shk_Mtr_Total.Text = ""
        lbl_Avg_Shk.Text = ""
        lbl_Pcs_Total.Text = ""
        Dim Total_Pcs As Integer = 0.00

        Dim Tmp_Tb As New DataTable
        Dim Grey_Mtr As Double = 0.00
        Dim Proc_Mtr As Double = 0.00
        Dim P_Shk_Mtr As Double = 0.00
        Dim P_Shk_Per As Double = 0.00
        Dim TotalThan As Double = 0.00
        Dim TotalFinishMtr As Double = 0.00
        Dim TotalShrPer As Double = 0.00
        Dim TotalShrRow As Double = 0.00


        Dim _srno As String = 1
        For i As Int16 = 1 To GrdItem.Rows - 1
            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text) > 0 Then




                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SRNO") + 1).Text = _srno
                Dim _FinishMtr As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP11") + 1).Text)
                Dim _Fold As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP12") + 1).Text)
                Dim _FoldShkper As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP13") + 1).Text)
                Dim _NoOfDesThan As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP18") + 1).Text)
                Dim _OrgGreyMtr As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP17") + 1).Text)
                Dim _RUNTHAN As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("DPR_RCPT_MTR") + 1).Text)



                If _FoldShkper <> 0 Then
                    Dim _gerFoldShkMtr As Double = _FinishMtr * _FoldShkper / 100
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP14") + 1).Text = _gerFoldShkMtr
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP14") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP14") + 1).Text), "0.00")
                Else
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP14") + 1).Text = ""
                End If
                Dim _FoldShkMtr As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP14") + 1).Text)
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text = _FinishMtr - _FoldShkMtr
                Dim _AvgMtr As Double = _OrgGreyMtr / _NoOfDesThan


                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1).Text = "MANUAL" Then

                    Dim _curtShkPer As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
                    'Dim _curtFinishMtr As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("OP11") + 1).Text)
                    Dim _curtFinishMtr As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
                    If _curtShkPer <> 0 Then
                        P_Shk_Per = (100 - _curtShkPer) / 100
                        Dim _getGreyMtr = _curtFinishMtr / P_Shk_Per
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = _getGreyMtr

                        Grey_Mtr = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                        Proc_Mtr = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
                        P_Shk_Mtr = Grey_Mtr - Proc_Mtr
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text = Format(P_Shk_Mtr, "0.00")
                    End If
                Else
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = _RUNTHAN * _AvgMtr

                    Grey_Mtr = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                    Proc_Mtr = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)

                    P_Shk_Mtr = Grey_Mtr - Proc_Mtr
                    If Challan_Data_Row.Item("ITEM_RATE_BY").ToString = "PMTR" Then
                        P_Shk_Per = Math.Round(((Grey_Mtr - Proc_Mtr) * 100) / Proc_Mtr, 2)
                    Else
                        P_Shk_Per = Math.Round(((Grey_Mtr - Proc_Mtr) * 100) / Grey_Mtr, 2)
                    End If
                    If P_Shk_Mtr <> 0 And Grey_Mtr > 0 And Proc_Mtr > 0 Then
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text = Format(P_Shk_Mtr, "0.00")
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text = Format(P_Shk_Per, "0.00")
                    Else
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text = ""
                        GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text = ""
                    End If
                End If






                Dim _RUNGMTR As Double = Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("Grey_Transfer_Paid_Mtr") + 1).Text = _RUNGMTR / _RUNTHAN
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("Grey_Transfer_Paid_Mtr") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("Grey_Transfer_Paid_Mtr") + 1).Text), "0.00")






                If Format_Fld = True Then
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text), "0.00")
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text), "0.00")
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text), "0.00")
                    GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text = Format(Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text), "0.00")

                    If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text) <> 0 Then
                        If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text) > Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text) Then
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).BackColor = Color.Yellow
                        Else
                            GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).BackColor = GrdItem.BackColor1
                        End If
                    End If
                End If

                TotalThan = TotalThan + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("DPR_RCPT_MTR") + 1).Text)
                TotalFinishMtr = TotalFinishMtr + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("op11") + 1).Text)
                lbl_Gmtr_Total.Text = Val(lbl_Gmtr_Total.Text) + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                lbl_Pmtr_Total.Text = Val(lbl_Pmtr_Total.Text) + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text)
                lbl_Shk_Mtr_Total.Text = Val(lbl_Shk_Mtr_Total.Text) + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_MTR") + 1).Text)

                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text <> "" And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) <> 0 And Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text) <> 0 Then
                    Total_Pcs = Total_Pcs + 1
                End If
                _srno += 1
            End If


            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text) > 0 Then
                If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PROCESS_OT4") + 1).Text = "MANUAL" Then
                    If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text) > 0 Then
                        TotalShrPer += Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text)
                        TotalShrRow += 1
                        P_Shk_Per = TotalShrPer / TotalShrRow
                    End If
                Else
                    P_Shk_Mtr = Grey_Mtr - Proc_Mtr
                    If Challan_Data_Row.Item("ITEM_RATE_BY").ToString = "PMTR" Then
                        P_Shk_Per = Math.Round(((Val(lbl_Gmtr_Total.Text) - Val(lbl_Pmtr_Total.Text)) * 100) / Val(lbl_Pmtr_Total.Text), 2)
                    Else
                        P_Shk_Per = Math.Round(((Val(lbl_Gmtr_Total.Text) - Val(lbl_Pmtr_Total.Text)) * 100) / Val(lbl_Gmtr_Total.Text), 2)
                    End If
                End If
            End If


        Next

        'Grey_Mtr = Val(lbl_Gmtr_Total.Text)
        'Proc_Mtr = Val(lbl_Pmtr_Total.Text)

        'If Grey_Mtr = 0 Then Exit Sub

        '    P_Shk_Mtr = Grey_Mtr - Proc_Mtr
        '    If Challan_Data_Row.Item("ITEM_RATE_BY").ToString = "PMTR" Then
        '        P_Shk_Per = Math.Round(((Grey_Mtr - Proc_Mtr) * 100) / Proc_Mtr, 2)
        '    Else
        '        P_Shk_Per = Math.Round(((Grey_Mtr - Proc_Mtr) * 100) / Grey_Mtr, 2)
        '    End If




        lbl_Avg_Shk.Text = P_Shk_Per

        If Total_Pcs > 0 Then
            If txtProcessName.Enabled = True Then
                txtProcessName.Enabled = False
            End If
        End If

        lbl_Pcs_Total.Text = TotalThan.ToString
        Lbl_FinishMtr.Text = TotalFinishMtr.ToString
        Label_Decimal_Setting()

        If Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text) <> 0 Then
            If Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text) > Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text) Then
                GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).BackColor = Color.Yellow
            Else
                GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).BackColor = GrdItem.BackColor1
            End If
        End If


        For i As Int16 = 1 To GrdItem.Rows - 1
            If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).Text) > 15 Then
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).BackColor = Color.Red
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).BackColor = Color.Red
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).BackColor = Color.Red
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PieceNo") + 1).BackColor = Color.Red
            Else
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("SHK_PER") + 1).BackColor = GrdItem.BackColor1
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).BackColor = GrdItem.BackColor1
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).BackColor = GrdItem.BackColor1
                GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PieceNo") + 1).BackColor = GrdItem.BackColor1
            End If
        Next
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
                Validate_Entry_No(Book_Vno, Org_Finish_Rcpt_Tbl_Name)
            End If
        ElseIf ENTRY_MODE = "EDIT" Or ENTRY_MODE = "DELETE" Then
            If Val(txtEntryNo.Text) = 0 Then
                Entry_Help()
            ElseIf Val(txtEntryNo.Text) <> 0 Then
                Validate_Entry_No(Book_Vno, Org_Finish_Rcpt_Tbl_Name)
            End If
        End If
    End Sub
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
        Help_Qry = Get_Help_Qry(_BookCode)
        If Help_Qry <> "" Then
            Show_Help_Selection_list(Help_Qry, Me, TxtBox_Name, TxtBox_Code, "", "INVOICE")
            If TxtBox_Code.Text <> "" Then
                Alter_Form(Trim(TxtBox_Code.Text))
                txtProcessName.Focus()
                txtProcessName.Select()
            Else
                txtEntryNo.Focus()
            End If
        End If
    End Sub
    Private Function Get_Help_Qry(ByVal Book_Code As String) As String
        _strQuery = New StringBuilder
        With _strQuery
            .Append(" SELECT A.BOOKVNO, ")
            .Append(" A.CHALLANNO AS [Challan No], ")
            .Append(" A.ENTRYNO AS [Entry No], ")
            .Append(" (A.CHALLANDATE) as [Challan Date], ")
            .Append(" B.accountname as [Process Name], ")
            .Append(" (SUM(A.PMTR)) as [Finish Mtrs] ")
            .Append(" FROM Trn_Rayon_FinishRcpt_Process a,MstMasterAccount b ")
            .Append(" WHERE 1=1 and a.processcode=b.accountcode  ")
            .Append(" AND a.bookcode='" & _BookCode & "' ")
            .Append(" GROUP BY A.BOOKVNO,A.ENTRYNO,A.CHALLANNO,A.CHALLANDATE,B.ACCOUNTNAME ")
            .Append(" ORDER BY A.ENTRYNO ")
        End With
        Get_Help_Qry = _strQuery.ToString

        Return Get_Help_Qry
    End Function
#End Region

#Region "Validate Entry No "
    Private Sub Validate_Entry_No(ByVal Book_Vno As String, ByVal Table_Name As String)
        Dim _TransctionNo As Integer = 0
        sqL = "SELECT TOP 1 ENTRYNO,BookVno FROM " & Table_Name & " WHERE BOOKCODE='" & _BookCode & "' AND ENTRYNO=" & Val(txtEntryNo.Text) & ""
        sql_connect_slect()


        'sqL = "SELECT TOP 1 ENTRYNO FROM " & Table_Name & " WHERE BOOKVNO='" & Book_Vno & "'"
        'sql_connect_slect()

        If ENTRY_MODE <> "ADD" Then
            If DefaltSoftTable.Rows.Count > 0 Then
                Book_Vno = DefaltSoftTable.Rows(0).Item(1)
                _BookVNo = DefaltSoftTable.Rows(0).Item(1)
            End If
        End If

        If DefaltSoftTable.Rows.Count > 0 Then
            _TransctionNo = DefaltSoftTable.Rows(0).Item(0)
        End If


        If _TransctionNo > 0 Then
            If ENTRY_MODE = "ADD" Then
                MsgBox("Entry No Already Exist", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtEntryNo.Focus()
                txtEntryNo.Select()

            ElseIf ENTRY_MODE = "EDIT" Then
                _FrmLoad = True
                Call Alter_Form(Book_Vno)
                _DefaultColOfGrid = _DataTableGrid.Columns.IndexOf("SRNO") + 1
                Ctrl_Visibility_With_One_Grid(True, Me.Controls, GrdItem)
                If Is_Adjusted_Yarn() = True Then
                    MsgBox("This Entry Is Consumed In Beam/Warping", MsgBoxStyle.Information, "Soft-Tex PRO")
                    Change_Grid_Data = False
                    GrdItem.Cell(1, _DefaultColOfGrid).SetFocus()
                    _FrmLoad = False
                    txtProcessName.Focus()
                    txtProcessName.Select()
                    'Stk_Calculate()
                Else
                    Change_Grid_Data = True
                    GrdItem.Cell(1, _DefaultColOfGrid).SetFocus()
                    _FrmLoad = False
                    txtProcessName.Focus()
                    txtProcessName.Select()
                    'txtHeaderRemark.Focus()
                    'txtHeaderRemark.Select()
                End If
            ElseIf ENTRY_MODE = "DELETE" Then
                _FrmLoad = True
                Call Alter_Form(Book_Vno)

                If MsgBox("Do You Want To Delete(Y/N)", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "Delete ?") = MsgBoxResult.Yes Then
                    Call Delete_Entry_SQLSERVER()
                End If
                Clear_Grid(GrdItem, 2)
                Label_Value_Nil_Rest()
                Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                If Val(txtEntryNo.Text) > 0 Then
                    UC_Buttons1._ButtonEnableDisable("LOAD")
                    UC_Buttons1.Set_Focus_Last_Clicked_Btn(ENTRY_MODE)
                Else
                    'btnAdd.Focus()
                    UC_Buttons1._ButtonEnableDisable("LOAD")
                    UC_Buttons1.Set_Focus_Last_Clicked_Btn(ENTRY_MODE)
                End If
                ENTRY_MODE = ""
                _FrmLoad = False
            End If
        Else
            If ENTRY_MODE = "EDIT" Or ENTRY_MODE = "DELETE" Then
                Clear_Grid(GrdItem, 2)
                Label_Value_Nil_Rest()
                Ctrl_Visibility_With_One_Grid(False, Me.Controls, GrdItem)
                txtEntryNo.Visible = True
                MsgBox("Entry No " + Trim(txtEntryNo.Text) + " Not Found", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtEntryNo.Focus()
                txtEntryNo.Select()
            ElseIf ENTRY_MODE = "ADD" Then
                txtChallanNo.Text = txtEntryNo.Text
                'Generate_Challan_No()
            End If
        End If
    End Sub
#End Region
#Region "Grey Challan No Utilities"
    Private Sub Generate_Challan_No()
        Dim Nxt_Chl_No As Int64 = 0

        sqL = "select max((challanno)) as challanno from Trn_Rayon_FinishRcpt_Process where 1=1  " & Challan_Data_Row("challan_book_code_filter_string").ToString & "  and bookcode='" & _BookCode & "'  and processcode='" & txt_ProcessCode.Text & "' "
        sql_connect_slect()

        If DefaltSoftTable.Rows.Count > 0 Then
            For Each dr As DataRow In DefaltSoftTable.Select
                If dr.IsNull("challanno") Then dr("challanno") = 0
            Next
            Nxt_Chl_No = DefaltSoftTable.Rows(0).Item(0)
        End If

        txtChallanNo.Text = Nxt_Chl_No + 1
        txtGPDate.Text = txtChallanDate.Text
        Generate_Date_For_DataBase(txtGPDate)
    End Sub
    Private Sub txtChallanNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChallanNo.Validated
        If _FrmLoad = True Then Exit Sub

        '_BookVNo = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)


        If ENTRY_MODE = "ADD" Then
            _BookVNo = Generate_Book_Vno(txtEntryNo.Text, _BookTrType)
        End If

        If txtChallanNo.Text = "" Or txtChallanNo.Text = "0" Then
            MsgBox("Invalid Challan No.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtChallanNo.Focus()
            Exit Sub
        End If
        Dim Cnt_Chl_No As Integer = 0
        sqL = "select count(challanno) from " & Org_Finish_Rcpt_Tbl_Name & " where 1=1  and processcode='" & txt_ProcessCode.Text & "' and challanno='" & txtChallanNo.Text & "'  and bookvno<>'" & _BookVNo & "' and bookcode='" & _BookCode & "' "
        sql_connect_slect()

        If DefaltSoftTable.Rows.Count > 0 Then
            Cnt_Chl_No = DefaltSoftTable.Rows(0).Item(0)
        End If
        If Cnt_Chl_No > 0 Then
            MsgBox("Challan No Already Exist", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            txtChallanNo.Focus()
        End If

    End Sub
#End Region
#Region "Check Adjustment Agnst Offer"
    Private Function Is_Adjusted_Yarn() As Boolean
        Dim Return_Value As Boolean = False
        'Dim Total_Record As Integer = 0
        'Dim Tmp_Data_Table As New DataTable
        '_strQuery = New StringBuilder
        'With _strQuery
        '    .Append(" SELECT A.OFFERBOOKVNO ")
        '    .Append(" FROM TRNINVOICEDETAIL A ")
        '    .Append(" WHERE A.PARTYCODE='" & txtParty_code.Text & "' ")
        '    .Append(" AND A.SUPPCODE='" & txtSupp_code.Text & "' ")
        '    .Append(" AND A.OFFERBOOKVNO='" & _BookVNo & "' ")
        'End With
        'strQuery = _strQuery.ToString

        'dbConnect.Fill_Data_Tables(_strQuery.ToString, Tmp_Data_Table)
        'Total_Record = Tmp_Data_Table.Rows.Count

        'If Total_Record > 0 Then
        '    Return_Value = True
        'Else
        '    Return_Value = False
        'End If
        Return Return_Value
    End Function
#End Region
#Region "Entry Delete System "
    Private Sub Delete_Entry_SQLSERVER()
        _FrmLoad = True
        Try
            sqL = " DELETE FROM " & Org_Finish_Rcpt_Tbl_Name & " WHERE BOOKCODE='" & _BookCode & "' AND ENTRYNO=" & Val(txtEntryNo.Text) & ""
            sql_Data_Save_Delete_Update()
            _KeyFieldValue = 0
            ENTRY_MODE = ""
            _LastEntryNo = 0


#Region "Edit Log Save"
            Dim _EntryType As String = "Delete"
            _EditLog(_EntryType)
#End Region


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
        Process_Challan_Entry_View_Qry(Challan_Data_Row.Item("ITEM_RATE_BY").ToString, _BookCode)
    End Sub
    Private Sub Get_View_Query()
        Process_Challan_Entry_View_Qry(Challan_Data_Row.Item("ITEM_RATE_BY").ToString, _BookCode)
    End Sub
    Private Sub Process_Challan_Entry_View_Qry(ByVal PROCESS_SHRINKAGE_CALC_BY As String, ByVal _BookCode As String)
        Generate_Date_For_DataBase(txt_From)
        Generate_Date_For_DataBase(txt_To)
        Dim View_Filter_Condition = " AND A.CHALLANDATE>='" & txt_From.Date_for_Database & "' AND A.CHALLANDATE<='" & txt_To.Date_for_Database & "'  "

        If Txt_EntryType.Text = "DETAIL" Then

            _strQuery = New StringBuilder
            With _strQuery
                .Append(" SELECT  A.ENTRYNO AS [Entry No],")
                .Append(" A.CHALLANNO as [Challan No],")
                .Append(" FORMAT(A.CHALLANDATE,'dd/MM/yyyy') AS [Chl-Date],")
                .Append(" B.ACCOUNTNAME AS [Account Name],")
                .Append(" A.PROC_BEAMNO AS BeamNo, ")
                .Append(" A.OP6 AS GrayChlNo, ")
                .Append(" A.SRNO AS SrNo, ")
                .Append(" A.OP4 AS BaleNo , ")
                .Append(" A.OP5 AS LrNo , ")
                .Append(" A.PROC_BEAMNO as LotNo , ")
                .Append(" A.Process_OT4 as ShkBy, ")
                .Append(" A.PIECENO AS [Piece No], ")
                .Append(" C.ITENNAME AS PartyMarka, ")
                .Append(" K.fabric_GroupName AS Quality, ")
                .Append(" F.Design_Name AS Design ,")
                .Append(" G.SHADE AS Shade,")
                .Append(" J.SELVEDGE_NAME AS Selvedge, ")
                .Append(" a.DPR_RCPT_MTR AS [Than], ")
                .Append(" (A.GMTR) AS [Grey Mtrs],")
                .Append(" A.OP12 as Fold,")
                .Append(" A.OP14 AS FshkMtr,")
                .Append(" (A.PMTR) AS [Finish Mtrs],")
                .Append(" (A.WEIGHT) AS FinishWt,")
                .Append(" (A.Debit_Note_Mtr) AS AvgWt,")
                .Append(" (A.shk_per) AS [Shk-Per],")
                .Append(" (A.SHK_MTR) AS [Shk-Mtrs],")
                .Append(" O.RemarkName AS ProcessType   ")
                .Append(" ,P.GraderName AS FolderName   ")
                .Append(" ,A.OP16 AS PRate   ")

                .Append(" ,Q.ACCOUNTNAME AS FoldingContractor   ")
                .Append(" ,R.ACCOUNTNAME AS PackingContractor   ")
                .Append(" ,S.ACCOUNTNAME AS LoadingContractor   ")
                .Append(" ,A.BOOKVNO  ")

                .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A ")
                .Append(" left join MstMasterAccount AS B  on A.PROCESSCODE= B.ACCOUNTCODE")
                .Append(" left join MSTFABRICITEM As C  On A.FABRIC_ITEMCODE=C.ID ")
                .Append(" left join Mst_Fabric_Design As F  On A.FABRIC_DESIGNCODE=F.Design_code ")
                .Append(" left join Mst_Fabric_Shade As G  On A.FABRIC_SHADECODE=G.ID  ")
                .Append(" left join Mst_selvedge As J  On A.LRNO=J.ID  ")
                .Append(" LEFT JOIN MstRemark AS O ON  A.Process_OT3=O.RemarkCode ")
                .Append(" LEFT JOIN MstGrader AS P ON  A.SYNSTATUS=P.GraderCode ")

                .Append(" LEFT JOIN MstFabricGroup AS K ON  A.ProcessCode_Transfer=K.ID ")
                .Append(" Left JOIN MstMasterAccount AS Q ON  A.OP24=Q.ACCOUNTCODE ")
                .Append(" Left JOIN MstMasterAccount AS R ON  A.OP25=R.ACCOUNTCODE ")
                .Append(" Left JOIN MstMasterAccount AS S ON  A.OP26=S.ACCOUNTCODE ")

                .Append(" WHERE 1=1  ")
                .Append(" And A.BOOKCODE='" & _BookCode & "' ")
                .Append(View_Filter_Condition)
                .Append(" ORDER BY A.ChallanDate,A.ENTRYNO ,A.SRNO")
            End With

        Else
            _strQuery = New StringBuilder
            With _strQuery
                .Append(" SELECT  A.ENTRYNO AS [Entry No],")
                .Append(" A.CHALLANNO as [Challan No],")
                .Append(" FORMAT(A.CHALLANDATE,'dd/MM/yyyy') AS [Chl-Date],")
                .Append(" B.ACCOUNTNAME AS [Account Name],")
                .Append(" sum(A.DPR_RCPT_MTR) AS [Than], ")
                .Append(" SUM(A.GMTR) AS [Grey Mtrs],")
                .Append(" SUM(A.PMTR) AS [Finish Mtrs],")
                .Append(" SUM(A.WEIGHT) AS FinishWt,")
                .Append(" SUM(A.Debit_Note_Mtr) AS AvgWt,")
                .Append(" SUM(A.SHK_MTR) AS [Shk-Mtrs],")
                .Append("  iif (SUM(A.GMTR)>0 ,ROUND(((SUM(A.GMTR)-SUM(A.PMTR))*100)/SUM(A.GMTR),2),0) as [Shk %]")
                .Append(" ,O.RemarkName AS ProcessType   ")
                .Append(" ,P.GraderName AS FolderName   ")
                .Append(" ,Q.ACCOUNTNAME AS FoldingContractor   ")
                .Append(" ,R.ACCOUNTNAME AS PackingContractor   ")
                .Append(" ,S.ACCOUNTNAME AS LoadingContractor   ")
                .Append(" ,A.BOOKVNO  ")
                .Append(" FROM Trn_Rayon_FinishRcpt_Process AS A ")
                .Append(" left join  MstMasterAccount AS B  on A.PROCESSCODE= B.ACCOUNTCODE")
                .Append(" LEFT JOIN MstRemark AS O ON  A.Process_OT3=O.RemarkCode ")
                .Append(" LEFT JOIN MstGrader AS P ON  A.SYNSTATUS=P.GraderCode ")
                .Append(" Left JOIN MstMasterAccount AS Q ON  A.OP24=Q.ACCOUNTCODE ")
                .Append(" Left JOIN MstMasterAccount AS R ON  A.OP25=R.ACCOUNTCODE ")
                .Append(" Left JOIN MstMasterAccount AS S ON  A.OP26=S.ACCOUNTCODE ")
                .Append(" WHERE 1=1 ")
                .Append(" AND A.BOOKCODE='" & _BookCode & "' ")
                .Append(View_Filter_Condition)
                .Append(" GROUP BY A.BOOKVNO, A.ENTRYNO, A.CHALLANNO, A.CHALLANDATE,B.ACCOUNTNAME ")
                .Append(" ,O.RemarkName  ")
                .Append(" ,P.GraderName ")
                .Append(" ,Q.ACCOUNTNAME")
                .Append(" ,R.ACCOUNTNAME ")
                .Append(" ,S.ACCOUNTNAME ")
                .Append(" ,A.BOOKVNO  ")
                .Append(" ORDER BY  A.ChallanDate,A.ENTRYNO ")
            End With
        End If

        sqL = _strQuery.ToString
        sql_connect_slect()

        Dim tblTmp As New DataTable
        tblTmp = DefaltSoftTable.Copy
        If tblTmp.Rows.Count > 0 Then

            FirstStage.Columns.Clear()
            GridControl1.DataSource = tblTmp


            FirstStage.Appearance.Row.Font = New Font("Tahoma", 8, FontStyle.Bold)
            FirstStage.Appearance.HeaderPanel.Font = New Font("Tahoma", 8, FontStyle.Bold)


            FirstStage.GroupRowHeight = 30
            FirstStage.Columns("Entry No").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            FirstStage.Columns("Entry No").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            FirstStage.Columns("BOOKVNO").Visible = False


            FirstStage.Columns("Than").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("Grey Mtrs").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("Finish Mtrs").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("Shk-Mtrs").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            FirstStage.Columns("FinishWt").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            'FirstStage.Columns("AvgWt").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far

            FirstStage.Columns("Than").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Than", "{0}"))
            FirstStage.Columns("Grey Mtrs").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Grey Mtrs", "{0}"))
            FirstStage.Columns("Finish Mtrs").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Finish Mtrs", "{0}"))
            FirstStage.Columns("Shk-Mtrs").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Shk-Mtrs", "{0}"))
            FirstStage.Columns("FinishWt").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "FinishWt", "{0}"))
            'FirstStage.Columns("AvgWt").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Average, "AvgWt", "{0}"))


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
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Than", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Than")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Grey Mtrs", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Grey Mtrs")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Finish Mtrs", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Finish Mtrs")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Shk-Mtrs", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Shk-Mtrs")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "FinishWt", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("FinishWt")})
        'gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "AvgWt", .SummaryType = DevExpress.Data.SummaryItemType.Average, .ShowInGroupColumnFooter = gridView.Columns("AvgWt")})

        gridView.Appearance.GroupRow.BackColor = Color.LightGreen

    End Sub
    Private Sub btn_View_Print_Click(sender As Object, e As EventArgs) Handles btn_View_Print.Click
        Dim _RptTiltle = " Report From :" & txt_From.Text & " To : " & txt_To.Text
        _DevExpressPrintPrivew(_RptTiltle, FirstStage)
    End Sub
    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click
        _DevExpressExcelExport(GridControl1)
    End Sub
#End Region

#Region "Pick Rate Events "
    Private Sub txtPick_Rate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = "1" Or e.KeyChar = "2" Or e.KeyChar = "3" Or e.KeyChar = "4" Or e.KeyChar = "5" Or e.KeyChar = "6" Or e.KeyChar = "7" Or e.KeyChar = "8" Or e.KeyChar = "9" Or e.KeyChar = "0" Or e.KeyChar = "." Then

        Else
            e.Handled = True
        End If
    End Sub
#End Region

    Private Sub txtChallanDate_KeyDown(sender As Object, e As KeyEventArgs) Handles txtChallanDate.KeyDown
        If e.KeyCode = Keys.Escape Then Exit Sub
        If e.KeyCode = Keys.Enter Then
            If Date_Check_According_To_Financial_Year(sender, _FrmLoad) = False Then
                MsgBox("Invalid Date", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
                txtChallanDate.Focus()
                txtChallanDate.Select()
            End If
        End If
    End Sub
    Function Get_Last_Folding_Pcs_No_Acc_To_Number() As Integer
        Get_Last_Folding_Pcs_No_Acc_To_Number = 0

        sqL = "SELECT MAX(PIECENO) FROM Trn_Rayon_GreyDesp_Process WHERE BOOKCODE='" & _BookCode & "' "
        sql_connect_slect()
        If DefaltSoftTable.Rows.Count > 0 Then
            Get_Last_Folding_Pcs_No_Acc_To_Number = DefaltSoftTable.Rows(0).Item(0) + 1
        End If


        Return Get_Last_Folding_Pcs_No_Acc_To_Number
    End Function
    Private Sub txtHeaderRemark_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        If _FrmLoad = True Then Exit Sub

        GrdItem.Focus()
        GrdItem.Select()
    End Sub

#Region "Greyt Stock Display System And Related Code "
    Public Function Get_Process_Stock_Qry_For_Data_Entry(ByVal Book_Code_Filter_String As String, ByVal Process_Code As String, ByVal Book_Vno As String, ByVal As_On_Dated As String, ByVal _ItemcodeFilter As String) As String
        _strQuery = New StringBuilder
        With _strQuery

            .Append(" SELECT ")
            .Append(" 'False' as TickMark,  ")
            .Append(" Z.CHALLANNO AS [Chl-No], ")
            .Append(" (Z.CHALLANDATE) AS [Chl-Date], ")
            .Append(" D.ACCOUNTNAME AS Party, ")
            .Append(" Z.BEAMNO AS LotNo, ")
            .Append(" E.ITENNAME AS PartyMarka, ")
            .Append(" (ROUND(Z.GreyThan,3) -ROUND(Z.DispatchThan,3))  AS Than, ")
            .Append(" (ROUND(Z.FoldFinishMtr,3) -ROUND(Z.DisFinishMtr,3))  AS [Balance Mtr], ")

            '.Append(" IIF ( ROUND(Z.GreyThan,3) - ROUND(Z.DispatchThan,3) >0,FORMAT( ( ROUND(Z.FoldFinishMtr,3) - ROUND(Z.DisFinishMtr,3) ) / ")
            '.Append(" ( ROUND(Z.GreyThan,3) - ROUND(Z.DispatchThan,3) ), 'N2'),0) AS AvgMtrThan, ")


            .Append(" Z.GREY_DESP_PCS_ID1 AS Final_Grey_ID, ")
            .Append(" CASE WHEN Z.TOTAL_TP>0 THEN Z.PIECENO+'-TP'+CAST((Z.TOTAL_TP+1) AS VARCHAR) ELSE Z.PIECENO END  AS [Piece No], ")
            .Append(" C.ACCOUNTNAME AS Factory, ")
            .Append(" F.Design_Name AS [Design No], ")
            .Append(" G.SHADE AS [Shade No], ")
            .Append(" I.SELVEDGE_NAME AS Selvedge, ")
            .Append(" B.ACCOUNTNAME AS Process,  ")
            .Append(" (ROUND(Z.FoldFinishMtr,3) -ROUND(Z.DisFinishMtr,3))  AS ORG_BALMTR, ")
            .Append(" (ROUND(Z.GreyThan,3) -ROUND(Z.DispatchThan,3))  AS OrgThan, ")
            '.Append(" CASE WHEN Z.TOTAL_TP>0 THEN Z.PIECENO+'-TP'+CAST((Z.TOTAL_TP+1) AS VARCHAR) ELSE Z.PIECENO END  AS ORG_PIECENO, ")
            .Append(" Z.PIECENO  AS ORG_PIECENO, ")
            .Append(" Z.TOTAL_TP AS PREV_TP_TOTAL,")
            .Append(" 0 AS CURRENT_TP_TOTAL,")
            .Append(" Z.FABRIC_ITEMCODE AS GREY_FABRIC_ITEMCODE,")
            .Append(" (Z.GreyMtr - Z.DispatchGreyMtr)   AS ORG_GMTR, ")
            .Append(" E.MAXSHRINK as MAX_SHRINK_PER,")
            .Append(" Z.FABRIC_DESIGNCODE AS DESIGNCODE,")
            .Append(" Z.FABRIC_SHADECODE AS SHADECODE,")
            .Append(" (Z.CHALLANDATE) AS F_CHALLANDATE,  ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME, ")
            .Append(" C.ACCOUNTNAME AS FACTORYNAME, ")
            .Append(" D.ACCOUNTNAME AS PARTYNAME, ")
            .Append(" E.ITENNAME AS FABRIC_ITEMNAME, ")
            .Append(" E.WTPERMTR AS AVG_WEIGHT,  ")
            .Append(" E.WTVERIANCE AS AVG_WEIGHT_VARIANCE, ")
            .Append(" F.Design_Name AS F_FABRIC_DESIGN_NO,  ")
            .Append(" G.SHADE AS F_FABRIC_SHADE_NO, ")
            .Append("  H.REMARKNAME AS FINISHREMARK, ")
            .Append(" I.SELVEDGE_NAME, ")
            .Append(" Z.WEIGHT ")
            .Append(" ,Z.PCAVGWT ")
            .Append(" ,Z.SELVCODE ")
            .Append(" ,Z.Process_Beamlotno ")
            .Append(" ,(Z.GreyMtr - Z.DispatchGreyMtr) as FoldMtr ")
            .Append(" ,Z.Sales_Challan_No as GreychallanNo ")
            .Append(" ,(Z.GreyMtr - Z.DispatchGreyMtr) as GreyMtr ") '40
            .Append(" ,ROW_NUMBER() OVER (ORDER BY Z.GREY_DESP_PCS_ID1) AS SRNO  ") '41
            .Append(" ,Z.FD_PD ") '42
            .Append(" ,Z.OLD_TOTAL_TP  ") '43
            .Append(" ,J.fabric_GroupName AS Quality  ") '44
            .Append(" ,Z.Fabric_Design_no AS QUALITYCODE  ") '45
            .Append(" ,Z.PROCESSRATE ")
            .Append(" ,Z.GREY_RATE ")
            .Append(" ,Z.RATEON  ")
            .Append(" FROM ")
            .Append(" ( ")
            .Append(" SELECT A.GREY_DESP_PCS_ID AS GREY_DESP_PCS_ID1, ")
            .Append(" A.PIECENO AS PIECENO,A.CHALLANNO,A.CHALLANDATE, ")
            .Append(" isnull( A.GMTR,0) AS GMTR, ")
            .Append(" isnull( A.GMTR,0) as GreyMtr, ")
            .Append(" isnull( SUM(B.GMTR),0) as DispatchGreyMtr, ")
            .Append(" isnull( A.GMTR ,0) as FoldFinishMtr, ")
            .Append(" isnull( A.PICK ,0) as GreyThan, ")
            .Append(" isnull( SUM(B.DPR_RCPT_MTR),0) as DispatchThan, ")
            .Append(" isnull( SUM(B.PMTR),0) +isnull( SUM(B.shk_mtr),0)  as DisFinishMtr, ")
            .Append(" isnull( A.GMTR,0)-isnull( ROUND(ISNULL(SUM(B.GMTR),0),3),0) AS BALMTR, ")
            .Append(" isnull( A.PICK,0)-isnull( ROUND(ISNULL(SUM(B.DPR_RCPT_MTR),0),3),0) AS BALTHAN, ")
            .Append(" isnull(ROUND(SUM(B.GMTR),3),0) AS USED_GMTR, ")
            .Append(" A.FABRIC_ITEMCODE, ")
            .Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.PROCESSCODE, ")
            .Append(" A.FACTORYCODE,A.ACCOUNTCODE,A.FINISH_REMARK_CODE, ")
            .Append(" A.SELVCODE,A.MTR_DESP_TO_PH_BY_GREY_PURCHASE AS WEIGHT,A.PCAVGWT ")
            .Append(" ,A.Process_Beamlotno ")
            .Append(" ,A.Sales_Challan_No ") ' GREY CHALLAN NO
            .Append(" ,0.00    AS TOTAL_TP ")
            .Append(" ,IIF(SUM(Z.TPCOUNT) = 1,0,SUM(Z.TPCOUNT)) AS OLD_TOTAL_TP ")
            .Append(" ,A.FD_PD")
            .Append(" ,A.BEAMNO")
            .Append(" ,A.Fabric_Design_no")
            .Append(" ,a.PROCESSRATE")
            .Append(" ,a.GREY_RATE")
            .Append(" ,ISNULL(a.FABRIC_SHADE_NO,'MTR') AS RATEON")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A ")
            .Append(" LEFT JOIN Trn_Rayon_FinishRcpt_Process AS B ")
            .Append(" ON  (A.GREY_DESP_PCS_ID=B.GREY_DESP_PCS_ID  and A.ACCOUNTCODE=B.PROCESSCODE  AND A.PieceNo =B.OP1")
            .Append(" AND B.BOOKVNO<>'" & Book_Vno & "' ")
            .Append(" )")
            .Append(" LEFT JOIN ( SELECT  COUNT (GREY_DESP_PCS_ID) AS TPCOUNT,GREY_DESP_PCS_ID FROM Trn_Rayon_GreyDesp_Process WHERE 1=1  GROUP BY GREY_DESP_PCS_ID ")
            .Append(" ) AS Z  ON A.GREY_DESP_PCS_ID = Z.GREY_DESP_PCS_ID ")
            .Append(" WHERE 1=1 ")
            .Append(_ItemcodeFilter)
            .Append(" AND ( A.AccountCode='" & Process_Code & "' ")
            .Append(" AND A.IDP='YES' ) ")
            .Append(" GROUP BY A.GREY_DESP_PCS_ID, A.PIECENO, ")
            .Append(" A.CHALLANNO,A.CHALLANDATE,A.FABRIC_ITEMCODE, ")
            .Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.PROCESSCODE, ")
            .Append(" A.FACTORYCODE,A.ACCOUNTCODE,A.FINISH_REMARK_CODE, ")
            .Append(" A.SELVCODE,A.MTR_DESP_TO_PH_BY_GREY_PURCHASE,A.PCAVGWT ")
            .Append(" ,A.Process_Beamlotno ")
            .Append(" ,A.GMtr ")
            .Append(" ,A.Sales_Challan_No ")
            .Append(" ,A.GMTR  ")
            .Append(" ,A.FD_PD")
            .Append(" ,A.BEAMNO")
            .Append(" ,A.PICK")
            .Append(" ,A.FABRIC_SHADE_NO")
            .Append(" ,A.Fabric_Design_no")
            .Append(" ,a.PROCESSRATE")
            .Append(" ,a.GREY_RATE")
            .Append(" HAVING A.GMTR-ROUND(ISNULL(SUM(B.GMTR),0),3)>0.00 ")
            .Append(" ) ")
            .Append(" AS Z ")
            .Append(" LEFT JOIN  MstMasterAccount AS B ON Z.PROCESSCODE=B.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MstMasterAccount AS C ON Z.FACTORYCODE=C.ACCOUNTCODE")
            .Append(" LEFT JOIN  MstMasterAccount AS D ON  Z.ACCOUNTCODE=D.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MSTFABRICITEM AS E ON Z.FABRIC_ITEMCODE=E.ID")
            .Append(" LEFT JOIN  Mst_Fabric_Design AS F ON Z.FABRIC_DESIGNCODE=F.Design_code ")
            .Append(" LEFT JOIN  Mst_Fabric_Shade AS G ON Z.FABRIC_SHADECODE=G.ID ")
            .Append(" LEFT JOIN  MSTREMARK AS H ON  Z.FINISH_REMARK_CODE=H.REMARKCODE ")
            .Append(" LEFT JOIN  Mst_selvedge AS I ON Z.SELVCODE=I.ID")
            .Append(" LEFT JOIN  MstFabricGroup AS J ON Z.Fabric_Design_no=J.ID")
            .Append(" WHERE 1=1 ")
            '.Append(" AND (ROUND(Z.GreyThan,3) - ROUND(Z.DispatchThan,3)) > 0 ")
            .Append(" AND (ROUND(Z.FoldFinishMtr,3) -ROUND(Z.DisFinishMtr,3)) > 2.00 ")
            .Append(" ORDER BY Z.CHALLANDATE,Z.CHALLANNO")
        End With
        Return _strQuery.ToString
    End Function
    Public Function Get_Process_Stock_Qry_RCPT_For_Data_Entry(ByVal Book_Code_Filter_String As String, ByVal Process_Code As String, ByVal Book_Vno As String, ByVal As_On_Dated As String, ByVal _ItemcodeFilter As String) As String
        _strQuery = New StringBuilder
        With _strQuery

            .Append(" SELECT ")
            .Append(" 'False' as TickMark,  ")
            .Append(" Z.CHALLANNO AS [Chl-No], ")
            .Append(" (Z.CHALLANDATE) AS [Chl-Date], ")
            .Append(" D.ACCOUNTNAME AS Party, ")
            .Append(" Z.BEAMNO AS LotNo, ")
            .Append(" E.ITENNAME AS PartyMarka, ")
            .Append(" (ROUND(Z.GreyThan,3) -ROUND(Z.DispatchThan,3))  AS Than, ")
            .Append(" (ROUND(Z.FoldFinishMtr,3) -ROUND(Z.DisFinishMtr,3))  AS [Balance Mtr], ")

            '.Append(" IIF ( ROUND(Z.GreyThan,3) - ROUND(Z.DispatchThan,3) >0,FORMAT( ( ROUND(Z.FoldFinishMtr,3) - ROUND(Z.DisFinishMtr,3) ) / ")
            '.Append(" ( ROUND(Z.GreyThan,3) - ROUND(Z.DispatchThan,3) ), 'N2'),0) AS AvgMtrThan, ")


            .Append(" Z.GREY_DESP_PCS_ID1 AS Final_Grey_ID, ")
            .Append(" CASE WHEN Z.TOTAL_TP>0 THEN Z.PIECENO+'-TP'+CAST((Z.TOTAL_TP+1) AS VARCHAR) ELSE Z.PIECENO END  AS [Piece No], ")
            .Append(" C.ACCOUNTNAME AS Factory, ")
            .Append(" F.Design_Name AS [Design No], ")
            .Append(" G.SHADE AS [Shade No], ")
            .Append(" I.SELVEDGE_NAME AS Selvedge, ")
            .Append(" B.ACCOUNTNAME AS Process,  ")
            .Append(" (ROUND(Z.FoldFinishMtr,3) -ROUND(Z.DisFinishMtr,3))  AS ORG_BALMTR, ")
            .Append(" (ROUND(Z.GreyThan,3) -ROUND(Z.DispatchThan,3))  AS OrgThan, ")
            '.Append(" CASE WHEN Z.TOTAL_TP>0 THEN Z.PIECENO+'-TP'+CAST((Z.TOTAL_TP+1) AS VARCHAR) ELSE Z.PIECENO END  AS ORG_PIECENO, ")
            .Append(" Z.PIECENO  AS ORG_PIECENO, ")
            .Append(" Z.TOTAL_TP AS PREV_TP_TOTAL,")
            .Append(" 0 AS CURRENT_TP_TOTAL,")
            .Append(" Z.FABRIC_ITEMCODE AS GREY_FABRIC_ITEMCODE,")
            .Append(" (Z.GreyMtr - Z.DispatchGreyMtr)   AS ORG_GMTR, ")
            .Append(" E.MAXSHRINK as MAX_SHRINK_PER,")
            .Append(" Z.FABRIC_DESIGNCODE AS DESIGNCODE,")
            .Append(" Z.FABRIC_SHADECODE AS SHADECODE,")
            .Append(" (Z.CHALLANDATE) AS F_CHALLANDATE,  ")
            .Append(" B.ACCOUNTNAME AS PROCESSNAME, ")
            .Append(" C.ACCOUNTNAME AS FACTORYNAME, ")
            .Append(" D.ACCOUNTNAME AS PARTYNAME, ")
            .Append(" E.ITENNAME AS FABRIC_ITEMNAME, ")
            .Append(" E.WTPERMTR AS AVG_WEIGHT,  ")
            .Append(" E.WTVERIANCE AS AVG_WEIGHT_VARIANCE, ")
            .Append(" F.Design_Name AS F_FABRIC_DESIGN_NO,  ")
            .Append(" G.SHADE AS F_FABRIC_SHADE_NO, ")
            .Append("  H.REMARKNAME AS FINISHREMARK, ")
            .Append(" I.SELVEDGE_NAME, ")
            .Append(" Z.WEIGHT ")
            .Append(" ,Z.PCAVGWT ")
            .Append(" ,Z.SELVCODE ")
            .Append(" ,Z.Process_Beamlotno ")
            .Append(" ,(Z.GreyMtr - Z.DispatchGreyMtr) as FoldMtr ")
            .Append(" ,Z.Sales_Challan_No as GreychallanNo ")
            .Append(" ,(Z.GreyMtr - Z.DispatchGreyMtr) as GreyMtr ") '40
            .Append(" ,ROW_NUMBER() OVER (ORDER BY Z.GREY_DESP_PCS_ID1) AS SRNO  ") '41
            .Append(" ,Z.FD_PD ") '42
            .Append(" ,Z.OLD_TOTAL_TP  ") '43
            .Append(" ,J.fabric_GroupName AS Quality  ") '44
            .Append(" ,Z.Fabric_Design_no AS QUALITYCODE  ") '45
            .Append(" ,Z.PROCESSRATE ")
            .Append(" ,Z.GREY_RATE ")
            .Append(" ,Z.RATEON  ")
            .Append(" ,z.ProcessCode ,Z.GODOWNCODE   ")
            .Append(" FROM ")
            .Append(" ( ")
            .Append(" SELECT A.GREY_DESP_PCS_ID AS GREY_DESP_PCS_ID1, ")
            .Append(" A.PIECENO AS PIECENO,A.CHALLANNO,A.CHALLANDATE, ")
            .Append(" isnull( A.GMTR,0) AS GMTR, ")
            .Append(" isnull( A.GMTR,0) as GreyMtr, ")
            .Append(" isnull( SUM(B.GMTR),0) as DispatchGreyMtr, ")
            .Append(" isnull( A.GMTR ,0) as FoldFinishMtr, ")
            .Append(" isnull( A.PICK ,0) as GreyThan, ")
            .Append(" isnull( SUM(B.DPR_RCPT_MTR),0) as DispatchThan, ")

            .Append(" isnull( SUM(B.PMTR),0) +isnull( SUM(B.shk_mtr),0)  as DisFinishMtr, ")
            .Append(" isnull( A.GMTR,0)-isnull( ROUND(ISNULL(SUM(B.GMTR),0),3),0) AS BALMTR, ")
            .Append(" isnull( A.PICK,0)-isnull( ROUND(ISNULL(SUM(B.DPR_RCPT_MTR),0),3),0) AS BALTHAN, ")
            .Append(" isnull(ROUND(SUM(B.GMTR),3),0) AS USED_GMTR, ")
            .Append(" A.FABRIC_ITEMCODE, ")
            .Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.PROCESSCODE,A.GODOWNCODE, ")
            '.Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.GODOWNCODE, ")
            .Append(" A.FACTORYCODE,A.ACCOUNTCODE,A.FINISH_REMARK_CODE, ")
            .Append(" A.SELVCODE,A.MTR_DESP_TO_PH_BY_GREY_PURCHASE AS WEIGHT,A.PCAVGWT ")
            .Append(" ,A.Process_Beamlotno ")
            .Append(" ,A.Sales_Challan_No ") ' GREY CHALLAN NO
            .Append(" ,0.00    AS TOTAL_TP ")
            .Append(" ,IIF(SUM(Z.TPCOUNT) = 1,0,SUM(Z.TPCOUNT)) AS OLD_TOTAL_TP ")
            .Append(" ,A.FD_PD")
            .Append(" ,A.BEAMNO")
            .Append(" ,A.Fabric_Design_no")
            .Append(" ,a.PROCESSRATE")
            .Append(" ,a.GREY_RATE")
            .Append(" ,ISNULL(a.FABRIC_SHADE_NO,'MTR') AS RATEON")
            .Append(" FROM Trn_Rayon_GreyDesp_Process AS A ")
            .Append(" LEFT JOIN Trn_Rayon_FinishRcpt_Process AS B ")
            .Append(" ON  (A.GREY_DESP_PCS_ID=B.GREY_DESP_PCS_ID  and A.ACCOUNTCODE=B.PROCESSCODE  AND A.PieceNo =B.OP1")
            '.Append(" ON  (A.GREY_DESP_PCS_ID=B.GREY_DESP_PCS_ID and A.ACCOUNTCODE=B.GODOWNCODE  AND A.PieceNo =B.OP1")
            .Append(" AND B.BOOKVNO<>'" & Book_Vno & "' ")
            .Append(" )")
            .Append(" LEFT JOIN ( SELECT  COUNT (GREY_DESP_PCS_ID) AS TPCOUNT,GREY_DESP_PCS_ID FROM Trn_Rayon_GreyDesp_Process WHERE 1=1  GROUP BY GREY_DESP_PCS_ID ")
            .Append(" ) AS Z  ON A.GREY_DESP_PCS_ID = Z.GREY_DESP_PCS_ID ")
            .Append(" WHERE 1=1 ")
            '.Append(_ItemcodeFilter)
            .Append(" AND ( A.AccountCode='" & Process_Code & "' ")
            '.Append(" AND ( A.GODOWNCODE='" & Party_Code & "' ")
            .Append(" AND A.IDP='YES' ) ")
            .Append(" GROUP BY A.GREY_DESP_PCS_ID, A.PIECENO, ")
            .Append(" A.CHALLANNO,A.CHALLANDATE,A.FABRIC_ITEMCODE, ")
            .Append(" A.FABRIC_DESIGNCODE,A.FABRIC_SHADECODE,A.PROCESSCODE,A.GODOWNCODE, ")
            .Append(" A.FACTORYCODE,A.ACCOUNTCODE,A.FINISH_REMARK_CODE, ")
            .Append(" A.SELVCODE,A.MTR_DESP_TO_PH_BY_GREY_PURCHASE,A.PCAVGWT ")
            .Append(" ,A.Process_Beamlotno ")
            .Append(" ,A.GMtr ")
            .Append(" ,A.Sales_Challan_No ")
            .Append(" ,A.GMTR  ")
            .Append(" ,A.FD_PD")
            .Append(" ,A.BEAMNO")
            .Append(" ,A.PICK")
            .Append(" ,A.FABRIC_SHADE_NO")
            .Append(" ,A.Fabric_Design_no")
            .Append(" ,a.PROCESSRATE")
            .Append(" ,a.GREY_RATE")
            .Append(" HAVING A.GMTR-ROUND(ISNULL(SUM(B.GMTR),0),3)>0.00 ")
            .Append(" ) ")
            .Append(" AS Z ")
            .Append(" LEFT JOIN  MstMasterAccount AS B ON Z.PROCESSCODE=B.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MstMasterAccount AS C ON Z.FACTORYCODE=C.ACCOUNTCODE")
            '.Append(" LEFT JOIN  MstMasterAccount AS D ON  Z.ACCOUNTCODE=D.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MstMasterAccount AS D ON  Z.GODOWNCODE=D.ACCOUNTCODE ")
            .Append(" LEFT JOIN  MSTFABRICITEM AS E ON Z.FABRIC_ITEMCODE=E.ID")
            .Append(" LEFT JOIN  Mst_Fabric_Design AS F ON Z.FABRIC_DESIGNCODE=F.Design_code ")
            .Append(" LEFT JOIN  Mst_Fabric_Shade AS G ON Z.FABRIC_SHADECODE=G.ID ")
            .Append(" LEFT JOIN  MSTREMARK AS H ON  Z.FINISH_REMARK_CODE=H.REMARKCODE ")
            .Append(" LEFT JOIN  Mst_selvedge AS I ON Z.SELVCODE=I.ID")
            .Append(" LEFT JOIN  MstFabricGroup AS J ON Z.Fabric_Design_no=J.ID")
            .Append(" WHERE 1=1 ")
            '.Append(" AND (ROUND(Z.GreyThan,3) - ROUND(Z.DispatchThan,3)) > 0 ")
            .Append(" AND (ROUND(Z.FoldFinishMtr,3) -ROUND(Z.DisFinishMtr,3)) > 2.00 ")
            .Append(" ORDER BY Z.CHALLANDATE,Z.CHALLANNO")
        End With
        Return _strQuery.ToString
    End Function
    Private Sub Stk_Calculate_(ByVal _ItemcodeFilter As String)
        If txt_ProcessCode.Text = "" Then Exit Sub
        'If Grd_Stk.Rows > 1 Then Clear_Grid(Grd_Stk, 2)
        Date_Formate1 = txtChallanDate.Text
        Date_Formate_set()


        Dim Book_Code_Filter_String As String = ""
        'If _BookCode = "0001-000000116" Or _BookCode = "0001-000000661" Then
        If _BookCode = "0001-000000900" Then
            Book_Code_Filter_String = " And (B.BOOKCODE='0001-000000135' OR B.BOOKCODE='0001-000000095' OR B.BOOKCODE='0001-000000654') "
            'Book_Code_Filter_String = " And (B.BOOKCODE='0001-000000900' OR B.BOOKCODE='0001-000000901') "
            sqL = Get_Process_Stock_Qry_For_Data_Entry(Book_Code_Filter_String, txt_PartyCode.Text, _BookVNo, Date_1, _ItemcodeFilter)

        Else
            Book_Code_Filter_String = " AND B.BOOKCODE<>'0001-000000135' AND B.BOOKCODE<>'0001-000000095' AND B.BOOKCODE<>'0001-000000654' "
            sqL = Get_Process_Stock_Qry_RCPT_For_Data_Entry(Book_Code_Filter_String, txt_ProcessCode.Text, _BookVNo, Date_1, _ItemcodeFilter)
        End If


        sql_connect_slect()

        Tbl_Stk.Clear()
        Tbl_Stk = DefaltSoftTable.Copy

        GridView1.Columns.Clear()

        If Tbl_Stk.Rows.Count > 0 Then
            GridControl2.DataSource = Tbl_Stk

            GridView1.Appearance.Row.Font = New Font("Tahoma", 8, FontStyle.Bold)
            GridView1.Appearance.HeaderPanel.Font = New Font("Tahoma", 8, FontStyle.Bold)

            GridView1.BestFitColumns()


            Dim repositoryCheckEdit1 As RepositoryItemCheckEdit = TryCast(GridControl1.RepositoryItems.Add("CheckEdit"), RepositoryItemCheckEdit)
            repositoryCheckEdit1.ValueChecked = "True"
            repositoryCheckEdit1.ValueUnchecked = "False"
            GridView1.Columns("TickMark").ColumnEdit = repositoryCheckEdit1
            GridView1.Columns("TickMark").Width = 30


            GridView1.Columns("Final_Grey_ID").Visible = False
            GridView1.Columns("Factory").Visible = False
            GridView1.Columns("Design No").Visible = False
            GridView1.Columns("Shade No").Visible = False
            GridView1.Columns("Selvedge").Visible = False
            GridView1.Columns("Process").Visible = False
            GridView1.Columns("ORG_BALMTR").Visible = False
            GridView1.Columns("ORG_PIECENO").Visible = False
            GridView1.Columns("PREV_TP_TOTAL").Visible = False
            GridView1.Columns("CURRENT_TP_TOTAL").Visible = False
            GridView1.Columns("GREY_FABRIC_ITEMCODE").Visible = False
            GridView1.Columns("ORG_GMTR").Visible = False
            GridView1.Columns("MAX_SHRINK_PER").Visible = False
            GridView1.Columns("DESIGNCODE").Visible = False
            GridView1.Columns("SHADECODE").Visible = False
            GridView1.Columns("F_CHALLANDATE").Visible = False
            GridView1.Columns("PROCESSNAME").Visible = False
            GridView1.Columns("FACTORYNAME").Visible = False
            GridView1.Columns("PARTYNAME").Visible = False
            GridView1.Columns("FABRIC_ITEMNAME").Visible = False
            GridView1.Columns("AVG_WEIGHT").Visible = False
            GridView1.Columns("AVG_WEIGHT_VARIANCE").Visible = False
            GridView1.Columns("F_FABRIC_DESIGN_NO").Visible = False
            GridView1.Columns("F_FABRIC_SHADE_NO").Visible = False
            GridView1.Columns("WEIGHT").Visible = False
            GridView1.Columns("SELVEDGE_NAME").Visible = False
            GridView1.Columns("PCAVGWT").Visible = False
            GridView1.Columns("SELVCODE").Visible = False
            GridView1.Columns("Process_Beamlotno").Visible = False
            GridView1.Columns("FoldMtr").Visible = False
            GridView1.Columns("GreychallanNo").Visible = False
            GridView1.Columns("GreyMtr").Visible = False
            GridView1.Columns("SRNO").Visible = False
            GridView1.Columns("FD_PD").Visible = False
            GridView1.Columns("OLD_TOTAL_TP").Visible = False
            GridView1.Columns("FINISHREMARK").Visible = False
            GridView1.Columns("Piece No").Visible = False
            GridView1.Columns("QUALITYCODE").Visible = False
            GridView1.Columns("OrgThan").Visible = False
            'GridView1.Columns("Party").Visible = False


            GridView1.Columns("Than").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Than", "{0}"))
            GridView1.Columns("Balance Mtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Balance Mtr", "{0}"))


            AlignGroupSummaryInGroupRow_Stock(GridControl2, GridView1)
            GridView1.Focus()
        Else
            'Grd_Stk.Rows = 2
            MsgBox("Grey Stock Not Found In Selected Process House", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            PNL_Stk.Visible = False

            GrdItem.Focus()
            Exit Sub
        End If


        lbl_Seek_Stk.Visible = True
        lbl_Seek_Stk.Text = ""
        lbl_T_Pcs_Stk.Text = ""
        lbl_T_Gmtr_Stk.Text = ""
        LblSelectedPcs.Text = ""



        lbl_Grd_View_Title_Stk.Text = "Due Piece Report : " & txtProcessName.Text
        'lbl_Grd_View_Title_Stk.Text = "Due Piece Report : " & Tbl_Stk.Rows(0)("Party")
    End Sub
    Private Sub Stk_Calculate(ByVal _ItemcodeFilter As String)
        If txt_ProcessCode.Text = "" Then Exit Sub
        'If Grd_Stk.Rows > 1 Then Clear_Grid(Grd_Stk, 2)
        Date_Formate1 = txtChallanDate.Text
        Date_Formate_set()


        Dim Book_Code_Filter_String As String = ""
        'If _BookCode = "0001-000000116" Or _BookCode = "0001-000000661" Then
        If _BookCode = "0001-000000900" Then
            Book_Code_Filter_String = " And (B.BOOKCODE='0001-000000135' OR B.BOOKCODE='0001-000000095' OR B.BOOKCODE='0001-000000654') "
            'Book_Code_Filter_String = " And (B.BOOKCODE='0001-000000900' OR B.BOOKCODE='0001-000000901') "
            sqL = Get_Process_Stock_Qry_For_Data_Entry(Book_Code_Filter_String, txt_PartyCode.Text, _BookVNo, Date_1, _ItemcodeFilter)

        Else
            Book_Code_Filter_String = " AND B.BOOKCODE<>'0001-000000135' AND B.BOOKCODE<>'0001-000000095' AND B.BOOKCODE<>'0001-000000654' "
            sqL = Get_Process_Stock_Qry_RCPT_For_Data_Entry(Book_Code_Filter_String, txt_ProcessCode.Text, _BookVNo, Date_1, _ItemcodeFilter)
        End If


        sql_connect_slect()

        Tbl_Stk.Clear()
        Tbl_Stk = DefaltSoftTable.Copy

        GridView1.Columns.Clear()

        If Tbl_Stk.Rows.Count > 0 Then
            GridControl2.DataSource = Tbl_Stk

            GridView1.Appearance.Row.Font = New Font("Tahoma", 8, FontStyle.Bold)
            GridView1.Appearance.HeaderPanel.Font = New Font("Tahoma", 8, FontStyle.Bold)

            GridView1.BestFitColumns()


            Dim repositoryCheckEdit1 As RepositoryItemCheckEdit = TryCast(GridControl1.RepositoryItems.Add("CheckEdit"), RepositoryItemCheckEdit)
            repositoryCheckEdit1.ValueChecked = "True"
            repositoryCheckEdit1.ValueUnchecked = "False"
            GridView1.Columns("TickMark").ColumnEdit = repositoryCheckEdit1
            GridView1.Columns("TickMark").Width = 30


            GridView1.Columns("Final_Grey_ID").Visible = False
            GridView1.Columns("Factory").Visible = False
            GridView1.Columns("Design No").Visible = False
            GridView1.Columns("Shade No").Visible = False
            GridView1.Columns("Selvedge").Visible = False
            GridView1.Columns("Process").Visible = False
            GridView1.Columns("ORG_BALMTR").Visible = False
            GridView1.Columns("ORG_PIECENO").Visible = False
            GridView1.Columns("PREV_TP_TOTAL").Visible = False
            GridView1.Columns("CURRENT_TP_TOTAL").Visible = False
            GridView1.Columns("GREY_FABRIC_ITEMCODE").Visible = False
            GridView1.Columns("ORG_GMTR").Visible = False
            GridView1.Columns("MAX_SHRINK_PER").Visible = False
            GridView1.Columns("DESIGNCODE").Visible = False
            GridView1.Columns("SHADECODE").Visible = False
            GridView1.Columns("F_CHALLANDATE").Visible = False
            GridView1.Columns("PROCESSNAME").Visible = False
            GridView1.Columns("FACTORYNAME").Visible = False
            GridView1.Columns("PARTYNAME").Visible = False
            GridView1.Columns("FABRIC_ITEMNAME").Visible = False
            GridView1.Columns("AVG_WEIGHT").Visible = False
            GridView1.Columns("AVG_WEIGHT_VARIANCE").Visible = False
            GridView1.Columns("F_FABRIC_DESIGN_NO").Visible = False
            GridView1.Columns("F_FABRIC_SHADE_NO").Visible = False
            GridView1.Columns("WEIGHT").Visible = False
            GridView1.Columns("SELVEDGE_NAME").Visible = False
            GridView1.Columns("PCAVGWT").Visible = False
            GridView1.Columns("SELVCODE").Visible = False
            GridView1.Columns("Process_Beamlotno").Visible = False
            GridView1.Columns("FoldMtr").Visible = False
            GridView1.Columns("GreychallanNo").Visible = False
            GridView1.Columns("GreyMtr").Visible = False
            GridView1.Columns("SRNO").Visible = False
            GridView1.Columns("FD_PD").Visible = False
            GridView1.Columns("OLD_TOTAL_TP").Visible = False
            GridView1.Columns("FINISHREMARK").Visible = False
            GridView1.Columns("Piece No").Visible = False
            GridView1.Columns("QUALITYCODE").Visible = False
            GridView1.Columns("OrgThan").Visible = False
            If txtBookName.Text = "RECIEVED FROM JOB WORK" AndAlso _BookCode = "0001-000000901" Then
                GridView1.Columns("GODOWNCODE").Visible = False
                'GridView1.Columns("Party").Visible = False
            End If

            GridView1.Columns("Than").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Than", "{0}"))
            GridView1.Columns("Balance Mtr").Summary.Add(New GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Balance Mtr", "{0}"))


            AlignGroupSummaryInGroupRow_Stock(GridControl2, GridView1)
            GridView1.Focus()
        Else
            'Grd_Stk.Rows = 2
            MsgBox("Grey Stock Not Found In Selected Process House", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Soft-Tex PRO")
            PNL_Stk.Visible = False

            GrdItem.Focus()
            Exit Sub
        End If


        lbl_Seek_Stk.Visible = True
        lbl_Seek_Stk.Text = ""
        lbl_T_Pcs_Stk.Text = ""
        lbl_T_Gmtr_Stk.Text = ""
        LblSelectedPcs.Text = ""


        If txtBookName.Text = "RECIEVED FROM JOB WORK" AndAlso _BookCode = "0001-000000901" Then
            lbl_Grd_View_Title_Stk.Text = "Due Piece Report : " & txtProcessName.Text
        Else
            lbl_Grd_View_Title_Stk.Text = "Due Piece Report : " & Tbl_Stk.Rows(0)("Party")
        End If

    End Sub
    Public Sub AlignGroupSummaryInGroupRow_Stock(ByVal gridControl As DevExpress.XtraGrid.GridControl, ByVal gridView As DevExpress.XtraGrid.Views.Grid.GridView)
        'gridView.Columns(CStr(("Bale No"))).Group()

        'Enable this option to move group footer summaries to group rows under corresponding column headers
        gridView.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.[True]
        'Create group summary
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Than", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Than")})
        gridView.GroupSummary.Add(New DevExpress.XtraGrid.GridGroupSummaryItem() With {.FieldName = "Balance Mtr", .SummaryType = DevExpress.Data.SummaryItemType.Sum, .ShowInGroupColumnFooter = gridView.Columns("Balance Mtr")})

        gridView.Appearance.GroupRow.BackColor = Color.LightGreen

    End Sub
    Private Sub _displayStkList()

        lbl_Seek_Stk.Text = ""
        LblSelectedPcs.Text = ""
        lblSELPcs.Text = 0
        lblSELMtr.Text = 0


        Dim Total_Rcpt_Gmtr As Double = 0
        Dim Total_Rcpt_Than As Double = 0
        Dim Total_Pcs As Int64 = 0
        Dim Entered_Pcs_No_Of_Tp As Int64 = 0
        Dim Total_Gmtr As Double = 0
        Dim G_Chl_No As String = ""




        Dim rowsToHide As New List(Of Integer)

        AddHandler GridView1.CustomRowFilter, Sub(sender, e)
                                                  e.Visible = True
                                                  e.Handled = False
                                              End Sub
        GridView1.RefreshData()

        For j As Integer = GridView1.RowCount - 1 To 0 Step -1
            Total_Rcpt_Gmtr = 0
            Entered_Pcs_No_Of_Tp = 0
            Total_Rcpt_Than = 0

            For i As Int64 = 1 To GrdItem.Rows - 1
                If Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text) <> 0 Then
                    If GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = GridView1.GetRowCellValue(j, "Final_Grey_ID").ToString Then
                        Total_Rcpt_Gmtr = Total_Rcpt_Gmtr + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text)
                        Total_Rcpt_Than = Total_Rcpt_Than + Val(GrdItem.Cell(i, _DataTableGrid.Columns.IndexOf("DPR_RCPT_MTR") + 1).Text)
                        Entered_Pcs_No_Of_Tp = Entered_Pcs_No_Of_Tp + 1
                    End If
                End If
            Next

            GridView1.SetRowCellValue(j, "CURRENT_TP_TOTAL", Entered_Pcs_No_Of_Tp)

            Dim _blmtr As Double = GridView1.GetRowCellValue(j, "ORG_BALMTR").ToString - Total_Rcpt_Gmtr
            _blmtr = Math.Round(_blmtr, 2)
            Dim _blmtrstring As String = FormatNumber(Val(_blmtr), 2, TriState.True, TriState.False, TriState.True)

            Dim _blThan As Double = GridView1.GetRowCellValue(j, "OrgThan").ToString - Total_Rcpt_Than
            _blThan = Math.Round(_blThan, 2)
            Dim _blThanstring As String = FormatNumber(Val(_blThan), 2, TriState.True, TriState.False, TriState.True)



            GridView1.SetRowCellValue(j, "Balance Mtr", _blmtrstring)
            GridView1.SetRowCellValue(j, "Than", _blThanstring)


            'If Entered_Pcs_No_Of_Tp > 0 Then
            '    If Val(GridView1.GetRowCellValue(j, "PREV_TP_TOTAL")) = 0 And Val(GridView1.GetRowCellValue(j, "CURRENT_TP_TOTAL")) = 1 Then
            '        Dim _getPieceNo As String = GridView1.GetRowCellValue(j, "ORG_PIECENO") & "-TP" & (Entered_Pcs_No_Of_Tp + 1).ToString
            '        GridView1.SetRowCellValue(j, "Piece No", _getPieceNo)
            '    Else
            '        'Dim _getPieceNo As String = Mid(GridView1.GetRowCellValue(j, "Piece No").ToString, 1, Len(GridView1.GetRowCellValue(j, "Piece No").ToString) - 1) & (Val(Mid(GridView1.GetRowCellValue(j, "Piece No").ToString, Len(GridView1.GetRowCellValue(j, "Piece No").ToString), 1)) + 1).ToString
            '        'GridView1.SetRowCellValue(j, "Piece No", _getPieceNo)
            '    End If
            'Else
            Dim _getPieceNo As String = GridView1.GetRowCellValue(j, "ORG_PIECENO")
            '    GridView1.SetRowCellValue(j, "Piece No", _getPieceNo)
            'End If



            ' Get the value from the "Balance Mtr" column
            Dim value As Double = Convert.ToDouble(GridView1.GetRowCellValue(j, "Balance Mtr"))
            If value = 0 Then
                rowsToHide.Add(j) ' Add the row index to the set
            End If
        Next



        AddHandler GridView1.CustomRowFilter, Sub(sender, e)
                                                  If rowsToHide.Contains(e.ListSourceRow) Then
                                                      e.Visible = False
                                                      e.Handled = True
                                                  End If
                                              End Sub
        If GridView1.RowCount > 0 Then
            GridView1.RefreshData()
            PNL_Stk.Visible = True
            PNL_Stk.BringToFront()
            GridView1.Focus()
        Else
            PNL_Stk.Visible = False
            GrdItem.Focus()
        End If

    End Sub
    Private Sub GridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles GridView1.KeyDown
        If e.KeyCode = Keys.Space Then
            If GridView1.GetFocusedRowCellValue("TickMark") = "" Then
                GridView1.SetRowCellValue(GridView1.FocusedRowHandle, "TickMark", "True")
            ElseIf GridView1.GetFocusedRowCellValue("TickMark") = "True" Then
                GridView1.SetRowCellValue(GridView1.FocusedRowHandle, "TickMark", "False")
                GridView1.ActiveFilter.Clear()
            ElseIf GridView1.GetFocusedRowCellValue("TickMark") = "False" Then
                GridView1.SetRowCellValue(GridView1.FocusedRowHandle, "TickMark", "True")
                GridView1.ActiveFilter.Clear()
            End If


            If GridView1.GetFocusedRowCellValue("TickMark") = "False" Then
                lblSELPcs.Text = Val(lblSELPcs.Text) + Val(GridView1.GetFocusedRowCellValue("Than"))
                lblSELMtr.Text = Val(lblSELMtr.Text) + Val(GridView1.GetFocusedRowCellValue("Balance Mtr"))
            ElseIf GridView1.GetFocusedRowCellValue("TickMark") = "True" Then
                lblSELPcs.Text = Val(lblSELPcs.Text) - Val(GridView1.GetFocusedRowCellValue("Than"))
                lblSELMtr.Text = Val(lblSELMtr.Text) - Val(GridView1.GetFocusedRowCellValue("Balance Mtr"))
            End If

            LblSelectedPcs.Text = "Total " & lblSELPcs.Text & " Than " & lblSELMtr.Text & " Mtrs Seleted"


        ElseIf e.KeyCode = Keys.F12 Then
            GridView1.ActiveFilter.Clear()
            _InsertStockRowInGrid()
            PNL_Stk.Visible = False
            GrdItem.Focus()
            GrdItem.Select()
        End If
    End Sub
    Private Sub _InsertStockRowInGrid()
        Try
            Dim ROWNO As Int64 = GrdItem.ActiveCell.Row
            Dim _RunBaleNo As Double = Val(GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("OP4") + 1).Text) + 1
            Dim _RunShadeNo As String = GrdItem.Cell(GrdItem.ActiveCell.Row - 1, _DataTableGrid.Columns.IndexOf("OP8") + 1).Text
            Dim _RunShrinkBy As String = GrdItem.Cell(GrdItem.ActiveCell.Row - 1, _DataTableGrid.Columns.IndexOf("Process_OT4") + 1).Text

            For i As Int64 = 0 To GridView1.RowCount - 1
                If GridView1.GetRowCellValue(i, "TickMark").ToString = True Then
                    GrdItem.Rows = GrdItem.Rows + 1

                    If GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP8") + 1).Text.Trim = "" AndAlso _RunShadeNo <> "Shade" Then
                        GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP8") + 1).Text = _RunShadeNo
                        GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("Process_OT4") + 1).Text = _RunShrinkBy
                        GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("Grey_Fold_Pcs_ID") + 1).Text = "MTR"
                    End If

                    GrdItem.Cell(ROWNO + 1, _DataTableGrid.Columns.IndexOf("OP4") + 1).Text = _RunBaleNo

                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("PROC_BEAMNO") + 1).Text = GridView1.GetRowCellValue(i, "LotNo").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP6") + 1).Text = GridView1.GetRowCellValue(i, "Chl-No").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP7") + 1).Text = GridView1.GetRowCellValue(i, "Chl-Date").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("GREY_DESP_PCS_ID") + 1).Text = GridView1.GetRowCellValue(i, "Final_Grey_ID").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("PIECENO") + 1).Text = GridView1.GetRowCellValue(i, "Piece No").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("GMTR") + 1).Text = GridView1.GetRowCellValue(i, "GreyMtr").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("Grey_Return_Mtr") + 1).Text = GridView1.GetRowCellValue(i, "GreyMtr").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP17") + 1).Text = GridView1.GetRowCellValue(i, "GreyMtr").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMNAME") + 1).Text = GridView1.GetRowCellValue(i, "PartyMarka").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("FABRIC_ITEMCODE") + 1).Text = GridView1.GetRowCellValue(i, "GREY_FABRIC_ITEMCODE").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("ORG_GMTR") + 1).Text = GridView1.GetRowCellValue(i, "ORG_GMTR").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("MAX_SHRINK_PER") + 1).Text = GridView1.GetRowCellValue(i, "MAX_SHRINK_PER").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("LRNO") + 1).Text = GridView1.GetRowCellValue(i, "SELVCODE").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("WEIGHT") + 1).Text = GridView1.GetRowCellValue(i, "WEIGHT").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("Debit_Note_Mtr") + 1).Text = GridView1.GetRowCellValue(i, "PCAVGWT").ToString
                    If txtBookName.Text = "RECIEVED FROM JOB WORK" AndAlso _BookCode = "0001-000000901" Then
                        GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("GodownName") + 1).Text = GridView1.GetRowCellValue(i, "Party").ToString
                        GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1).Text = GridView1.GetRowCellValue(i, "GODOWNCODE").ToString
                    End If
                    'GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("GODOWNCODE") + 1).Text = "0000-000000001"
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP1") + 1).Text = GridView1.GetRowCellValue(i, "ORG_PIECENO").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP2") + 1).Text = GridView1.GetRowCellValue(i, "SRNO").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("EWAYBILLNO") + 1).Text = GridView1.GetRowCellValue(i, "FD_PD").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("DPR_RCPT_MTR") + 1).Text = GridView1.GetRowCellValue(i, "Than").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP18") + 1).Text = GridView1.GetRowCellValue(i, "OrgThan").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP3") + 1).Text = "NO"
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("FABRIC_DESIGNCODE") + 1).Text = "0000-000000001"
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("FABRIC_SHADECODE") + 1).Text = "0000-000000001"
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("QUALITYNAME") + 1).Text = GridView1.GetRowCellValue(i, "Quality").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("ProcessCode_Transfer") + 1).Text = GridView1.GetRowCellValue(i, "QUALITYCODE").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP11") + 1).Text = GridView1.GetRowCellValue(i, "GreyMtr").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("PMTR") + 1).Text = GridView1.GetRowCellValue(i, "GreyMtr").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("Grey_Transfer_Rcpt_Mtr") + 1).Text = GridView1.GetRowCellValue(i, "GreyMtr").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP15") + 1).Text = GridView1.GetRowCellValue(i, "GREY_RATE").ToString
                    GrdItem.Cell(ROWNO, _DataTableGrid.Columns.IndexOf("OP16") + 1).Text = GridView1.GetRowCellValue(i, "PROCESSRATE").ToString

                    ROWNO = ROWNO + 1
                    _RunBaleNo += 1
                End If

                GridView1.SetRowCellValue(i, "TickMark", "False")
            Next
            Total_For_Grid_Item_Fields()

        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub


    Private Sub txtProcessName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProcessName.LostFocus
        If _FrmLoad = True Then Exit Sub
        If PNL_Stk.Visible = True Then Exit Sub

    End Sub
    Private Sub GrdItem_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles GrdItem.MouseClick
        If PNL_Stk.Visible = True Then
            PNL_Stk.Visible = False
            'Grd_Stk.Focus()
            'Grd_Stk.Select()
            SendKeys.Send("{tab}")
            SendKeys.Send("{f1}")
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


    Private Sub Txt_TransportName_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_TransportName.KeyDown
        If e.KeyCode = Keys.Enter Then
            'Party_selection.txtSearch.Text = Txt_TransportName.Text
            'obj_Party_Selection.SINGLE_TRANSPORT_SELECTION()
            'If MULTY_SELECTION_COLOUM_3_DATA > "" Then
            '    Txt_TransportName.Text = MULTY_SELECTION_COLOUM_1_DATA
            '    txt_TransportCode.Text = MULTY_SELECTION_COLOUM_3_DATA
            'End If
            Dim _FilterAccountcode As String = ""
            Dim _LoadQuery = NewSelectionList.SINGLE_TRANSPORT_SELECTION(_FilterAccountcode)
            Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), Txt_TransportName.Text, "SINGLE")
            If selected IsNot Nothing Then
                If selected.ContainsKey("ACCOUNTCODE") Then txt_TransportCode.Text = selected("ACCOUNTCODE").ToString()
                If selected.ContainsKey("TransportName") Then Txt_TransportName.Text = selected("TransportName").ToString()
            End If
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub GridControl1_KeyDown(sender As Object, e As KeyEventArgs) Handles GridControl1.KeyDown
        If e.KeyCode = Keys.Escape Then Exit Sub

        If e.KeyCode = Keys.Enter Then
            Dim _ActBookvno As String = FirstStage.GetRowCellValue(FirstStage.FocusedRowHandle, "BOOKVNO").ToString()
            txtEntryNo.Text = FirstStage.GetRowCellValue(FirstStage.FocusedRowHandle, "Entry No").ToString()

            If _ActBookvno <> "" Then
                PNL_View.Visible = False
                ENTRY_MODE = "EDIT"
                Last_Focused_Btn = "EDIT"
                txtBookName.Visible = True

                Modify_From_View = True
                Call Validate_Entry_No(_ActBookvno, Org_Finish_Rcpt_Tbl_Name)

                Txt_TransportName.Focus()
                Txt_TransportName.Select()
                Exit Sub
            End If

        End If
    End Sub

    Private Sub BtnPrintStock_Click(sender As Object, e As EventArgs) Handles BtnPrintStock.Click
        Dim _RptTiltle = "Rayon Transfer To Process Report " & txtProcessName.Text
        _DevExpressPrintPrivew(_RptTiltle, GridView1)
    End Sub

    Private Sub BtnExpoStock_Click(sender As Object, e As EventArgs) Handles BtnExpoStock.Click
        _DevExpressExcelExport(GridControl2)
    End Sub
#End Region

End Class