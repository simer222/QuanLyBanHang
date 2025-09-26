<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMN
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnTSP = New System.Windows.Forms.Button()
        Me.btnNV = New System.Windows.Forms.Button()
        Me.btnHD = New System.Windows.Forms.Button()
        Me.btnDX = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(156, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(237, 38)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "MENU CHÍNH"
        '
        'btnTSP
        '
        Me.btnTSP.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTSP.Location = New System.Drawing.Point(59, 106)
        Me.btnTSP.Name = "btnTSP"
        Me.btnTSP.Size = New System.Drawing.Size(184, 112)
        Me.btnTSP.TabIndex = 1
        Me.btnTSP.Text = "Thêm Sản Phẩm "
        Me.btnTSP.UseVisualStyleBackColor = True
        '
        'btnNV
        '
        Me.btnNV.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNV.Location = New System.Drawing.Point(59, 308)
        Me.btnNV.Name = "btnNV"
        Me.btnNV.Size = New System.Drawing.Size(184, 112)
        Me.btnNV.TabIndex = 1
        Me.btnNV.Text = "Nhân Viên"
        Me.btnNV.UseVisualStyleBackColor = True
        '
        'btnHD
        '
        Me.btnHD.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD.Location = New System.Drawing.Point(313, 106)
        Me.btnHD.Name = "btnHD"
        Me.btnHD.Size = New System.Drawing.Size(184, 112)
        Me.btnHD.TabIndex = 1
        Me.btnHD.Text = "Hóa Đơn"
        Me.btnHD.UseVisualStyleBackColor = True
        '
        'btnDX
        '
        Me.btnDX.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDX.Location = New System.Drawing.Point(313, 308)
        Me.btnDX.Name = "btnDX"
        Me.btnDX.Size = New System.Drawing.Size(184, 112)
        Me.btnDX.TabIndex = 1
        Me.btnDX.Text = "Đăng Xuất "
        Me.btnDX.UseVisualStyleBackColor = True
        '
        'frmMN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleTurquoise
        Me.ClientSize = New System.Drawing.Size(575, 450)
        Me.Controls.Add(Me.btnDX)
        Me.Controls.Add(Me.btnHD)
        Me.Controls.Add(Me.btnNV)
        Me.Controls.Add(Me.btnTSP)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmMN"
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnTSP As Button
    Friend WithEvents btnNV As Button
    Friend WithEvents btnHD As Button
    Friend WithEvents btnDX As Button
End Class
