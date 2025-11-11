using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Views
{
    public class PemasokForm : Form
    {
        public event Action OnRefresh;
        public event Action<Pemasok> OnCreate;
        public event Action<Pemasok> OnUpdate;
        public event Action<int> OnDelete;

        private ListView lv;
        private TextBox txtNama, txtKontak;
        private Button btnCreate, btnEdit, btnDelete, btnRefresh;

        public PemasokForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Manajemen Pemasok";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            lv = new ListView { Location = new Point(20, 20), Size = new Size(480, 500), View = View.Details, FullRowSelect = true };
            lv.Columns.Add("Id", 60);
            lv.Columns.Add("Nama", 220);
            lv.Columns.Add("Kontak", 180);

            var lblNama = new Label { Text = "Nama:", Location = new Point(520, 40) };
            txtNama = new TextBox { Location = new Point(600, 35), Width = 150 };

            var lblKontak = new Label { Text = "Kontak:", Location = new Point(520, 90) };
            txtKontak = new TextBox { Location = new Point(600, 85), Width = 150 };

            btnCreate = new Button { Text = "Tambah", Location = new Point(520, 140), Width = 230 };
            btnEdit = new Button { Text = "Edit", Location = new Point(520, 190), Width = 230 };
            btnDelete = new Button { Text = "Hapus", Location = new Point(520, 240), Width = 230 };
            btnRefresh = new Button { Text = "Refresh", Location = new Point(520, 290), Width = 230 };

            this.Controls.AddRange(new Control[] { lv, lblNama, txtNama, lblKontak, txtKontak, btnCreate, btnEdit, btnDelete, btnRefresh });

            btnRefresh.Click += (s, e) => OnRefresh?.Invoke();
            btnCreate.Click += BtnCreate_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama harus diisi."); return; }
            var p = new Pemasok { Nama = txtNama.Text.Trim(), Kontak = txtKontak.Text.Trim() };
            OnCreate?.Invoke(p);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0) { MessageBox.Show("Pilih pemasok."); return; }
            var id = int.Parse(lv.SelectedItems[0].SubItems[0].Text);
            var p = new Pemasok { Id = id, Nama = txtNama.Text.Trim(), Kontak = txtKontak.Text.Trim() };
            OnUpdate?.Invoke(p);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0) { MessageBox.Show("Pilih pemasok."); return; }
            var id = int.Parse(lv.SelectedItems[0].SubItems[0].Text);
            if (MessageBox.Show("Hapus pemasok?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                OnDelete?.Invoke(id);
            }
        }

        public void SetList(IEnumerable<Pemasok> data)
        {
            lv.Items.Clear();
            foreach (var p in data)
            {
                var row = new ListViewItem(p.Id.ToString());
                row.SubItems.Add(p.Nama);
                row.SubItems.Add(p.Kontak);
                lv.Items.Add(row);
            }
        }

        public void PrefillFromSelected()
        {
            if (lv.SelectedItems.Count == 0) return;
            var item = lv.SelectedItems[0];
            txtNama.Text = item.SubItems[1].Text;
            txtKontak.Text = item.SubItems[2].Text;
        }
    }
}
