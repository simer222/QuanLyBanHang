<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSP
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.dgvTK = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmcbTK = New System.Windows.Forms.ComboBox()
        Me.txtTK = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnThoat = New System.Windows.Forms.Button()
        CType(Me.dgvTK, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnXoa
        '
        Me.btnXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(832, 430)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(153, 85)
        Me.btnXoa.TabIndex = 0
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(832, 248)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(153, 85)
        Me.btnThem.TabIndex = 0
        Me.btnThem.Text = "Thêm "
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(832, 339)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(153, 85)
        Me.btnSua.TabIndex = 0
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'dgvTK
        '
        Me.dgvTK.AllowUserToAddRows = False
        Me.dgvTK.AllowUserToDeleteRows = False
        Me.dgvTK.BackgroundColor = System.Drawing.SystemColors.Control
        Me.dgvTK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTK.Location = New System.Drawing.Point(12, 206)
        Me.dgvTK.MultiSelect = False
        Me.dgvTK.Name = "dgvTK"
        Me.dgvTK.ReadOnly = True
        Me.dgvTK.RowHeadersWidth = 51
        Me.dgvTK.RowTemplate.Height = 24
        Me.dgvTK.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTK.Size = New System.Drawing.Size(794, 408)
        Me.dgvTK.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(336, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(284, 38)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Thêm Sản Phẩm "
        '
        'cmcbTK
        '
        Me.cmcbTK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmcbTK.FormattingEnabled = True
        Me.cmcbTK.Items.AddRange(New Object() {"Mã Sản Phẩm", "Tên Sản Phẩm"})
        Me.cmcbTK.Location = New System.Drawing.Point(140, 158)
        Me.cmcbTK.Name = "cmcbTK"
        Me.cmcbTK.Size = New System.Drawing.Size(212, 30)
        Me.cmcbTK.TabIndex = 3
        '
        'txtTK
        '
        Me.txtTK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTK.Location = New System.Drawing.Point(358, 160)
        Me.txtTK.Name = "txtTK"
        Me.txtTK.Size = New System.Drawing.Size(448, 28)
        Me.txtTK.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 160)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(105, 22)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Tìm Kiếm :"
        '
        'btnThoat
        '
        Me.btnThoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(832, 521)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(153, 85)
        Me.btnThoat.TabIndex = 0
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = True
        '
        'frmSP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PowderBlue
        Me.ClientSize = New System.Drawing.Size(1047, 626)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtTK)
        Me.Controls.Add(Me.cmcbTK)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvTK)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnXoa)
        Me.Name = "frmSP"
        Me.Text = "Form3"
        CType(Me.dgvTK, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents dgvTK As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents cmcbTK As ComboBox
    Friend WithEvents txtTK As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnThoat As Button
End Class
