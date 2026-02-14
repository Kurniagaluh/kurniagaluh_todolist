# Todo List API - Technical Test Backend Intern

Oleh: **Kurniagaluh** - **D3 Teknik Informatika, Universitas Sebelas Maret (UNS)**

Aplikasi REST API Todo List ini dibangun untuk memenuhi kriteria tes teknis *Backend Intern* menggunakan teknologi **ASP.NET Core 8**.

---

## 🚀 Teknologi yang Digunakan
* **Framework**: .NET 8.0 [cite: 5]
* **Database**: SQLite (Entity Framework Core) 
* **Dokumentasi**: Swagger UI

---

## 🛠️ Persiapan Awal (Prerequisites)
Sebelum menjalankan project ini, pastikan anda sudah menginstal perangkat lunak berikut:
* **.NET 8.0 SDK**: Diperlukan untuk melakukan build dan menjalankan aplikasi.
* **Entity Framework Core Tools**: Jalankan perintah ini di terminal untuk mengelola migrasi database:
    ```bash
    dotnet tool install --global dotnet-ef
    ```

---

## 📂 Fitur & Endpoint API

Project ini telah mengimplementasikan seluruh fitur CRUD (Create, Read, Update, Delete) sesuai dengan kriteria penilaian:

| Method | Endpoint | Deskripsi |
| :--- | :--- | :--- |
| **POST** | `/api/todos` | Membuat tugas baru (**Title** wajib diisi) |
| **GET** | `/api/todos` | Mengambil seluruh daftar tugas |
| **GET** | `/api/todos/{id}` | Mengambil detail tugas berdasarkan ID (GUID) |
| **PUT** | `/api/todos/{id}/complete` | Mengubah status tugas menjadi **Complete** |
| **DELETE** | `/api/todos/{id}` | Menghapus tugas dari database secara permanen |

---


## 🚀 Cara Menjalankan Project
Ikuti langkah-langkah berikut untuk menjalankan project:

### 1. Clone & Persiapan Project
* Buka terminal dan arahkan ke folder project `kurniagaluh_todolist`, lalu jalankan:

```bash
cd kurniagaluh_todolist
```

* Jalankan perintah berikut untuk mengunduh semua library dan dependencies NuGet yang dibutuhkan:

```bash
dotnet restore
```

### 2. Setup Database (Migration) 
* Project ini menggunakan SQLite sebagai database utama agar proses setup lebih sederhana
* Pastikan kamu sudah memiliki Entity Framework Core Tools. Jalankan perintah migrasi berikut untuk membuat file database (.db) dan tabel Todo secara otomatis:

```bash
dotnet ef database update
``` 

### 3. Menjalankan Aplikasi
* Aplikasi ini dikembangkan menggunakan .NET 8. Untuk menjalankan server, gunakan perintah:

```bash
dotnet run
``` 
* Setelah berhasil berjalan, aplikasi dapat diakses melalui alamat URL yang muncul di terminal 
(biasanya http://localhost:5128 atau http://localhost:5000)

### 4. Akses Dokumentasi Swagger
Anda  dapat menguji seluruh endpoint API secara langsung melalui antarmuka Swagger dengan membuka:
http://localhost:5128/swagger/index.html (sesuai dengan port anda)