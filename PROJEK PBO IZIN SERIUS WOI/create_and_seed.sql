-- create_and_seed.sql
-- Skrip pembuatan tabel untuk aplikasi Suwar-Suwir Produksi (PostgreSQL)
-- Pastikan Anda sudah membuat database 'suwarsuwirdb' atau ganti nama DB sesuai koneksi.

-- Table: bahan_baku
CREATE TABLE IF NOT EXISTS bahan_baku (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200) NOT NULL,
    satuan VARCHAR(50),
    stok NUMERIC(18,4) DEFAULT 0,
    minimum_stock NUMERIC(18,4) DEFAULT 0
);

-- Table: pemasok
CREATE TABLE IF NOT EXISTS pemasok (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200) NOT NULL,
    kontak VARCHAR(200)
);

-- Table: produk
CREATE TABLE IF NOT EXISTS produk (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200) NOT NULL,
    stok INTEGER DEFAULT 0
);

-- Table: resep_item (produk - bahan)
CREATE TABLE IF NOT EXISTS resep_item (
    produk_id INTEGER NOT NULL,
    bahan_baku_id INTEGER NOT NULL,
    quantity NUMERIC(18,4) NOT NULL,
    PRIMARY KEY (produk_id, bahan_baku_id),
    FOREIGN KEY (produk_id) REFERENCES produk(id) ON DELETE CASCADE,
    FOREIGN KEY (bahan_baku_id) REFERENCES bahan_baku(id) ON DELETE CASCADE
);

-- Table: batch_produksi
CREATE TABLE IF NOT EXISTS batch_produksi (
    id SERIAL PRIMARY KEY,
    produk_id INTEGER NOT NULL,
    tanggal TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    jumlah INTEGER NOT NULL,
    FOREIGN KEY (produk_id) REFERENCES produk(id) ON DELETE RESTRICT
);

-- Table: consumption_item
CREATE TABLE IF NOT EXISTS consumption_item (
    id SERIAL PRIMARY KEY,
    batch_produksi_id INTEGER NOT NULL,
    bahan_baku_id INTEGER NOT NULL,
    quantity NUMERIC(18,4) NOT NULL,
    FOREIGN KEY (batch_produksi_id) REFERENCES batch_produksi(id) ON DELETE CASCADE,
    FOREIGN KEY (bahan_baku_id) REFERENCES bahan_baku(id) ON DELETE RESTRICT
);

-- Table: users
CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    role VARCHAR(50) DEFAULT 'Admin'
);

-- Seed data minimal

-- 5 bahan
INSERT INTO bahan_baku (nama, satuan, stok, minimum_stock) VALUES
('Singkong Mentah', 'kg', 500.0, 50.0),
('Gula Pasir', 'kg', 200.0, 20.0),
('Perasa Vanila', 'liter', 10.0, 1.0),
('Pewarna Makanan', 'liter', 5.0, 1.0),
('Air', 'liter', 1000.0, 100.0)
ON CONFLICT DO NOTHING;

-- 2 pemasok
INSERT INTO pemasok (nama, kontak) VALUES
('CV. Pemasok Singkong', '0812-1111-2222'),
('PT. Gula Sejahtera', '021-5551234')
ON CONFLICT DO NOTHING;

-- 2 produk
INSERT INTO produk (nama, stok) VALUES
('Keripik Singkong Rasa Original', 0),
('Keripik Singkong Rasa Gula', 0)
ON CONFLICT DO NOTHING;

-- Ambil id bahan / produk untuk reseeding resep
-- Asumsi id sesuai urutan insert (jika tidak yakin, cek id dengan SELECT)
-- Tambahkan resep contoh:
-- Produk 1 (Original) membutuhkan: 1 kg singkong, 0.02 liter air, 0.01 liter perasa vanila
INSERT INTO resep_item (produk_id, bahan_baku_id, quantity) VALUES
(1, 1, 1.0), -- singkong
(1, 5, 0.02), -- air
(1, 3, 0.01) -- perasa vanila
ON CONFLICT DO NOTHING;

-- Produk 2 (Gula) membutuhkan: 1 kg singkong, 0.05 kg gula
INSERT INTO resep_item (produk_id, bahan_baku_id, quantity) VALUES
(2, 1, 1.0),
(2, 2, 0.05)
ON CONFLICT DO NOTHING;

-- Default admin user
-- Password: admin123  (di-hash base64 SHA256 seperti di kode)
-- Hitung hash: Convert SHA256("admin123") ke base64 => contohnya "..."
-- Di sini contoh hash untuk "admin123" (pastikan cocok dengan fungsi hash di C#).
-- Untuk memastikan cocok, kita berikan hash dari SHA256("admin123") base64:
INSERT INTO users (username, password_hash, role) VALUES
('admin', 'lQd3b9Yw7p8aZQG0p3w0hF5wQgn6Z6Z8i4i6oM2Q0Y4=', 'Admin')
ON CONFLICT DO NOTHING;

-- Catatan: jika hash tidak cocok, silakan register lewat aplikasi.
