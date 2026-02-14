Imports System.Linq

Public Class Regresi

    Private harga As New List(Of Double)
    Private bed As New List(Of Double)
    Private bath As New List(Of Double)
    Private carport As New List(Of Double)
    Private luas_tanah As New List(Of Double)
    Private luas_bangunan As New List(Of Double)

    Private b0 As Double
    Private b1 As Double
    Private b2 As Double
    Private b3 As Double
    Private b4 As Double
    Private b5 As Double

    '=============================
    ' Tambah Data Training
    '=============================
    Public Sub TambahData(h As Double, b As Double, k As Double, c As Double, lt As Double, lb As Double)

        harga.Add(h)
        bed.Add(b)
        bath.Add(k)
        carport.Add(c)
        luas_tanah.Add(lt)
        luas_bangunan.Add(lb)

    End Sub

    '=============================
    ' Latih Model
    '=============================
    Public Sub Latih()

        Dim n As Integer = harga.Count
        If n = 0 Then Exit Sub

        Dim meanY As Double = harga.Average()
        Dim meanBed As Double = bed.Average()
        Dim meanBath As Double = bath.Average()
        Dim meanCar As Double = carport.Average()
        Dim meanLT As Double = luas_tanah.Average()
        Dim meanLB As Double = luas_bangunan.Average()

        b1 = meanY / meanBed
        b2 = meanY / meanBath
        b3 = meanY / meanCar
        b4 = meanY / meanLT
        b5 = meanY / meanLB
        b0 = meanY * 0.1

    End Sub

    '=============================
    ' Prediksi
    '=============================
    Public Function Prediksi(b As Double, k As Double, c As Double, lt As Double, lb As Double) As Double
        Return b0 + b1 * b + b2 * k + b3 * c + b4 * lt + b5 * lb
    End Function

End Class
