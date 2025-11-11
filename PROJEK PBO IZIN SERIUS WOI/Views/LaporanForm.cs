using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Views
{
    public class LaporanForm : Form
    {
        public event Func<DateTime, DateTime, IEnumerable<BatchProduksi>> OnRequestReport;

        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Button btnCari;
        private ListView lvReport;

        public LaporanForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Laporan Produksi";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblFrom = new Label { Text = "Dari:", Location = new Point(20, 20) };
            dtFrom = new DateTimePicker { Location = new Point(70, 15), Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };
            var lblTo = new Label { Text = "Sampai:", Location = new Point(260, 20) };
            dtTo = new DateTimePicker { Location = new Point(320, 15), Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };

            btnCari = new Button { Text = "Tampilkan Laporan", Location = new Point(520, 12), Width = 200 };

            lvReport = new ListView { Location = new Point(20, 60), Size = new Size(840, 480), View = View.Details, FullRowSelect = true };
            lvReport.Columns.Add("Tanggal", 160);
            lvReport.Columns.Add("Produk", 300);
            lvReport.Columns.Add("Jumlah", 120);
            lvReport.Columns.Add("Konsumsi Bahan", 240);

            this.Controls.AddRange(new Control[] { lblFrom, dtFrom, lblTo, dtTo, btnCari, lvReport });

            btnCari.Click += BtnCari_Click;
        }

        private void BtnCari_Click(object sender, EventArgs e)
        {
            var from = dtFrom.Value.Date;
            var to = dtTo.Value.Date.AddDays(1).AddSeconds(-1); // seluruh hari
            var data = OnRequestReport?.Invoke(from, to);
            SetReport(data ?? new List<BatchProduksi>());
        }

        public void SetReport(IEnumerable<BatchProduksi> data)
        {
            lvReport.Items.Clear();
            foreach (var b in data)
            {
                var row = new ListViewItem(b.Tanggal.ToString("yyyy-MM-dd HH:mm"));
                row.SubItems.Add(b.Produk?.Nama ?? "");
                row.SubItems.Add(b.Jumlah.ToString());
                row.SubItems.Add(string.Join(", ", b.ConsumptionItems?.Select(c => $"{c.BahanBaku?.Nama}:{c.Quantity}") ?? new string[0]));
                lvReport.Items.Add(row);
            }
        }
    }
}
