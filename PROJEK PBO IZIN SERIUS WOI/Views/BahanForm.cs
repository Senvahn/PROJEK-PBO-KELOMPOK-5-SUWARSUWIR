using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Views
{
    // Form untuk CRUD bahan baku
    public class BahanForm : Form
    {
        public event Action OnRefreshRequested;
        public event Action<BahanBaku> OnCreate;
        public event Action<BahanBaku> OnUpdate;
        public event Action<int> OnDelete;

        private ListView lv;
        private Button btnRefresh, btnCreate, btnEdit, btnDelete;
        private TextBox txtNama, txtSatuan, txtStok, txtMin;

        public BahanForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Manajemen Bahan Baku";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            lv = new ListView { Location = new Point(20, 20), Size = new Size(540, 500), View = View.Details, FullRowSelect = true };
            lv.Columns.Add("Id", 50);
            lv.Columns.Add("Nama", 180);
            lv.Columns.Add("Satuan", 80);
            lv.Columns.Add("Stok", 80);
            lv.Columns.Add("Min Stock", 80);

            var lblNama = new Label { Text = "Nama:", Location = new Point(580, 40) };
            txtNama = new TextBox { Location = new Point(650, 35), Width = 200 };

            var lblSatuan = new Label { Text = "Satuan:", Location = new Point(580, 90) };
            txtSatuan = new TextBox { Location = new Point(650, 85), Width = 200 };

            var lblStok = new Label { Text = "Stok:", Location = new Point(580, 140) };
            txtStok = new TextBox { Location = new Point(650, 135), Width = 200 };

            var lblMin = new Label { Text = "Min Stock:", Location = new Point(580, 190) };
            txtMin = new TextBox { Location = new Point(650, 185), Width = 200 };

            btnCreate = new Button { Text = "Tambah Bahan", Location = new Point(580, 240), Width = 270 };
            btnEdit = new Button { Text = "Edit Bahan", Location = new Point(580, 290), Width = 270 };
            btnDelete = new Button { Text = "Hapus Bahan", Location = new Point(580, 340), Width = 270 };
            btnRefresh = new Button { Text = "Refresh List", Location = new Point(580, 390), Width = 270 };

            this.Controls.AddRange(new Control[] { lv, lblNama, txtNama, lblSatuan, txtSatuan, lblStok, txtStok, lblMin, txtMin, btnCreate, btnEdit, btnDelete, btnRefresh });

            btnRefresh.Click += (s, e) => OnRefreshRequested?.Invoke();
            btnCreate.Click += BtnCreate_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text) || string.IsNullOrWhiteSpace(txtSatuan.Text))
            {
                MessageBox.Show("Nama dan satuan harus diisi.");
                return;
            }

            if (!decimal.TryParse(txtStok.Text, out decimal stok)) stok = 0;
            if (!decimal.TryParse(txtMin.Text, out decimal min)) min = 0;

            var b = new BahanBaku
            {
                Nama = txtNama.Text.Trim(),
                Satuan = txtSatuan.Text.Trim(),
                Stok = stok,
                MinimumStock = min
            };

            OnCreate?.Invoke(b);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0)
            {
                MessageBox.Show("Pilih bahan untuk diedit.");
                return;
            }
            var item = lv.SelectedItems[0];
            int id = int.Parse(item.SubItems[0].Text);

            if (!decimal.TryParse(txtStok.Text, out decimal stok)) stok = 0;
            if (!decimal.TryParse(txtMin.Text, out decimal min)) min = 0;

            var b = new BahanBaku
            {
                Id = id,
                Nama = txtNama.Text.Trim(),
                Satuan = txtSatuan.Text.Trim(),
                Stok = stok,
                MinimumStock = min
            };

            OnUpdate?.Invoke(b);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0)
            {
                MessageBox.Show("Pilih bahan untuk dihapus.");
                return;
            }
            var item = lv.SelectedItems[0];
            int id = int.Parse(item.SubItems[0].Text);
            var ok = MessageBox.Show("Anda yakin ingin menghapus bahan ini?", "Konfirmasi", MessageBoxButtons.YesNo);
            if (ok == DialogResult.Yes)
            {
                OnDelete?.Invoke(id);
            }
        }

        // helper untuk menampilkan list
        public void SetList(IEnumerable<BahanBaku> bahanList)
        {
            lv.Items.Clear();
            foreach (var b in bahanList)
            {
                var row = new ListViewItem(b.Id.ToString());
                row.SubItems.Add(b.Nama);
                row.SubItems.Add(b.Satuan);
                row.SubItems.Add(b.Stok.ToString());
                row.SubItems.Add(b.MinimumStock.ToString());
                lv.Items.Add(row);
            }
        }

        // helper untuk prefill editing ketika item dipilih
        public void PrefillFromSelected()
        {
            if (lv.SelectedItems.Count == 0) return;
            var item = lv.SelectedItems[0];
            txtNama.Text = item.SubItems[1].Text;
            txtSatuan.Text = item.SubItems[2].Text;
            txtStok.Text = item.SubItems[3].Text;
            txtMin.Text = item.SubItems[4].Text;
        }
    }
}
