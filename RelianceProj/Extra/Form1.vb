Imports System.Net
Imports DevExpress.XtraMap
Public Class Form1
    Private MapVectorLayer As VectorItemsLayer
    Private MapStorage As MapItemStorage
    Private OSMProvider As OpenStreetMapDataProvider
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MapControl1.CenterPoint = New GeoPoint(26.9124, 75.7873)

        MapControl1.ZoomLevel = 8

        Dim map As New MapControl()
        map.Dock = DockStyle.Fill
        Me.Controls.Add(map)
    End Sub
    Private Sub InitializePartyMap()

        Try

            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12

            MapControl1.Layers.Clear()

            '-----------------------------
            ' OPEN STREET MAP
            '-----------------------------

            Dim imageLayer As New ImageLayer()

            OSMProvider = New OpenStreetMapDataProvider()

            AddHandler OSMProvider.WebRequest,
                AddressOf OSM_WebRequest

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
    Private Sub AddTestPartyLocations()

        MapStorage.Items.Clear()

        '-----------------------------
        ' JAIPUR
        '-----------------------------

        Dim pin1 As New MapPushpin()

        pin1.Location = New GeoPoint(26.9124, 75.7873)
        pin1.Text = "Jaipur Party"
        pin1.Tag = "JAIPUR"

        MapStorage.Items.Add(pin1)

        '-----------------------------
        ' DELHI
        '-----------------------------

        Dim pin2 As New MapPushpin()

        pin2.Location = New GeoPoint(28.6139, 77.209)
        pin2.Text = "Delhi Party"
        pin2.Tag = "DELHI"

        MapStorage.Items.Add(pin2)

        '-----------------------------
        ' MUMBAI
        '-----------------------------

        Dim pin3 As New MapPushpin()

        pin3.Location = New GeoPoint(19.076, 72.8777)
        pin3.Text = "Mumbai Party"
        pin3.Tag = "MUMBAI"

        MapStorage.Items.Add(pin3)

    End Sub
    Private Sub AddTestBubbles()

        Dim bubble1 As New MapBubble()

        bubble1.Location = New GeoPoint(26.9124, 75.7873)
        bubble1.Argument = "Jaipur Party"
        bubble1.Value = 500000
        bubble1.Size = 35

        MapStorage.Items.Add(bubble1)


        Dim bubble2 As New MapBubble()

        bubble2.Location = New GeoPoint(28.6139, 77.209)
        bubble2.Argument = "Delhi Party"
        bubble2.Value = 1200000
        bubble2.Size = 50

        MapStorage.Items.Add(bubble2)


        Dim bubble3 As New MapBubble()

        bubble3.Location = New GeoPoint(19.076, 72.8777)
        bubble3.Argument = "Mumbai Party"
        bubble3.Value = 250000
        bubble3.Size = 25

        MapStorage.Items.Add(bubble3)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        InitializePartyMap()

        AddTestPartyLocations()

        AddTestBubbles()

        MapControl1.CenterPoint =
        New GeoPoint(22.5, 79.0)

        MapControl1.ZoomLevel = 4

    End Sub
    Private Sub MapControl1_MouseClick(
    sender As Object,
    e As MouseEventArgs
) Handles MapControl1.MouseClick

        Dim hitInfo As MapHitInfo =
            MapControl1.CalcHitInfo(e.Location)

        If hitInfo.InMapPushpin Then

            Dim pin As MapPushpin = hitInfo.MapPushpin

            MessageBox.Show(
                "Party : " & pin.Text &
                vbCrLf &
                "Code : " & pin.Tag.ToString(),
                "Party Details"
            )

        ElseIf hitInfo.InMapBubble Then

            Dim bubble As MapBubble = hitInfo.MapBubble

            MessageBox.Show(
                "Party : " & bubble.Argument.ToString() &
                vbCrLf &
                "Amount : " & bubble.Value.ToString("N2"),
                "Sales Details"
            )

        End If

    End Sub
End Class