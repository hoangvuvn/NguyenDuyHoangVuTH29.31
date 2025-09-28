<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmQLHD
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
        Me.btnTimKiem = New System.Windows.Forms.Button()
        Me.cboTimKiem = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dgvHienThi = New System.Windows.Forms.DataGridView()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtTongTien = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtMaHD = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.dtpNgayLap = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cboMaKH = New System.Windows.Forms.ComboBox()
        Me.cboMaNV = New System.Windows.Forms.ComboBox()
        Me.cboMaSP = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        CType(Me.dgvHienThi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnTimKiem
        '
        Me.btnTimKiem.Location = New System.Drawing.Point(34, 497)
        Me.btnTimKiem.Name = "btnTimKiem"
        Me.btnTimKiem.Size = New System.Drawing.Size(104, 45)
        Me.btnTimKiem.TabIndex = 51
        Me.btnTimKiem.Text = "Tìm kiếm"
        Me.btnTimKiem.UseVisualStyleBackColor = True
        '
        'cboTimKiem
        '
        Me.cboTimKiem.FormattingEnabled = True
        Me.cboTimKiem.Location = New System.Drawing.Point(222, 337)
        Me.cboTimKiem.Name = "cboTimKiem"
        Me.cboTimKiem.Size = New System.Drawing.Size(126, 24)
        Me.cboTimKiem.TabIndex = 50
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label6.Location = New System.Drawing.Point(33, 337)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 24)
        Me.Label6.TabIndex = 49
        Me.Label6.Text = "Tìm kiếm"
        '
        'dgvHienThi
        '
        Me.dgvHienThi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHienThi.Location = New System.Drawing.Point(441, 66)
        Me.dgvHienThi.Name = "dgvHienThi"
        Me.dgvHienThi.RowTemplate.Height = 24
        Me.dgvHienThi.Size = New System.Drawing.Size(532, 543)
        Me.dgvHienThi.TabIndex = 48
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(301, 564)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(104, 45)
        Me.btnSua.TabIndex = 47
        Me.btnSua.Text = "Sửa thông tin HD"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label4.Location = New System.Drawing.Point(37, 446)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 24)
        Me.Label4.TabIndex = 46
        Me.Label4.Text = "Tổng tiền"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label5.Location = New System.Drawing.Point(35, 388)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(160, 24)
        Me.Label5.TabIndex = 45
        Me.Label5.Text = "Ngày lập hóa đơn"
        '
        'txtTongTien
        '
        Me.txtTongTien.Location = New System.Drawing.Point(222, 448)
        Me.txtTongTien.Name = "txtTongTien"
        Me.txtTongTien.Size = New System.Drawing.Size(121, 22)
        Me.txtTongTien.TabIndex = 44
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label3.Location = New System.Drawing.Point(33, 239)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(140, 24)
        Me.Label3.TabIndex = 42
        Me.Label3.Text = "Mã khách hàng"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label2.Location = New System.Drawing.Point(33, 80)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(112, 24)
        Me.Label2.TabIndex = 41
        Me.Label2.Text = "Mã hóa đơn"
        '
        'txtMaHD
        '
        Me.txtMaHD.Location = New System.Drawing.Point(222, 82)
        Me.txtMaHD.Name = "txtMaHD"
        Me.txtMaHD.Size = New System.Drawing.Size(126, 22)
        Me.txtMaHD.TabIndex = 39
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(393, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(165, 25)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "Quản lí hóa đơn"
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(165, 564)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(104, 45)
        Me.btnXoa.TabIndex = 37
        Me.btnXoa.Text = "Xóa thông tin HD"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(165, 497)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(104, 45)
        Me.btnThem.TabIndex = 36
        Me.btnThem.Text = "Thêm thông tin HD"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(33, 564)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(104, 45)
        Me.btnBack.TabIndex = 35
        Me.btnBack.Text = "Quay lại"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'dtpNgayLap
        '
        Me.dtpNgayLap.Location = New System.Drawing.Point(207, 388)
        Me.dtpNgayLap.Name = "dtpNgayLap"
        Me.dtpNgayLap.Size = New System.Drawing.Size(198, 22)
        Me.dtpNgayLap.TabIndex = 52
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label7.Location = New System.Drawing.Point(33, 289)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(124, 24)
        Me.Label7.TabIndex = 54
        Me.Label7.Text = "Mã nhân viên"
        '
        'cboMaKH
        '
        Me.cboMaKH.FormattingEnabled = True
        Me.cboMaKH.Location = New System.Drawing.Point(222, 241)
        Me.cboMaKH.Name = "cboMaKH"
        Me.cboMaKH.Size = New System.Drawing.Size(126, 24)
        Me.cboMaKH.TabIndex = 55
        '
        'cboMaNV
        '
        Me.cboMaNV.FormattingEnabled = True
        Me.cboMaNV.Location = New System.Drawing.Point(222, 291)
        Me.cboMaNV.Name = "cboMaNV"
        Me.cboMaNV.Size = New System.Drawing.Size(126, 24)
        Me.cboMaNV.TabIndex = 56
        '
        'cboMaSP
        '
        Me.cboMaSP.FormattingEnabled = True
        Me.cboMaSP.Location = New System.Drawing.Point(222, 190)
        Me.cboMaSP.Name = "cboMaSP"
        Me.cboMaSP.Size = New System.Drawing.Size(126, 24)
        Me.cboMaSP.TabIndex = 58
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label8.Location = New System.Drawing.Point(33, 188)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(124, 24)
        Me.Label8.TabIndex = 57
        Me.Label8.Text = "Mã sản phẩm"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label9.Location = New System.Drawing.Point(33, 133)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(86, 24)
        Me.Label9.TabIndex = 60
        Me.Label9.Text = "Số lượng"
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(222, 135)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(126, 22)
        Me.txtSoLuong.TabIndex = 59
        '
        'frmQLHD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(985, 632)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtSoLuong)
        Me.Controls.Add(Me.cboMaSP)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.cboMaNV)
        Me.Controls.Add(Me.cboMaKH)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.dtpNgayLap)
        Me.Controls.Add(Me.btnTimKiem)
        Me.Controls.Add(Me.cboTimKiem)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.dgvHienThi)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtTongTien)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtMaHD)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.btnBack)
        Me.Name = "frmQLHD"
        Me.Text = "Quản lý hóa đơn"
        CType(Me.dgvHienThi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnTimKiem As Button
    Friend WithEvents cboTimKiem As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents dgvHienThi As DataGridView
    Friend WithEvents btnSua As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTongTien As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents dtpNgayLap As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents cboMaKH As ComboBox
    Friend WithEvents cboMaNV As ComboBox
    Friend WithEvents cboMaSP As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSoLuong As TextBox
End Class
