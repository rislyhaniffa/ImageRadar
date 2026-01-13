<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ImageRadar
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.RefreshBtn = New System.Windows.Forms.Button()
        Me.ZoomInBtn = New System.Windows.Forms.Button()
        Me.ZoomOutBtn = New System.Windows.Forms.Button()
        Me.BrightBtn = New System.Windows.Forms.Button()
        Me.DarkBtn = New System.Windows.Forms.Button()
        Me.NextBtn = New System.Windows.Forms.Button()
        Me.PreviewBtn = New System.Windows.Forms.Button()
        Me.DBtn = New System.Windows.Forms.Button()
        Me.UnprocessBtn = New System.Windows.Forms.Button()
        Me.ProcessBtn = New System.Windows.Forms.Button()
        Me.BrightSBtn = New System.Windows.Forms.Button()
        Me.DarkSBtn = New System.Windows.Forms.Button()
        Me.ImageLocTxtBox = New System.Windows.Forms.TextBox()
        Me.PlateInfoTxtBox = New System.Windows.Forms.TextBox()
        Me.PlatNoTxtBox = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PicBoxB = New System.Windows.Forms.PictureBox()
        Me.PicBoxS = New System.Windows.Forms.PictureBox()
        Me.ProcessTxtBox = New System.Windows.Forms.TextBox()
        Me.UnprocessTxtBox = New System.Windows.Forms.TextBox()
        Me.ImageListCountTxtBox = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ImageListViews = New System.Windows.Forms.ListView()
        Me.colFileName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        CType(Me.PicBoxB, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicBoxS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(584, 59)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(70, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Plate Infor"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(822, 361)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(110, 18)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Plate Number"
        '
        'RefreshBtn
        '
        Me.RefreshBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RefreshBtn.Location = New System.Drawing.Point(17, 95)
        Me.RefreshBtn.Name = "RefreshBtn"
        Me.RefreshBtn.Size = New System.Drawing.Size(95, 36)
        Me.RefreshBtn.TabIndex = 2
        Me.RefreshBtn.Text = "Refresh"
        Me.RefreshBtn.UseVisualStyleBackColor = True
        '
        'ZoomInBtn
        '
        Me.ZoomInBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ZoomInBtn.Location = New System.Drawing.Point(17, 137)
        Me.ZoomInBtn.Name = "ZoomInBtn"
        Me.ZoomInBtn.Size = New System.Drawing.Size(95, 36)
        Me.ZoomInBtn.TabIndex = 3
        Me.ZoomInBtn.Text = "Zoom In"
        Me.ZoomInBtn.UseVisualStyleBackColor = True
        '
        'ZoomOutBtn
        '
        Me.ZoomOutBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ZoomOutBtn.Location = New System.Drawing.Point(17, 179)
        Me.ZoomOutBtn.Name = "ZoomOutBtn"
        Me.ZoomOutBtn.Size = New System.Drawing.Size(95, 36)
        Me.ZoomOutBtn.TabIndex = 4
        Me.ZoomOutBtn.Text = "Zoom Out"
        Me.ZoomOutBtn.UseVisualStyleBackColor = True
        '
        'BrightBtn
        '
        Me.BrightBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BrightBtn.Location = New System.Drawing.Point(17, 305)
        Me.BrightBtn.Name = "BrightBtn"
        Me.BrightBtn.Size = New System.Drawing.Size(95, 36)
        Me.BrightBtn.TabIndex = 5
        Me.BrightBtn.Text = "Bright"
        Me.BrightBtn.UseVisualStyleBackColor = True
        '
        'DarkBtn
        '
        Me.DarkBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DarkBtn.Location = New System.Drawing.Point(17, 347)
        Me.DarkBtn.Name = "DarkBtn"
        Me.DarkBtn.Size = New System.Drawing.Size(95, 36)
        Me.DarkBtn.TabIndex = 6
        Me.DarkBtn.Text = "Dark"
        Me.DarkBtn.UseVisualStyleBackColor = True
        '
        'NextBtn
        '
        Me.NextBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NextBtn.Location = New System.Drawing.Point(17, 263)
        Me.NextBtn.Name = "NextBtn"
        Me.NextBtn.Size = New System.Drawing.Size(95, 36)
        Me.NextBtn.TabIndex = 7
        Me.NextBtn.Text = "Next"
        Me.NextBtn.UseVisualStyleBackColor = True
        '
        'PreviewBtn
        '
        Me.PreviewBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PreviewBtn.Location = New System.Drawing.Point(17, 221)
        Me.PreviewBtn.Name = "PreviewBtn"
        Me.PreviewBtn.Size = New System.Drawing.Size(95, 36)
        Me.PreviewBtn.TabIndex = 8
        Me.PreviewBtn.Text = "Previous"
        Me.PreviewBtn.UseVisualStyleBackColor = True
        '
        'DBtn
        '
        Me.DBtn.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DBtn.Location = New System.Drawing.Point(17, 389)
        Me.DBtn.Name = "DBtn"
        Me.DBtn.Size = New System.Drawing.Size(95, 36)
        Me.DBtn.TabIndex = 9
        Me.DBtn.Text = "Detect"
        Me.DBtn.UseVisualStyleBackColor = True
        '
        'UnprocessBtn
        '
        Me.UnprocessBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UnprocessBtn.Location = New System.Drawing.Point(816, 429)
        Me.UnprocessBtn.Name = "UnprocessBtn"
        Me.UnprocessBtn.Size = New System.Drawing.Size(96, 31)
        Me.UnprocessBtn.TabIndex = 10
        Me.UnprocessBtn.Text = "Un Process"
        Me.UnprocessBtn.UseVisualStyleBackColor = True
        '
        'ProcessBtn
        '
        Me.ProcessBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProcessBtn.Location = New System.Drawing.Point(816, 389)
        Me.ProcessBtn.Name = "ProcessBtn"
        Me.ProcessBtn.Size = New System.Drawing.Size(75, 31)
        Me.ProcessBtn.TabIndex = 11
        Me.ProcessBtn.Text = "Process"
        Me.ProcessBtn.UseVisualStyleBackColor = True
        '
        'BrightSBtn
        '
        Me.BrightSBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BrightSBtn.Location = New System.Drawing.Point(1053, 355)
        Me.BrightSBtn.Name = "BrightSBtn"
        Me.BrightSBtn.Size = New System.Drawing.Size(75, 31)
        Me.BrightSBtn.TabIndex = 12
        Me.BrightSBtn.Text = "Bright"
        Me.BrightSBtn.UseVisualStyleBackColor = True
        '
        'DarkSBtn
        '
        Me.DarkSBtn.Font = New System.Drawing.Font("Tahoma", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DarkSBtn.Location = New System.Drawing.Point(1134, 355)
        Me.DarkSBtn.Name = "DarkSBtn"
        Me.DarkSBtn.Size = New System.Drawing.Size(75, 31)
        Me.DarkSBtn.TabIndex = 13
        Me.DarkSBtn.Text = "Dark"
        Me.DarkSBtn.UseVisualStyleBackColor = True
        '
        'ImageLocTxtBox
        '
        Me.ImageLocTxtBox.Location = New System.Drawing.Point(17, 56)
        Me.ImageLocTxtBox.Name = "ImageLocTxtBox"
        Me.ImageLocTxtBox.Size = New System.Drawing.Size(561, 24)
        Me.ImageLocTxtBox.TabIndex = 14
        '
        'PlateInfoTxtBox
        '
        Me.PlateInfoTxtBox.Location = New System.Drawing.Point(660, 56)
        Me.PlateInfoTxtBox.Name = "PlateInfoTxtBox"
        Me.PlateInfoTxtBox.Size = New System.Drawing.Size(548, 24)
        Me.PlateInfoTxtBox.TabIndex = 15
        '
        'PlatNoTxtBox
        '
        Me.PlatNoTxtBox.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlatNoTxtBox.Location = New System.Drawing.Point(938, 357)
        Me.PlatNoTxtBox.Name = "PlatNoTxtBox"
        Me.PlatNoTxtBox.Size = New System.Drawing.Size(104, 26)
        Me.PlatNoTxtBox.TabIndex = 16
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.Highlight
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(-6, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(1390, 34)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "                                                                  Image Radar App" & _
            "lication                                                              "
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PicBoxB
        '
        Me.PicBoxB.Location = New System.Drawing.Point(0, 0)
        Me.PicBoxB.Margin = New System.Windows.Forms.Padding(0)
        Me.PicBoxB.Name = "PicBoxB"
        Me.PicBoxB.Size = New System.Drawing.Size(669, 362)
        Me.PicBoxB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicBoxB.TabIndex = 18
        Me.PicBoxB.TabStop = False
        '
        'PicBoxS
        '
        Me.PicBoxS.Location = New System.Drawing.Point(817, 95)
        Me.PicBoxS.Name = "PicBoxS"
        Me.PicBoxS.Size = New System.Drawing.Size(391, 246)
        Me.PicBoxS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicBoxS.TabIndex = 19
        Me.PicBoxS.TabStop = False
        '
        'ProcessTxtBox
        '
        Me.ProcessTxtBox.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProcessTxtBox.Location = New System.Drawing.Point(897, 392)
        Me.ProcessTxtBox.Name = "ProcessTxtBox"
        Me.ProcessTxtBox.Size = New System.Drawing.Size(311, 26)
        Me.ProcessTxtBox.TabIndex = 20
        '
        'UnprocessTxtBox
        '
        Me.UnprocessTxtBox.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UnprocessTxtBox.Location = New System.Drawing.Point(918, 431)
        Me.UnprocessTxtBox.Name = "UnprocessTxtBox"
        Me.UnprocessTxtBox.Size = New System.Drawing.Size(290, 26)
        Me.UnprocessTxtBox.TabIndex = 21
        '
        'ImageListCountTxtBox
        '
        Me.ImageListCountTxtBox.Font = New System.Drawing.Font("Tahoma", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImageListCountTxtBox.Location = New System.Drawing.Point(19, 431)
        Me.ImageListCountTxtBox.Name = "ImageListCountTxtBox"
        Me.ImageListCountTxtBox.Size = New System.Drawing.Size(92, 28)
        Me.ImageListCountTxtBox.TabIndex = 25
        Me.ImageListCountTxtBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.PicBoxB)
        Me.Panel1.Location = New System.Drawing.Point(128, 95)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(669, 362)
        Me.Panel1.TabIndex = 26
        '
        'ImageListViews
        '
        Me.ImageListViews.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ImageListViews.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colFileName})
        Me.ImageListViews.Font = New System.Drawing.Font("Tahoma", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImageListViews.FullRowSelect = True
        Me.ImageListViews.HideSelection = False
        Me.ImageListViews.Location = New System.Drawing.Point(19, 476)
        Me.ImageListViews.MultiSelect = False
        Me.ImageListViews.Name = "ImageListViews"
        Me.ImageListViews.Size = New System.Drawing.Size(1190, 183)
        Me.ImageListViews.TabIndex = 27
        Me.ImageListViews.UseCompatibleStateImageBehavior = False
        Me.ImageListViews.View = System.Windows.Forms.View.Details
        '
        'colFileName
        '
        Me.colFileName.Text = "File Name"
        Me.colFileName.Width = 1200
        '
        'ImageRadar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1229, 675)
        Me.Controls.Add(Me.ImageListViews)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ImageListCountTxtBox)
        Me.Controls.Add(Me.UnprocessTxtBox)
        Me.Controls.Add(Me.ProcessTxtBox)
        Me.Controls.Add(Me.PicBoxS)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PlatNoTxtBox)
        Me.Controls.Add(Me.PlateInfoTxtBox)
        Me.Controls.Add(Me.ImageLocTxtBox)
        Me.Controls.Add(Me.DarkSBtn)
        Me.Controls.Add(Me.BrightSBtn)
        Me.Controls.Add(Me.ProcessBtn)
        Me.Controls.Add(Me.UnprocessBtn)
        Me.Controls.Add(Me.DBtn)
        Me.Controls.Add(Me.PreviewBtn)
        Me.Controls.Add(Me.NextBtn)
        Me.Controls.Add(Me.DarkBtn)
        Me.Controls.Add(Me.BrightBtn)
        Me.Controls.Add(Me.ZoomOutBtn)
        Me.Controls.Add(Me.ZoomInBtn)
        Me.Controls.Add(Me.RefreshBtn)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "ImageRadar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Image Radar Application"
        CType(Me.PicBoxB, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicBoxS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RefreshBtn As System.Windows.Forms.Button
    Friend WithEvents ZoomInBtn As System.Windows.Forms.Button
    Friend WithEvents ZoomOutBtn As System.Windows.Forms.Button
    Friend WithEvents BrightBtn As System.Windows.Forms.Button
    Friend WithEvents DarkBtn As System.Windows.Forms.Button
    Friend WithEvents NextBtn As System.Windows.Forms.Button
    Friend WithEvents PreviewBtn As System.Windows.Forms.Button
    Friend WithEvents DBtn As System.Windows.Forms.Button
    Friend WithEvents UnprocessBtn As System.Windows.Forms.Button
    Friend WithEvents ProcessBtn As System.Windows.Forms.Button
    Friend WithEvents BrightSBtn As System.Windows.Forms.Button
    Friend WithEvents DarkSBtn As System.Windows.Forms.Button
    Friend WithEvents ImageLocTxtBox As System.Windows.Forms.TextBox
    Friend WithEvents PlateInfoTxtBox As System.Windows.Forms.TextBox
    Friend WithEvents PlatNoTxtBox As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PicBoxB As System.Windows.Forms.PictureBox
    Friend WithEvents PicBoxS As System.Windows.Forms.PictureBox
    Friend WithEvents ProcessTxtBox As System.Windows.Forms.TextBox
    Friend WithEvents UnprocessTxtBox As System.Windows.Forms.TextBox
    Friend WithEvents ImageListView As System.Windows.Forms.ListView
    Friend WithEvents ImageListCountTxtBox As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ImageListViews As System.Windows.Forms.ListView
    Friend WithEvents colFileName As System.Windows.Forms.ColumnHeader

End Class
