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
        tbnama = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        tbnim = New TextBox()
        Label3 = New Label()
        GroupBox1 = New GroupBox()
        rdperempuan = New RadioButton()
        rdlaki = New RadioButton()
        nohp = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        tbtglpinjam = New TextBox()
        btsimpan = New Button()
        bthapus = New Button()
        btubah = New Button()
        lsv = New ListView()
        cbjudulbuku = New ComboBox()
        Label6 = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' tbnama
        ' 
        tbnama.Location = New Point(166, 12)
        tbnama.Name = "tbnama"
        tbnama.Size = New Size(831, 23)
        tbnama.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(30, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(96, 15)
        Label1.TabIndex = 1
        Label1.Text = "Nama Peminjam"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(30, 46)
        Label2.Name = "Label2"
        Label2.Size = New Size(30, 15)
        Label2.TabIndex = 2
        Label2.Text = "NIM"
        ' 
        ' tbnim
        ' 
        tbnim.Location = New Point(166, 46)
        tbnim.Name = "tbnim"
        tbnim.Size = New Size(147, 23)
        tbnim.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(30, 71)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 15)
        Label3.TabIndex = 4
        Label3.Text = "Jenis Kelamin"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rdperempuan)
        GroupBox1.Controls.Add(rdlaki)
        GroupBox1.Location = New Point(166, 75)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(114, 67)
        GroupBox1.TabIndex = 5
        GroupBox1.TabStop = False
        ' 
        ' rdperempuan
        ' 
        rdperempuan.AutoSize = True
        rdperempuan.Location = New Point(16, 38)
        rdperempuan.Name = "rdperempuan"
        rdperempuan.Size = New Size(86, 19)
        rdperempuan.TabIndex = 7
        rdperempuan.TabStop = True
        rdperempuan.Text = "Perempuan"
        rdperempuan.UseVisualStyleBackColor = True
        ' 
        ' rdlaki
        ' 
        rdlaki.AutoSize = True
        rdlaki.Location = New Point(16, 13)
        rdlaki.Name = "rdlaki"
        rdlaki.Size = New Size(69, 19)
        rdlaki.TabIndex = 6
        rdlaki.TabStop = True
        rdlaki.Text = "Laki-laki"
        rdlaki.UseVisualStyleBackColor = True
        ' 
        ' nohp
        ' 
        nohp.Location = New Point(166, 158)
        nohp.Name = "nohp"
        nohp.Size = New Size(358, 23)
        nohp.TabIndex = 7
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(30, 158)
        Label4.Name = "Label4"
        Label4.Size = New Size(45, 15)
        Label4.TabIndex = 6
        Label4.Text = "No. HP"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(30, 199)
        Label5.Name = "Label5"
        Label5.Size = New Size(88, 15)
        Label5.TabIndex = 8
        Label5.Text = "Tanggal Pinjam"
        ' 
        ' tbtglpinjam
        ' 
        tbtglpinjam.Location = New Point(166, 196)
        tbtglpinjam.Name = "tbtglpinjam"
        tbtglpinjam.Size = New Size(147, 23)
        tbtglpinjam.TabIndex = 9
        ' 
        ' btsimpan
        ' 
        btsimpan.BackColor = Color.Lime
        btsimpan.Location = New Point(760, 280)
        btsimpan.Name = "btsimpan"
        btsimpan.Size = New Size(75, 23)
        btsimpan.TabIndex = 10
        btsimpan.Text = "Simpan"
        btsimpan.UseVisualStyleBackColor = False
        ' 
        ' bthapus
        ' 
        bthapus.BackColor = Color.Red
        bthapus.ForeColor = Color.White
        bthapus.Location = New Point(922, 280)
        bthapus.Name = "bthapus"
        bthapus.Size = New Size(75, 23)
        bthapus.TabIndex = 11
        bthapus.Text = "Hapus"
        bthapus.UseVisualStyleBackColor = False
        ' 
        ' btubah
        ' 
        btubah.BackColor = Color.Blue
        btubah.ForeColor = Color.White
        btubah.Location = New Point(841, 280)
        btubah.Name = "btubah"
        btubah.Size = New Size(75, 23)
        btubah.TabIndex = 12
        btubah.Text = "Ubah"
        btubah.UseVisualStyleBackColor = False
        ' 
        ' lsv
        ' 
        lsv.FullRowSelect = True
        lsv.GridLines = True
        lsv.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lsv.Location = New Point(30, 309)
        lsv.Name = "lsv"
        lsv.Size = New Size(967, 134)
        lsv.TabIndex = 13
        lsv.UseCompatibleStateImageBehavior = False
        lsv.View = View.Details
        ' 
        ' cbjudulbuku
        ' 
        cbjudulbuku.DropDownStyle = ComboBoxStyle.DropDownList
        cbjudulbuku.FormattingEnabled = True
        cbjudulbuku.Location = New Point(166, 235)
        cbjudulbuku.Name = "cbjudulbuku"
        cbjudulbuku.Size = New Size(831, 23)
        cbjudulbuku.TabIndex = 14
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(30, 243)
        Label6.Name = "Label6"
        Label6.Size = New Size(65, 15)
        Label6.TabIndex = 15
        Label6.Text = "Judul Buku"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1020, 455)
        Controls.Add(Label6)
        Controls.Add(cbjudulbuku)
        Controls.Add(lsv)
        Controls.Add(btubah)
        Controls.Add(bthapus)
        Controls.Add(btsimpan)
        Controls.Add(tbtglpinjam)
        Controls.Add(Label5)
        Controls.Add(nohp)
        Controls.Add(Label4)
        Controls.Add(GroupBox1)
        Controls.Add(Label3)
        Controls.Add(tbnim)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(tbnama)
        Name = "Form1"
        Text = "Peminjaman Buku "
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tbnama As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents tbnim As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rdperempuan As RadioButton
    Friend WithEvents rdlaki As RadioButton
    Friend WithEvents nohp As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents tbtglpinjam As TextBox
    Friend WithEvents btsimpan As Button
    Friend WithEvents bthapus As Button
    Friend WithEvents btubah As Button
    Friend WithEvents lsv As ListView
    Friend WithEvents cbjudulbuku As ComboBox
    Friend WithEvents Label6 As Label

End Class
