# Prediksi Harga Rumah di Jogja

Aplikasi desktop sederhana berbasis **Gambas** untuk memprediksi harga rumah di wilayah Jogja menggunakan metode regresi linear sederhana.

---

## Deskripsi

Aplikasi ini dibuat sebagai project pembelajaran untuk menerapkan:

* Pemrograman GUI menggunakan Gambas
* Konsep class dan object
* Pengolahan data numerik
* Perhitungan regresi linear sederhana

Pengguna dapat memasukkan data rumah berupa jumlah kamar tidur, kamar mandi, carport, luas tanah, dan luas bangunan, kemudian sistem akan menghitung estimasi harga rumah.

---

## Fitur

* Input data rumah melalui Form GUI
* Dataset training dimasukkan manual dalam kode
* Proses training model saat aplikasi dijalankan
* Prediksi harga otomatis
* Validasi input sederhana

---

## Struktur Project

```
Prediksi_Harga_Rumah_di_Jogja/
│
├── FMain.class        → Form utama (GUI)
├── Regresi.class      → Logika regresi linear
├── .gambas            → File konfigurasi project
```

---

## Cara Menjalankan

1. Buka Gambas IDE
2. Pilih "Open Project"
3. Buka folder `Prediksi_Harga_Rumah_di_Jogja`
4. Klik tombol Run

---

## Cara Menggunakan

1. Masukkan:

   * Jumlah kamar tidur
   * Jumlah kamar mandi
   * Jumlah carport
   * Luas tanah
   * Luas bangunan
2. Klik tombol **Prediksi**
3. Hasil estimasi harga akan ditampilkan

---

## Metode Perhitungan

Model menggunakan regresi linear sederhana dengan rumus:

```
Harga = b0 + b1(bed) + b2(bath) + b3(carport) + b4(luas_tanah) + b5(luas_bangunan)
```

Koefisien dihitung berdasarkan rata-rata dataset training.

---

## Keterbatasan

* Model regresi masih sederhana
* Dataset manual (belum dari database/CSV)
* Tidak menggunakan metode least square penuh

---

## Pengembangan Selanjutnya

* Integrasi database
* Import dataset dari CSV
* Peningkatan metode regresi
* Visualisasi grafik

---

## Author

Nama: Santanam Wishal
NIM: 250401010193
Project UAS Pemrograman Visual
