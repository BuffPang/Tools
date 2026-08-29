Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic
Imports System.Diagnostics
Public Class Form1

    Inherits System.Windows.Forms.Form

    Private Declare Function RegisterHotKey Lib "user32" (ByVal hWnd As IntPtr, ByVal id As Integer, ByVal fsModifier As Integer, ByVal vk As Integer) As Integer
    Private Declare Sub UnregisterHotKey Lib "user32" (ByVal hWnd As IntPtr, ByVal id As Integer)
    Private Const Key_NONE As Integer = &H0
    Private Const WM_HOTKEY As Integer = &H312

    Private Declare Ansi Function GetPrivateProfileString Lib "kernel32.dll" Alias "GetPrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Int32, ByVal lpFileName As String) As Int32
    Private Declare Ansi Function WritePrivateProfileString Lib "kernel32.dll" Alias "WritePrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpString As String, ByVal lpFileName As String) As Int32

    Public Function INI_ReadValueFromFile(ByVal strSection As String, ByVal strKey As String, ByVal strDefault As String, ByVal strFile As String) As String

        Dim strTemp As String = Space(1024), lLength As Integer
        lLength = GetPrivateProfileString(strSection, strKey, strDefault, strTemp, strTemp.Length, strFile)
        Return (strTemp.Substring(0, lLength))
    End Function

    Public Function INI_WriteValueToFile(ByVal strSection As String, ByVal strKey As String, ByVal strValue As String, ByVal strFile As String) As Boolean
        Return (Not (WritePrivateProfileString(strSection, strKey, strValue, strFile) = 0))
    End Function

    Private Sub ReadItemList()
        Try
            With OpenFileDialog3
                .InitialDirectory = Application.StartupPath
                .FileName = "ItemList.txt"
                .RestoreDirectory = True
                Dim fs As New FileStream(OpenFileDialog3.FileName, FileMode.Open, FileAccess.Read)
                Dim strmReader As New StreamReader(fs)
                Dim line As String = strmReader.ReadLine()      ' erste Zeile lesen
                Dim start As Integer = 0
                Do While line <> Nothing
                    Dim ende As Integer = line.IndexOf("	", start)    ' Ende des ersten Eintrags
                    Dim s1 As String = line.Substring(start, ende)    ' ersten Eintrag lesen
                    start = ende + 1                         ' Anfang des zweiten Eintrags
                    ende = line.IndexOf("	", start)          ' Ende des zweiten Eintrags
                    Dim s2 As String = line.Substring(start, ende - start)   ' zweiten Eintrag lesen
                    start = ende + 1                            ' Anfang des letzten Eintrags 
                    Dim s3 As String = line.Substring(start)    ' letzten Eintrag lesen
                    Dim lvi As New ListViewItem(New String() {s1, s2, s3})
                    ListView1.Items.Add(lvi)
                    start = 0                               ' Zurücksetzen
                    line = strmReader.ReadLine()            ' nächste Zeile lesen
                Loop
                strmReader.Close()
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ReadHonorList()
        Try
            With OpenFileDialog4
                .InitialDirectory = Application.StartupPath
                .FileName = "HonorList.txt"
                .RestoreDirectory = True
                Dim fs As New FileStream(OpenFileDialog4.FileName, FileMode.Open, FileAccess.Read)
                Dim strmReader As New StreamReader(fs)
                Dim line As String = strmReader.ReadLine()      ' erste Zeile lesen
                Dim start As Integer = 0
                Do While line <> Nothing
                    Dim ende As Integer = line.IndexOf("	", start)    ' Ende des ersten Eintrags
                    Dim s1 As String = line.Substring(start, ende)    ' ersten Eintrag lesen
                    start = ende + 1                         ' Anfang des zweiten Eintrags
                    ende = line.IndexOf("	", start)          ' Ende des zweiten Eintrags
                    Dim s2 As String = line.Substring(start, ende - start)   ' zweiten Eintrag lesen
                    start = ende + 1                            ' Anfang des letzten Eintrags 
                    Dim s3 As String = line.Substring(start)    ' letzten Eintrag lesen
                    Dim lvi As New ListViewItem(New String() {s1, s2, s3})
                    ListView3.Items.Add(lvi)
                    start = 0                               ' Zurücksetzen
                    line = strmReader.ReadLine()            ' nächste Zeile lesen
                Loop
                strmReader.Close()
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ReadMonsterList()
        Try
            With OpenFileDialog5
                .InitialDirectory = Application.StartupPath
                .FileName = "MonsterList.txt"
                .RestoreDirectory = True
                Dim fs As New FileStream(OpenFileDialog5.FileName, FileMode.Open, FileAccess.Read)
                Dim strmReader As New StreamReader(fs)
                Dim line As String = strmReader.ReadLine()      ' erste Zeile lesen
                Dim start As Integer = 0
                Do While line <> Nothing
                    Dim ende As Integer = line.IndexOf("	", start)    ' Ende des ersten Eintrags
                    Dim s1 As String = line.Substring(start, ende)    ' ersten Eintrag lesen
                    start = ende + 1                         ' Anfang des zweiten Eintrags
                    ende = line.IndexOf("	", start)          ' Ende des zweiten Eintrags
                    Dim s2 As String = line.Substring(start, ende - start)   ' zweiten Eintrag lesen
                    start = ende + 1                            ' Anfang des letzten Eintrags 
                    Dim s3 As String = line.Substring(start)    ' letzten Eintrag lesen
                    Dim lvi As New ListViewItem(New String() {s1, s2, s3})
                    ListView2.Items.Add(lvi)
                    start = 0                               ' Zurücksetzen
                    line = strmReader.ReadLine()            ' nächste Zeile lesen
                Loop
                strmReader.Close()
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function CallWebPage(ByVal url As String)
        Dim httpRequest As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(url)
        Dim httpResponse As System.Net.HttpWebResponse = httpRequest.GetResponse()
        Dim reader As System.IO.StreamReader = New System.IO.StreamReader(httpResponse.GetResponseStream)
        Dim httpContent As String = reader.ReadToEnd
        Return httpContent
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_HOTKEY Then
            Select Case m.WParam
                Case 1
                    Try
                        Call AppActivate("FLYFF")
                        SendKeys.Send("{ENTER}")
                        SendKeys.Send(CMD.Text)
                        SendKeys.Send("{ENTER}")
                    Catch
                        MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
                    End Try
            End Select
        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub Form1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If CheckBox1.Checked = True Then
            If e.KeyCode = Keys.NumPad0 Then
                MsgBox(Form2.SCUT_GER.Text, MsgBoxStyle.Information, "Short Cuts")
            ElseIf e.KeyCode = Keys.NumPad1 Then
                MsgBox(Form2.LOG_GER.Text, MsgBoxStyle.Information, "Change Log")
            ElseIf e.KeyCode = Keys.NumPad5 Then
                If CMD.Text = "" Then
                    MsgBox("Es ist kein Command in der Box.", MsgBoxStyle.Information, "Info")
                Else
                    If ListView5.Items.Count >= 5 Then
                        MsgBox("Du hast bereits 5 Befehle gespeichert. Lösche bitte einen um diesen einzufügen.", MsgBoxStyle.Information, "Info")
                    Else
                        ListView5.Items.Add(CMD.Text)
                    End If
                End If
            ElseIf e.KeyCode = Keys.NumPad9 Then
                Me.Close()
            End If
        Else
            ' nichts
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Patch As String = "1.7"
        INFO.Text = ""

        Dim nTime As Date = Now
        Me.Text &= " - Patch " + Patch
        Me.Text &= "                         ~* Coded by Sedrika *~"

        If File.Exists(Application.StartupPath + "\MonsterList.txt") = False And File.Exists(Application.StartupPath + "\ItemList.txt") = False And File.Exists(Application.StartupPath + "\HonorList.txt") = False Then
            Time.Text = "Keine Resourcen zum laden gefunden."
        Else
            Time.Text &= Format$(Now.Subtract(nTime).TotalSeconds, " 0.#### Sekunden.")
        End If

        RegisterHotKey(Me.Handle, 1, Key_NONE, Keys.F10)

        ReDim pListe(pmax - 1)
        ' Datensätze initialisieren:
        For i As Integer = 0 To pListe.Length - 1
            pListe(i).MapName = String.Empty
            pListe(i).ID = String.Empty
            pListe(i).X = String.Empty
            pListe(i).Y = String.Empty
            pListe(i).Z = String.Empty
        Next i
        readFile()     ' Datei lesen bzw. neu erzeugen
        anzeigen()

        If File.Exists(Application.StartupPath + "\MonsterList.txt") = False Then
            'MsgBox("MonsterList.txt wurde nicht gefunden.", MsgBoxStyle.OkOnly, "MonsterList")
        Else
            ReadMonsterList()
        End If

        If File.Exists(Application.StartupPath + "\ItemList.txt") = False Then
            'MsgBox("ItemList.txt wurde nicht gefunden.", MsgBoxStyle.OkOnly, "ItemList")
        Else
            ReadItemList()
        End If

        If File.Exists(Application.StartupPath + "\HonorList.txt") = False Then
            'MsgBox("HonorList.txt wurde nicht gefunden.", MsgBoxStyle.OkOnly, "HonorList")
        Else
            ReadHonorList()
        End If

        If File.Exists(Application.StartupPath + "\Notizen.txt") = False Then

        Else
            Call OpenTextfile(ListView4)
        End If
    End Sub

    Private Structure Teleport                    ' Struktur definieren
        Dim MapName As String
        Dim ID As String
        Dim X As String
        Dim Y As String
        Dim Z As String
    End Structure

    Private pmax As Int32 = 100                 ' maximale Anzahl Teleport Positionen
    Private pListe() As Teleport                 ' statisches Array aus Strukturvariablen
    Private pos As Integer = 0

    ' Anzeigen eines Datensatzes:
    Private Sub anzeigen()
        Label14.Text = (pos + 1).ToString()
        MapName.Text = pListe(pos).MapName
        ID.Text = pListe(pos).ID
        X.Text = pListe(pos).X
        Y.Text = pListe(pos).Y
        Z.Text = pListe(pos).Z
    End Sub

    Private Sub speichern()
        pListe(pos).MapName = MapName.Text
        pListe(pos).ID = ID.Text
        pListe(pos).X = X.Text
        pListe(pos).Y = Y.Text
        pListe(pos).Z = Z.Text
    End Sub

    Private Sub Button34_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button34.Click
        If pos < pmax - 1 Then            ' Anschlagkontrolle
            speichern()
            pos += 1
            anzeigen()
        End If
    End Sub

    Private Sub Button35_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button35.Click
        If pos > 0 Then               ' Anschlagkontrolle
            speichern()
            pos -= 1
            anzeigen()
        End If
    End Sub

    Private pfad As String = ".\TeleportList.dat"

    Private Sub readFile()
        Dim rStream As New FileStream(pfad, FileMode.OpenOrCreate, FileAccess.Read)
        Dim binReader As New BinaryReader(rStream)
        If rStream.Length > 0 Then                ' nicht bei neu erzeugter Datei
            For i As Integer = 0 To pmax - 1
                pListe(i).MapName = binReader.ReadString()
                pListe(i).ID = binReader.ReadString()
                pListe(i).X = binReader.ReadString()
                pListe(i).Y = binReader.ReadString()
                pListe(i).Z = binReader.ReadString()
            Next i
        End If
        binReader.Close()
        rStream.Close()
    End Sub

    Private Sub writeFile()
        Dim wStream As New FileStream(pfad, FileMode.OpenOrCreate, FileAccess.Write)
        Dim binWriter As New BinaryWriter(wStream)
        For i As Integer = 0 To pmax - 1
            binWriter.Write(pListe(i).MapName)
            binWriter.Write(pListe(i).ID)
            binWriter.Write(pListe(i).X)
            binWriter.Write(pListe(i).Y)
            binWriter.Write(pListe(i).Z)
        Next i
        binWriter.Flush()   ' Puffer => Disk
        binWriter.Close()
        wStream.Close()
    End Sub


    Private Sub Form1_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        speichern()        ' aktuellen Datensatz im Array sichern
        writeFile()        ' Arrayinhalt in Datei abspeichern
        UnregisterHotKey(Me.Handle, 1)
        Call ListViewSave(ListView4)
    End Sub

    Private Sub delay(ByVal zeit As Integer)
        Dim zeit1 As Integer = System.Environment.TickCount
        While (System.Environment.TickCount - zeit1) < zeit
            Application.DoEvents()
        End While
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        CMD.Text = "/onekill"
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        CMD.Text = "/noonekill"
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        CMD.Text = "/invisible"
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        CMD.Text = "/noinvisible"
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        CMD.Text = "/undying"
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        CMD.Text = "/undying2"
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        CMD.Text = "/noundying"
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        If ComboBox1.Text = "Strengh (STR)" Then
            Form2.ComboBox1.Text = "STR"
        ElseIf ComboBox1.Text = "Stamina (STA)" Then
            Form2.ComboBox1.Text = "STA"
        ElseIf ComboBox1.Text = "Dextary (DEX)" Then
            Form2.ComboBox1.Text = "DEX"
        ElseIf ComboBox1.Text = "Intelligence (INT)" Then
            Form2.ComboBox1.Text = "INT"
        ElseIf ComboBox1.Text = "All" Then
            Form2.ComboBox1.Text = "ALL"
        End If
        CMD.Text = "/stat " + Form2.ComboBox1.Text + " " + TextBox1.Text
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        If ComboBox3.Text = "Normal" Then
            Form2.TextBox1.Text = ""
        ElseIf ComboBox3.Text = "Master" Then
            Form2.TextBox1.Text = " 1"
        ElseIf ComboBox3.Text = "Hero" Then
            Form2.TextBox1.Text = " 2"
        End If
        CMD.Text = "/level " + ComboBox2.Text + " " + ComboBox4.Text + Form2.TextBox1.Text
    End Sub

    Private Sub ComboBox3_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox3.MouseHover
        INFO.Text = "Der Status, des Jobs."
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged
        If ComboBox3.Text = "Normal" Then
            ComboBox4.Items.Clear()
            ComboBox4.Text = ("1")
            ComboBox4.BeginUpdate()
            For i As Integer = 1 To 120
                ComboBox4.Items.Add(i.ToString())
            Next i
            ComboBox4.EndUpdate()
            ComboBox2.Text = "Vargrant"
            ComboBox2.Items.Clear()
            ComboBox2.Items.Add("Vargrant")
            ComboBox2.Items.Add("Mercanary")
            ComboBox2.Items.Add("Assist")
            ComboBox2.Items.Add("Acrobat")
            ComboBox2.Items.Add("Magician")
            ComboBox2.Items.Add("Blade")
            ComboBox2.Items.Add("Knight")
            ComboBox2.Items.Add("Billposter")
            ComboBox2.Items.Add("Ringmaster")
            ComboBox2.Items.Add("Elementor")
            ComboBox2.Items.Add("Psykeeper")
            ComboBox2.Items.Add("Jester")
            ComboBox2.Items.Add("Ranger")
        ElseIf ComboBox3.Text = "Master" Then
            ComboBox4.Items.Clear()
            ComboBox4.Text = ("60")
            ComboBox4.BeginUpdate()
            For i As Integer = 60 To 120
                ComboBox4.Items.Add(i.ToString())
            Next i
            ComboBox4.EndUpdate()
            ComboBox2.Text = "Blade"
            ComboBox2.Items.Clear()
            ComboBox2.Items.Add("Blade")
            ComboBox2.Items.Add("Knight")
            ComboBox2.Items.Add("Billposter")
            ComboBox2.Items.Add("Ringmaster")
            ComboBox2.Items.Add("Elementor")
            ComboBox2.Items.Add("Psykeeper")
            ComboBox2.Items.Add("Jester")
            ComboBox2.Items.Add("Ranger")
        ElseIf ComboBox3.Text = "Hero" Then
            ComboBox4.Items.Clear()
            ComboBox4.Text = ("121")
            ComboBox4.Items.Add("121")
            ComboBox2.Text = "Blade"
            ComboBox2.Items.Clear()
            ComboBox2.Items.Add("Blade")
            ComboBox2.Items.Add("Knight")
            ComboBox2.Items.Add("Billposter")
            ComboBox2.Items.Add("Ringmaster")
            ComboBox2.Items.Add("Elementor")
            ComboBox2.Items.Add("Psykeeper")
            ComboBox2.Items.Add("Jester")
            ComboBox2.Items.Add("Ranger")
        End If
    End Sub

    Private Sub CLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CLog.Click
        MsgBox(Form2.LOG_GER.Text, MsgBoxStyle.Information, "Change Log")
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If CMD.Text = "" Then
            MsgBox("Nichts zum Kopieren da!", MsgBoxStyle.Information, "Info")
        Else
            Clipboard.SetText(CMD.Text)
        End If
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        CMD.Text = "/summon " + TextBox3.Text
    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click
        CMD.Text = "/out " + TextBox3.Text
    End Sub

    Private Sub Button16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button16.Click
        CMD.Text = "/freeze " + TextBox3.Text
    End Sub

    Private Sub Button17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button17.Click
        CMD.Text = "/nofreeze " + TextBox3.Text
    End Sub

    Private Sub Button18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button18.Click
        CMD.Text = "/notalk " + TextBox3.Text
    End Sub

    Private Sub Button19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button19.Click
        CMD.Text = "/talk " + TextBox3.Text
    End Sub

    Private Sub Button20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button20.Click
        CMD.Text = "/ip " + TextBox3.Text
    End Sub

    Private Sub Button21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button21.Click
        CMD.Text = "/Mute " + TextBox3.Text + " " + TextBox2.Text
    End Sub

    Private Sub Button22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button22.Click
        CMD.Text = "/RemoveQuest " + TextBox3.Text
    End Sub

    Private Sub Button23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button23.Click
        CMD.Text = "/ci2 " + TextBox9.Text + " " + Form2.TextBox6.Text
    End Sub

    Private Sub ComboBox9_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox9.SelectedIndexChanged
        If ComboBox9.Text = "+1 STR" Then
            Form2.TextBox6.Text = "1"
        ElseIf ComboBox9.Text = "+1 DEX" Then
            Form2.TextBox6.Text = "2"
        ElseIf ComboBox9.Text = "+1 INT" Then
            Form2.TextBox6.Text = "3"
        ElseIf ComboBox9.Text = "+1 STA" Then
            Form2.TextBox6.Text = "4"
        ElseIf ComboBox9.Text = "+1 STA +1 STR" Then
            Form2.TextBox6.Text = "5"
        ElseIf ComboBox9.Text = "+1 STR +1 DEX" Then
            Form2.TextBox6.Text = "6"
        ElseIf ComboBox9.Text = "+1 DEX +1 STA" Then
            Form2.TextBox6.Text = "7"
        ElseIf ComboBox9.Text = "+1 INT +1 STA" Then
            Form2.TextBox6.Text = "8"
        ElseIf ComboBox9.Text = "+2 STR" Then
            Form2.TextBox6.Text = "9"
        ElseIf ComboBox9.Text = "+2 DEX" Then
            Form2.TextBox6.Text = "10"
        ElseIf ComboBox9.Text = "+2 INT" Then
            Form2.TextBox6.Text = "11"
        ElseIf ComboBox9.Text = "+2 STA" Then
            Form2.TextBox6.Text = "12"
        ElseIf ComboBox9.Text = "+2 STR +1 STA" Then
            Form2.TextBox6.Text = "13"
        ElseIf ComboBox9.Text = "+1 STR +2 STA" Then
            Form2.TextBox6.Text = "14"
        ElseIf ComboBox9.Text = "+2 STR +1 DEX" Then
            Form2.TextBox6.Text = "15"
        ElseIf ComboBox9.Text = "+1 STR +2 DEX" Then
            Form2.TextBox6.Text = "16"
        ElseIf ComboBox9.Text = "+1 STA +2 DEX" Then
            Form2.TextBox6.Text = "17"
        ElseIf ComboBox9.Text = "+1 DEX +2 STA" Then
            Form2.TextBox6.Text = "18"
        ElseIf ComboBox9.Text = "+1STA +2 INT" Then
            Form2.TextBox6.Text = "19"
        ElseIf ComboBox9.Text = "+1 INT +2 STA" Then
            Form2.TextBox6.Text = "20"
        ElseIf ComboBox9.Text = "+3 STR" Then
            Form2.TextBox6.Text = "21"
        ElseIf ComboBox9.Text = "+3 DEX" Then
            Form2.TextBox6.Text = "22"
        ElseIf ComboBox9.Text = "+3 INT" Then
            Form2.TextBox6.Text = "23"
        ElseIf ComboBox9.Text = "+3 STA" Then
            Form2.TextBox6.Text = "24"
        ElseIf ComboBox9.Text = "+2 STR +2 STA" Then
            Form2.TextBox6.Text = "25"
        ElseIf ComboBox9.Text = "+1 STR +3 STA" Then
            Form2.TextBox6.Text = "26"
        ElseIf ComboBox9.Text = "+3 STR +1 STA" Then
            Form2.TextBox6.Text = "27"
        ElseIf ComboBox9.Text = "+2 DEX +2 STR" Then
            Form2.TextBox6.Text = "28"
        ElseIf ComboBox9.Text = "+3 STR +1 DEX" Then
            Form2.TextBox6.Text = "29"
        ElseIf ComboBox9.Text = "+1 STR +3 DEX" Then
            Form2.TextBox6.Text = "30"
        ElseIf ComboBox9.Text = "+2 STA +2 DEX" Then
            Form2.TextBox6.Text = "31"
        ElseIf ComboBox9.Text = "+3 DEX +1 STA" Then
            Form2.TextBox6.Text = "32"
        ElseIf ComboBox9.Text = "+1 DEX +3 STA" Then
            Form2.TextBox6.Text = "33"
        ElseIf ComboBox9.Text = "+2 INT +2STA" Then
            Form2.TextBox6.Text = "34"
        ElseIf ComboBox9.Text = "+3 INT +1 STA" Then
            Form2.TextBox6.Text = "35"
        ElseIf ComboBox9.Text = "+1 INT +3 STA" Then
            Form2.TextBox6.Text = "36"
        ElseIf ComboBox9.Text = "+4 STR" Then
            Form2.TextBox6.Text = "37"
        ElseIf ComboBox9.Text = "+4 DEX" Then
            Form2.TextBox6.Text = "38"
        ElseIf ComboBox9.Text = "+4 INT" Then
            Form2.TextBox6.Text = "39"
        ElseIf ComboBox9.Text = "+4 STA" Then
            Form2.TextBox6.Text = "40"
        ElseIf ComboBox9.Text = "+3 STR +2 STA" Then
            Form2.TextBox6.Text = "41"
        ElseIf ComboBox9.Text = "+2 STR +3 STA" Then
            Form2.TextBox6.Text = "42"
        ElseIf ComboBox9.Text = "+3 STR +2 DEX" Then
            Form2.TextBox6.Text = "43"
        ElseIf ComboBox9.Text = "+2 STR +3 DEX" Then
            Form2.TextBox6.Text = "44"
        ElseIf ComboBox9.Text = "+3DEX +2 STA" Then
            Form2.TextBox6.Text = "45"
        ElseIf ComboBox9.Text = "+2 DEX +3 STA" Then
            Form2.TextBox6.Text = "46"
        ElseIf ComboBox9.Text = "+3 INT +2 STA" Then
            Form2.TextBox6.Text = "47"
        ElseIf ComboBox9.Text = "+2 INT +3 STA" Then
            Form2.TextBox6.Text = "48"
        End If
    End Sub

    Private Sub Button26_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button26.Click
        If TextBox8.Text > "2000000000" Then
            TextBox8.Text = "2000000000"
        End If
        CMD.Text = "/getgold " + TextBox8.Text
    End Sub

    Private Sub Button27_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button27.Click
        CMD.Text = "/ritem " + Form2.TextBox7.Text + " " + ComboBox11.Text + " " + ComboBox12.Text
    End Sub

    Private Sub ComboBox10_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox10.SelectedIndexChanged
        If ComboBox10.Text = "Fire" Then
            Form2.TextBox7.Text = "1"
        ElseIf ComboBox10.Text = "Water" Then
            Form2.TextBox7.Text = "2"
        ElseIf ComboBox10.Text = "Blitz" Then
            Form2.TextBox7.Text = "3"
        ElseIf ComboBox10.Text = "Earth" Then
            Form2.TextBox7.Text = "5"
        ElseIf ComboBox10.Text = "Wind" Then
            Form2.TextBox7.Text = "4"
        End If
    End Sub

    Private Sub Button28_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button28.Click
        CMD.Text = "/Piercing " + ComboBox13.Text
    End Sub

    Private Sub Button29_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button29.Click
        CMD.Text = "/RefineAccessory " + ComboBox14.Text
    End Sub

    Private Sub Button30_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button30.Click
        CMD.Text = "/RefineCollector " + ComboBox15.Text
    End Sub

    Private Sub Button31_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button31.Click
        Dim ValueCheck As String
        ValueCheck = 500

        If ValueCheck < Value1.Text Then
            Value1.Text = "500"
        End If
        If ValueCheck < Value2.Text Then
            Value2.Text = "500"
        End If
        If ValueCheck < Value3.Text Then
            Value3.Text = "500"
        End If

        If Value1.Text = "" = False Then
            CMD.Text = "/sro " + Form2.Slot1.Text + Value1.Text
        End If
        If Value2.Text = "" = False And Slot2.Text = "None" = False Then
            CMD.Text = "/sro " + Form2.Slot1.Text + Value1.Text + " " + Form2.Slot2.Text + Value2.Text
        End If
        If Value3.Text = "" = False And Slot3.Text = "None" = False Then
            CMD.Text = "/sro " + Form2.Slot1.Text + Value1.Text + " " + Form2.Slot2.Text + Value2.Text + " " + Form2.Slot3.Text + Value3.Text
        End If
    End Sub

    Private Sub Slot1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Slot1.SelectedIndexChanged
        If Slot1.Text = "STR" Then
            Form2.Slot1.Text = "1 "
        ElseIf Slot1.Text = "DEX" Then
            Form2.Slot1.Text = "2 "
        ElseIf Slot1.Text = "INT" Then
            Form2.Slot1.Text = "3 "
        ElseIf Slot1.Text = "STA" Then
            Form2.Slot1.Text = "4 "
        ElseIf Slot1.Text = "Kritische Trefferrate" Then
            Form2.Slot1.Text = "9 "
        ElseIf Slot1.Text = "Kritischer Schaden" Then
            Form2.Slot1.Text = "77 "
        ElseIf Slot1.Text = "Geschwindigkeit" Then
            Form2.Slot1.Text = "11 "
        ElseIf Slot1.Text = "Angriffstempo" Then
            Form2.Slot1.Text = "24 "
        ElseIf Slot1.Text = "DEF" Then
            Form2.Slot1.Text = "26 "
        ElseIf Slot1.Text = "ATK" Then
            Form2.Slot1.Text = "83 "
        ElseIf Slot1.Text = "HP" Then
            Form2.Slot1.Text = "35 "
        ElseIf Slot1.Text = "MP" Then
            Form2.Slot1.Text = "36 "
        ElseIf Slot1.Text = "FP" Then
            Form2.Slot1.Text = "37 "
        ElseIf Slot1.Text = "Magiebeschleunigung" Then
            Form2.Slot1.Text = "75 "
        End If
    End Sub

    Private Sub Slot2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Slot2.SelectedIndexChanged
        If Slot2.Text = "None" Then
            Value2.ReadOnly = True
            Value2.Text = ""
            Value3.ReadOnly = True
            Value3.Text = ""
        Else
            Value2.ReadOnly = False
        End If
        If Slot2.Text = "STR" Then
            Form2.Slot2.Text = "1 "
        ElseIf Slot2.Text = "DEX" Then
            Form2.Slot2.Text = "2 "
        ElseIf Slot2.Text = "INT" Then
            Form2.Slot2.Text = "3 "
        ElseIf Slot2.Text = "STA" Then
            Form2.Slot2.Text = "4 "
        ElseIf Slot2.Text = "Kritische Trefferrate" Then
            Form2.Slot2.Text = "9 "
        ElseIf Slot2.Text = "Kritischer Schaden" Then
            Form2.Slot2.Text = "77 "
        ElseIf Slot2.Text = "Geschwindigkeit" Then
            Form2.Slot2.Text = "11 "
        ElseIf Slot2.Text = "Angriffstempo" Then
            Form2.Slot2.Text = "24 "
        ElseIf Slot2.Text = "DEF" Then
            Form2.Slot2.Text = "26 "
        ElseIf Slot2.Text = "ATK" Then
            Form2.Slot2.Text = "83 "
        ElseIf Slot2.Text = "HP" Then
            Form2.Slot2.Text = "35 "
        ElseIf Slot2.Text = "MP" Then
            Form2.Slot2.Text = "36 "
        ElseIf Slot2.Text = "FP" Then
            Form2.Slot2.Text = "37 "
        ElseIf Slot2.Text = "Magiebeschleunigung" Then
            Form2.Slot2.Text = "75 "
        End If
    End Sub

    Private Sub Slot3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Slot3.SelectedIndexChanged
        If Slot3.Text = "None" Then
            Value3.ReadOnly = True
            Value3.Text = ""
        Else
            Value3.ReadOnly = False
            Value2.ReadOnly = False
        End If
        If Slot3.Text = "STR" Then
            Form2.Slot3.Text = "1 "
        ElseIf Slot3.Text = "DEX" Then
            Form2.Slot3.Text = "2 "
        ElseIf Slot3.Text = "INT" Then
            Form2.Slot3.Text = "3 "
        ElseIf Slot3.Text = "STA" Then
            Form2.Slot3.Text = "4 "
        ElseIf Slot3.Text = "Kritische Trefferrate" Then
            Form2.Slot3.Text = "9 "
        ElseIf Slot3.Text = "Kritischer Schaden" Then
            Form2.Slot3.Text = "77 "
        ElseIf Slot3.Text = "Geschwindigkeit" Then
            Form2.Slot3.Text = "11 "
        ElseIf Slot3.Text = "Angriffstempo" Then
            Form2.Slot3.Text = "24 "
        ElseIf Slot3.Text = "DEF" Then
            Form2.Slot3.Text = "26 "
        ElseIf Slot3.Text = "ATK" Then
            Form2.Slot3.Text = "83 "
        ElseIf Slot3.Text = "HP" Then
            Form2.Slot3.Text = "35 "
        ElseIf Slot3.Text = "MP" Then
            Form2.Slot3.Text = "36 "
        ElseIf Slot3.Text = "FP" Then
            Form2.Slot3.Text = "37 "
        ElseIf Slot3.Text = "Magiebeschleunigung" Then
            Form2.Slot3.Text = "75 "
        End If
    End Sub

    Private Sub Button32_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button32.Click
        CMD.Text = "/GenRandomOption"
    End Sub

    Private Sub Button33_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button33.Click
        CMD.Text = "/InitializeRandomOption"
    End Sub

    Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button12.Click
        CMD.Text = "/makepetfeed"
    End Sub

    Private Sub Button13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button13.Click
        CMD.Text = "/te " + ID.Text + " " + X.Text + " " + Y.Text + " " + Z.Text
    End Sub

    Private Sub Button42_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button42.Click
        CMD.Text = "/createguild"
    End Sub

    Private Sub Button43_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button43.Click
        CMD.Text = "/destroyguild"
    End Sub

    Private Sub Button44_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button44.Click
        CMD.Text = "/guildranking"
    End Sub

    Private Sub Button45_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button45.Click
        CMD.Text = "/GuildStat " & ComboBox5.Text & " " & TextBox12.Text
    End Sub

    Private Sub Button46_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button46.Click
        CMD.Text = "/PartyLevel " & TextBox13.Text
    End Sub

    Private Sub Button47_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button47.Click
        CMD.Text = "/GCIn " & TextBox14.Text
    End Sub

    Private Sub Button48_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button48.Click
        CMD.Text = "/GCOpen"
    End Sub

    Private Sub Button49_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button49.Click
        CMD.Text = "/GCNext"
    End Sub

    Private Sub Button50_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button50.Click
        CMD.Text = "/GCClose"
    End Sub

    Private Sub Button51_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button51.Click
        CMD.Text = "/FallSnow"
    End Sub

    Private Sub Button52_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button52.Click
        CMD.Text = "/StopSnow"
    End Sub

    Private Sub Button53_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button53.Click
        CMD.Text = "/FallRain"
    End Sub

    Private Sub Button54_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button54.Click
        CMD.Text = "/StopRain"
    End Sub

    Private Sub Button55_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button55.Click
        CMD.Text = "/system " & TextBox15.Text
    End Sub

    Private Sub Button56_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button56.Click
        CMD.Text = "/count"
    End Sub

    Private Sub Button57_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button57.Click
        CMD.Text = "/indirect"
    End Sub

    Private Sub Button58_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button58.Click
        CMD.Text = "/EVENTLIST"
    End Sub

    Private Sub Button60_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button60.Click
        CMD.Text = "/EVENTINFO " & TextBox16.Text
    End Sub

    Private Sub Button59_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button59.Click
        CMD.Text = "/gamesetting"
    End Sub

    Private Sub Button61_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button61.Click
        CMD.Text = "/GuildStat Logo 1"
    End Sub

    Private Sub Button62_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button62.Click
        CMD.Text = "/GuildStat Logo 2"
    End Sub

    Private Sub Button63_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button63.Click
        CMD.Text = "/GuildStat Logo 3"
    End Sub

    Private Sub Button64_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button64.Click
        CMD.Text = "/GuildStat Logo 4"
    End Sub

    Private Sub Button65_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button65.Click
        CMD.Text = "/GuildStat Logo 5"
    End Sub

    Private Sub Button66_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button66.Click
        CMD.Text = "/GuildStat Logo 6"
    End Sub

    Private Sub Button84_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button84.Click
        CMD.Text = "/GuildStat Logo 7"
    End Sub

    Private Sub Button85_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button85.Click
        CMD.Text = "/GuildStat Logo 8"
    End Sub

    Private Sub Button81_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button81.Click
        CMD.Text = "/GuildStat Logo 9"
    End Sub

    Private Sub Button76_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button76.Click
        CMD.Text = "/GuildStat Logo 10"
    End Sub

    Private Sub Button67_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button67.Click
        CMD.Text = "/GuildStat Logo 11"
    End Sub

    Private Sub Button83_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button83.Click
        CMD.Text = "/GuildStat Logo 12"
    End Sub

    Private Sub Button82_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button82.Click
        CMD.Text = "/GuildStat Logo 13"
    End Sub

    Private Sub Button80_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button80.Click
        CMD.Text = "/GuildStat Logo 14"
    End Sub

    Private Sub Button75_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button75.Click
        CMD.Text = "/GuildStat Logo 15"
    End Sub

    Private Sub Button68_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button68.Click
        CMD.Text = "/GuildStat Logo 16"
    End Sub

    Private Sub Button77_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button77.Click
        CMD.Text = "/GuildStat Logo 17"
    End Sub

    Private Sub Button78_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button78.Click
        CMD.Text = "/GuildStat Logo 18"
    End Sub

    Private Sub Button79_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button79.Click
        CMD.Text = "/GuildStat Logo 19"
    End Sub

    Private Sub Button74_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button74.Click
        CMD.Text = "/GuildStat Logo 20"
    End Sub

    Private Sub Button69_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button69.Click
        CMD.Text = "/GuildStat Logo 21"
    End Sub

    Private Sub Button70_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button70.Click
        CMD.Text = "/GuildStat Logo 22"
    End Sub

    Private Sub Button71_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button71.Click
        CMD.Text = "/GuildStat Logo 23"
    End Sub

    Private Sub Button72_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button72.Click
        CMD.Text = "/GuildStat Logo 24"
    End Sub

    Private Sub Button73_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button73.Click
        CMD.Text = "/GuildStat Logo 25"
    End Sub

    Private Sub Button86_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button86.Click
        CMD.Text = "/SetPetName " + PetName.Text
    End Sub

    Private Sub Button87_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button87.Click
        CMD.Text = "/ClearPetName"
    End Sub

    Private Sub Button88_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button88.Click
        CMD.Text = "/petexp " + ComboBox7.Text
    End Sub

    Private Sub Button89_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button89.Click
        CMD.Text = "/ci 21037 9999"
    End Sub

    Private Sub Lion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lion.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 1" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 1" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 1" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 1" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 1" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If
    End Sub

    Private Sub Button90_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button90.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 4" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 4" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 4" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 4" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 4" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If
    End Sub

    Private Sub Button91_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button91.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 3" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 3" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 3" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 3" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 3" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If

    End Sub

    Private Sub Button92_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button92.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 5" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 5" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 5" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 5" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 5" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If
    End Sub

    Private Sub Button93_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button93.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 2" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 2" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 2" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 2" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 2" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If
    End Sub

    Private Sub Button94_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button94.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 0" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 0" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 0" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 0" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 0" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If
    End Sub

    Private Sub Button95_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button95.Click
        If PetLevel.Text = "D" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 6" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "C" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 6" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "B" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 6" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "A" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 6" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + " " + ComboBox17.Text
        ElseIf PetLevel.Text = "S" Then
            CMD.Text = "/Pet " + TextBox17.Text + " 6" + " " + ComboBox16.Text + " " + TrackBar5.Value.ToString + TrackBar4.Value.ToString + TrackBar3.Value.ToString + TrackBar2.Value.ToString + TrackBar1.Value.ToString + " " + ComboBox17.Text
        End If
    End Sub

    Private Sub Button36_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button36.Click
        CMD.Text = "/InitSkillEXP"
    End Sub

    Private Sub Button37_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button37.Click
        CMD.Text = "/skilllevelAll"
    End Sub

    Private Sub Button38_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button38.Click
        CMD.Text = "/removeAllQuest"
    End Sub

    Private Sub Button39_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button39.Click
        CMD.Text = "/RemoveCompleteQuest"
    End Sub

    Private Sub Button40_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button40.Click
        CMD.Text = "/BeginQuest " & TextBox10.Text
    End Sub

    Private Sub Button41_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button41.Click
        CMD.Text = "/EndQuest " & TextBox11.Text
    End Sub

    Private Sub Button96_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button96.Click
        CMD.Text = Form2.TextBox9.Text + "commands"
    End Sub

    Private Sub Button97_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button97.Click
        CMD.Text = Form2.TextBox9.Text + "players"
    End Sub

    Private Sub Button98_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button98.Click
        CMD.Text = Form2.TextBox9.Text + "rates"
    End Sub

    Private Sub Button99_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button99.Click
        CMD.Text = Form2.TextBox9.Text + "time"
    End Sub

    Private Sub Button100_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button100.Click
        CMD.Text = Form2.TextBox9.Text + "gmlist"
    End Sub

    Private Sub Button101_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button101.Click
        CMD.Text = Form2.TextBox9.Text + "isgm " + TextBox18.Text
    End Sub

    Private Sub Button102_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button102.Click
        CMD.Text = Form2.TextBox9.Text + "get_ip" + " " + TextBox18.Text
    End Sub

    Private Sub Button103_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button103.Click
        CMD.Text = Form2.TextBox9.Text + "get_account" + " " + TextBox18.Text
    End Sub

    Private Sub Button104_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button104.Click
        CMD.Text = Form2.TextBox9.Text + "notice_gm" + " " + TextBox18.Text
    End Sub

    Private Sub Button105_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button105.Click
        CMD.Text = Form2.TextBox9.Text + "notice" + " " + TextBox18.Text
    End Sub

    Private Sub Button106_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button106.Click
        CMD.Text = Form2.TextBox9.Text + "notice_anonymous" + " " + TextBox18.Text
    End Sub

    Private Sub Button107_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button107.Click
        CMD.Text = Form2.TextBox9.Text + "ban" + " " + TextBox18.Text
    End Sub

    Private Sub Button108_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button108.Click
        CMD.Text = Form2.TextBox9.Text + "ban_account" + " " + TextBox18.Text
    End Sub

    Private Sub Button109_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button109.Click
        CMD.Text = Form2.TextBox9.Text + "ban_ip" + " " + TextBox18.Text
    End Sub

    Private Sub Button110_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button110.Click
        CMD.Text = Form2.TextBox9.Text + "unban" + " " + TextBox18.Text
    End Sub

    Private Sub Button111_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button111.Click
        CMD.Text = Form2.TextBox9.Text + "unban_ip" + " " + TextBox18.Text
    End Sub

    Private Sub Button112_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button112.Click
        CMD.Text = Form2.TextBox9.Text + "get_connections"
    End Sub

    Private Sub Button113_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button113.Click
        CMD.Text = Form2.TextBox9.Text + "outall"
    End Sub

    Private Sub Button114_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button114.Click
        CMD.Text = Form2.TextBox9.Text + "add_admin" + " " + TextBox18.Text
    End Sub

    Private Sub Button115_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button115.Click
        CMD.Text = Form2.TextBox9.Text + "remove_admin" + " " + TextBox18.Text
    End Sub

    Private Sub SCut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SCut.Click
        MsgBox(Form2.SCUT_GER.Text, MsgBoxStyle.Information, "Short Cuts")
    End Sub

    Private Sub Update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Update.Click

    End Sub

    Private Sub ListView3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView3.Click
        If ComboBox6.Text = "Yes" Then
            CMD.Text = "/hts " + Form2.TextBox3.Text + ListView3.FocusedItem.SubItems(2).Text + Form2.TextBox3.Text + " " + ListView3.FocusedItem.SubItems(1).Text
        ElseIf ComboBox6.Text = "No" Then
            CMD.Text = "/hts " + Form2.TextBox3.Text + ListView3.FocusedItem.SubItems(2).Text + Form2.TextBox3.Text + " 0"
        Else
            ComboBox6.Text = "No"
        End If

    End Sub

    Private Sub ListView2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView2.Click
        If ComboBox8.Text = "Yes" Then
            Form2.TextBox2.Text = "1"
        ElseIf ComboBox8.Text = "No" Then
            Form2.TextBox2.Text = "0"
        Else
            ComboBox8.Text = "No"
        End If
        CMD.Text = "/cn " + ListView2.FocusedItem.SubItems(1).Text + " " + TextBox7.Text + " " + Form2.TextBox2.Text
    End Sub

    Private Sub ListView1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView1.Click
        CMD.Text = "/ci " + ListView1.FocusedItem.SubItems(1).Text + " " + Text2.Text
        TextBox9.Text = ListView1.FocusedItem.SubItems(1).Text
    End Sub

    Private Sub Button117_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button117.Click
        ListView1.Items.Clear()
        ReadItemList()
    End Sub

    Private Sub PetLevel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PetLevel.Click
        If PetLevel.Text = "D" Then
            PetLevel.Text = "C"
        ElseIf PetLevel.Text = "C" Then
            PetLevel.Text = "B"
        ElseIf PetLevel.Text = "B" Then
            PetLevel.Text = "A"
        ElseIf PetLevel.Text = "A" Then
            PetLevel.Text = "S"
        ElseIf PetLevel.Text = "S" Then
            PetLevel.Text = "D"
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        CMD.Text = "%green_text" + " " + TextBox18.Text
    End Sub

    Private Sub Button24_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button24.Click
        CMD.Text = "%green_text_gm" + " " + TextBox18.Text
    End Sub

    Private Sub Button116_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button116.Click
        TextBox4.Text = TextBox4.Text.ToLower()
        If Not TextBox4.Text = "" Then
            Dim num2 As Integer = (Me.ListView1.Items.Count - 1)
            Dim i As Integer = 0
            Do While (i <= num2)
                If ((Me.ListView1.Items.Item(i).SubItems.Item(2).Text.Contains(Me.TextBox4.Text) Or Me.ListView1.Items.Item(i).SubItems.Item(2).Text.ToUpper.Contains(Me.TextBox4.Text)) Or Me.ListView1.Items.Item(i).SubItems.Item(2).Text.ToLower.Contains(Me.TextBox4.Text)) Then
                    MsgBox((Me.TextBox4.Text & " ist an der Stelle " & (Me.ListView1.Items.Item(i).Index + 1) & " in der Liste und wurde markiert!"), MsgBoxStyle.Information, "RockNetwork")
                    Me.ListView1.Select()
                    Me.ListView1.Items.Item(i).Selected = True
                End If
                i += 1
            Loop
        End If
    End Sub

    Private Sub OpenTextfile(ByRef lv As ListView)
        Dim hStream As Stream
        Dim sr As StreamReader
        Dim Element() As String
        Dim Line As String

        Try
            With OpenFileDialog6
                .InitialDirectory = Application.StartupPath
                .FileName = "Notizen.txt"
                .RestoreDirectory = True
                hStream = OpenFileDialog6.OpenFile()
                sr = New StreamReader(hStream, Encoding.Default)
                sr.BaseStream.Seek(0, SeekOrigin.Begin)
                lv.Items.Clear()
                While (sr.Peek() > -1)
                    Line = sr.ReadLine()
                    Element = Split(Line, vbTab)
                    Dim lvi As ListViewItem = New ListViewItem(Element(0)) ' Spalte 1
                    lvi.SubItems.Add(Element(1)) ' Spalte 2
                    lv.Items.Add(lvi)
                End While
                sr.Close()
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "Info")
        End Try
    End Sub

    Public Sub ListViewSave(ByRef LstVw As ListView)
        Dim ListViewContent As String = ""
        Dim Path As String = ".\Notizen.txt"

        For i As Integer = 0 To ListView4.Items.Count - 1
            'ListViewContent += LstVw.Items.Item(i).Text & vbTab
            For Int As Integer = 0 To 1
                ListViewContent += LstVw.Items.Item(i).SubItems(Int).Text + vbTab
            Next
            ListViewContent += vbNewLine
        Next

        If System.IO.File.Exists(Path) Then
            System.IO.File.Delete(Path)
        End If
        System.IO.File.AppendAllText(Path, ListViewContent)
    End Sub

    Private Sub NOTIZ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOTIZ.Click
        If DATUM.Text = "" Or EREIGNIS.Text = "" Then
            MsgBox("Bitte fülle beide Felder aus.", MsgBoxStyle.Information, "Info")
        ElseIf DATUM.Text.Contains("-") = False Then
            MsgBox("Bitte trage es in diesem Format ein:" + vbNewLine + "JJJJ-MM-TT", MsgBoxStyle.Information, "Info")
        Else
            Dim lvi As ListViewItem = New ListViewItem(DATUM.Text) ' Spalte 1
            lvi.SubItems.Add(EREIGNIS.Text) ' Spalte 2
            ListView4.Items.Add(lvi)
            ListView4.Sort()
        End If
    End Sub

    Private Sub DATUM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles DATUM.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57, 8
            Case 45, 8
            Case Else
                e.Handled = True
        End Select
    End Sub

    Private Sub RemoveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemoveToolStripMenuItem.Click
        If ListView4.Items.Count = 0 Then
            MsgBox("Kein Inhalt vorhanden.", MsgBoxStyle.Information, "Info")
        Else
            ListView4.FocusedItem.Remove()
        End If
    End Sub

    Private Sub ListView4_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView4.DoubleClick
        If ListView4.Items.Count = 0 Then
            MsgBox("Kein Inhalt vorhanden.", MsgBoxStyle.Information, "Info")
        Else
            MsgBox(ListView4.FocusedItem.SubItems(1).Text, MsgBoxStyle.Information, "Info")
        End If
    End Sub

    Private Sub SaveCommandToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveCommandToolStripMenuItem.Click
        If CMD.Text = "" Then
            MsgBox("Es ist kein Command in der Box.", MsgBoxStyle.Information, "Info")
        Else
            If ListView5.Items.Count >= 5 Then
                MsgBox("Du hast bereits 5 Befehle gespeichert. Lösche bitte einen um diesen einzufügen.", MsgBoxStyle.Information, "Info")
            Else
                ListView5.Items.Add(CMD.Text)
            End If
        End If
    End Sub

    Private Sub RemoveToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemoveToolStripMenuItem1.Click
        If ListView5.Items.Count = 0 Then
            MsgBox("Kein Inhalt vorhanden.", MsgBoxStyle.Information, "Info")
        Else
            ListView5.FocusedItem.Remove()
        End If
    End Sub

    Private Sub SendIngameToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendIngameToolStripMenuItem.Click
        If ListView5.Items.Count = 0 Then
            MsgBox("Es ist kein Command in der Box", MsgBoxStyle.Information, "Info")
        Else
            CMD.Text = ListView5.FocusedItem.Text
            delay(10)
            Try
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
            Catch
                MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
            End Try
        End If
    End Sub

    Private Sub SendAllIngameToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendAllIngameToolStripMenuItem.Click
        If ListView5.Items.Count = 0 Then
            MsgBox("Es ist kein Command in der Box", MsgBoxStyle.Information, "Info")
        ElseIf ListView5.Items.Count = 1 Then
            Try
                CMD.Text = ListView5.Items(0).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
            Catch
                MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
            End Try
        ElseIf ListView5.Items.Count = 2 Then
            Try
                CMD.Text = ListView5.Items(0).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(1).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
            Catch
                MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
            End Try
        ElseIf ListView5.Items.Count = 3 Then
            Try
                CMD.Text = ListView5.Items(0).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(1).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(2).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
            Catch
                MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
            End Try
        ElseIf ListView5.Items.Count = 4 Then
            Try
                CMD.Text = ListView5.Items(0).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(1).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(2).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(3).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
            Catch
                MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
            End Try
        ElseIf ListView5.Items.Count = 5 Then
            Try
                CMD.Text = ListView5.Items(0).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(1).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(2).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(3).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
                delay(1000)
                CMD.Text = ListView5.Items(4).Text
                Call AppActivate("FLYFF")
                SendKeys.Send("{ENTER}")
                SendKeys.Send(CMD.Text)
                SendKeys.Send("{ENTER}")
            Catch
                MsgBox("FLYFF ist nicht Aktiv.", MsgBoxStyle.Information, "Info")
            End Try
        End If
    End Sub

    Private Sub Button3_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button3.MouseHover
        INFO.Text = "Du kannst alle Gegner mit einem schlag töten."
    End Sub

    Private Sub Button4_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button4.MouseHover
        INFO.Text = "Alle Gegner wieder normal töten."
    End Sub

    Private Sub Button5_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button5.MouseHover
        INFO.Text = "Dein Character wird Unsichtbar für normale Spieler."
    End Sub

    Private Sub Button6_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button6.MouseHover
        INFO.Text = "Dein Character wird wieder Sichbar für alle."
    End Sub

    Private Sub Button7_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button7.MouseHover
        INFO.Text = "Dein Character wird unverwurdbar."
    End Sub

    Private Sub Button8_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button8.MouseHover
        INFO.Text = "Dein Character kann nicht sterben."
    End Sub

    Private Sub Button9_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button9.MouseHover
        INFO.Text = "Dein Character ist nicht mehr im Unverwundbarkeitsmodus."
    End Sub

    Private Sub MapName_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles MapName.MouseHover
        INFO.Text = "Der Platz, an dem dich die Koordinaten Teleportieren."
    End Sub

    Private Sub ID_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ID.MouseHover
        INFO.Text = "Die Map ID, an dem du Teleportiert wirst."
    End Sub

    Private Sub X_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles X.MouseHover
        INFO.Text = "Die X-Achse des gewünschten Ortes."
    End Sub

    Private Sub Y_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Y.MouseHover
        INFO.Text = "Die Y-Achse des gewünschten Ortes."
    End Sub

    Private Sub Z_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Z.MouseHover
        INFO.Text = "Die Z-Achse des gewünschten Ortes."
    End Sub

    Private Sub Button35_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button35.MouseHover
        INFO.Text = "Eine Seite zurück blättern."
    End Sub

    Private Sub Button34_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button34.MouseHover
        INFO.Text = "Eine Seite weiter blättern."
    End Sub

    Private Sub Button13_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button13.MouseHover
        INFO.Text = "Erstellt dir den Code fürs Teleportieren."
    End Sub

    Private Sub Button36_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button36.MouseHover
        INFO.Text = "Setzt alle Skills zurück."
    End Sub

    Private Sub Button37_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button37.MouseHover
        INFO.Text = "Setzt alle Skills auf Max."
    End Sub

    Private Sub Button38_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button38.MouseHover
        INFO.Text = "Löscht alle Quests, die du bisher gemacht hast."
    End Sub

    Private Sub Button39_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button39.MouseHover
        INFO.Text = "Löscht alle fertigen Quests, die du bisher gemacht hast."
    End Sub

    Private Sub Button40_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button40.MouseHover
        INFO.Text = "Beginnt eine Quest nach der ID."
    End Sub

    Private Sub TextBox10_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox10.MouseHover
        INFO.Text = "ID der Quest, die du beginnen willst."
    End Sub

    Private Sub Button41_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button41.MouseHover
        INFO.Text = "Beendet die Quest nach der ID."
    End Sub

    Private Sub TextBox11_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox11.MouseHover
        INFO.Text = "ID der Quest, die du beenden willst."
    End Sub

    Private Sub ListView3_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView3.MouseHover
        INFO.Text = "Die Rangtitel, die du auswählen kannst."
    End Sub

    Private Sub ComboBox6_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox6.MouseHover
        INFO.Text = "Yes, fürs erhalten des Rangs. No, fürs löschen des Rangs."
    End Sub

    Private Sub ComboBox2_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox2.MouseHover
        INFO.Text = "Job klassen, zwischen denen du entscheiden kannst."
    End Sub

    Private Sub ComboBox4_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox4.MouseHover
        INFO.Text = "Das gewünschte Job Level."
    End Sub

    Private Sub Button11_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button11.MouseHover
        INFO.Text = "Erstellt dir den Code für den Jobchange."
    End Sub

    Private Sub Button10_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button10.MouseHover
        INFO.Text = "Erstellt die den Code für Stats."
    End Sub

    Private Sub TextBox1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.MouseHover
        INFO.Text = "Anzahl der Stat punkte für " + ComboBox1.Text + "."
    End Sub

    Private Sub ComboBox1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox1.MouseHover
        INFO.Text = "Das gewünschte Stat."
    End Sub

    Private Sub Button1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.MouseHover
        INFO.Text = "Kopieren des Commands in der Box."
    End Sub

    Private Sub CMD_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles CMD.MouseHover
        INFO.Text = "Die Command Box, hier steht der Befehl, den du Kopieren oder in FLYFF absenden kannst."
    End Sub

    Private Sub StatusStrip1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles StatusStrip1.MouseHover
        INFO.Text = "Die Info Anzeige, hier werden Informationen zu den Elementen stehen."
    End Sub

    Private Sub Label26_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Label26.MouseHover
        INFO.Text = "Hase xD"
    End Sub

    Private Sub Update_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Update.MouseHover
        INFO.Text = "Überprüft, ob ein Update verfügbar ist."
    End Sub

    Private Sub CLog_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles CLog.MouseHover
        INFO.Text = "Zeigt dir die Change Log, zu den Patches davor."
    End Sub

    Private Sub SCut_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles SCut.MouseHover
        INFO.Text = "Zeigt die Liste der Shortcuts, diese müssen erst freigegeben werden."
    End Sub

    Private Sub Time_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Time.MouseHover
        INFO.Text = "Zeigt die zeit, in dem die gefundenen Resourcen geladen wurden."
    End Sub

    Private Sub CheckBox1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBox1.MouseHover
        INFO.Text = "Aktiviert/Deaktiviert die Shortcuts."
    End Sub

    Private Sub Label34_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Label34.MouseHover
        INFO.Text = "Bild eines NPC's."
    End Sub

    Private Sub Label23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label23.Click
        INFO.Text = "Bild eines NPC's, den Sedrika gemacht hat, mit dem Devil Set."
    End Sub

    Private Sub TextBox3_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox3.MouseHover
        INFO.Text = "Charactername des Characters, bei dem die Befehle unten ausgeführt werden."
    End Sub

    Private Sub Button14_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button14.MouseHover
        INFO.Text = "Ruft einen Character zu dir."
    End Sub

    Private Sub Button15_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button15.MouseHover
        INFO.Text = "Lässt einen Character Dissconnecten."
    End Sub

    Private Sub Button16_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button16.MouseHover
        INFO.Text = "Freezed den den Character auf der stelle, so das dieser sich nicht bewegen kann."
    End Sub

    Private Sub Button17_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button17.MouseHover
        INFO.Text = "Unfreezed den Character, so dass dieser sich wieder bewegen kann."
    End Sub

    Private Sub Button18_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button18.MouseHover
        INFO.Text = "Verbietet dem Character, am Chat teilzunehmen."
    End Sub

    Private Sub Button19_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button19.MouseHover
        INFO.Text = "Erlaubt dem Character, wieder am Chat teilzunehmen."
    End Sub

    Private Sub Button20_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button20.MouseHover
        INFO.Text = "Zeigt dir die IP-Adresse des Characters an."
    End Sub

    Private Sub Button21_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button21.MouseHover
        INFO.Text = "Verbietet dem ausgewählten Character am Chat teilzunehmen für die angegebene Zeit."
    End Sub

    Private Sub TextBox2_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox2.MouseHover
        INFO.Text = "Zeit, die der Character nicht am Chat teilnehmen darf."
    End Sub

    Private Sub Button22_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button22.MouseHover
        INFO.Text = "Löscht die Quests des Characters."
    End Sub

    Private Sub Label24_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Label24.MouseHover
        INFO.Text = "Schwarz-Goldener Tiger, der dir den Hintern zeigt."
    End Sub

    Private Sub TextBox7_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox7.TextChanged
        INFO.Text = "Anzahl der Monster, die zu Spawnen sind."
    End Sub

    Private Sub ComboBox8_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox8.SelectedIndexChanged
        INFO.Text = "No = Keine Aggros. Yes = Aggros."
    End Sub

    Private Sub ListView2_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView2.MouseHover
        INFO.Text = "Auswahl der Monster, die du Spawnen kannst."
    End Sub

    Private Sub Button51_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button51.MouseHover
        INFO.Text = "Schneien lassen."
    End Sub

    Private Sub Button52_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button52.MouseHover
        INFO.Text = "Das Schneien beenden."
    End Sub

    Private Sub Button53_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button53.MouseHover
        INFO.Text = "Regnen lassen."
    End Sub

    Private Sub Button54_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button54.MouseHover
        INFO.Text = "Das Regnen beenden."
    End Sub

    Private Sub Button55_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button55.MouseHover
        INFO.Text = "Fette blaue Notiz, die jeder Spieler lesen kann."
    End Sub

    Private Sub Button56_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button56.MouseHover
        INFO.Text = "Zeigt die Anzahl der Spieler, die Connected sind."
    End Sub

    Private Sub Button58_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button58.MouseHover
        INFO.Text = "Zeigt die Eventliste."
    End Sub

    Private Sub Button60_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button60.MouseHover
        INFO.Text = "Wiedergibt eine Info zudem ausgewählten Event."
    End Sub

    Private Sub TextBox16_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox16.MouseHover
        INFO.Text = "Die Event ID."
    End Sub

    Private Sub Button59_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button59.MouseHover
        INFO.Text = "Zeigt die Game Settings an."
    End Sub

    Private Sub Button57_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button57.MouseHover
        INFO.Text = "Eröffnet das Menü fürs Indirekte gespräch. Damit kann man andere Sprechen lassen."
    End Sub

    Private Sub TextBox15_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TextBox15.MouseMove
        INFO.Text = "Die Fette blaue Message, die jeder User zu lesen bekommt."
    End Sub

    Private Sub Button42_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button42.MouseHover
        INFO.Text = "Eröffnet dir eine Guild."
    End Sub

    Private Sub Button43_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button43.MouseHover
        INFO.Text = "Löscht deine Guild."
    End Sub

    Private Sub Button44_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button44.MouseHover
        INFO.Text = "Zeigt die Guildranking an."
    End Sub

    Private Sub Button45_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button45.MouseHover
        INFO.Text = "Verändert die Guild Stats."
    End Sub

    Private Sub TextBox12_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox12.MouseHover
        INFO.Text = "Der Wert des Stats."
    End Sub

    Private Sub ComboBox5_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox5.MouseHover
        INFO.Text = "Erhört die PXP oder die Penya Anzahl der Guilde."
    End Sub

    Private Sub Button46_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button46.MouseHover
        INFO.Text = "Verändert das Party-Level, doch gibt diesem keine EXP dazu."
    End Sub

    Private Sub TextBox13_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox13.MouseHover
        INFO.Text = "Das gewünschte Party-Level."
    End Sub
End Class
