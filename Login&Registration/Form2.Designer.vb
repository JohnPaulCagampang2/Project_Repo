<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        Button2 = New Button()
        Usrnmelbl = New Label()
        passlbl = New Label()
        usrnmtxtbx = New TextBox()
        passtxtbx = New TextBox()
        CheckBox1 = New CheckBox()
        Label1 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(12, 39)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(386, 366)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(496, 319)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 37)
        Button1.TabIndex = 1
        Button1.Text = "Register"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(631, 319)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 37)
        Button2.TabIndex = 2
        Button2.Text = "Login"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Usrnmelbl
        ' 
        Usrnmelbl.AutoSize = True
        Usrnmelbl.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Usrnmelbl.Location = New Point(545, 117)
        Usrnmelbl.Name = "Usrnmelbl"
        Usrnmelbl.Size = New Size(110, 30)
        Usrnmelbl.TabIndex = 3
        Usrnmelbl.Text = "Username"
        ' 
        ' passlbl
        ' 
        passlbl.AutoSize = True
        passlbl.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        passlbl.Location = New Point(550, 204)
        passlbl.Name = "passlbl"
        passlbl.Size = New Size(105, 30)
        passlbl.TabIndex = 4
        passlbl.Text = "Password"
        ' 
        ' usrnmtxtbx
        ' 
        usrnmtxtbx.Location = New Point(496, 150)
        usrnmtxtbx.Multiline = True
        usrnmtxtbx.Name = "usrnmtxtbx"
        usrnmtxtbx.Size = New Size(210, 35)
        usrnmtxtbx.TabIndex = 5
        ' 
        ' passtxtbx
        ' 
        passtxtbx.Location = New Point(496, 237)
        passtxtbx.Multiline = True
        passtxtbx.Name = "passtxtbx"
        passtxtbx.Size = New Size(210, 35)
        passtxtbx.TabIndex = 6
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(496, 278)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(137, 24)
        CheckBox1.TabIndex = 7
        CheckBox1.Text = "Show Password"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(471, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(264, 40)
        Label1.TabIndex = 8
        Label1.Text = "Registration Form"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label1)
        Controls.Add(CheckBox1)
        Controls.Add(passtxtbx)
        Controls.Add(usrnmtxtbx)
        Controls.Add(passlbl)
        Controls.Add(Usrnmelbl)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(PictureBox1)
        Name = "Form2"
        Text = "Form2"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Usrnmelbl As Label
    Friend WithEvents passlbl As Label
    Friend WithEvents usrnmtxtbx As TextBox
    Friend WithEvents passtxtbx As TextBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Label1 As Label
End Class
