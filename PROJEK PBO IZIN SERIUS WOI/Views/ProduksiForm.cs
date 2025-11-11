using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Views
{
    public class ProduksiForm : Form
    {
        public event Action OnRefresh;
        public event Func<int, int, (bool success, string message)> OnCreateBatch;

        private ComboBox cbProduk;
        private NumericUpDown nudJumlah;
        private Button btnCreate, btnRefresh;
        private ListView lvHistory;
        private Label lblInfo;

        public ProduksiForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Pencatatan Produksi (Buat Batch)";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblProduk = new Label { Text = "Pilih Produk:", Location = new Point(20, 20) };
            cbProduk = new ComboBox { Location = new Point(120, 15), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblJumlah = new Label { Text = "Jumlah (unit):", Location = new Point(450, 20) };
            nudJumlah = new NumericUpDown { Location = new Point(560, 15), Width = 120, Minimum = 1, Maximum = 100000 };

            btnCreate = new Button { Text = "Buat Produksi", Location = new Point(700, 12), Width = 150 };
            btnRefresh = new Button { Text = "Refresh History", Location = new Point(860, 12), Width = 100 };

            lvHistory = new ListView { Location = new Point(20, 60), Size = new Size(940, 540), View = View.Details, FullRowSelect = true };
            lvHistory.Columns.Add("Id", 60);
            lvHistory.Columns.Add("Produk", 260);
            lvHistory.Columns.Add("Tanggal", 220);
            lvHistory.Columns.Add("Jumlah", 100);
            lvHistory.Columns.Add("Keterangan", 260);

            lblInfo = new Label { Location = new Point(20, 610), AutoSize = false, Width = 940, Height = 40, ForeColor = Color.DarkGreen };

            this.Controls.AddRange(new Control[] { lblProduk, cbProduk, lblJumlah, nudJumlah, btnCreate, btnRefresh, lvHistory, lblInfo });

            btnRefresh.Click += (s, e) => OnRefresh?.Invoke();
            btnCreate.Click += BtnCreate_Click;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cbProduk.SelectedItem == null) { MessageBox.Show("Pilih produk."); return; }
            var prodTuple = (Tuple<int, string>)cbProduk.SelectedItem;
            int produkId = prodTuple.Item1;
            int jumlah = (int)nudJumlah.Value;

            if (OnCreateBatch != null)
            {
                var result = OnCreateBatch.Invoke(produkId, jumlah);
                lblInfo.ForeColor = result.success ? Color.DarkGreen : Color.Red;
                lblInfo.Text = result.message;
                if (result.success)
                {
                    OnRefresh?.Invoke();
                }
            }
        }

        public void SetProdukList(IEnumerable<(int id, string nama)> list)
        {
            cbProduk.Items.Clear();
            foreach (var p in list)
            {
                cbProduk.Items.Add(Tuple.Create(p.id, p.nama));
            }
            if (cbProduk.Items.Count > 0) cbProduk.SelectedIndex = 0;
        }

        public void SetHistory(IEnumerable<BatchProduksi> batches)
        {
            lvHistory.Items.Clear();
            foreach (var b in batches)
            {
                var row = new ListViewItem(b.Id.ToString());
                row.SubItems.Add(b.Produk?.Nama ?? "");
                row.SubItems.Add(b.Tanggal.ToString("yyyy-MM-dd HH:mm"));
                row.SubItems.Add(b.Jumlah.ToString());
                row.SubItems.Add(string.Join(", ", b.ConsumptionItems?.Select(c => $"{c.BahanBaku?.Nama}:{c.Quantity}") ?? new string[0]));
                lvHistory.Items.Add(row);
            }
        }
    }
}
