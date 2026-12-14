
Imports System.Text

Module GetMasterDataJoinInMaster
    Public Class JoinResult
        Public Property LeftJoin As String
        Public Property JoinHeader As String
        Public Property MasterList As List(Of String) ' 👈 NEW

    End Class
    Public Property masterListcode1 As New List(Of Tuple(Of String, String, String))
    Public Property masterListcode2 As New List(Of Tuple(Of String, String, String))
    Public Property masterListcode3 As New List(Of Tuple(Of String, String, String))
    Public Property masterListcode4 As New List(Of Tuple(Of String, String, String))
    Public Property masterListcode5 As New List(Of Tuple(Of String, String, String))
    Public _UniqueValues As New List(Of Tuple(Of String, String, String))
    Public _DataTableGrid1 As New DataTable
    Public _DataTableGrid2 As New DataTable
    Public _DataTableGrid3 As New DataTable
    Public _DataTableGrid4 As New DataTable
    Public _DataTableGrid5 As New DataTable
    Public Function GetAccountMaster(_DatabaseHeaderName As String, _OppositCode As String, _SelectionMastrName As String) As JoinResult
        Dim result As New JoinResult()
        ' Master list help page par load niche wali list se hota h
        If _SelectionMastrName = "GET_LIST" Then
            result.MasterList = New List(Of String) From {
            "ACCOUNT MASTER",
            "AGENT MASTER",
            "CITY MASTER",
            "STATE MASTER",
            "FABRIC ITEM MASTER",
            "FABRIC DESIGN MASTER",
            "FABRIC SHADE MASTER",
            "FABRIC SELVEDGE MASTER",
            "YARN TYPE MASTER",
            "YARN SHADE COUNT MASTER",
            "GENRAL ITEM MASTER",
            "SUBITEM MASTER",
            "SIZE MASTER",
            "COLOR MASTER",
            "REMARK MASTER",
            "PROCESS MASTER",
            "CUT MASTER",
            "DEPARTMENT MASTER",
            "POST MASTER",
            "EMPLOYEE MASTER",
            "FABRIC GROUP MASTER",
            "GODOWN MASTER",
            "GRADER MASTER",
            "INSURANCE MASTER",
            "LOOMNO MASTER",
            "SALESMAN MASTER",
            "TRANSPORT MASTER",
            "BOOK MASTER",
            "BRAND MASTER",
            "AC OF MASTER",
            "FINANCE GROUP MASTER",
            "UNIT MASTER",
            "LOCATION MASTER",
            "YARN SHADE MASTER",
            "GENRAL ITEM GROUP MASTER",
            "LOOM TYPE MASTER",
            "NARATION MASTER",
            "MILL SHADE MASTER",
            "FINANCE SCHEDULE MASTER",
            "FABRIC HEAD MASTER",
            "WEAVER TYPE MASTER",
            "INSURANCE COMPANY MASTER"
        }
            Return result
        End If
        'Z1....27 use
        If _SelectionMastrName = "ACCOUNT MASTER" Then
            result.JoinHeader = ",Z4.Accountname as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstMasterAccount as Z4 ON A." & _OppositCode & " = Z4.ACCOUNTCODE"
        ElseIf _SelectionMastrName = "AGENT MASTER" Then
            result.JoinHeader = ",Z5.Accountname as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstMasterAccount As Z5 ON A." & _OppositCode & " = Z5.ACCOUNTCODE"
        ElseIf _SelectionMastrName = "CITY MASTER" Then
            result.JoinHeader = ",Z6.Cityname as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstCity as Z6 ON A." & _OppositCode & " = Z6.citycode"
        ElseIf _SelectionMastrName = "STATE MASTER" Then
            result.JoinHeader = ",Z7.StateName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstState as Z7 ON A." & _OppositCode & " = Z7.STATEID"
        ElseIf _SelectionMastrName = "FABRIC ITEM MASTER" Then
            result.JoinHeader = ",Z8.ITENNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstFabricItem as Z8 ON A." & _OppositCode & " = Z8.ID"
        ElseIf _SelectionMastrName = "FABRIC DESIGN MASTER" Then
            result.JoinHeader = ",Z9.Design_Name as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN Mst_Fabric_Design as Z9 ON A." & _OppositCode & " = Z9.Design_code"
        ElseIf _SelectionMastrName = "FABRIC SHADE MASTER" Then
            result.JoinHeader = ",Z10.SHADE as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN Mst_Fabric_Shade as Z10 ON A." & _OppositCode & " = Z10.Id"
        ElseIf _SelectionMastrName = "FABRIC SELVEDGE MASTER" Then
            result.JoinHeader = ",Z11.SELVEDGE_NAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN Mst_selvedge as Z11 ON A." & _OppositCode & " = Z11.Id"
        ElseIf _SelectionMastrName = "YARN TYPE MASTER" Then
            result.JoinHeader = ",Z12.YarnTypeName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstYarnType as Z12 ON A." & _OppositCode & " = Z12.YarnTypeCode"
        ElseIf _SelectionMastrName = "YARN SHADE COUNT MASTER" Then
            result.JoinHeader = ",Z13.CountName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstYarnCount as Z13 ON A." & _OppositCode & " = Z13.CountCode"
        ElseIf _SelectionMastrName = "BRAND MASTER" Then
            result.JoinHeader = ",Z14.TYPE_NAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstStoreItemType as Z14 ON A." & _OppositCode & " = Z14.TYPE_ID"
        ElseIf _SelectionMastrName = "AC OF MASTER" Then
            result.JoinHeader = ",Z15.AC_NAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN Mst_Acof_Supply as Z15 ON A." & _OppositCode & " = Z15.ID"
        ElseIf _SelectionMastrName = "FINANCE GROUP MASTER" Then
            result.JoinHeader = ",Z16.GROUPNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstFinGroup as Z16 ON A." & _OppositCode & " = Z16.GROUPCODE"
        ElseIf _SelectionMastrName = "UNIT MASTER" Then
            result.JoinHeader = ",Z17.ToUnit as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstUnitMaster as Z17 ON A." & _OppositCode & " = Z17.UnitID"
        ElseIf _SelectionMastrName = "RACK MASTER" Then
            result.JoinHeader = ",Z18.Location as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstLocation as Z18 ON A." & _OppositCode & " = Z18.locationCode"
        ElseIf _SelectionMastrName = "YARN SHADE MASTER" Then
            result.JoinHeader = ",Z19.YARN_SHADE_NAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstYarnItemShade as Z19 ON A." & _OppositCode & " = Z19.ID"
        ElseIf _SelectionMastrName = "GENRAL ITEM GROUP MASTER" Then
            result.JoinHeader = ",Z20.GroupName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstStoreItemGroup as Z20 ON A." & _OppositCode & " = Z20.GroupCode"
        ElseIf _SelectionMastrName = "LOOM TYPE MASTER" Then
            result.JoinHeader = ",Z21.LOOM_TYPE as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstLoomType as Z21 ON A." & _OppositCode & " = Z21.ID"
        ElseIf _SelectionMastrName = "NARATION MASTER" Then
            result.JoinHeader = ",Z22.Narration as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstNarration as Z22 ON A." & _OppositCode & " = Z22.NarrCode"
        ElseIf _SelectionMastrName = "MILL SHADE MASTER" Then
            result.JoinHeader = ",Z23.MILLNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstMillShade as Z23 ON A." & _OppositCode & " = Z23.SHADECODE"
        ElseIf _SelectionMastrName = "FINANCE SCHEDULE MASTER" Then
            result.JoinHeader = ",Z24.ScheduleName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstFinSchedule as Z24 ON A." & _OppositCode & " = Z24.ID"
        ElseIf _SelectionMastrName = "FABRIC HEAD MASTER" Then
            result.JoinHeader = ",Z25.FABRICHEAD as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstFabricHead as Z25 ON A." & _OppositCode & " = Z25.ID"
        ElseIf _SelectionMastrName = "WEAVER TYPE MASTER" Then
            result.JoinHeader = ",Z26.WeaveTypename as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstWeaveType as Z26 ON A." & _OppositCode & " = Z26.WeaveTypecode"
        ElseIf _SelectionMastrName = "INSURANCE COMPANY MASTER" Then
            result.JoinHeader = ",Z27.COMPANYNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstInsuranceCompany as Z27 ON A." & _OppositCode & " = Z27.ID"
        ElseIf _SelectionMastrName = "GENRAL ITEM MASTER" Then
            result.JoinHeader = ",L.ItemName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstStoreItem as L ON A." & _OppositCode & " = L.ItemCode"
        ElseIf _SelectionMastrName = "SUBITEM MASTER" Then
            result.JoinHeader = ",M.SUBITEMNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstStoreSubItem as M ON A." & _OppositCode & " = M.subItemCode"
        ElseIf _SelectionMastrName = "SIZE MASTER" Then
            result.JoinHeader = ",N.SizeName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstSize as N ON A." & _OppositCode & " = N.SizeCode"
        ElseIf _SelectionMastrName = "COLOR MASTER" Then
            result.JoinHeader = ",O.ColorName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstColor as O ON A." & _OppositCode & " = O.ColorCode"
        ElseIf _SelectionMastrName = "REMARK MASTER" Then
            result.JoinHeader = ",P.RemarkName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstRemark as P ON A." & _OppositCode & " = P.RemarkCode"
        ElseIf _SelectionMastrName = "PROCESS MASTER" Then
            result.JoinHeader = ",Q.ACCOUNTNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstMasterAccount as Q ON A." & _OppositCode & " = Q.ACCOUNTCODE"
        ElseIf _SelectionMastrName = "CUT MASTER" Then
            result.JoinHeader = ",R.CUTNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstCutMaster as R ON A." & _OppositCode & " = R.ID"
        ElseIf _SelectionMastrName = "DEPARTMENT MASTER" Then
            result.JoinHeader = ",S.Departmentname as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstDepartment as S ON A." & _OppositCode & " = S.Departmentcode"
        ElseIf _SelectionMastrName = "POST MASTER" Then
            result.JoinHeader = ",T.POSTNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MSTPOST as T ON A." & _OppositCode & " = T.POSTCODE"
        ElseIf _SelectionMastrName = "EMPLOYEE MASTER" Then
            result.JoinHeader = ",U.EMPNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstEmployee as U ON A." & _OppositCode & " = U.EMPCODE"
        ElseIf _SelectionMastrName = "FABRIC GROUP MASTER" Then
            result.JoinHeader = ",V.fabric_GroupName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstFabricGroup as V ON A." & _OppositCode & " = V.ID"
        ElseIf _SelectionMastrName = "GODOWN MASTER" Then
            result.JoinHeader = ",W.GodownName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstGodown as W ON A." & _OppositCode & " = W.GodownCode"
        ElseIf _SelectionMastrName = "GRADER MASTER" Then
            result.JoinHeader = ",X.GraderName as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstGrader as X ON A." & _OppositCode & " = X.GraderCode"
        ElseIf _SelectionMastrName = "INSURANCE MASTER" Then
            result.JoinHeader = ",Y.COMPANYNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstInsuranceCompany as Y ON A." & _OppositCode & " = Y.ID"
        ElseIf _SelectionMastrName = "LOOMNO MASTER" Then
            result.JoinHeader = ",Z.LOOMNO as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MSTLOOMNO as Z ON A." & _OppositCode & " = Z.LoomNoCode"
        ElseIf _SelectionMastrName = "SALESMAN MASTER" Then
            result.JoinHeader = ",Z1.salesmanname as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstSalesMan as Z1 ON A." & _OppositCode & " = Z1.salesmancode"
        ElseIf _SelectionMastrName = "TRANSPORT MASTER" Then
            result.JoinHeader = ",Z2.TRANSPORTNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstTransport as Z2 ON A." & _OppositCode & " = Z2.ID"
        ElseIf _SelectionMastrName = "BOOK MASTER" Then
            result.JoinHeader = ",Z3.BOOKNAME as [" & _DatabaseHeaderName & "]"
            result.LeftJoin = " LEFT JOIN MstBook as Z3 ON A." & _OppositCode & " = Z3.BookCode"
        End If
        Return result
    End Function
    Public Sub HandleMultipleMasterSelection(ByVal masterName As String, ByVal listtype As String)
        Dim ExtracolumnsToHide = {""}
        Select Case masterName
            Case "ACCOUNT MASTER"
                Dim _LoadQuery = NewSelectionList.MstMasterAccount_Select("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim list = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In list
                        If dict.ContainsKey("AccountName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("AccountName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "AGENT MASTER"
                Dim _LoadQuery = NewSelectionList.Bill_Agent_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim list = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In list
                        If dict.ContainsKey("AgentName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("AgentName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "CITY MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_City_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim list = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In list
                        If dict.ContainsKey("cityname") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("cityname").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "STATE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_State_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim list = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In list
                        If dict.ContainsKey("StateName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("StateName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FABRIC ITEM MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_ITEM_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("ITENNAME") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("ITENNAME").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FABRIC DESIGN MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_DESIGN_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("DesignName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("DesignName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FABRIC SHADE MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_SHADE_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("ShadeName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("ShadeName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FABRIC SELVEDGE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Selvedge_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("SelvedgeName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("SelvedgeName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "YARN TYPE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Yarn_Type_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("YarnType") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("YarnType").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "YARN SHADE COUNT MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_YarnItem_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("CountName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("CountName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "GENRAL ITEM MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_storeItem_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("ItemName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("ItemName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "SUBITEM MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_store_Sub_Item_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("SubItemName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("SubItemName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "SIZE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_size_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("SizeName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("SizeName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "COLOR MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Color_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("ColorName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("ColorName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "REMARK MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Remark_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Remark") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Remark").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "PROCESS MASTER"
                Dim _LoadQuery = NewSelectionList.Single_process_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("ACCOUNTNAME") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("ACCOUNTNAME").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "CUT MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Cut_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("CUTNAME") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("CUTNAME").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "DEPARTMENT MASTER"
                Dim _LoadQuery = NewSelectionList.Single_STORE_DEPARTMENT_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("DepName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("DepName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "POST MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_POST_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Post") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Post").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "EMPLOYEE MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Employee_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("EmployeeName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("EmployeeName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FABRIC GROUP MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Fabric_Item_Group_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("GroupName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("GroupName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "GODOWN MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Godown_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("GodownName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("GodownName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "GRADER MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_GRADER_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("GraderName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("GraderName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "INSURANCE MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_INSURANCE_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("COMPANYNAME") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("COMPANYNAME").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "LOOMNO MASTER"
                Dim _LoadQuery = NewSelectionList.Single_LoomNo_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("LoomNo") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("LoomNo").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "SALESMAN MASTER"
                Dim _LoadQuery = NewSelectionList.Single_SalesMan_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Saleman") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Saleman").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "TRANSPORT MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_TRANSPORT_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("TransportName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("TransportName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "BOOK MASTER"
                Dim _LoadQuery = NewSelectionList.MstBookSelection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("BookName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("BookName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "BRAND MASTER"
                Dim _LoadQuery = NewSelectionList.MstStoreItemType("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Company") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Company").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "AC OF MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_ACC_OF_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("A/C Of") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("A/C Of").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FINANCE GROUP MASTER"
                Dim _LoadQuery = NewSelectionList.Finance_Group_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Group Name") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Group Name").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "UNIT MASTER"
                Dim _LoadQuery = NewSelectionList.Unit_Master_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Unit Type") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Unit Type").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "LOCATION MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Location("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Location") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Location").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "YARN SHADE MASTER"
                Dim _LoadQuery = NewSelectionList.Yarn_Shade_selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Yarn Shade") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Yarn Shade").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "GENRAL ITEM GROUP MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_StoreItemGroup_SELECTION("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("GroupName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("GroupName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "LOOM TYPE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_LoomType_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Loom Type") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Loom Type").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "NARATION MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Voucher_Narration("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Narration") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Narration").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "MILL SHADE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_MillShade_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("MILLNAME") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("MILLNAME").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FINANCE SCHEDULE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Finance_Schedule_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("ScheduleName") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("ScheduleName").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "FABRIC HEAD MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Fabric_Head_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Fabric Head Name") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Fabric Head Name").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "WEAVER TYPE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Weaver_Name_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Weaver Name") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Weaver Name").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
            Case "INSURANCE COMPANY MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Insurance_Company_Selection("")
                Dim SelectedaccountCode As New List(Of String)
                Dim selected = MultyAccountSelectionForm(_LoadQuery, GetType(Store_Item), "", "MULTY", SelectedaccountCode, ExtracolumnsToHide)
                If selected IsNot Nothing Then
                    Dim List = CType(selected, List(Of Dictionary(Of String, Object)))
                    For Each dict In List
                        If dict.ContainsKey("Company Name") AndAlso dict.ContainsKey("ACCOUNTCODE") Then
                            AddToMasterList(dict("Company Name").ToString(), dict("ACCOUNTCODE").ToString(), masterName)
                        End If
                    Next
                End If
        End Select
    End Sub
    Public Sub AddToMasterList(name As String, code As String, masterName As String)
        masterListcode1.Add(New Tuple(Of String, String, String)(code, name, masterName))
        masterListcode2.Add(New Tuple(Of String, String, String)(code, name, masterName))
        masterListcode3.Add(New Tuple(Of String, String, String)(code, name, masterName))
        masterListcode4.Add(New Tuple(Of String, String, String)(code, name, masterName))
        masterListcode5.Add(New Tuple(Of String, String, String)(code, name, masterName))
    End Sub

    Public Sub HandleMasterSelection(ByVal masterName As String, ByVal activeColName As String, ByVal offMasterCode As String, ByVal CntrlName As Control, ByVal ActivetextName As String, ByVal listtype As String, ByVal _BookmasterFilter As String, ByVal _MainColumTbl As DataTable, ByVal _GetFormMode As String, ByRef _MaxEntrytxt As Control, ByVal FormNameCurrent As Form)
        Select Case masterName
            Case "ACCOUNT MASTER"
                Dim _LoadQuery = NewSelectionList.MstMasterAccount_Select("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("AccountName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("AccountName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "AGENT MASTER"
                Dim _LoadQuery = NewSelectionList.Bill_Agent_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("AgentName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("AgentName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "CITY MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_City_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("cityname") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("cityname").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "STATE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_State_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("StateName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("StateName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FABRIC ITEM MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_ITEM_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ITENNAME") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("ITENNAME").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FABRIC DESIGN MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_DESIGN_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("DesignName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("DesignName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FABRIC SHADE MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_SHADE_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ShadeName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("ShadeName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FABRIC SELVEDGE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Selvedge_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("SelvedgeName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("SelvedgeName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "YARN TYPE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Yarn_Type_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("YarnType") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("YarnType").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "YARN SHADE COUNT MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_YarnItem_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("CountName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("CountName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "GENRAL ITEM MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_storeItem_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ItemName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("ItemName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "SUBITEM MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_store_Sub_Item_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("SubItemName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("SubItemName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "SIZE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_size_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("SizeName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("SizeName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "COLOR MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Color_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ColorName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("ColorName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "REMARK MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Remark_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Remark") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Remark").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "PROCESS MASTER"
                Dim _LoadQuery = NewSelectionList.Single_process_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ACCOUNTNAME") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("ACCOUNTNAME").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "CUT MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Cut_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("CUTNAME") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("CUTNAME").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "DEPARTMENT MASTER"
                Dim _LoadQuery = NewSelectionList.Single_STORE_DEPARTMENT_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("DepName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("DepName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "POST MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_POST_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Post") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Post").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "EMPLOYEE MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Employee_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("EmployeeName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("EmployeeName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FABRIC GROUP MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Fabric_Item_Group_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("GroupName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("GroupName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "GODOWN MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Godown_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("GodownName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("GodownName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "GRADER MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_GRADER_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("GraderName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("GraderName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "INSURANCE MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_INSURANCE_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("COMPANYNAME") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("COMPANYNAME").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "LOOMNO MASTER"
                Dim _LoadQuery = NewSelectionList.Single_LoomNo_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("LoomNo") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("LoomNo").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "SALESMAN MASTER"
                Dim _LoadQuery = NewSelectionList.Single_SalesMan_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Saleman") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Saleman").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "TRANSPORT MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_TRANSPORT_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("TransportName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("TransportName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "BOOK MASTER"
                Dim _LoadQuery = NewSelectionList.MstBookSelection(_BookmasterFilter)
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("BookName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("BookName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                        Dim currentForm As MainFormRead = TryCast(FormNameCurrent, MainFormRead)
                        If currentForm IsNot Nothing Then
                            Dim selectedBookCode As String = selected("ACCOUNTCODE").ToString()
                            Dim selectedBookName As String = selected("BookName").ToString()
                            Dim maxEntryTextBox As TextBox = TryCast(_MaxEntrytxt, TextBox)
                            If selectedBookName = "UNIT - I" Then
                                'currentForm._GetMaxEntryNo(selectedBookCode, _MainColumTbl, _GetFormMode, maxEntryTextBox, currentForm)
                            ElseIf selectedBookName <> "UNIT - I" Then
                                currentForm._GetMaxEntryNo(selectedBookCode, _MainColumTbl, _GetFormMode, maxEntryTextBox, currentForm)
                            Else
                                currentForm._GetMaxEntryNo(selectedBookCode, _MainColumTbl, _GetFormMode, maxEntryTextBox, currentForm)
                            End If
                        End If
                    End If
                End If
            Case "BRAND MASTER"
                Dim _LoadQuery = NewSelectionList.MstStoreItemType("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Company") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Company").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "AC OF MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_ACC_OF_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("A/C Of") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("A/C Of").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FINANCE GROUP MASTER"
                Dim _LoadQuery = NewSelectionList.Finance_Group_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Group Name") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Group Name").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "UNIT MASTER"
                Dim _LoadQuery = NewSelectionList.Unit_Master_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Unit Type") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Unit Type").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "LOCATION MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Location("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Location") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Location").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "YARN SHADE MASTER"
                Dim _LoadQuery = NewSelectionList.Yarn_Shade_selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Yarn Shade") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Yarn Shade").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "GENRAL ITEM GROUP MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_StoreItemGroup_SELECTION("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("GroupName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("GroupName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "LOOM TYPE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_LoomType_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Loom Type") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Loom Type").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "NARATION MASTER"
                Dim _LoadQuery = NewSelectionList.SINGLE_Voucher_Narration("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Narration") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Narration").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "MILL SHADE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_MillShade_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("MILLNAME") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("MILLNAME").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FINANCE SCHEDULE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Finance_Schedule_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("ScheduleName") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("ScheduleName").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "FABRIC HEAD MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Fabric_Head_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Fabric Head Name") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Fabric Head Name").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "WEAVER TYPE MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Weaver_Name_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Weaver Name") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Weaver Name").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
            Case "INSURANCE COMPANY MASTER"
                Dim _LoadQuery = NewSelectionList.Single_Insurance_Company_Selection("")
                Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), ActivetextName, listtype)
                If selected IsNot Nothing Then
                    If selected.ContainsKey("Company Name") AndAlso selected.ContainsKey("ACCOUNTCODE") Then
                        SetGridValue(selected("Company Name").ToString(), selected("ACCOUNTCODE").ToString(), activeColName, offMasterCode, CntrlName)
                    End If
                End If
        End Select
    End Sub
    Public Sub SetGridValue(ByVal displayValue As String, ByVal codeValue As String, ByVal activeColName As String, ByVal offMasterCode As String, ByVal ctrl As Control)
        If ctrl IsNot Nothing Then
            If TypeOf ctrl Is TextBox Then
                Dim txt As TextBox = DirectCast(ctrl, TextBox)
                txt.Text = displayValue
                txt.ReadOnly = True
                Dim existingItem = _UniqueValues.FirstOrDefault(Function(x) String.Equals(x.Item1, ctrl.Name, StringComparison.OrdinalIgnoreCase))
                If existingItem Is Nothing Then
                    _UniqueValues.Add(Tuple.Create(ctrl.Name, offMasterCode, codeValue))
                Else
                    ' 🔹 Agar value update karni ho to replace karo
                    _UniqueValues.Remove(existingItem)
                    _UniqueValues.Add(Tuple.Create(ctrl.Name, offMasterCode, codeValue))
                End If
            ElseIf TypeOf ctrl Is FlexCell.Grid Then
                Dim grd = DirectCast(ctrl, FlexCell.Grid)
                If ctrl.Name = "Grid1" Then
                    If Not _DataTableGrid1.Columns.Contains(offMasterCode) Then
                        _DataTableGrid1.Columns.Add(offMasterCode, GetType(String))
                    End If
                    ' FlexCell Grid में Column Add करें
                    If _DataTableGrid1.Columns.Count > grd.Cols - 1 Then
                        grd.Cols = _DataTableGrid1.Columns.Count + 1
                    End If
                    Dim codeColIndex As Integer = _DataTableGrid1.Columns.IndexOf(offMasterCode) + 1
                    If codeColIndex > 0 Then
                        grd.Column(codeColIndex).Visible = False
                    End If
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid1.Columns.IndexOf(activeColName) + 1).Text = displayValue
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid1.Columns.IndexOf(offMasterCode) + 1).Text = codeValue
                ElseIf ctrl.Name = "Grid2" Then
                    If Not _DataTableGrid2.Columns.Contains(offMasterCode) Then
                        _DataTableGrid2.Columns.Add(offMasterCode, GetType(String))
                    End If
                    ' FlexCell Grid में Column Add करें
                    If _DataTableGrid2.Columns.Count > grd.Cols - 1 Then
                        grd.Cols = _DataTableGrid2.Columns.Count + 1
                    End If
                    Dim codeColIndex As Integer = _DataTableGrid2.Columns.IndexOf(offMasterCode) + 1
                    If codeColIndex > 0 Then
                        grd.Column(codeColIndex).Visible = False
                    End If
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid2.Columns.IndexOf(activeColName) + 1).Text = displayValue
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid2.Columns.IndexOf(offMasterCode) + 1).Text = codeValue
                ElseIf ctrl.Name = "Grid3" Then
                    If Not _DataTableGrid3.Columns.Contains(offMasterCode) Then
                        _DataTableGrid3.Columns.Add(offMasterCode, GetType(String))
                    End If
                    ' FlexCell Grid में Column Add करें
                    If _DataTableGrid3.Columns.Count > grd.Cols - 1 Then
                        grd.Cols = _DataTableGrid3.Columns.Count + 1
                    End If
                    Dim codeColIndex As Integer = _DataTableGrid3.Columns.IndexOf(offMasterCode) + 1
                    If codeColIndex > 0 Then
                        grd.Column(codeColIndex).Visible = False
                    End If
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid3.Columns.IndexOf(activeColName) + 1).Text = displayValue
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid3.Columns.IndexOf(offMasterCode) + 1).Text = codeValue
                ElseIf ctrl.Name = "Grid4" Then
                    If Not _DataTableGrid4.Columns.Contains(offMasterCode) Then
                        _DataTableGrid4.Columns.Add(offMasterCode, GetType(String))
                    End If
                    ' FlexCell Grid में Column Add करें
                    If _DataTableGrid4.Columns.Count > grd.Cols - 1 Then
                        grd.Cols = _DataTableGrid4.Columns.Count + 1
                    End If
                    Dim codeColIndex As Integer = _DataTableGrid4.Columns.IndexOf(offMasterCode) + 1
                    If codeColIndex > 0 Then
                        grd.Column(codeColIndex).Visible = False
                    End If
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid4.Columns.IndexOf(activeColName) + 1).Text = displayValue
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid4.Columns.IndexOf(offMasterCode) + 1).Text = codeValue
                ElseIf ctrl.Name = "Grid5" Then
                    If Not _DataTableGrid5.Columns.Contains(offMasterCode) Then
                        _DataTableGrid5.Columns.Add(offMasterCode, GetType(String))
                    End If
                    ' FlexCell Grid में Column Add करें
                    If _DataTableGrid5.Columns.Count > grd.Cols - 1 Then
                        grd.Cols = _DataTableGrid5.Columns.Count + 1
                    End If
                    Dim codeColIndex As Integer = _DataTableGrid5.Columns.IndexOf(offMasterCode) + 1
                    If codeColIndex > 0 Then
                        grd.Column(codeColIndex).Visible = False
                    End If
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid5.Columns.IndexOf(activeColName) + 1).Text = displayValue
                    grd.Cell(grd.ActiveCell.Row, _DataTableGrid5.Columns.IndexOf(offMasterCode) + 1).Text = codeValue
                End If
            End If
        End If
    End Sub

    Public Function SelectBookType(ByVal SearchText As String) As Dictionary(Of String, Object)
        Dim _LoadQuery As String =
            "SELECT 'RQSS-000000001' AS ACCOUNTCODE, 'STORE' AS BookName " &
            "UNION ALL SELECT 'RQSS-000000002','RAW MATERIALS' " &
            "UNION ALL SELECT 'RQSS-000000003','PET BOTTELS'"
        Dim selected = SingleAccountSelectionForm(_LoadQuery, Nothing, SearchText, "SINGLE")
        Return selected
    End Function
    Public Function SelectInwardBookType(ByVal SearchText As String) As Dictionary(Of String, Object)
        Dim _LoadQuery As String =
            "SELECT 'GISS-000000001' AS ACCOUNTCODE, 'STORE INWARD' AS BookName " &
            "UNION ALL SELECT 'GISS-000000002','RAW MATERIALS INWARD' " &
            "UNION ALL SELECT 'GISS-000000003','PET BOTTELS INWARD'"
        Dim selected = SingleAccountSelectionForm(_LoadQuery, Nothing, SearchText, "SINGLE")
        Return selected
    End Function
    'Public Sub LoadShadeSelection(ByVal ReqBookvnorawData As String, ByVal _ReqBookCode As String, ByVal GrdItem As Object, ByVal _DataTableGrid As DataTable)
    '    Dim _StrQuery As New StringBuilder
    '    With _StrQuery
    '        .Append(" SELECT ")
    '        .Append(" DISTINCT B.SUBITEMNAME AS COMPANYNAME, ")
    '        .Append(" A.SHADECODE AS SHADECODE ")
    '        .Append(" FROM TrnPackingSlip AS A ")
    '        .Append(" LEFT JOIN MstStoreSubItem AS B ")
    '        .Append(" ON A.SHADECODE = B.SUBITEMCODE ")
    '        .Append(" WHERE 1=1 ")
    '        '.Append(" AND A.Bookcode = '" & _ReqBookCode & "' ")
    '        .Append(" AND A.BOOKVNO IN " & ReqBookvnorawData & " ")
    '    End With
    '    Dim _LoadQuery As String = _StrQuery.ToString()
    '    Dim selected = SingleAccountSelectionForm(_LoadQuery, GetType(Master_frm), "", "SINGLE")
    '    If selected IsNot Nothing Then
    '        If selected.ContainsKey("SHADECODE") Then
    '            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("SHADECODE") + 1).Text = selected("SHADECODE").ToString()
    '        End If
    '        If selected.ContainsKey("COMPANYNAME") Then
    '            GrdItem.Cell(GrdItem.ActiveCell.Row, _DataTableGrid.Columns.IndexOf("COMPANYNAME") + 1).Text = selected("COMPANYNAME").ToString()
    '        End If
    '    End If
    'End Sub
End Module
