Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports DevExpress.Utils
Imports DevExpress.Utils.Design
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraMap
Imports Newtonsoft.Json.Linq
Public Class DevExpressCountMap
    Private OSMProvider As OpenStreetMapDataProvider

    Private MapVectorLayer As VectorItemsLayer

    Private MapStorage As MapItemStorage
    Private Shared ReadOnly GeoClient As New HttpClient()

    Private Shared ReadOnly GeoCulture As CultureInfo = CultureInfo.InvariantCulture
    Private PartyToolTipController As New DevExpress.Utils.ToolTipController()
    Private LastPartyCode As String = ""
    Private PartyMapData As DataTable
    Private PartyPopup As Form = Nothing
    Private LoadingForm As Form
    Private LoadingProgress As ProgressBar
    Private LoadingLabel As Label
    Private IsPartyMapLoaded As Boolean = False
    Private ENTRY_MODE As String = ""
    Private _FrmLoad As Boolean = True
    Dim CityData As New DataTable()
    Dim AddedCity As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private Sub DevExpressCountMap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFromDate1.Text = Main_MDI_Frm.FINE_YEAR_START.Text
        dtpFromDate1.Focus()
        dtpFromDate1.Select()
        dtpToDate1.Text = Now.ToString("dd/MM/yyyy")
        Generate_Date_For_DataBase(dtpFromDate1)
        Generate_Date_For_DataBase(dtpToDate1)
    End Sub

    Private Sub DevExpressCountMap_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Dim _STRTRNOBJECT As String = ""
        _STRTRNOBJECT = ActivatedControl(Me)
        If e.KeyCode = Keys.Escape Then
            If ENTRY_MODE = "" Then
                Me.Close()
                Me.Dispose(True)
            Else
                Select Case _STRTRNOBJECT
                    Case "DTPFROMDATE1"
                        _FrmLoad = True
                        'ObjCls_General.Blank_Object(Me)
                        _FrmLoad = False
                        ENTRY_MODE = ""
                    Case "DTPTODATE1"
                        _FrmLoad = True
                        'ObjCls_General.Blank_Object(Me)
                        dtpFromDate1.Focus()
                        _FrmLoad = False
                        ENTRY_MODE = ""
                    Case "MAPCONTROL1"
                        _FrmLoad = True
                        'ObjCls_General.Blank_Object(Me)
                        dtpToDate1.Focus()
                        _FrmLoad = False
                        ENTRY_MODE = ""
                End Select
            End If
        End If
    End Sub

    Private Async Sub BtnView_Click(sender As Object, e As EventArgs) Handles BtnView.Click
        If IsPartyMapLoaded Then Exit Sub
        BtnView.Enabled = False
        Try
            ShowLoadingPopup()
            Await Task.Delay(100)
            InitializeGeoClient()
            If MapStorage Is Nothing Then
                InitializePartyMap()
            End If
            MapStorage.Items.Clear()
            'Dim dt As DataTable = GetPartyMapData()
            PartyMapData = GetPartyMapData()
            If PartyMapData Is Nothing OrElse PartyMapData.Rows.Count = 0 Then
                MessageBox.Show("No Party Found.")
                Exit Sub
            End If
            Dim successCount As Integer = 0
            Dim failedCount As Integer = 0
            Dim apiRequestCount As Integer = 0
            ' Same city ke liye API baar-baar call nahi hogi
            LoadingProgress.Minimum = 0
            LoadingProgress.Value = 1
            LoadingProgress.Maximum = PartyMapData.Rows.Count
            Dim CityLocation As New Dictionary(Of String, Tuple(Of Double, Double))
            For Each row As DataRow In PartyMapData.Rows
                'Dim city As String = row("CityName").ToString().Trim()
                Dim city As String = row("PartyCount").ToString().Trim()
                Dim state As String = row("StateName").ToString().Trim()
                Dim pincode As String = row("Pincode").ToString().Trim()
                Dim country As String = row("CountryName").ToString().Trim()
                If String.IsNullOrWhiteSpace(city) Then
                    failedCount += 1
                    Continue For
                End If
                Dim searchKey As String = String.Join(", ", {city, state, pincode, country}.Where(Function(x) Not String.IsNullOrWhiteSpace(x)))
                Dim coordinates As Tuple(Of Double, Double) = Nothing
                '--------------------------------
                ' CHECK CITY ALREADY SEARCHED
                '--------------------------------
                If CityLocation.ContainsKey(searchKey) Then
                    coordinates = CityLocation(searchKey)
                Else
                    ' Nominatim API rate limit
                    If apiRequestCount > 0 Then
                        Await Task.Delay(1100)
                    End If
                    apiRequestCount += 1
                    coordinates = Await GetCityCoordinatesAsync(searchKey)
                    If coordinates IsNot Nothing Then
                        CityLocation.Add(searchKey, coordinates)
                    End If
                End If
                '--------------------------------
                ' ADD PARTY TO MAP
                '--------------------------------
                If coordinates IsNot Nothing Then
                    'AddPartyToMap(row, coordinates.Item1, coordinates.Item2)
                    Dim cityKey As String = searchKey.Trim()
                    If Not AddedCity.Contains(cityKey) Then
                        AddPartyToMap(row, coordinates.Item1, coordinates.Item2)
                        AddedCity.Add(cityKey)
                    End If
                    successCount += 1
                Else
                    failedCount += 1
                End If
                If LoadingProgress.Value < LoadingProgress.Maximum Then
                    LoadingProgress.Value += 1
                End If
            Next
            '--------------------------------
            ' MAP CENTER
            '--------------------------------
            MapControl1.CenterPoint = New GeoPoint(22.5, 79.0)
            MapControl1.ZoomLevel = 4
            LoadingProgress.Value = LoadingProgress.Maximum
            ' Loading Complete
            IsPartyMapLoaded = True
            LoadingProgress.Visible = False
            LoadingForm.Visible = False
            MapControl1.Focus()
            'MessageBox.Show("Total Party : " & PartyMapData.Rows.Count & vbCrLf & "Map Location : " & successCount & vbCrLf & "Location Not Found : " & failedCount, "Party Sales Map")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Party Map Error")
        Finally
            LoadingProgress.Visible = False
            LoadingForm.Visible = False
            Cursor = Cursors.Default
            BtnView.Enabled = True
        End Try
    End Sub
    Private Sub ShowLoadingPopup()
        LoadingForm = New Form()
        With LoadingForm
            .Size = New Size(380, 135)
            .FormBorderStyle = FormBorderStyle.None
            .StartPosition = FormStartPosition.CenterScreen
            .BackColor = Color.White
            .ShowInTaskbar = False
            .TopMost = True
        End With
        Dim pnl As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(15)}
        LoadingForm.Controls.Add(pnl)
        ' Heading
        LoadingLabel = New Label With {.Text = "Loading Party Sales Map...", .Font = New Font("Verdana", 11, FontStyle.Bold), .ForeColor = Color.FromArgb(35, 65, 105), .Location = New Point(18, 15), .Size = New Size(330, 25)}
        pnl.Controls.Add(LoadingLabel)
        ' Progress Bar
        LoadingProgress = New ProgressBar With {.Location = New Point(18, 52), .Size = New Size(330, 18), .Style = ProgressBarStyle.Marquee, .MarqueeAnimationSpeed = 25}
        pnl.Controls.Add(LoadingProgress)
        ' Footer
        Dim lblFooter As New Label With {.Text = "Please wait, fetching party locations...", .Font = New Font("Verdana", 8), .ForeColor = Color.Gray, .Location = New Point(18, 80), .Size = New Size(330, 20)}
        pnl.Controls.Add(lblFooter)
        LoadingForm.Show()
        LoadingForm.Refresh()
    End Sub
    Private Sub AddPartyToMap(row As DataRow, lat As Double, lon As Double)
        Dim location As New GeoPoint(lat, lon)
        Dim pin As New MapPushpin()
        pin.Location = location
        pin.Text = row("CityName").ToString()
        'pin.Text = row("PartyCount").ToString()
        'pin.Tag = row("PartyCode").ToString()
        pin.Tag = row("CityName").ToString()
        MapStorage.Items.Add(pin)
        Dim bubble As New MapBubble()
        bubble.Location = location
        bubble.Argument = row("PartyName").ToString()
        bubble.Value = Val(row("Amount").ToString())
        bubble.Size = 15
        ' Bubble Background Color
        bubble.Fill = Color.DarkRed

        ' Bubble Border Color
        bubble.Stroke = Color.White
        bubble.StrokeWidth = 2
        MapStorage.Items.Add(bubble)
    End Sub
    Private Async Function GetCityCoordinatesAsync(address As String) As Task(Of Tuple(Of Double, Double))
        Try
            Dim url As String = "https://nominatim.openstreetmap.org/search?q=" & Uri.EscapeDataString(address) & "&format=json&limit=1"
            Dim response As HttpResponseMessage = Await GeoClient.GetAsync(url)
            response.EnsureSuccessStatusCode()
            Dim json As String = Await response.Content.ReadAsStringAsync()
            Dim results As JArray = JArray.Parse(json)
            If results.Count = 0 Then
                Return Nothing
            End If
            Dim lat As Double = Double.Parse(results(0)("lat").ToString(), Globalization.CultureInfo.InvariantCulture)
            Dim lon As Double = Double.Parse(results(0)("lon").ToString(), Globalization.CultureInfo.InvariantCulture)
            Return Tuple.Create(lat, lon)
        Catch ex As Exception
            Debug.WriteLine("Geocoding Error: " & ex.Message)
            Return Nothing
        End Try
    End Function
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
            MapControl1.CenterPoint = New GeoPoint(22.5, 79.0)
            MapControl1.ZoomLevel = 4
            MapControl1.ShowToolTips = True
            MapControl1.Refresh()
            PartyToolTipController.InitialDelay = 300
            PartyToolTipController.AutoPopDelay = 10000
            PartyToolTipController.ReshowDelay = 100
            MapControl1.ToolTipController = PartyToolTipController
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub OSM_WebRequest(sender As Object, e As MapWebRequestEventArgs)
        e.UserAgent = "SoftTexPRO/1.0"
        e.Referer = "https://www.yourdomain.com"
    End Sub
    Private Sub InitializeGeoClient()
        If Not GeoClient.DefaultRequestHeaders.UserAgent.Any() Then
            GeoClient.DefaultRequestHeaders.UserAgent.ParseAdd("SoftTexPRO/1.0 (your-real-email@domain.com)")
        End If
    End Sub
    Private Function GetPartyMapData() As DataTable
        ENTRY_MODE = "Load"
        _FrmLoad = False
        Dim dt As New DataTable()
        Dim query As String =
    "SELECT " &
    "A.ACCOUNTCODE AS PartyCode, " &
    "A.ACCOUNTNAME AS PartyName, " &
    "A.MOBILE AS MobileNo, " &
    "A.EMAILADD AS EmailId, " &
    "A.ADDRESS1 AS AddressLine1, " &
    "A.ADDRESS2 AS AddressLine2, " &
    "A.ADDRESS3 AS AddressLine3, " &
    "C.CITYNAME AS CityName, " &
    "D.STATENAME AS StateName, " &
    "C.PINCODE AS Pincode, " &
    "D.COUNTRY AS CountryName, " &
    "CAST(ROUND(ISNULL(S.Qty, 0), 2) AS DECIMAL(18,2)) AS Qty, " &
    "CAST(ROUND(ISNULL(S.Amount, 0), 2) AS DECIMAL(18,2)) AS Amount, " &
    "COUNT(*) OVER(PARTITION BY C.CITYNAME) AS PartyCount " &
    "FROM MstMasterAccount A " &
    "LEFT JOIN mstcity C ON A.CITYCODE=C.CITYCODE " &
    "LEFT JOIN mststate D ON C.STATEID=D.STATEID " &
    "LEFT JOIN (" &
    " SELECT T.ACCOUNTCODE, " &
    " SUM(T.MTR_WEIGHT) AS Qty, " &
    " SUM(T.RATE*T.MTR_WEIGHT) AS Amount " &
    " FROM trnInvoiceDetail T " &
    " INNER JOIN MSTBOOK G ON T.BOOKCODE=G.BOOKCODE " &
    " WHERE T.BILLDATE >= '" & CDate(dtpFromDate1.Text).ToString("yyyy-MM-dd") & "' " &
    " AND T.BILLDATE < DATEADD(DAY,1,'" & CDate(dtpToDate1.Text).ToString("yyyy-MM-dd") & "') " &
    " AND G.BOOKCATEGORY='INVOICE' " &
    " GROUP BY T.ACCOUNTCODE " &
    ") S ON A.ACCOUNTCODE=S.ACCOUNTCODE " &
    "WHERE A.PINCOD NOT IN ('','0','.') " &
    "AND S.Qty IS NOT NULL AND S.Amount IS NOT NULL " &
    "ORDER BY A.ACCOUNTNAME"
        '
        sqL = query
        sql_connect_slect()
        dt.Clear()
        dt = DefaltSoftTable.Copy
        Return dt
    End Function
    Private Sub MapControl1_MouseMove(sender As Object, e As MouseEventArgs) Handles MapControl1.MouseMove
        Try
            Dim hitInfo = MapControl1.CalcHitInfo(e.Location)
            If hitInfo.InMapPushpin Then
                Dim pin As MapPushpin = hitInfo.MapPushpin
                If pin Is Nothing OrElse pin.Tag Is Nothing Then Exit Sub
                Dim cityName As String = pin.Tag.ToString()
                If LastPartyCode = cityName Then Exit Sub
                LastPartyCode = cityName
                Dim rows() As DataRow = PartyMapData.Select("CityName = '" & cityName.Replace("'", "''") & "'")
                If rows.Length = 0 Then Exit Sub
                ShowProfessionalPartyPopup(rows)
            Else
                LastPartyCode = ""
                If PartyPopup IsNot Nothing Then
                    PartyPopup.Close()
                    PartyPopup.Dispose()
                    PartyPopup = Nothing
                End If
            End If
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
        End Try
    End Sub

    Private Sub ShowProfessionalPartyPopup(rows() As DataRow)
        Try
            If rows Is Nothing OrElse rows.Length = 0 Then Exit Sub

            Dim cityName As String = rows(0)("CityName").ToString()
            Dim partyCount As Integer = rows.Length

            If PartyPopup IsNot Nothing Then
                PartyPopup.Close()
                PartyPopup.Dispose()
            End If

            Dim popup As New Form()

            With popup
                .FormBorderStyle = FormBorderStyle.None
                .StartPosition = FormStartPosition.Manual
                .Size = New Size(390, 420)
                .BackColor = Color.White
                .ShowInTaskbar = False
                .TopMost = True
                .ControlBox = False
            End With

            ' MAIN PANEL
            Dim mainPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
            popup.Controls.Add(mainPanel)

            ' HEADER
            Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 65, .BackColor = Color.FromArgb(25, 55, 95)}
            mainPanel.Controls.Add(header)
            Dim lblTitle As New Label With {.Text = "  PARTY SALES DETAILS", .ForeColor = Color.White, .Font = New Font("Verdana", 11, FontStyle.Bold), .Dock = DockStyle.Top, .Height = 35, .TextAlign = ContentAlignment.MiddleLeft}
            header.BringToFront()
            header.Controls.Add(lblTitle)

            Dim lblCityTitle As New Label With {.Text = "  " & cityName & "   |   TOTAL PARTIES : " & partyCount, .ForeColor = Color.LightSkyBlue, .Font = New Font("Verdana", 8, FontStyle.Bold), .Dock = DockStyle.Bottom, .Height = 25, .TextAlign = ContentAlignment.MiddleLeft}
            header.BringToFront()
            header.Controls.Add(lblCityTitle)

            ' SCROLL PANEL
            Dim scrollPanel As New Panel With {.Dock = DockStyle.None, .Location = New Point(0, 65), .Size = New Size(388, 305), .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right, .AutoScroll = True, .BackColor = Color.FromArgb(245, 247, 250), .Padding = New Padding(10)}
            mainPanel.Controls.Add(scrollPanel)
            ' PARTY CARDS
            Dim topPosition As Integer = 5
            Dim totalQty As Decimal = 0
            Dim totalAmount As Decimal = 0

            For Each r As DataRow In rows
                Dim partyName As String = r("PartyName").ToString()
                Dim mobile As String = r("MobileNo").ToString()
                Dim qty As Decimal = Val(r("Qty").ToString())
                Dim amount As Decimal = Val(r("Amount").ToString())
                totalQty += qty
                totalAmount += amount
                Dim card As New Panel With {.Location = New Point(5, topPosition), .Size = New Size(345, 105), .BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle}
                scrollPanel.Controls.Add(card)
                ' PARTY NAME
                Dim lblParty As New Label With {.Text = partyName, .Font = New Font("Verdana", 9, FontStyle.Bold), .ForeColor = Color.FromArgb(35, 55, 80), .Location = New Point(10, 8), .Size = New Size(320, 22), .AutoEllipsis = True}
                card.Controls.Add(lblParty)
                ' PARTY CITY
                Dim lblCode As New Label With {.Text = "CITY : " & r("CityName").ToString(), .Font = New Font("Verdana", 7), .ForeColor = Color.Gray, .Location = New Point(10, 32), .Size = New Size(150, 18)}
                card.Controls.Add(lblCode)
                ' MOBILE
                Dim lblMobile As New Label With {.Text = "MOBILE : " & mobile, .Font = New Font("Verdana", 8), .ForeColor = Color.DimGray, .Location = New Point(10, 52), .Size = New Size(320, 18), .AutoEllipsis = True}
                card.Controls.Add(lblMobile)
                ' QTY
                Dim lblQty As New Label With {.Text = "QTY : " & qty.ToString("N2"), .Font = New Font("Verdana", 8, FontStyle.Bold), .ForeColor = Color.FromArgb(25, 55, 95), .Location = New Point(10, 77), .Size = New Size(140, 18)}
                card.Controls.Add(lblQty)
                ' AMOUNT
                Dim lblAmount As New Label With {.Text = "₹ " & amount.ToString("N2"), .Font = New Font("Verdana", 8, FontStyle.Bold), .ForeColor = Color.FromArgb(20, 110, 60), .Location = New Point(165, 77), .Size = New Size(165, 18)}
                card.Controls.Add(lblAmount)
                topPosition += 112
            Next

            ' FOOTER
            Dim footer As New Panel With {.Dock = DockStyle.Bottom, .Height = 48, .BackColor = Color.FromArgb(25, 55, 95)}
            mainPanel.Controls.Add(footer)
            Dim lblTotal As New Label With {.Text = "TOTAL QTY : " & totalQty.ToString("N2") & " | AMOUNT : ₹ " & totalAmount.ToString("N2"), .Dock = DockStyle.Fill, .ForeColor = Color.White, .Font = New Font("Verdana", 8, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter}
            footer.Controls.Add(lblTotal)
            ' BORDER
            popup.Padding = New Padding(1)
            popup.BackColor = Color.FromArgb(190, 200, 215)
            ' POPUP POSITION
            Dim mousePos As Point = Control.MousePosition
            Dim screenArea As Rectangle = Screen.FromPoint(mousePos).WorkingArea

            Dim popupX As Integer = mousePos.X + 18
            Dim popupY As Integer = mousePos.Y + 18

            If popupX + popup.Width > screenArea.Right Then
                popupX = mousePos.X - popup.Width - 18
            End If

            If popupY + popup.Height > screenArea.Bottom Then
                popupY = mousePos.Y - popup.Height - 18
            End If

            popup.Location = New Point(popupX, popupY)

            PartyPopup = popup
            popup.Show()

        Catch ex As Exception
            Debug.WriteLine(ex.Message)
        End Try

    End Sub

    'Private Sub ShowProfessionalPartyPopup(r As DataRow)
    'Private Sub ShowProfessionalPartyPopup(rows() As DataRow)
    '    Try
    '        If rows Is Nothing OrElse rows.Length = 0 Then Exit Sub
    '        Dim cityName As String = rows(0)("CityName").ToString()
    '        Dim partyCount As Integer = rows.Length
    '        If PartyPopup IsNot Nothing Then
    '            PartyPopup.Close()
    '            PartyPopup.Dispose()
    '        End If
    '        Dim popup As New Form()
    '        With popup
    '            .FormBorderStyle = FormBorderStyle.None
    '            .StartPosition = FormStartPosition.Manual
    '            .Size = New Size(360, 245)
    '            .BackColor = Color.White
    '            .ShowInTaskbar = False
    '            .TopMost = True
    '            .ControlBox = False
    '        End With
    '        '-------------------------------
    '        ' MAIN PANEL
    '        '-------------------------------
    '        Dim mainPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
    '        popup.Controls.Add(mainPanel)
    '        '-------------------------------
    '        ' HEADER
    '        '-------------------------------
    '        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 55, .BackColor = Color.FromArgb(25, 55, 95)}
    '        mainPanel.Controls.Add(header)
    '        Dim lblTitle As New Label With {.Text = "  PARTY SALES DETAILS", .ForeColor = Color.White, .Font = New Font("Verdana", 12, FontStyle.Bold), .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft}
    '        header.Controls.Add(lblTitle)
    '        '-------------------------------
    '        ' PARTY NAME
    '        '-------------------------------
    '        Dim lblParty As New Label With {.Text = r("PartyName").ToString(), .Font = New Font("Verdana", 11, FontStyle.Bold), .ForeColor = Color.FromArgb(35, 55, 80), .Location = New Point(18, 68), .Size = New Size(325, 27), .AutoEllipsis = True}
    '        mainPanel.Controls.Add(lblParty)
    '        '-------------------------------
    '        ' CITY
    '        '-------------------------------
    '        Dim lblCity As New Label With {.Text = "LOCATION     :  " & r("CityName").ToString(), .Font = New Font("Verdana", 9), .ForeColor = Color.DimGray, .Location = New Point(18, 102), .Size = New Size(325, 22)}
    '        mainPanel.Controls.Add(lblCity)
    '        '-------------------------------
    '        ' MOBILE
    '        '-------------------------------
    '        Dim mobile As String = ""
    '        If r.Table.Columns.Contains("MobileNo") Then
    '            mobile = r("MobileNo").ToString()
    '        End If
    '        Dim lblMobile As New Label With {.Text = "MOBILE        :  " & mobile, .Font = New Font("Verdana", 9), .ForeColor = Color.DimGray, .Location = New Point(18, 128), .Size = New Size(325, 22)}
    '        mainPanel.Controls.Add(lblMobile)
    '        '-------------------------------
    '        ' SEPARATOR
    '        '-------------------------------
    '        Dim separator As New Panel With {.Location = New Point(18, 158), .Size = New Size(325, 1), .BackColor = Color.LightGray}
    '        mainPanel.Controls.Add(separator)
    '        '-------------------------------
    '        ' QUANTITY CARD
    '        '-------------------------------
    '        Dim qtyPanel As New Panel With {.Location = New Point(18, 173), .Size = New Size(150, 58), .BackColor = Color.FromArgb(232, 241, 252)}
    '        mainPanel.Controls.Add(qtyPanel)
    '        Dim lblQtyTitle As New Label With {.Text = "TOTAL QUANTITY", .Font = New Font("Verdana", 6, FontStyle.Bold), .ForeColor = Color.FromArgb(50, 85, 130), .Location = New Point(10, 5), .AutoSize = True}
    '        qtyPanel.Controls.Add(lblQtyTitle)
    '        Dim lblQty As New Label With {.Text = Val(r("Qty").ToString()).ToString("N2"), .Font = New Font("Verdana", 8, FontStyle.Bold), .ForeColor = Color.FromArgb(25, 55, 95), .Location = New Point(10, 25), .AutoSize = True}
    '        qtyPanel.Controls.Add(lblQty)
    '        '-------------------------------
    '        ' AMOUNT CARD
    '        '-------------------------------
    '        Dim amountPanel As New Panel With {.Location = New Point(183, 173), .Size = New Size(160, 58), .BackColor = Color.FromArgb(229, 245, 235)}
    '        mainPanel.Controls.Add(amountPanel)
    '        Dim lblAmountTitle As New Label With {.Text = "SALES AMOUNT", .Font = New Font("Verdana", 6, FontStyle.Bold), .ForeColor = Color.FromArgb(35, 115, 70), .Location = New Point(10, 5), .AutoSize = True}
    '        amountPanel.Controls.Add(lblAmountTitle)
    '        Dim lblAmount As New Label With {.Text = "₹ " & Val(r("Amount").ToString()).ToString("N2"), .Font = New Font("Verdana", 8, FontStyle.Bold), .ForeColor = Color.FromArgb(20, 100, 55), .Location = New Point(10, 25), .AutoSize = True}
    '        amountPanel.Controls.Add(lblAmount)
    '        '-------------------------------
    '        ' BORDER
    '        '-------------------------------
    '        popup.Padding = New Padding(1)
    '        popup.BackColor = Color.FromArgb(190, 200, 215)
    '        '-------------------------------
    '        ' POPUP POSITION
    '        '-------------------------------
    '        Dim mousePos As Point = Control.MousePosition
    '        Dim screenArea As Rectangle = Screen.FromPoint(mousePos).WorkingArea
    '        Dim popupX As Integer = mousePos.X + 18
    '        Dim popupY As Integer = mousePos.Y + 18
    '        If popupX + popup.Width > screenArea.Right Then
    '            popupX = mousePos.X - popup.Width - 18
    '        End If
    '        If popupY + popup.Height > screenArea.Bottom Then
    '            popupY = mousePos.Y - popup.Height - 18
    '        End If
    '        popup.Location = New Point(popupX, popupY)
    '        PartyPopup = popup
    '        popup.Show()
    '    Catch ex As Exception
    '        Debug.WriteLine(ex.Message)
    '    End Try
    'End Sub
End Class