<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        loginbtn = New Button()
        cnclbtn = New Button()
        logshwpsschckbx = New CheckBox()
        logpasslbl = New Label()
        logpasstxtbx = New TextBox()
        logusrnmlbl = New Label()
        logusrtxtbx = New TextBox()
        titlelbl = New Label()
        loginpic = New PictureBox()
        rgstrsnlnk = New LinkLabel()
        CType(loginpic, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' loginbtn
        ' 
        loginbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        loginbtn.Location = New Point(590, 302)
        loginbtn.Name = "loginbtn"
        loginbtn.Size = New Size(75, 30)
        loginbtn.TabIndex = 4
        loginbtn.Text = "Login"
        loginbtn.UseVisualStyleBackColor = True
        ' 
        ' cnclbtn
        ' 
        cnclbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cnclbtn.Location = New Point(713, 302)
        cnclbtn.Name = "cnclbtn"
        cnclbtn.Size = New Size(75, 30)
        cnclbtn.TabIndex = 5
        cnclbtn.Text = "Cancel"
        cnclbtn.UseVisualStyleBackColor = True
        ' 
        ' logshwpsschckbx
        ' 
        logshwpsschckbx.AutoSize = True
        logshwpsschckbx.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        logshwpsschckbx.Location = New Point(590, 272)
        logshwpsschckbx.Name = "logshwpsschckbx"
        logshwpsschckbx.Size = New Size(137, 24)
        logshwpsschckbx.TabIndex = 3
        logshwpsschckbx.Text = "Show Password"
        logshwpsschckbx.UseVisualStyleBackColor = True
        ' 
        ' logpasslbl
        ' 
        logpasslbl.AutoSize = True
        logpasslbl.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        logpasslbl.Location = New Point(473, 236)
        logpasslbl.Name = "logpasslbl"
        logpasslbl.Size = New Size(111, 30)
        logpasslbl.TabIndex = 7
        logpasslbl.Text = "Password:"
        ' 
        ' logpasstxtbx
        ' 
        logpasstxtbx.Location = New Point(590, 236)
        logpasstxtbx.Multiline = True
        logpasstxtbx.Name = "logpasstxtbx"
        logpasstxtbx.Size = New Size(253, 32)
        logpasstxtbx.TabIndex = 2
        ' 
        ' logusrnmlbl
        ' 
        logusrnmlbl.AutoSize = True
        logusrnmlbl.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        logusrnmlbl.Location = New Point(473, 179)
        logusrnmlbl.Name = "logusrnmlbl"
        logusrnmlbl.Size = New Size(108, 30)
        logusrnmlbl.TabIndex = 8
        logusrnmlbl.Text = "Usename:"
        ' 
        ' logusrtxtbx
        ' 
        logusrtxtbx.Location = New Point(590, 177)
        logusrtxtbx.Multiline = True
        logusrtxtbx.Name = "logusrtxtbx"
        logusrtxtbx.Size = New Size(253, 32)
        logusrtxtbx.TabIndex = 1
        ' 
        ' titlelbl
        ' 
        titlelbl.AutoSize = True
        titlelbl.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titlelbl.Location = New Point(544, 44)
        titlelbl.Name = "titlelbl"
        titlelbl.Size = New Size(285, 65)
        titlelbl.TabIndex = 10
        titlelbl.Text = "Login Form"
        ' 
        ' loginpic
        ' 
        loginpic.Image = CType(resources.GetObject("loginpic.Image"), Image)
        loginpic.Location = New Point(12, 22)
        loginpic.Name = "loginpic"
        loginpic.Size = New Size(426, 402)
        loginpic.SizeMode = PictureBoxSizeMode.StretchImage
        loginpic.TabIndex = 0
        loginpic.TabStop = False
        ' 
        ' rgstrsnlnk
        ' 
        rgstrsnlnk.AutoSize = True
        rgstrsnlnk.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rgstrsnlnk.Location = New Point(603, 335)
        rgstrsnlnk.Name = "rgstrsnlnk"
        rgstrsnlnk.Size = New Size(169, 17)
        rgstrsnlnk.TabIndex = 11
        rgstrsnlnk.TabStop = True
        rgstrsnlnk.Text = "No Account, Register here"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(922, 446)
        Controls.Add(rgstrsnlnk)
        Controls.Add(titlelbl)
        Controls.Add(logusrnmlbl)
        Controls.Add(logpasslbl)
        Controls.Add(cnclbtn)
        Controls.Add(loginbtn)
        Controls.Add(logshwpsschckbx)
        Controls.Add(logpasstxtbx)
        Controls.Add(logusrtxtbx)
        Controls.Add(loginpic)
        Name = "Form1"
        Text = "Form1"
        CType(loginpic, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents loginpic As PictureBox
    Friend WithEvents logusrtxtbx As TextBox
    Friend WithEvents logpasstxtbx As TextBox
    Friend WithEvents logshwpsschckbx As CheckBox
    Friend WithEvents loginbtn As Button
    Friend WithEvents cnclbtn As Button
    Friend WithEvents logpasslbl As Label
    Friend WithEvents logusrnmlbl As Label
    Friend WithEvents titlelbl As Label
    Friend WithEvents rgstrsnlnk As LinkLabel
    Friend WithEvents GroupBox1 As GroupBox

End Class
