# Platform E-Commerce & Logistik Omnichannel

## Demonstrasi

https://github.com/user-attachments/assets/54223b24-8711-43a7-8d21-d776cd305baf

https://github.com/user-attachments/assets/d25d31ab-2fb0-4240-a039-e1d06a582963

Monorepo terintegrasi untuk platform **E-Commerce**, **Point of Sale (POS)**, **Warehouse & Accounting ERP**, serta aplikasi kurir *mobile native* **Android** dan **iOS**.

Proyek ini dirancang untuk mensimulasikan arsitektur ritel *omnichannel* tingkat *enterprise* dengan menggabungkan **7 teknologi utama**: **PHP 8.3 (Laravel 11)**, **C# (.NET 8)**, **JavaScript (Vue 3)**, **Kotlin (Android)**, **Swift (iOS)**, **MySQL 8**, dan **MS SQL Server 2022**.

---

## Arsitektur & Stack Teknologi

| Komponen | Direktori | Teknologi | Port |
| :--- | :--- | :--- | :--- |
| **Database Infrastructure** | `docker-compose.yml` | MySQL 8 & MS SQL Server 2022 | `3306`, `1433` |
| **Warehouse, B2B & Accounting ERP** | `warehouse-erp-dotnet/` | C# / .NET 8 Web API + EF Core | `5000` |
| **Storefront & Vendor CMS** | `storefront-laravel/` | PHP 8.3 / Laravel 11 + MySQL 8 | `8000` |
| **Web Point of Sale (POS)** | `web-pos-vue/` | JavaScript (Vue 3 + Pinia + Tailwind CSS) | `5173` |
| **Mobile Courier (Android)** | `courier-android-kotlin/` | Kotlin + Jetpack Compose + Retrofit | - |
| **Mobile Courier (iOS)** | `courier-ios-swift/` | Swift + SwiftUI + CoreLocation | - |

---

## Prasyarat

- **Docker & Docker Compose**
- **.NET 8 SDK**
- **PHP 8.3+** (ekstensi `xml`, `mysql`) & **Composer**
- **Node.js 20+** & **npm**
- **Android Studio** (untuk `courier-android-kotlin/`)
- **Xcode 15+** (macOS, untuk `courier-ios-swift/`)

---

## Cara Menjalankan Ekosistem (Step-by-Step)

### 1. Jalankan Database (MySQL 8 & MS SQL Server 2022)

```bash
docker compose up -d
docker compose ps
```

Tunggu hingga kedua container berstatus `healthy`.

### 2. Jalankan .NET 8 Warehouse & Logistics ERP (`:5000`)

```bash
cd warehouse-erp-dotnet
dotnet test
dotnet run --project src/WarehouseErp.Api
```

- EF Core akan otomatis menjalankan migrasi ke MS SQL Server (`OmnichannelWarehouseErp`) dan mengisi data awal (*seeder*):
  - Gudang utama `WH-JKT-01`
  - 7 produk elektronik (`ELEC-LAPTOP-001` s/d `ELEC-ROUTER-007`)
  - 2 tugas pengiriman untuk kurir `COURIER-01` (`TRK-2026-0001`, `TRK-2026-0002`)
  - 1 faktur B2B beserta jurnal *double-entry* seimbang.
- Swagger UI tersedia di `http://localhost:5000/swagger`.

### 3. Jalankan Laravel 11 Storefront & Vendor CMS (`:8000`)

```bash
cd storefront-laravel
cp -n .env.example .env
composer install
php artisan key:generate
php artisan migrate --seed
php artisan serve --port=8000
```

- Storefront Web: `http://localhost:8000`
- Vendor CMS: `http://localhost:8000/vendor-cms`
- REST API: `http://localhost:8000/api/v1/products`, `/api/v1/vendors`, `/api/v1/orders`.

### 4. Jalankan Vue 3 Web POS (`:5173`)

```bash
cd web-pos-vue
npm install
npm run dev
```

- Aplikasi Kasir: `http://localhost:5173`
- Terhubung langsung ke `.NET ERP` (`http://localhost:5000`) untuk katalog stok *real-time*, checkout POS + PPN 11%, dan buku besar jurnal akuntansi.

---

## Panduan Lengkap Menjalankan Aplikasi Kurir Mobile (`COURIER-01`)

### A. Android (`courier-android-kotlin/`) di HP Android Fisik

#### 1. Pastikan `.NET ERP` Berjalan di Laptop
```bash
cd warehouse-erp-dotnet
dotnet run --project src/WarehouseErp.Api
```
Pastikan `http://localhost:5000/` terbuka di browser laptop.

#### 2. Aktifkan Developer Options & USB Debugging di HP Android
1. Buka **Settings (Pengaturan)** &rarr; **About Phone (Tentang Ponsel)**.
2. Ketuk **Build Number (Nomor Versi)** sebanyak **7 kali** hingga muncul pesan *"You are now a developer!"*.
3. Kembali ke **Settings** &rarr; **System / Additional Settings** &rarr; **Developer Options (Opsi Pengembang)**.
4. Aktifkan **USB Debugging**.
5. Hubungkan HP ke laptop dengan kabel USB (pilih mode **File Transfer / MTP** dan tekan **Allow / Izinkan** pada pop-up *Allow USB debugging* di layar HP).

#### 3. Buka & Jalankan dari Android Studio
1. Buka folder `courier-android-kotlin/` di **Android Studio**.
2. Tunggu proses **Gradle Sync** selesai.
3. Pada toolbar atas Android Studio, pastikan target device yang terpilih adalah **nama HP Android Anda** (bukan Emulator).
4. Klik tombol **Run (▶)** untuk meng-install dan membuka aplikasi di HP.

#### 4. Hubungkan `ERP_BASE_URL` Laptop ke HP Android
- **Cara A — Via Kabel USB (Paling Mudah & Bebas Firewall, Direkomendasikan):**
  Jalankan perintah berikut di terminal laptop (atau Terminal Android Studio) saat HP terhubung via USB:
  ```bash
  adb reverse tcp:5000 tcp:5000
  ```
  Perintah ini mem-forward port `5000` di HP (`http://127.0.0.1:5000/`) langsung ke `.NET ERP` di laptop (`localhost:5000`). Karena default `ERP_BASE_URL` sudah `http://127.0.0.1:5000/`, aplikasi di HP langsung terhubung — tekan ikon **Refresh (↻)** di kanan atas aplikasi.

- **Cara B — Via Wi-Fi (Tanpa Kabel USB setelah Install):**
  1. Pastikan laptop dan HP terhubung ke **jaringan Wi-Fi yang sama**.
  2. Cek IPv4 laptop Anda (di Windows: `ipconfig`; di Linux/macOS: `ip a` atau `ifconfig`), misalnya `192.168.1.15`.
  3. Di aplikasi Android, ketuk ikon **Pengaturan (⚙)** di kanan atas, masukkan `http://192.168.1.15:5000/`, lalu tekan **Simpan**.
  4. *(Jika firewall laptop memblokir port `5000`, izinkan port `5000/tcp` pada Windows Defender Firewall / `ufw`)*.

### B. iOS (`courier-ios-swift/`)
Buka `courier-ios-swift/Package.swift` di Xcode pada macOS, pilih target iOS Simulator, lalu jalankan (`baseURL` mengarah ke `http://localhost:5000`).

---

## Skenario Uji Integrasi End-to-End

1. **Sinkronisasi SKU (`Laravel` &rarr; `.NET ERP`):**
   Tambah produk baru di `http://localhost:8000/vendor-cms`. Produk tersimpan di MySQL dan otomatis terdaftar di `.NET ERP` (`POST /api/erp/inventory/sync-sku`), lalu langsung muncul di Web POS (`:5173`).
2. **Alokasi Pesanan Online & Pengiriman (`Laravel` &rarr; `.NET ERP` &rarr; `Mobile Kurir`):**
   Checkout produk dari Storefront (`:8000`). `.NET ERP` memotong stok (`POST /api/erp/inventory/allocate`) dan membuat `Shipment` berstatus `READY_FOR_PICKUP` untuk `COURIER-01`. Paket baru langsung tampil di aplikasi kurir Android/iOS.
3. **Anti-Overselling (`RowVersion` Optimistic Concurrency):**
   Jika stok tersisa 1 dan POS (`:5173`) serta Storefront (`:8000`) mencoba membeli bersamaan, `.NET ERP` melakukan *retry* hingga 3 kali pada `DbUpdateConcurrencyException` dan mengembalikan `409 Conflict` untuk permintaan yang melebihi stok fisik.
4. **Pembukuan Double-Entry Otomatis:**
   Setiap checkout di Web POS (`:5173`) otomatis mencatat jurnal seimbang ($\sum \text{Debit} = \sum \text{Credit}$) pada `1100-CASH`, `4100-SALES`, dan `2100-TAX-PAYABLE` (PPN 11%), yang dapat dipantau di tab **Riwayat & Jurnal** pada Web POS.
5. **Pelacakan Kurir Real-Time (`Android`/`iOS` &rarr; `.NET ERP`):**
   Di aplikasi kurir, tekan **Pick Up -> In Transit**, aktifkan **Simulasi Live GPS** atau **Kirim GPS**, lalu tekan **Delivered**. Koordinat tersimpan di tabel `CourierLocations` pada MS SQL Server.
