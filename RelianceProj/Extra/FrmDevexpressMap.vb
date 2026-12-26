Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports DevExpress.Utils
Imports DevExpress.XtraMap
Imports Newtonsoft.Json.Linq


Public Class FrmDevexpressMap
    Private OSMProvider As OpenStreetMapDataProvider

    Private MapVectorLayer As VectorItemsLayer

    Private MapStorage As MapItemStorage
    Private Shared ReadOnly GeoClient As New HttpClient()

    Private Shared ReadOnly GeoCulture As CultureInfo = CultureInfo.InvariantCulture
    Private Function GetPartyMapData() As DataTable

        Dim dt As New DataTable()

        'Dim query As String =
        '    "SELECT " &
        '    "A.ACCOUNTCODE AS PartyCode, " &
        '    "A.ACCOUNTNAME AS PartyName, " &
        '    "A.MOBILE AS MobileNo, " &
        '    "A.EMAILADD AS EmailId, " &
        '    "A.ADDRESS1 AS AddressLine1, " &
        '    "A.ADDRESS2 AS AddressLine2, " &
        '    "A.ADDRESS3 AS AddressLine3, " &
        '    "C.CITYNAME AS CityName, " &
        '    "D.STATENAME AS StateName, " &
        '    "C.PINCODE AS Pincode, " &
        '    "D.COUNTRY AS CountryName, " &
        '    "ISNULL(S.Qty,0) AS Qty, " &
        '    "ISNULL(S.Amount,0) AS Amount " &
        '    "FROM MstMasterAccount A " &
        '    "LEFT JOIN mstcity C ON A.CITYCODE=C.CITYCODE " &
        '    "LEFT JOIN mststate D ON C.STATEID=D.STATEID " &
        '    "LEFT JOIN (" &
        '    " SELECT T.ACCOUNTCODE, " &
        '    " SUM(T.MTR_WEIGHT) AS Qty, " &
        '    " SUM(T.RATE*T.MTR_WEIGHT) AS Amount " &
        '    " FROM trnInvoiceDetail T " &
        '    " INNER JOIN MSTBOOK G ON T.BOOKCODE=G.BOOKCODE " &
        '    " WHERE T.BILLDATE >= @DateFrom " &
        '    " AND T.BILLDATE < DATEADD(DAY,1,@DateTo) " &
        '    " AND G.BOOKCATEGORY='INVOICE' " &
        '    " AND G.NATURE='SALES' " &
        '    " AND G.BEHAVIOUR='FINISH' " &
        '    " GROUP BY T.ACCOUNTCODE " &
        '    ") S ON A.ACCOUNTCODE=S.ACCOUNTCODE " &
        '    "WHERE A.PINCOD NOT IN ('','0','.') " &
        '    "ORDER BY A.ACCOUNTNAME"
        'sqL = query
        'sql_connect_slect()
        Dim sqL As String = Get_Party_Wise_Sales_Qry()
        Using cmd As New SqlCommand(sqL, sql_connect_slect())
            cmd.Parameters.Add("@DateFrom", SqlDbType.Date).Value = dtpFromDate1.Text
            ' txt_Date_From.DateTime.Date
            cmd.Parameters.Add("@DateTo", SqlDbType.Date).Value = dtpToDate1.Text
            'txt_Date_To.DateTime.Date
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt

    End Function
    Public Function Get_Party_Wise_Sales_Qry() As String

        _strQuery = New StringBuilder

        With _strQuery

            .Append(" SELECT ")

            .Append(" A.ACCOUNTCODE AS PartyCode, ")
            .Append(" A.ACCOUNTNAME AS PartyName, ")
            .Append(" A.MOBILE AS MobileNo, ")
            .Append(" A.EMAILADD AS EmailId, ")

            .Append(" A.ADDRESS1 AS AddressLine1, ")
            .Append(" A.ADDRESS2 AS AddressLine2, ")
            .Append(" A.ADDRESS3 AS AddressLine3, ")

            .Append(" C.CITYNAME AS CityName, ")
            .Append(" D.STATENAME AS StateName, ")
            .Append(" C.PINCODE AS Pincode, ")
            .Append(" D.COUNTRY AS CountryName, ")

            .Append(" ISNULL(S.Qty,0) AS Qty, ")
            .Append(" ISNULL(S.Amount,0) AS Amount ")

            .Append(" FROM MstMasterAccount AS A ")

            .Append(" LEFT JOIN mstcity AS C ON A.CITYCODE=C.CITYCODE ")

            .Append(" LEFT JOIN mststate AS D ON C.STATEID=D.STATEID ")

            .Append(" LEFT JOIN ( ")

            .Append(" SELECT ")
            .Append(" T.ACCOUNTCODE, ")

            .Append(" SUM(T.MTR_WEIGHT) AS Qty, ")

            .Append(" SUM(T.RATE*T.MTR_WEIGHT) AS Amount ")

            .Append(" FROM trnInvoiceDetail AS T ")

            .Append(" INNER JOIN MSTBOOK AS G ON T.BOOKCODE=G.BOOKCODE ")

            .Append(" WHERE T.BILLDATE >= @DateFrom ")

            .Append(" AND T.BILLDATE < DATEADD(DAY,1,@DateTo) ")

            .Append(" AND G.BOOKCATEGORY='INVOICE' ")

            .Append(" AND G.NATURE='SALES' ")

            .Append(" AND G.BEHAVIOUR='FINISH' ")

            .Append(" GROUP BY T.ACCOUNTCODE ")

            .Append(" ) AS S ON A.ACCOUNTCODE=S.ACCOUNTCODE ")

            .Append(" WHERE A.PINCOD NOT IN ('','0','.') ")

            .Append(" ORDER BY A.ACCOUNTNAME ")

        End With

        Return _strQuery.ToString

    End Function
    Private Sub FrmDevexpressMap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFromDate1.Text = Main_MDI_Frm.FINE_YEAR_START.Text
        dtpFromDate1.Focus()
        dtpFromDate1.Select()
        dtpToDate1.Text = Now.ToString("dd/MM/yyyy")
        Generate_Date_For_DataBase(dtpFromDate1)
        Generate_Date_For_DataBase(dtpToDate1)
    End Sub


    Private Async Function GetCoordinates(
    address As String
) As Task(Of (Lat As Double, Lon As Double)?)

        Try

            Dim url As String =
            "https://nominatim.openstreetmap.org/search?q=" &
            Uri.EscapeDataString(address) &
            "&format=jsonv2&limit=1"

            Dim response As String =
            Await GeoClient.GetStringAsync(url)

            Dim results As JArray =
            JArray.Parse(response)

            If results.Count = 0 Then
                Return Nothing
            End If
            Dim lat As Double = Double.Parse(results(0)("lat").ToString(), GeoCulture)
            Dim lon As Double = Double.Parse(results(0)("lon").ToString(), GeoCulture)
            Return (lat, lon)

        Catch ex As Exception

            Return Nothing

        End Try

    End Function

    Private Sub InitializeGeoClient()

        If Not GeoClient.DefaultRequestHeaders.UserAgent.Any() Then

            GeoClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "SoftTexPRO/1.0 (your-real-email@domain.com)"
        )

        End If

    End Sub
    Private Sub AddPartyToMap(
    row As DataRow,
    lat As Double,
    lon As Double)

        Dim location As New GeoPoint(lat, lon)

        Dim partyName As String =
            row("PartyName").ToString()

        Dim qty As Double =
            Convert.ToDouble(row("Qty"))

        Dim amount As Double =
            Convert.ToDouble(row("Amount"))

        '-----------------------------
        ' PARTY PUSH PIN
        '-----------------------------

        Dim pin As New MapPushpin()

        pin.Location = location

        pin.Text = partyName

        pin.Tag = row("PartyCode").ToString()

        MapStorage.Items.Add(pin)

        '-----------------------------
        ' SALES BUBBLE
        '-----------------------------

        Dim bubble As New MapBubble()

        bubble.Location = location

        bubble.Argument = partyName

        bubble.Value = amount

        bubble.Size = CInt(
            Math.Min(60,
                Math.Max(12,
                    12 + Math.Sqrt(Math.Abs(amount)) / 10
                )
            )
        )

        MapStorage.Items.Add(bubble)

    End Sub

    Private Sub BtnView_Click(sender As Object, e As EventArgs) Handles BtnView.Click
        Try

            BtnView.Enabled = False

            InitializeGeoClient()

            '-----------------------------
            ' INITIALIZE MAP
            '-----------------------------

            If MapStorage Is Nothing Then

                InitializePartyMap()

            End If

            MapStorage.Items.Clear()

            '-----------------------------
            ' GET SQL DATA
            '-----------------------------

            Dim dt As DataTable = GetPartyMapData()

            'GridControl1.DataSource = dt

            If dt.Rows.Count = 0 Then

                MessageBox.Show("No Party Found.")

                Exit Sub

            End If

            Dim successCount As Integer = 0
            Dim failedCount As Integer = 0

            Dim apiRequestCount As Integer = 0

            For Each row As DataRow In dt.Rows

                Dim accountCode As String =
                    row("PartyCode").ToString().Trim()

                Dim city As String =
                    row("CityName").ToString().Trim()

                Dim state As String =
                    row("StateName").ToString().Trim()

                Dim pincode As String =
                    row("Pincode").ToString().Trim()

                Dim country As String =
                    row("CountryName").ToString().Trim()

                Dim address As String =
                    String.Join(", ",
                        New String() {
                            row("AddressLine1").ToString(),
                            row("AddressLine2").ToString(),
                            row("AddressLine3").ToString(),
                            city,
                            state,
                            pincode,
                            country
                        }.Where(
                            Function(x)
                                Return Not String.IsNullOrWhiteSpace(x)
                            End Function
                        )
                    )

                '-----------------------------
                ' FIRST CHECK DATABASE
                '-----------------------------

                'Dim coordinates = GetSavedCoordinates(accountCode)

                '-----------------------------
                ' IF NOT FOUND CALL API
                '-----------------------------

                'If Not coordinates.HasValue Then

                If String.IsNullOrWhiteSpace(city) OrElse
                       String.IsNullOrWhiteSpace(pincode) Then

                    failedCount += 1
                    Continue For

                End If

                ' Public Nominatim: one request per second
                If apiRequestCount > 0 Then
                    Task.Delay(1100)
                End If

                'coordinates = GetCoordinates(address)

                apiRequestCount += 1

                'If coordinates.HasValue Then

                '    SaveCoordinates(
                '        accountCode,
                '        coordinates.Value.Lat,
                '        coordinates.Value.Lon,
                '        address
                '    )

                'End If

                'End If

                '-----------------------------
                ' ADD PARTY TO MAP
                '-----------------------------

                'If coordinates.HasValue Then


                'AddPartyToMap(
                '        row,
                '        coordinates.Value.Lat,
                '        coordinates.Value.Lon
                '    )

                '    successCount += 1

                'Else

                '    failedCount += 1

                'End If

            Next

            '-----------------------------
            ' FINAL MESSAGE
            '-----------------------------

            MapControl1.CenterPoint = New GeoPoint(22.5, 79.0)

            MapControl1.ZoomLevel = 4

            MessageBox.Show(
                "Total Party : " & dt.Rows.Count &
                vbCrLf &
                "Map Location : " & successCount &
                vbCrLf &
                "Location Not Found : " & failedCount,
                "Party Sales Map"
            )

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Party Map Error"
            )

        Finally

            BtnView.Enabled = True

        End Try
    End Sub

    Private Sub InitializePartyMap()

        Try

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            MapControl1.Layers.Clear()
            '-----------------------------
            ' OPEN STREET MAP
            '-----------------------------
            Dim imageLayer As New ImageLayer()
            OSMProvider = New OpenStreetMapDataProvider()
            AddHandler OSMProvider.WebRequest, AddressOf OSM_WebRequest
            imageLayer.DataProvider = OSMProvider
            MapControl1.Layers.Add(imageLayer)
            '-----------------------------
            ' PARTY VECTOR LAYER
            '-----------------------------

            MapVectorLayer = New VectorItemsLayer()

            MapStorage = New MapItemStorage()

            MapVectorLayer.Data = MapStorage

            MapControl1.Layers.Add(MapVectorLayer)

            '-----------------------------
            ' DEFAULT LOCATION INDIA
            '-----------------------------

            MapControl1.CenterPoint =
                New GeoPoint(22.5, 79.0)

            MapControl1.ZoomLevel = 4

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
    Private Sub OSM_WebRequest(
    sender As Object,
    e As MapWebRequestEventArgs)

        e.UserAgent = "SoftTexPRO/1.0"

        e.Referer = "https://www.yourdomain.com"

    End Sub
End Class