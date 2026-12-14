Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        daftarbuku()
        aturListview()
    End Sub

    'fungsi untuk mngisi cbjudulbuku
    Private Sub daftarbuku()
        cbjudulbuku.Items.Clear()
        cbjudulbuku.Items.AddRange({"Judul Buku", "Basis Data", "Pengenalan AI", "Visual Basic Pemula"})
        cbjudulbuku.SelectedIndex = 0
    End Sub
    'fungsi menpilkan data di listview as lsv
    Private Sub aturListview()
        With lsv
            'pengaturan property 
            .View = View.Details
            .GridLines = True
            .FullRowSelect = True
            .Columns.Clear()

            'data untuk tampilan awal 
            .Columns.Add("Nama", 250, HorizontalAlignment.Left)
            .Columns.Add("NIM", 100, HorizontalAlignment.Left)
            .Columns.Add("Jen. Kelamin", 80, HorizontalAlignment.Center)
            .Columns.Add("No. HP", 100, HorizontalAlignment.Left)
            .Columns.Add("Tanggal Pinjam", 100, HorizontalAlignment.Left)
            .Columns.Add("Judul Buku", 230, HorizontalAlignment.Left)
            .Columns.Add("Status", 100, HorizontalAlignment.Left)

        End With

    End Sub

    Private Sub tambahData(nama As String, nim As String, gender As String, nohp As String, tglpinjam As String, judulbuku As String, status As String)
        Dim item As New ListViewItem(nama)
        item.SubItems.Add(nim)
        item.SubItems.Add(gender)
        item.SubItems.Add(nohp)
        item.SubItems.Add(tglpinjam)
        item.SubItems.Add(judulbuku)
        item.SubItems.Add(status)
        lsv.Items.Add(item)
    End Sub

    Private Sub lsv_DoubleClick(sender As Object, e As EventArgs) Handles lsv.DoubleClick
        If lsv.SelectedItems.Count > 0 Then
            Dim baris As ListViewItem = lsv.SelectedItems(0)
            tbnama.Text = baris.SubItems(0).Text
            tbnim.Text = baris.SubItems(1).Text
            If baris.SubItems(2).Text = "L" Then
                rdlaki.Checked = True
            Else
                rdperempuan.Checked = True
            End If
            nohp.Text = baris.SubItems(3).Text
            tbtglpinjam.Text = baris.SubItems(4).Text
            cbjudulbuku.Text = baris.SubItems(5).Text

        Else
            MsgBox("Silahkan Pilih Data yang ingin ditampilkan", MsgBoxStyle.Information, "Peringatan")
        End If
    End Sub

    Private Sub btsimpan_Click(sender As Object, e As EventArgs) Handles btsimpan.Click
        Dim nama As String = tbnama.Text.Trim()
        Dim nim As String = tbnim.Text.Trim()
        Dim pilihkelamin As Boolean = False
        Dim kelamin As String
        Dim hp As String = nohp.Text.Trim()
        Dim tglpinjam As String = tbtglpinjam.Text.Trim()
        Dim namabuku As String = cbjudulbuku.Text.Trim()
        Dim status As String = "Belum Kembali"

        If nama = "" Then
            MsgBox("Nama harus disi!", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        End If

        If nim = "" Then
            MsgBox("NIM harus disi!", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        End If

        If rdlaki.Checked = True Or rdperempuan.Checked = True Then
            pilihkelamin = True
        End If

        If pilihkelamin = False Then
            MsgBox("Jenis Kelamin harus disi!", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        Else

            If rdlaki.Checked = True Then
                kelamin = "L"
            Else
                kelamin = "P"
            End If

        End If

        If hp = "" Then
            MsgBox("No. HP harus disi!", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        End If

        If tglpinjam = "" Then
            MsgBox("Tanggal Pinjam harus disi!", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        End If

        If cbjudulbuku.SelectedIndex = 0 Then
            MsgBox("Nama buku harus disi!", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        End If

        tambahData(nama, nim, kelamin, hp, tglpinjam, namabuku, "Belum Kembali")
        MsgBox("Data berhasil disimpan", MsgBoxStyle.OkOnly, "Sukses Input")
        kosongkan_form()

    End Sub

    Private Sub btubah_Click(sender As Object, e As EventArgs) Handles btubah.Click
        If lsv.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan klik data di tabel terlebih dahulu yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else
            Dim dataDipilih As ListViewItem = lsv.SelectedItems(0)

            dataDipilih.SubItems(0).Text = tbnama.Text
            dataDipilih.SubItems(1).Text = tbnim.Text
            Dim kelamin As String
            If rdlaki.Checked Then
                kelamin = "L"
            Else
                kelamin = "P"
            End If

            dataDipilih.SubItems(2).Text = kelamin
            dataDipilih.SubItems(3).Text = nohp.Text
            dataDipilih.SubItems(4).Text = tbtglpinjam.Text
            dataDipilih.SubItems(5).Text = cbjudulbuku.Text
            lsv.SelectedItems.Clear()
            MsgBox("Data berhasil di ubah", MsgBoxStyle.Information, "Sukses")
            kosongkan_form()

        End If
    End Sub

    Private Sub kosongkan_form()
        tbnama.Clear()
        tbnim.Clear()
        rdlaki.Checked = False
        rdperempuan.Checked = False
        nohp.Clear()
        tbtglpinjam.Clear()
        daftarbuku()
    End Sub

    Private Sub bthapus_Click(sender As Object, e As EventArgs) Handles bthapus.Click
        If lsv.SelectedItems.Count = 0 Then
            MsgBox("Silakan pilih data di tabel yang ingin dihapus!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Dim namaTerpilih As String = lsv.SelectedItems(0).SubItems(1).Text

        If MsgBox("Yakin ingin menghapus data '" & namaTerpilih & "'?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Konfirmasi") = MsgBoxResult.Yes Then
            lsv.SelectedItems(0).Remove()
            kosongkan_form()
            MsgBox("Data berhasil dihapus!", MsgBoxStyle.Information, "Sukses")
        End If
    End Sub


End Class