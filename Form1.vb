Public Class Form1

    Dim reg As New Regresi

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '==============================
        ' DATASET TRAINING
        '==============================
        reg.TambahData(1790000000, 3, 3, 2, 120, 110)
        reg.TambahData(170000000, 3, 2, 1, 102, 126)
        reg.TambahData(695000000, 2, 2, 1, 100, 100)
        reg.TambahData(560000000, 3, 1, 1, 109, 67)
        reg.TambahData(200000000, 2, 1, 1, 60, 30)
        reg.TambahData(1470000000, 5, 3, 1, 125, 157)
        reg.TambahData(560000000, 3, 1, 1, 109, 67)
        reg.TambahData(2100000000, 11, 11, 2, 206, 290)
        reg.TambahData(1600000000, 5, 4, 2, 300, 200)
        reg.TambahData(1250000000, 2, 1, 1, 135, 45)

        ' (boleh tambahkan sisanya juga)

        reg.Latih()

        lblHasil.Text = "Silakan masukkan data rumah"

    End Sub

    '==============================
    ' EVENT BUTTON
    '==============================
    Private Sub btnPrediksi_Click(sender As Object, e As EventArgs) Handles btnPrediksi.Click

        Dim b As Double
        Dim k As Double
        Dim c As Double
        Dim lt As Double
        Dim lb As Double
        Dim hasil As Double

        If Not Double.TryParse(txtKamarTidur.Text, b) OrElse
           Not Double.TryParse(txtKamarMandi.Text, k) OrElse
           Not Double.TryParse(txtCarport.Text, c) OrElse
           Not Double.TryParse(txtLuasTanah.Text, lt) OrElse
           Not Double.TryParse(txtLuasBangunan.Text, lb) Then

            lblHasil.Text = "Input tidak valid!"
            Exit Sub
        End If

        If b <= 0 Or k <= 0 Or c < 0 Or lt <= 0 Or lb <= 0 Then
            lblHasil.Text = "Input tidak valid!"
            Exit Sub
        End If

        hasil = reg.Prediksi(b, k, c, lt, lb)

        lblHasil.Text = "Perkiraan harga: Rp " & FormatNumber(hasil, 0)

    End Sub

End Class
