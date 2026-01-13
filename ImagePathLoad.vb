Imports System.IO
Imports System.Xml
Module ModulePrimary
#Region " Section - Settings"
    Structure Settings_
        Shared EMI_ImagePath As String
        Shared EMI_All_Path As String
        Shared EMI_Pro_Path As String
        Shared EMI_UnPro_Path As String
        'Shared AUH_All_Path As String
        'Shared AUH_Pro_Path As String
        'Shared AUH_UnPro_Path As String
        'Shared AJM_All_Path As String
        'Shared AJM_Pro_Path As String
        'Shared AJM_UnPro_Path As String
        'Shared DXB_All_Path As String
        'Shared DXB_Pro_Path As String
        'Shared DXB_UnPro_Path As String
        'Shared FUJ_All_Path As String
        'Shared FUJ_Pro_Path As String
        'Shared FUJ_UnPro_Path As String
        'Shared RAK_All_Path As String
        'Shared RAK_Pro_Path As String
        'Shared RAK_UnPro_Path As String
        'Shared SHJ_All_Path As String
        'Shared SHJ_Pro_Path As String
        'Shared SHJ_UnPro_Path As String
        'Shared UAQ_All_Path As String
        'Shared UAQ_Pro_Path As String
        'Shared UAQ_UnPro_Path As String
    End Structure


    ''' <summary>
    ''' Read general settings data from XML file
    ''' Default image path
    ''' </summary>
    ''' 
    Public Function LoadDefaultSettings() As Boolean
        LoadDefaultSettings = Nothing
        Dim xDataDoc As New XmlDocument
        Dim xTxtReader As New XmlTextReader("Settings.xml")
        Try
            xTxtReader.WhitespaceHandling = WhitespaceHandling.None     ' ignore whitespace
            xDataDoc.Load(xTxtReader)                                   ' load the synchronized object
            Dim xNod As XmlNode = xDataDoc.DocumentElement.SelectSingleNode("Settings")
            '§_______________________________________________________________________________________________________________________________________________________________________§'
            '§_______________________________________________________________ Get General Setting data ______________________________________________________________________________§'
            Settings_.EMI_ImagePath = xNod.Item("EMI_IMG_PATH").InnerText.ToString

            Settings_.EMI_All_Path = Settings_.EMI_ImagePath
            Settings_.EMI_Pro_Path = Settings_.EMI_All_Path & "\Processed"
            If Not Directory.Exists(Settings_.EMI_Pro_Path) Then
                Directory.CreateDirectory(Settings_.EMI_Pro_Path)
            End If
            Settings_.EMI_UnPro_Path = Settings_.EMI_All_Path & "\UnProcessed"
            If Not Directory.Exists(Settings_.EMI_UnPro_Path) Then
                Directory.CreateDirectory(Settings_.EMI_UnPro_Path)
            End If

        Catch ex As Exception
            LoadDefaultSettings = False
            MessageBox.Show("Error while try to read general settings data " & vbNewLine & ex.Message & vbNewLine & " Please, Call Technical support ", "Read settings file", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            xTxtReader.Close()
        End Try
    End Function
#End Region

#Region " Section - Write Log"
    ''' <summary>
    ''' Write Log data to logs file 
    ''' </summary>
    ''' <param name="WriteTo">Type of log file want to write on ,[EXCEPTION, DOWNLOAD_EXCEPTION, ... etc]</param>
    ''' <param name="StrData">The string line added to log file</param>
    ''' <remarks></remarks>
    Public Sub WriteLog(ByVal WriteTo As String, ByVal StrData As String)
        Try
            Dim StrDate As String = Now.ToLongDateString & "  " & Now.TimeOfDay.ToString
            Dim StrDateLog As String = Now.ToLongDateString

            Select Case WriteTo
                Case "EXCEPTION"
                    Dim xStrWriter As New StreamWriter("General_Exception.log", True)
                    StrData = StrDate & vbTab & StrData
                    xStrWriter.WriteLine(StrData)
                    xStrWriter.Dispose()
                Case "PROCESSED"
                    Dim xStrWriter As New StreamWriter("Processed_Information.log", True)
                    StrData = StrDate & vbTab & StrData
                    xStrWriter.WriteLine(StrData)
                    xStrWriter.Dispose()
                Case "UNPROCESSED"
                    Dim xStrWriter As New StreamWriter("Unprocessed_Information.log", True)
                    StrData = StrDate & vbTab & StrData
                    xStrWriter.WriteLine(StrData)
                    xStrWriter.Dispose()
            End Select
        Catch ex As Exception
            WriteLog("EXCEPTION", "ModulePrimary - WriteLog" & vbTab & ex.Message)
            MessageBox.Show(ex.Message, "ModulePrimary - WriteLog", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#End Region

End Module