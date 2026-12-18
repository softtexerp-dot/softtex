Imports System.Data.SqlClient

Public Class EDP_Utility
    Public Function _CheckColumnInTable(ByVal tableName As String, ByVal FieldName As String) As Boolean
        'Dim result As Boolean = False
        '' यहां Column Check करने का SQL Logic लिखें
        'Return result
        Try
            sqL = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS " &
              "WHERE TABLE_NAME = '" & tableName & "' " &
              "AND COLUMN_NAME = '" & FieldName & "'"
            sql_connect_slect()
            If DefaltSoftTable IsNot Nothing AndAlso DefaltSoftTable.Rows.Count > 0 Then
                Return Convert.ToInt32(DefaltSoftTable.Rows(0)(0)) > 0
            End If
            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class