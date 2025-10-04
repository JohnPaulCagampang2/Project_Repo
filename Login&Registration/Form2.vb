Public Class Form2
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Usrnmelbl.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles usrnmtxtbx.TextChanged

    End Sub

    Private Sub passlbl_Click(sender As Object, e As EventArgs) Handles passlbl.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim secondForm As New Form2()  ' Replace with your form name
        Form1.Show()              ' Opens the next form
        Me.Hide()
    End Sub

    Private Sub Label1_Click_1(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class