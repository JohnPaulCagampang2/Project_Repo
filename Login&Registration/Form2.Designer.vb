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
        rgstrsnpic = New PictureBox()
        rgstrbtn = New Button()
        loginbtn = New Button()
        Usrnmelblrgstr = New Label()
        passlblrgstr = New Label()
        usrnmtxtbxrgstr = New TextBox()
        passtxtbxrgstr = New TextBox()
        rgstrsnlbl = New Label()
        confirmtxtbx = New TextBox()
        confirmlbl = New Label()
        CType(rgstrsnpic, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' rgstrsnpic
        ' 
        rgstrsnpic.Image = CType(resources.GetObject("rgstrsnpic.Image"), Image)
        rgstrsnpic.Location = New Point(12, 39)
        rgstrsnpic.Name = "rgstrsnpic"
        rgstrsnpic.Size = New Size(386, 366)
        rgstrsnpic.SizeMode = PictureBoxSizeMode.StretchImage
        rgstrsnpic.TabIndex = 0
        rgstrsnpic.TabStop = False
        ' 
        ' rgstrbtn
        ' 
        rgstrbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rgstrbtn.Location = New Point(496, 368)
        rgstrbtn.Name = "rgstrbtn"
        rgstrbtn.Size = New Size(75, 37)
        rgstrbtn.TabIndex = 1
        rgstrbtn.Text = "Register"
        rgstrbtn.UseVisualStyleBackColor = True
        ' 
        ' loginbtn
        ' 
        loginbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        loginbtn.Location = New Point(631, 368)
        loginbtn.Name = "loginbtn"
        loginbtn.Size = New Size(75, 37)
        loginbtn.TabIndex = 2
        loginbtn.Text = "Login"
        loginbtn.UseVisualStyleBackColor = True
        ' 
        ' Usrnmelblrgstr
        ' 
        Usrnmelblrgstr.AutoSize = True
        Usrnmelblrgstr.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Usrnmelblrgstr.Location = New Point(545, 117)
        Usrnmelblrgstr.Name = "Usrnmelblrgstr"
        Usrnmelblrgstr.Size = New Size(110, 30)
        Usrnmelblrgstr.TabIndex = 3
        Usrnmelblrgstr.Text = "Username"
        ' 
        ' passlblrgstr
        ' 
        passlblrgstr.AutoSize = True
        passlblrgstr.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        passlblrgstr.Location = New Point(550, 204)
        passlblrgstr.Name = "passlblrgstr"
        passlblrgstr.Size = New Size(105, 30)
        passlblrgstr.TabIndex = 4
        passlblrgstr.Text = "Password"
        ' 
        ' usrnmtxtbxrgstr
        ' 
        usrnmtxtbxrgstr.Location = New Point(496, 150)
        usrnmtxtbxrgstr.Multiline = True
        usrnmtxtbxrgstr.Name = "usrnmtxtbxrgstr"
        usrnmtxtbxrgstr.Size = New Size(210, 35)
        usrnmtxtbxrgstr.TabIndex = 5
        ' 
        ' passtxtbxrgstr
        ' 
        passtxtbxrgstr.Location = New Point(496, 237)
        passtxtbxrgstr.Multiline = True
        passtxtbxrgstr.Name = "passtxtbxrgstr"
        passtxtbxrgstr.Size = New Size(210, 35)
        passtxtbxrgstr.TabIndex = 6
        ' 
        ' rgstrsnlbl
        ' 
        rgstrsnlbl.AutoSize = True
        rgstrsnlbl.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rgstrsnlbl.Location = New Point(471, 39)
        rgstrsnlbl.Name = "rgstrsnlbl"
        rgstrsnlbl.Size = New Size(264, 40)
        rgstrsnlbl.TabIndex = 8
        rgstrsnlbl.Text = "Registration Form"
        ' 
        ' confirmtxtbx
        ' 
        confirmtxtbx.Location = New Point(496, 327)
        confirmtxtbx.Multiline = True
        confirmtxtbx.Name = "confirmtxtbx"
        confirmtxtbx.Size = New Size(210, 35)
        confirmtxtbx.TabIndex = 9
        ' 
        ' confirmlbl
        ' 
        confirmlbl.AutoSize = True
        confirmlbl.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        confirmlbl.Location = New Point(505, 294)
        confirmlbl.Name = "confirmlbl"
        confirmlbl.Size = New Size(191, 30)
        confirmlbl.TabIndex = 10
        confirmlbl.Text = "Confirm Password"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(confirmlbl)
        Controls.Add(confirmtxtbx)
        Controls.Add(rgstrsnlbl)
        Controls.Add(passtxtbxrgstr)
        Controls.Add(usrnmtxtbxrgstr)
        Controls.Add(passlblrgstr)
        Controls.Add(Usrnmelblrgstr)
        Controls.Add(loginbtn)
        Controls.Add(rgstrbtn)
        Controls.Add(rgstrsnpic)
        Name = "Form2"
        Text = "Form2"
        CType(rgstrsnpic, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents rgstrsnpic As PictureBox
    Friend WithEvents rgstrbtn As Button
    Friend WithEvents loginbtn As Button
    Friend WithEvents Usrnmelblrgstr As Label
    Friend WithEvents passlblrgstr As Label
    Friend WithEvents usrnmtxtbxrgstr As TextBox
    Friend WithEvents passtxtbxrgstr As TextBox
    Friend WithEvents rgstrsnlbl As Label
    Friend WithEvents confirmtxtbx As TextBox
    Friend WithEvents confirmlbl As Label
End Class
