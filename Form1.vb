Imports System.IO
Imports System.Drawing
Imports System.Drawing.Imaging


Public Class ImageRadar

    Dim iActualImage As String

    Public OriginImage As New PictureBox

#Region "Crop Images"
    Private X_Crop As Integer, Y_Crop As Integer, Width_Crop As Integer, Height_Crop As Integer
    Private Image_Croped As Bitmap = Nothing, Pen_Crop As Pen
    Private X_Factor As Double = Nothing, Y_Factor As Double = Nothing

    Private Sub PicBoxB_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PicBoxB.MouseDown
        Try
            If e.Button = MouseButtons.Left OrElse e.Button = MouseButtons.Right Then
                If Me.PicBoxB.Image Is Nothing Then Exit Sub
                If e.Button = MouseButtons.Left Then
                    'CropToTrans = True
                    Pen_Crop = New Pen(Color.Red, 2)
                    Pen_Crop.DashStyle = Drawing2D.DashStyle.Solid
                Else
                    'CropToPlate = True
                    Pen_Crop = New Pen(Color.GreenYellow, 2)
                    Pen_Crop.DashStyle = Drawing2D.DashStyle.Dot
                End If
                Cursor = Cursors.Cross
                X_Crop = e.X
                Y_Crop = e.Y
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "FrmSI - PicBoxOrigin_MouseDown", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.PicBoxB.Refresh()
    End Sub

    Private Sub PicBoxB_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PicBoxB.MouseMove
        Try
            If Me.PicBoxB.Image Is Nothing Then Exit Sub
            If e.Button = MouseButtons.Left OrElse e.Button = MouseButtons.Right Then
                Me.PicBoxB.Refresh()
                Width_Crop = e.X - X_Crop
                Height_Crop = e.Y - Y_Crop
                Me.PicBoxB.CreateGraphics.DrawRectangle(Pen_Crop, X_Crop, Y_Crop, Width_Crop, Height_Crop)
            End If
        Catch ex As Exception
            If Err.Number = 5 Then Exit Sub
            MessageBox.Show(ex.Message, "FrmSI - PicBoxOrigin_MouseMove", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PicBoxB_MouseUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PicBoxB.MouseUp
        Cursor = Cursors.Default
        If Me.PicBoxB.Image Is Nothing Then Exit Sub
        Try
            If Me.PicBoxB.Image.Width > Me.PicBoxB.Width Then
                X_Factor = Me.PicBoxB.Image.Width / Me.PicBoxB.Width
            Else
                X_Factor = Me.PicBoxB.Width / Me.PicBoxB.Image.Width
            End If
            If Me.PicBoxB.Image.Height > Me.PicBoxB.Height Then
                Y_Factor = Me.PicBoxB.Image.Height / Me.PicBoxB.Height
            Else
                Y_Factor = Me.PicBoxB.Height / Me.PicBoxB.Image.Height
            End If
            Dim Rect As Rectangle = New Rectangle(CInt(X_Crop * X_Factor), CInt(Y_Crop * Y_Factor), CInt(Width_Crop * X_Factor), CInt(Height_Crop * Y_Factor) + 1)
            If Rect.Width <= 10 Or Rect.Height <= 10 Then Exit Try
            Image_Croped = New Bitmap(CInt(Math.Abs(Width_Crop) * X_Factor), CInt(Math.Abs(Height_Crop) * Y_Factor), 4, PixelFormat.Format32bppPArgb, New IntPtr(0)) 'Format32bppPArgb) 'cropWidth, cropHeight)
            If Me.PicBoxB.Image.HorizontalResolution = 300 Or Me.PicBoxB.Image.VerticalResolution = 300 Then
                Image_Croped.SetResolution(300, 300)
            ElseIf Me.PicBoxB.Image.HorizontalResolution = 96 Or Me.PicBoxB.Image.VerticalResolution = 96 Then
                Image_Croped.SetResolution(96, 96)
            Else
                Image_Croped.SetResolution(Me.PicBoxB.Image.HorizontalResolution, Me.PicBoxB.Image.HorizontalResolution)
            End If
            Dim gr As Graphics = Graphics.FromImage(Image_Croped)
            gr.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            gr.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
            gr.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            gr.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
            gr.DrawImage(Me.PicBoxB.Image, 0, 0, Rect, GraphicsUnit.Pixel)
            Me.PicBoxS.Image = Image_Croped

        Catch ex As Exception
            MessageBox.Show(ex.Message, "FrmSI - PicBoxOrigin_MouseUp", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        'Showing Plate Number
        Dim ItemSelected As ListViewItem.ListViewSubItemCollection = ImageListViews.SelectedItems.Item(0).SubItems
        Dim SubImagePath As String = ItemSelected(0).Text
        Try
            'Read Image data
            Dim a$
            Dim str As String
            Dim Platetxt As String
            Platetxt = Nothing
            Dim streamReader As System.IO.StreamReader
            streamReader = System.IO.File.OpenText(SubImagePath)

            str = streamReader.ReadLine
            Do While streamReader.EndOfStream <> True
                a$ = streamReader.ReadToEnd
                Platetxt = Mid(a$, a$.LastIndexOf("Plate:") + 6)
            Loop
            PlateInfoTxtBox.Text = Platetxt

            Dim PlateNumber As String = Mid(Platetxt, Platetxt.IndexOf("|") + 2)
            PlateNumber = Mid(PlateNumber, PlateNumber.IndexOf("*") + 2)
            PlateNumber = Mid(PlateNumber, 1, PlateNumber.IndexOf("*"))
            PlatNoTxtBox.Text = PlateNumber

            streamReader.Close()
        Catch ex As Exception
            MsgBox("Error in reading plate number" & vbNewLine & ex.Message)
        End Try


    End Sub
#End Region

    Private Function MoveImage(ByRef SrcImagePath As String, ByRef DestImagePath As String) As Boolean
        If File.Exists(SrcImagePath) Then
            If File.Exists(DestImagePath) Then
                File.Delete(DestImagePath)
            End If
            File.Move(SrcImagePath, DestImagePath)
            Dim index As Integer = GetselectedIndexImageList()
            ImageListViews.Items.Item(index).Remove()
            If index >= 0 AndAlso index <= ImageListViews.Items.Count - 1 Then
                'Going to next record if current record having rows below
                ImageListViews.Items(index).Selected = True
                'Show record count
                ImageListCountTxtBox.Text = index + 1 & " of " & ImageListViews.Items.Count
            ElseIf index = ImageListViews.Items.Count AndAlso ImageListViews.Items.Count > 0 Then
                'If current record is last record, then next record is previous record
                ImageListViews.Items(index - 1).Selected = True
                'Show record count
                ImageListCountTxtBox.Text = index & " of " & ImageListViews.Items.Count
            End If
            ImageListViews_SelectedIndexChanged(Nothing, Nothing)
            If index = 0 AndAlso ImageListViews.Items.Count = 0 Then
                'List contains no records.
                ImageListCountTxtBox.Text = index & " of " & ImageListViews.Items.Count
                PicBoxB.Image = Nothing
                PicBoxS.Image = Nothing
                PlatNoTxtBox.Clear()
                MsgBox("There is no more images to load")
            End If
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub ImageListView_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ImageListViews.KeyDown
        If e.KeyCode = Keys.Left Then
            UnprocessBtn_Click(sender, e)
        ElseIf e.KeyCode = Keys.Right Then
            ProcessBtn_Click(sender, e)
        Else
            Exit Sub
        End If
    End Sub
    Private Sub UnprocessBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnprocessBtn.Click
        If ImageListViews.SelectedItems.Count > 0 Then
            Dim ItemSelected As ListViewItem.ListViewSubItemCollection = ImageListViews.SelectedItems.Item(0).SubItems
            Dim SrcPath As String = ItemSelected(0).Text
            Dim filename As String = Path.GetFileName(SrcPath)
            Dim DestPath As String = Path.Combine(Settings_.EMI_UnPro_Path, filename)
            If MoveImage(SrcPath, DestPath) Then
                WriteLog("UNPROCESSED", "ImageRadar - UnprocessBtn_Click() " & vbTab & _
                                                    "Moved filename =" & filename)
            End If
        End If
    End Sub

    Private Sub ProcessBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProcessBtn.Click
        If ImageListViews.SelectedItems.Count > 0 Then
            Dim ItemSelected As ListViewItem.ListViewSubItemCollection = ImageListViews.SelectedItems.Item(0).SubItems
            Dim SrcPath As String = ItemSelected(0).Text
            Dim filename As String = Path.GetFileName(SrcPath)
            Dim DestPath As String = Path.Combine(Settings_.EMI_Pro_Path, filename)
            If MoveImage(SrcPath, DestPath) Then
                WriteLog("PROCESSED", "ImageRadar - ProcessBtn_Click() " & vbTab & _
                                         "Moved filename =" & filename)
            End If
        End If
    End Sub



    Private Sub ImageRadar_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Z Then
            ProcessBtn.Focus()
            ProcessBtn_Click(sender, New System.EventArgs())
        ElseIf e.KeyCode = Keys.X Then
            UnprocessBtn.Focus()
            UnprocessBtn_Click(sender, New System.EventArgs())
        End If
    End Sub

    Private Sub ImageRadar_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadDefaultSettings()
        ImageLocTxtBox.Text = Settings_.EMI_All_Path
        ProcessTxtBox.Text = Settings_.EMI_Pro_Path
        UnprocessTxtBox.Text = Settings_.EMI_UnPro_Path

        ImageListViews.Items.Clear()
        Dim files() As String = IO.Directory.GetFiles(Settings_.EMI_All_Path)
        For Each file As String In files
            ImageListViews.Items.Add(file)
        Next
        If ImageListViews.Items.Count > 0 Then
            ImageListViews.Items.Item(0).Selected = True
        End If
    End Sub

    Private Sub RefreshBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshBtn.Click
        Application.Restart()
        If Me.PicBoxB.Image Is Nothing Then Exit Sub
        Me.PicBoxB.Size = Me.OriginImage.Size
    End Sub


    Dim PictureWidth As String
    Dim PictureHeight As String

    Private Sub ZoomInBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZoomInBtn.Click
        If Me.PicBoxB.Image Is Nothing Then Exit Sub

        PictureHeight = PicBoxB.Size.Height
        PictureWidth = PicBoxB.Size.Width
        PictureHeight = PictureHeight + 250
        PictureWidth = PictureWidth + 250
        PicBoxB.Size = New Size(PictureWidth, PictureHeight)
    End Sub

    Private Sub ZoomOutBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZoomOutBtn.Click
        If Me.PicBoxB.Image Is Nothing Then Exit Sub

        PictureHeight = PicBoxB.Size.Height
        PictureWidth = PicBoxB.Size.Width
        PictureHeight = PictureHeight - 250
        PictureWidth = PictureWidth - 250
        PicBoxB.Size = New Size(PictureWidth, PictureHeight)
    End Sub

    Private Sub NextBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NextBtn.Click
        Dim index As Integer = GetselectedIndexImageList()
        If index >= 0 AndAlso index < ImageListViews.Items.Count - 1 Then
            ImageListViews.Items(index).Selected = False
            ImageListViews.Items(index + 1).Selected = True
            ImageListViews_SelectedIndexChanged(Nothing, Nothing)
            PicBoxS.Image = Nothing
            PlateInfoTxtBox.Text = Nothing
        End If
    End Sub

    Private Sub PreviewBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewBtn.Click
        Dim index As Integer = GetselectedIndexImageList()
        If index > 0 AndAlso index <= ImageListViews.Items.Count - 1 Then
            ImageListViews.Items(index).Selected = False
            ImageListViews.Items(index - 1).Selected = True
            ImageListViews_SelectedIndexChanged(Nothing, Nothing)
            PicBoxS.Image = Nothing
            PlateInfoTxtBox.Text = Nothing
        End If
    End Sub

    Private Function GetselectedIndexImageList() As Integer
        GetselectedIndexImageList = -1
        For Each itm As ListViewItem In ImageListViews.Items
            If itm.Selected Then
                GetselectedIndexImageList = itm.Index
            End If
        Next
    End Function

    Private Sub ImageListViews_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImageListViews.SelectedIndexChanged
        If ImageListViews.SelectedItems.Count > 0 Then

            PlatNoTxtBox.Clear()
            Dim ItemSelected As ListViewItem.ListViewSubItemCollection = ImageListViews.SelectedItems.Item(0).SubItems
            Dim SubImagePath As String = ItemSelected(0).Text



            'Show Full Image
            'picOrgImg.ImageLocation = SubImagePath
            If File.Exists(SubImagePath) Then
                Dim imgStream As New FileStream(SubImagePath, FileMode.Open)
                Me.PicBoxB.Image = System.Drawing.Image.FromStream(imgStream, True, True) ' FromFile(FullFilePath, True)
                imgStream.Dispose()

                Application.DoEvents()
                'btnD_Click(sender, e)

                Me.OriginImage.Image = Me.PicBoxB.Image
                Me.OriginImage.Size = Me.PicBoxB.Size
            End If

            'Show record count
            Dim index As Integer = GetselectedIndexImageList()
            ImageListCountTxtBox.Text = index + 1 & " of " & ImageListViews.Items.Count


        End If
    End Sub

    Private Sub DBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DBtn.Click
        'Ignesh mod
        If ImageListViews.SelectedItems.Count > 0 Then
            Try 'Read Image data
                Dim Pos&
                Dim a$
                Dim str As String
                Dim TimeStamptxt, Lanex, recX, recY, recW, recH As String
                'jini
                Dim Platetxt As String
                TimeStamptxt = Nothing
                Platetxt = Nothing
                Lanex = Nothing
                recX = Nothing
                recY = Nothing
                recW = Nothing
                recH = Nothing

                Dim streamReader As System.IO.StreamReader
                Dim ItemSelected As ListViewItem.ListViewSubItemCollection = ImageListViews.SelectedItems.Item(0).SubItems
                Dim iActualImage As String = ItemSelected(0).Text
                streamReader = System.IO.File.OpenText(iActualImage)
                str = streamReader.ReadLine
                Dim temp As String
                Do While streamReader.EndOfStream <> True
                    a$ = streamReader.ReadToEnd
                    Pos = InStr(a$, "ID:")
                    temp = ""
                    temp = Mid(a$, Pos)
                    TimeStamptxt = Mid(a$, InStr(a$, "Timestamp:") + 10, 17)
                    Lanex = Mid(a$, InStr(a$, "Lane:") + 5, 1)
                    Platetxt = Mid(a$, InStr(a$, "Plate:") + 6, InStr(a$, "NbOfLanes:") - (InStr(a$, "Plate:") + 6))

                    recX = Mid(a$, InStr(a$, "recX:") + 5, 4)
                    recY = Mid(a$, InStr(a$, "recY:") + 5, 4)
                    recW = Mid(a$, InStr(a$, "recW:") + 5, 4)
                    recH = Mid(a$, InStr(a$, "recH:") + 5, 4)
                Loop
                streamReader.Close()

                Dim myPen As Pen
                myPen = New Pen(Brushes.Green, 2)
                If Len(Trim(recX)) > 0 Then
                    Dim xscale As Integer = 4096 / Me.PicBoxB.Width
                    Dim yscale As Integer = 3000 / Me.PicBoxB.Height
                    Dim nCropX, nCropY, nCropWidth, nCropHeight As Integer
                    nCropX = (recX / xscale) + 50
                    nCropY = (recY / yscale)
                    nCropWidth = recW / xscale
                    nCropHeight = recH / yscale

                    Me.PicBoxB.CreateGraphics.DrawRectangle(myPen, nCropX, nCropY, nCropWidth, nCropHeight)

                    Dim xPointTxt, yPointTxt, xPointTxtS, yPointTxtS As Integer
                    Dim txtPen As Pen
                    txtPen = New Pen(Brushes.White, 2)
                    Dim txtBrush As Brush
                    txtBrush = New SolidBrush(Color.White)
                    'Text on the Image
                    xPointTxt = (recX / xscale) + 55     'Left
                    yPointTxt = (recY / yscale) + 5    'Top
                    Dim InfoBoxwidth As Integer = nCropWidth / 5
                    Me.PicBoxB.CreateGraphics.FillRectangle(txtBrush, nCropX, nCropY, InfoBoxwidth, 25)
                    Me.PicBoxB.CreateGraphics.DrawString(Lanex, New Font("Times New Roman", 12, FontStyle.Bold), New SolidBrush(Color.Black), New Point(xPointTxt, yPointTxt))

                    xPointTxtS = (recX / xscale) + 50               'Left
                    yPointTxtS = (recY / yscale) + nCropHeight      'Top
                    Me.PicBoxB.CreateGraphics.FillRectangle(txtBrush, nCropX, nCropY + nCropHeight, nCropWidth, 20)
                    Me.PicBoxB.CreateGraphics.DrawString("Plate No:" & Platetxt, New Font("Times New Roman", 12, FontStyle.Bold), New SolidBrush(Color.Black), New Point(xPointTxtS, yPointTxtS))

                    Me.PicBoxB.CreateGraphics.Dispose()
                Else
                    MsgBox("There is NO X,Y,W,H - Value Inside the Image for Draw Box")
                End If

            Catch ex As Exception
                'MsgBox(ex.Message)
                MsgBox("There is NO X,Y,W,H - Value Inside the Image for Draw Box")
            End Try
        End If
    End Sub

#Region "Bright & dark Images"
    Private Sub changeBrightness(ByRef outputImage As Image, ByVal brightNess As Single)
        Dim contrast As Single = 1.0F ' no change in contrast

        Dim adjustedBrightness As Single = brightNess - 1.0F
        'create matrix that will brighten and contrast the image
        Dim image_attr As New ImageAttributes
        Dim cm As ColorMatrix = New ColorMatrix(New Single()() _
            { _
            New Single() {contrast, 0.0, 0.0, 0.0, 0.0}, _
            New Single() {0.0, contrast, 0.0, 0.0, 0.0}, _
            New Single() {0.0, 0.0, contrast, 0.0, 0.0}, _
            New Single() {0.0, 0.0, 0.0, 1.0, 0.0}, _
            New Single() {adjustedBrightness, adjustedBrightness, adjustedBrightness, 0.0, 1.0}})

        Dim rect As Rectangle = _
            Rectangle.Round(outputImage.GetBounds(GraphicsUnit.Pixel))
        Dim wid As Integer = outputImage.Width
        Dim hgt As Integer = outputImage.Height

        Dim img As New Bitmap(wid, hgt)
        Dim gr As Graphics = Graphics.FromImage(img)

        image_attr.SetColorMatrix(cm)
        gr.DrawImage(outputImage, rect, 0, 0, wid, _
            hgt, GraphicsUnit.Pixel, image_attr)

        outputImage = img
    End Sub

    Private Sub BrightBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BrightBtn.Click
        Static brighter As Boolean = True
        Dim brightness As Single
        If brighter Then
            brightness = 1.04F
        Else
            brightness = 1.01F
        End If
        changeBrightness(PicBoxB.Image, brightness)
        brighter = Not brighter
    End Sub

    Private Sub DarkBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DarkBtn.Click
        Static brighter As Boolean = True
        Dim brightness As Single
        If brighter Then
            brightness = 0.95F
        Else
            brightness = 0.99F
        End If
        changeBrightness(PicBoxB.Image, brightness)
        brighter = Not brighter
    End Sub

    Private Sub BrightSBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BrightSBtn.Click
        Static brighter As Boolean = True
        Dim brightness As Single
        If brighter Then
            brightness = 1.04F
        Else
            brightness = 1.01F
        End If
        changeBrightness(PicBoxS.Image, brightness)
        brighter = Not brighter
    End Sub

    Private Sub DarkSBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DarkSBtn.Click
        Static brighter As Boolean = True
        Dim brightness As Single
        If brighter Then
            brightness = 0.95F
        Else
            brightness = 0.99F
        End If
        changeBrightness(PicBoxS.Image, brightness)
        brighter = Not brighter
    End Sub
#End Region

End Class
