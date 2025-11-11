using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Views
{
    public class ProdukForm : Form
    {
        public event Action OnRefresh;
        public event Action<Produk> OnCreate;
        public event Action<Produk> OnUpdate;
        public event Action<int> OnDelete;

        // resep events
        public event Action<ResepItem> OnAddResep;
        public event Action<int, int> OnRemoveResep; // produkId, bahanId

        private ListView lvProduk;
        private ListView lvResep;
        private TextBox txtNama;
        private NumericUpDown nudStok;
        private Button btnCreate, btnEdit, btnDelete, btnRefresh;
        private ComboBox cbBahan;
        private TextBox txtQtyResep;
        private Button btnAddResep, btnRemoveResep;

        public ProdukForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Manajemen Produk & Resep";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            lvProduk = new ListView { Location = new Point(20, 20), Size = new Size(500, 400), View = View.Details, FullRowSelect = true };
            lvProduk.Columns.Add("Id", 60);
            lvProduk.Columns.Add("Nama", 260);
            lvProduk.Columns.Add("Stok", 120);

            var lblNama = new Label { Text = "Nama Produk:", Location = new Point(550, 30) };
            txtNama = new TextBox { Location = new Point(660, 25), Width = 320 };

            var lblStok = new Label { Text = "Stok (produk jadi):", Location = new Point(550, 80) };
            nudStok = new NumericUpDown { Location = new Point(660, 75), Minimum = 0, Maximum = 1000000, Width = 120 };

            btnCreate = new Button { Text = "Tambah Produk", Location = new Point(550, 130), Width = 200 };
            btnEdit = new Button { Text = "Edit Produk", Location = new Point(780, 130), Width = 200 };
            btnDelete = new Button { Text = "Hapus Produk", Location = new Point(550, 180), Width = 200 };
            btnRefresh = new Button { Text = "Refresh", Location = new Point(780, 180), Width = 200 };

            // resep area
            lvResep = new ListView { Location = new Point(20, 440), Size = new Size(500, 150), View = View.Details, FullRowSelect = true };
            lvResep.Columns.Add("BahanId", 80);
            lvResep.Columns.Add("Nama Bahan", 260);
            lvResep.Columns.Add("Qty per unit", 120);

            var lblBahan = new Label { Text = "Bahan (untuk resep):", Location = new Point(550, 260) };
            cbBahan = new ComboBox { Location = new Point(700, 255), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblQty = new Label { Text = "Qty per unit:", Location = new Point(550, 310) };
            txtQtyResep = new TextBox { Location = new Point(700, 305), Width = 200 };

            btnAddResep = new Button { Text = "Tambah Resep Item", Location = new Point(550, 360), Width = 200 };
            btnRemoveResep = new Button { Text = "Hapus Resep Item", Location = new Point(780, 360), Width = 200 };

            this.Controls.AddRange(new Control[] { lvProduk, lblNama, txtNama, lblStok, nudStok, btnCreate, btnEdit, btnDelete, btnRefresh,
                lvResep, lblBahan, cbBahan, lblQty, txtQtyResep, btnAddResep, btnRemoveResep });

            btnRefresh.Click += (s, e) => OnRefresh?.Invoke();
            btnCreate.Click += BtnCreate_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnAddResep.Click += BtnAddResep_Click;
            btnRemoveResep.Click += BtnRemoveResep_Click;

            lvProduk.ItemSelectionChanged += (s, e) => SelectedProdukChanged();
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama produk harus diisi."); return; }
            var p = new Produk { Nama = txtNama.Text.Trim(), Stok = (int)nudStok.Value };
            OnCreate?.Invoke(p);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lvProduk.SelectedItems.Count == 0) { MessageBox.Show("Pilih produk."); return; }
            var id = int.Parse(lvProduk.SelectedItems[0].SubItems[0].Text);
            var p = new Produk { Id = id, Nama = txtNama.Text.Trim(), Stok = (int)nudStok.Value };
            OnUpdate?.Invoke(p);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lvProduk.SelectedItems.Count == 0) { MessageBox.Show("Pilih produk."); return; }
            var id = int.Parse(lvProduk.SelectedItems[0].SubItems[0].Text);
            if (MessageBox.Show("Hapus produk?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
                OnDelete?.Invoke(id);
        }

        private void BtnAddResep_Click(object sender, EventArgs e)
        {
            if (lvProduk.SelectedItems.Count == 0) { MessageBox.Show("Pilih produk terlebih dahulu."); return; }
            if (cbBahan.SelectedItem == null) { MessageBox.Show("Pilih bahan."); return; }
            if (!decimal.TryParse(txtQtyResep.Text, out decimal qty))
            {
                MessageBox.Show("Qty resep harus angka.");
                return;
            }

            var produkId = int.Parse(lvProduk.SelectedItems[0].SubItems[0].Text);
            // cbBahan value: "id|nama" -> kita set item value as Tuple<int, string>
            var bahanTuple = (Tuple<int, string>)cbBahan.SelectedItem;
            var bahanId = bahanTuple.Item1;

            var item = new ResepItem { ProdukId = produkId, BahanBakuId = bahanId, Quantity = qty };
            OnAddResep?.Invoke(item);
        }

        private void BtnRemoveResep_Click(object sender, EventArgs e)
        {
            if (lvProduk.SelectedItems.Count == 0) { MessageBox.Show("Pilih produk."); return; }
            if (lvResep.SelectedItems.Count == 0) { MessageBox.Show("Pilih resep item."); return; }
            int produkId = int.Parse(lvProduk.SelectedItems[0].SubItems[0].Text);
            int bahanId = int.Parse(lvResep.SelectedItems[0].SubItems[0].Text);
            OnRemoveResep?.Invoke(produkId, bahanId);
        }

        public void SetProdukList(IEnumerable<Produk> data)
        {
            lvProduk.Items.Clear();
            foreach (var p in data)
            {
                var row = new ListViewItem(p.Id.ToString());
                row.SubItems.Add(p.Nama);
                row.SubItems.Add(p.Stok.ToString());
                lvProduk.Items.Add(row);
            }
        }

        public void SetResepList(IEnumerable<ResepItem> resep)
        {
            lvResep.Items.Clear();
            foreach (var r in resep)
            {
                var row = new ListViewItem(r.BahanBakuId.ToString());
                row.SubItems.Add(r.BahanBaku?.Nama ?? ""); // perlu include Bahan nama jika ada
                row.SubItems.Add(r.Quantity.ToString());
                lvResep.Items.Add(row);
            }
        }

        public void SetBahanCombo(IEnumerable<(int id, string nama)> bahanList)
        {
            cbBahan.Items.Clear();
            foreach (var b in bahanList)
            {
                // simpan tuple di item agar mudah ambil id
                cbBahan.Items.Add(Tuple.Create(b.id, b.nama));
            }
            if (cbBahan.Items.Count > 0) cbBahan.SelectedIndex = 0;
        }

        private void SelectedProdukChanged()
        {
            if (lvProduk.SelectedItems.Count == 0) return;
            var id = int.Parse(lvProduk.SelectedItems[0].SubItems[0].Text);
            txtNama.Text = lvProduk.SelectedItems[0].SubItems[1].Text;
            nudStok.Value = int.Parse(lvProduk.SelectedItems[0].SubItems[2].Text);
            // Form utama akan memanggil OnRefresh untuk memuat resep
        }
    }
}
