Imports System.IO

Public Class Form1
    Private Sub loginbtn_Click(sender As Object, e As EventArgs) Handles loginbtn.Click
        Dim username As String = logusrtxtbx.Text.Trim()
        Dim password As String = logpasstxtbx.Text.Trim()
        Dim filePath As String = "users.txt"

        ' ✅ Check if fields are empty
        If username = "" Or password = "" Then
            MessageBox.Show("Please enter both username and password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' ✅ Admin login (default)
        If username.ToLower() = "admin" And password = "admin123" Then
            MessageBox.Show("Admin login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Hide()
            Return
        End If

        ' ✅ Check if users.txt exists
        If Not File.Exists(filePath) Then
            MessageBox.Show("No users found! Please register first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' ✅ Validate user credentials
        Dim users() As String = File.ReadAllLines(filePath)
        For Each user As String In users
            Dim data() As String = user.Split("|"c)
            If data.Length = 2 AndAlso data(0) = username AndAlso data(1) = password Then
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Hide()
                Return
            End If
        Next

        ' ❌ If no match
        MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub logshwpsschckbx_CheckedChanged(sender As Object, e As EventArgs) Handles logshwpsschckbx.CheckedChanged
        If logshwpsschckbx.Checked Then
            logpasstxtbx.PasswordChar = ""
        Else
            logpasstxtbx.PasswordChar = "•"
        End If
    End Sub

    Private Sub rgstrsnlnk_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles rgstrsnlnk.LinkClicked
        Dim secondForm As New Form2  ' Replace with your form name
        Form2.Show()              ' Opens the next form
        Hide()
    End Sub
End Class
