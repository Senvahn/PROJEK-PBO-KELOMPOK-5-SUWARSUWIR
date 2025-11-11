using System;
using System.Linq;
using System.Windows.Forms;
using SuwarSuwirProduksi.Controllers;
using SuwarSuwirProduksi.Models;
using SuwarSuwirProduksi.Views;

namespace SuwarSuwirProduksi
{
        static class Program
        {
            // Sesuaikan connection string PostgreSQL
            private static string CONNECTION_STRING = "Host=localhost;Port=5432;Username=postgres;Password=postgresql;Database=suwarsuwirdb";


            [STAThread]
            static void Main()
            {
                ApplicationConfiguration.Initialize();
                Application.EnableVisualStyles();

                // Inisialisasi controller
                var userController = new UserController(CONNECTION_STRING);
                var bahanController = new BahanController(CONNECTION_STRING);
                var pemasokController = new PemasokController(CONNECTION_STRING);
                var produkController = new ProdukController(CONNECTION_STRING);
                var produksiController = new ProduksiController(CONNECTION_STRING);

                // Login / Register
                var loginForm = new LoginForm();
                loginForm.OnLogin += (username, password) =>
                {
                    var ok = userController.Login(username, password, out string message);
                    if (!ok) MessageBox.Show(message, "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return ok;
                };
                loginForm.OnRegister += (username, password) =>
                {
                    var ok = userController.Register(username, password, out string message);
                    if (!ok) MessageBox.Show(message, "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else MessageBox.Show(message, "Registrasi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return ok;
                };

                var dr = loginForm.ShowDialog();
                if (dr != DialogResult.OK) return;

                // Main form
                var mainForm = new MainForm();

                // ===== Modul Bahan =====
                mainForm.OnOpenBahan += () =>
                {
                    var form = new BahanForm();

                    // CRUD handlers (form memanggil event, Program.cs melakukan operasi DB dan memperbarui view)
                    form.OnRefreshRequested += () =>
                    {
                        form.SetList(bahanController.GetAll());
                    };

                    form.OnCreate += (b) =>
                    {
                        bahanController.Create(b);
                        form.SetList(bahanController.GetAll());
                        RefreshLowStock(mainForm, bahanController);
                    };

                    form.OnUpdate += (b) =>
                    {
                        bahanController.Update(b);
                        form.SetList(bahanController.GetAll());
                        RefreshLowStock(mainForm, bahanController);
                    };

                    form.OnDelete += (id) =>
                    {
                        bahanController.Delete(id);
                        form.SetList(bahanController.GetAll());
                        RefreshLowStock(mainForm, bahanController);
                    };

                    // Inisialisasi data saat form tampil
                    form.Load += (s, e) => form.SetList(bahanController.GetAll());

                    form.ShowDialog();
                };

                // ===== Modul Pemasok =====
                mainForm.OnOpenPemasok += () =>
                {
                    var form = new PemasokForm();

                    form.OnRefresh += () =>
                    {
                        form.SetList(pemasokController.GetAll());
                    };

                    form.OnCreate += (p) =>
                    {
                        pemasokController.Create(p);
                        form.SetList(pemasokController.GetAll());
                    };

                    form.OnUpdate += (p) =>
                    {
                        pemasokController.Update(p);
                        form.SetList(pemasokController.GetAll());
                    };

                    form.OnDelete += (id) =>
                    {
                        pemasokController.Delete(id);
                        form.SetList(pemasokController.GetAll());
                    };

                    form.Load += (s, e) => form.SetList(pemasokController.GetAll());

                    form.ShowDialog();
                };

                // ===== Modul Produk =====
                mainForm.OnOpenProduk += () =>
                {
                    var form = new ProdukForm();

                    // Tidak memanggil event OnRefresh dari luar.
                    // Sebagai gantinya, inisialisasi langsung saat Load dan perbarui manual setelah operasi.
                    form.Load += (s, e) =>
                    {
                        form.SetProdukList(produkController.GetAll());
                        var bahanList = bahanController.GetAll().Select(b => (b.Id, b.Nama));
                        form.SetBahanCombo(bahanList);
                    };

                    form.OnCreate += (p) =>
                    {
                        produkController.Create(p);
                        form.SetProdukList(produkController.GetAll());
                    };

                    form.OnUpdate += (p) =>
                    {
                        produkController.Update(p);
                        form.SetProdukList(produkController.GetAll());
                    };

                    form.OnDelete += (id) =>
                    {
                        produkController.Delete(id);
                        form.SetProdukList(produkController.GetAll());
                    };

                    form.OnAddResep += (r) =>
                    {
                        produkController.AddResepItem(r);
                        MessageBox.Show("Resep berhasil ditambahkan.", "Informasi");
                        // perbarui daftar resep & produk manual
                        form.SetProdukList(produkController.GetAll());
                        var bahanList = bahanController.GetAll().Select(b => (b.Id, b.Nama));
                        form.SetBahanCombo(bahanList);
                    };

                    form.OnRemoveResep += (prodId, bahanId) =>
                    {
                        produkController.RemoveResepItem(prodId, bahanId);
                        MessageBox.Show("Resep berhasil dihapus.", "Informasi");
                        form.SetProdukList(produkController.GetAll());
                        var bahanList = bahanController.GetAll().Select(b => (b.Id, b.Nama));
                        form.SetBahanCombo(bahanList);
                    };

                    form.ShowDialog();
                };

                // ===== Modul Produksi =====
                mainForm.OnOpenProduksi += () =>
                {
                    var form = new ProduksiForm();

                    // Inisialisasi produk & history pada Load
                    form.Load += (s, e) =>
                    {
                        var produkList = produkController.GetAll().Select(p => (p.Id, p.Nama));
                        form.SetProdukList(produkList);
                        form.SetHistory(produksiController.GetAll());
                    };

                    // Event pembuatan batch
                    form.OnCreateBatch += (prodId, jumlah) =>
                    {
                        bool ok = produksiController.CreateBatch(prodId, jumlah, out string msg);
                        // Jika sukses, perbarui history dan juga notifikasi stok
                        if (ok)
                        {
                            form.SetHistory(produksiController.GetAll());
                            RefreshLowStock(mainForm, bahanController);
                        }
                        return (ok, msg);
                    };

                    form.ShowDialog();
                };

                // ===== Modul Laporan =====
                mainForm.OnOpenLaporan += () =>
                {
                    var form = new LaporanForm();
                    form.OnRequestReport += (from, to) => produksiController.GetByDateRange(from, to);
                    form.ShowDialog();
                };

                // Tampilkan low stock awal
                RefreshLowStock(mainForm, bahanController);

                Application.Run(mainForm);
            }

            private static void RefreshLowStock(MainForm mainForm, BahanController bahanController)
            {
                var low = bahanController.GetLowStock()
                    .Select(b => $"{b.Nama} - Stok: {b.Stok} {b.Satuan} (Min: {b.MinimumStock})")
                    .ToArray();

                mainForm.SetLowStockNotifications(low);
            }
        }
    }
