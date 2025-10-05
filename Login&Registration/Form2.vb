Imports System.IO

Public Class Form2
    Private Sub rgstrbtn_Click(sender As Object, e As EventArgs) Handles rgstrbtn.Click
        Dim username As String = usrnmtxtbxrgstr.Text.Trim()
        Dim password As String = passtxtbxrgstr.Text.Trim()
        Dim confirmPassword As String = confirmtxtbx.Text.Trim()
        Dim filePath As String = "users.txt" ' File to store users

        ' ✅ Check if fields are filled
        If username = "" Or password = "" Or confirmPassword = "" Then
            MessageBox.Show("All fields are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' ✅ Check if passwords match
        If password <> confirmPassword Then
            MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' ✅ Create the file if not exists
        If Not File.Exists(filePath) Then
            File.Create(filePath).Close()
        End If

        ' ✅ Check if username already exists
        Dim users() As String = File.ReadAllLines(filePath)
        For Each user As String In users
            Dim data() As String = user.Split("|"c)
            If data(0).ToLower() = username.ToLower() Then
                MessageBox.Show("Username already taken!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
        Next

        ' ✅ Save new user
        Using writer As StreamWriter = File.AppendText(filePath)
            writer.WriteLine(username & "|" & password)
        End Using

        MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' ✅ Go back to login form
        Dim loginForm As New Form1()
        loginForm.Show()
        Me.Hide()
    End Sub
End Class
