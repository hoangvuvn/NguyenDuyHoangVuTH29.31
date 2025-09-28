<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDKTK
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
        Me.rdoNV = New System.Windows.Forms.RadioButton()
        Me.rdoADMIN = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnFDN = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnDK = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'rdoNV
        '
        Me.rdoNV.AutoSize = True
        Me.rdoNV.Location = New System.Drawing.Point(382, 163)
        Me.rdoNV.Name = "rdoNV"
        Me.rdoNV.Size = New System.Drawing.Size(93, 21)
        Me.rdoNV.TabIndex = 30
        Me.rdoNV.TabStop = True
        Me.rdoNV.Text = "Nhân viên"
        Me.rdoNV.UseVisualStyleBackColor = True
        '
        'rdoADMIN
        '
        Me.rdoADMIN.AutoSize = True
        Me.rdoADMIN.Location = New System.Drawing.Point(272, 163)
        Me.rdoADMIN.Name = "rdoADMIN"
        Me.rdoADMIN.Size = New System.Drawing.Size(78, 21)
        Me.rdoADMIN.TabIndex = 29
        Me.rdoADMIN.TabStop = True
        Me.rdoADMIN.Text = "Quản lý"
        Me.rdoADMIN.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(33, 162)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 20)
        Me.Label2.TabIndex = 28
        Me.Label2.Text = "Quyền"
        '
        'btnFDN
        '
        Me.btnFDN.BackColor = System.Drawing.Color.Lime
        Me.btnFDN.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFDN.ForeColor = System.Drawing.Color.Black
        Me.btnFDN.Location = New System.Drawing.Point(103, 237)
        Me.btnFDN.Margin = New System.Windows.Forms.Padding(4)
        Me.btnFDN.Name = "btnFDN"
        Me.btnFDN.Size = New System.Drawing.Size(129, 73)
        Me.btnFDN.TabIndex = 27
        Me.btnFDN.Text = "Đã có tài khoản"
        Me.btnFDN.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Blue
        Me.Label5.Location = New System.Drawing.Point(151, 24)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(179, 25)
        Me.Label5.TabIndex = 26
        Me.Label5.Text = "Đăng kí tài khoản"
        '
        'btnDK
        '
        Me.btnDK.BackColor = System.Drawing.Color.Yellow
        Me.btnDK.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDK.ForeColor = System.Drawing.Color.Black
        Me.btnDK.Location = New System.Drawing.Point(272, 237)
        Me.btnDK.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDK.Name = "btnDK"
        Me.btnDK.Size = New System.Drawing.Size(129, 73)
        Me.btnDK.TabIndex = 25
        Me.btnDK.Text = "Đăng kí"
        Me.btnDK.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.Lime
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.Black
        Me.btnExit.Location = New System.Drawing.Point(103, 328)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(129, 47)
        Me.btnExit.TabIndex = 24
        Me.btnExit.Text = "Thoát"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'txtPass
        '
        Me.txtPass.Location = New System.Drawing.Point(272, 112)
        Me.txtPass.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.Size = New System.Drawing.Size(188, 22)
        Me.txtPass.TabIndex = 23
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(272, 65)
        Me.txtUser.Margin = New System.Windows.Forms.Padding(4)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(188, 22)
        Me.txtUser.TabIndex = 22
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(33, 112)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(85, 20)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Mật khẩu"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(33, 68)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 20)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Tên đăng nhập"
        '
        'frmDKTK
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(509, 399)
        Me.Controls.Add(Me.rdoNV)
        Me.Controls.Add(Me.rdoADMIN)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnFDN)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnDK)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmDKTK"
        Me.Text = "Đăng kí tài khoản"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents rdoNV As RadioButton
    Friend WithEvents rdoADMIN As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents btnFDN As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents btnDK As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtPass As TextBox
    Friend WithEvents txtUser As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
End Class
