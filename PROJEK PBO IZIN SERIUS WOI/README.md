# Suwar-Suwir Sistem Produksi & Gudang (WinForms .NET 8)

## Persyaratan
- Visual Studio 2022 (dengan .NET 8 workload / .NET desktop development)
- PostgreSQL (contoh versi 14/15) dan PgAdmin (untuk import SQL)
- Paket NuGet: Npgsql.EntityFrameworkCore.PostgreSQL, Microsoft.EntityFrameworkCore.Tools

## Langkah setup di Visual Studio 2022
1. Buat project baru: **Windows Forms App (.NET)** -> Pilih .NET 8.
2. Tambahkan folder sesuai struktur: `Models`, `Controllers`, `Views`.
3. Tambahkan tiap file `.cs` sesuai kode yang saya berikan (copy-paste).
4. Tambahkan file `Program.cs` yang saya sediakan.

## Menambahkan paket NuGet
Buka `Tools -> NuGet Package Manager -> Manage NuGet Packages for Solution...`
Install paket:
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.Tools`

(Atau gunakan Package Manager Console:)
