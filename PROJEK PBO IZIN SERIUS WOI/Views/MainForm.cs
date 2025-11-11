using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuwarSuwirProduksi.Views
{
    public class MainForm : Form
    {
        // tombol untuk membuka modul
        public event Action OnOpenBahan;
        public event Action OnOpenPemasok;
        public event Action OnOpenProduk;
        public event Action OnOpenProduksi;
        public event Action OnOpenLaporan;

        private Label lblWelcome;
        private ListBox lstLowStock;
        private Button btnBahan, btnPemasok, btnProduk, btnProduksi, btnLaporan;

        public MainForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Suwar-Suwir UD Mutiara Rasa - Sistem Produksi & Gudang";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblWelcome = new Label { Text = "Selamat datang!", Font = new Font("Segoe UI", 16), Location = new Point(20, 20), AutoSize = true };
            this.Controls.Add(lblWelcome);

            btnBahan = new Button { Text = "Manajemen Bahan Baku", Location = new Point(20, 80), Size = new Size(220, 50) };
            btnPemasok = new Button { Text = "Manajemen Pemasok", Location = new Point(260, 80), Size = new Size(220, 50) };
            btnProduk = new Button { Text = "Manajemen Produk", Location = new Point(500, 80), Size = new Size(220, 50) };
            btnProduksi = new Button { Text = "Produksi (Buat Batch)", Location = new Point(740, 80), Size = new Size(220, 50) };
            btnLaporan = new Button { Text = "Laporan Produksi", Location = new Point(20, 150), Size = new Size(220, 50) };

            var lblLow = new Label { Text = "Notifikasi: Stok Rendah", Location = new Point(20, 230), Font = new Font("Segoe UI", 12), AutoSize = true };
            lstLowStock = new ListBox { Location = new Point(20, 260), Size = new Size(460, 300) };

            this.Controls.AddRange(new Control[] { btnBahan, btnPemasok, btnProduk, btnProduksi, btnLaporan, lblLow, lstLowStock });

            btnBahan.Click += (s, e) => OnOpenBahan?.Invoke();
            btnPemasok.Click += (s, e) => OnOpenPemasok?.Invoke();
            btnProduk.Click += (s, e) => OnOpenProduk?.Invoke();
            btnProduksi.Click += (s, e) => OnOpenProduksi?.Invoke();
            btnLaporan.Click += (s, e) => OnOpenLaporan?.Invoke();
        }

        // update notifikasi stok rendah
        public void SetLowStockNotifications(string[] messages)
        {
            lstLowStock.Items.Clear();
            if (messages == null || messages.Length == 0)
            {
                lstLowStock.Items.Add("Tidak ada barang yang di bawah minimum stock.");
                return;
            }
            lstLowStock.Items.AddRange(messages);
        }
    }
}
