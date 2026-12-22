
using Cvecara_AP.Repositories;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormIzvestaj : Form
    {
        private StatistikaRepository repo =
            new StatistikaRepository();

        private DataTable podaciIzvestaja =
            new DataTable();

        private PrintDocument dokument =
            new PrintDocument();

        private int redZaStampu = 0;

        private Color roze =
            Color.FromArgb(176, 42, 96);

        private Color tamno =
            Color.FromArgb(60, 40, 50);

        public FormIzvestaj()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            PodesiTabelu();

            dtpOd.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpDo.Value = DateTime.Today;

            btnPrikazi.Click += btnPrikazi_Click;
            btnStampaj.Click += btnStampaj_Click;
            btnZatvori.Click += (s, e) => this.Close();

            dokument.PrintPage += Dokument_PrintPage;

            this.Load += (s, e) => UcitajIzvestaj();
        }

        // =========================================
        // PODEŠAVANJE TABELE
        // =========================================

        private void PodesiTabelu()
        {
            dgvIzvestaj.BackgroundColor = Color.White;
            dgvIzvestaj.BorderStyle = BorderStyle.FixedSingle;

            dgvIzvestaj.AllowUserToAddRows = false;
            dgvIzvestaj.AllowUserToDeleteRows = false;
            dgvIzvestaj.ReadOnly = true;

            dgvIzvestaj.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvIzvestaj.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvIzvestaj.MultiSelect = false;
            dgvIzvestaj.RowHeadersVisible = false;

            dgvIzvestaj.EnableHeadersVisualStyles = false;

            dgvIzvestaj.ColumnHeadersDefaultCellStyle.BackColor =
                roze;

            dgvIzvestaj.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvIzvestaj.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvIzvestaj.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            dgvIzvestaj.DefaultCellStyle.ForeColor = tamno;

            dgvIzvestaj.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(245, 210, 225);

            dgvIzvestaj.DefaultCellStyle.SelectionForeColor =
                tamno;

            dgvIzvestaj.RowTemplate.Height = 32;
        }

        // =========================================
        // PRIKAZ IZVEŠTAJA
        // =========================================

        private void btnPrikazi_Click(
            object sender,
            EventArgs e)
        {
            UcitajIzvestaj();
        }

        private void UcitajIzvestaj()
        {
            DateTime od = dtpOd.Value.Date;
            DateTime doDatuma = dtpDo.Value.Date;

            if (od > doDatuma)
            {
                MessageBox.Show(
                    "Početni datum ne može biti posle krajnjeg datuma.",
                    "Neispravan period",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int brojPorudzbina =
                    repo.BrojPorudzbinaPeriod(od, doDatuma);

                int brojIsporucenih =
                    repo.BrojIsporucenihPeriod(od, doDatuma);

                int brojStorniranih =
                    repo.BrojStorniranihPeriod(od, doDatuma);

                decimal promet =
                    repo.UkupanPrometPeriod(od, doDatuma);

                podaciIzvestaja =
                    repo.PorudzbineZaIzvestaj(od, doDatuma);

                lblBrojPorudzbina.Text =
                    brojPorudzbina.ToString();

                lblBrojIsporucenih.Text =
                    brojIsporucenih.ToString();

                lblBrojStorniranih.Text =
                    brojStorniranih.ToString();

                lblUkupanPromet.Text =
                    promet.ToString("N2") + " RSD";

                dgvIzvestaj.DataSource = podaciIzvestaja;

                if (dgvIzvestaj.Columns.Contains("Iznos"))
                {
                    dgvIzvestaj.Columns["Iznos"]
                        .DefaultCellStyle.Format = "N2";
                }

                btnStampaj.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri učitavanju izveštaja:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // PREGLED ŠTAMPE
        // =========================================

        private void btnStampaj_Click(
            object sender,
            EventArgs e)
        {
            if (podaciIzvestaja == null)
                return;

            redZaStampu = 0;

            using (PrintPreviewDialog pregled =
                new PrintPreviewDialog())
            {
                pregled.Document = dokument;

                pregled.Width = 1200;
                pregled.Height = 850;

                pregled.PrintPreviewControl.AutoZoom = false;
                pregled.PrintPreviewControl.Zoom = 0.85;

                pregled.ShowDialog();
            }
        }

        // =========================================
        // ŠTAMPANJE
        // =========================================

        private void Dokument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            g.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.AntiAlias;

            using (Font naslovFont =
                new Font("Segoe UI", 22F, FontStyle.Bold))
            using (Font podnaslovFont =
                new Font("Segoe UI", 13F, FontStyle.Bold))
            using (Font tekstFont =
                new Font("Segoe UI", 11F))
            using (Font tekstBold =
                new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Pen linija =
                new Pen(Color.FromArgb(220, 180, 195), 1))
            using (SolidBrush rozeCetka =
                new SolidBrush(roze))
            using (SolidBrush tamnaCetka =
                new SolidBrush(tamno))
            using (SolidBrush belaCetka =
                new SolidBrush(Color.White))
            {
                float x = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;

                float sirina = e.MarginBounds.Width;

                // NASLOV

                g.DrawString(
                    "CVEĆARA - POSLOVNI IZVEŠTAJ",
                    naslovFont,
                    rozeCetka,
                    x,
                    y);

                y += 55;

                g.DrawString(
                    "Period: " +
                    dtpOd.Value.ToString("dd.MM.yyyy") +
                    " - " +
                    dtpDo.Value.ToString("dd.MM.yyyy"),
                    tekstBold,
                    tamnaCetka,
                    x,
                    y);

                y += 35;

                g.DrawLine(
                    linija,
                    x,
                    y,
                    x + sirina,
                    y);

                y += 25;

                // STATISTIKA

                g.DrawString(
                    "UKUPNO PORUDŽBINA: " +
                    lblBrojPorudzbina.Text,
                    podnaslovFont,
                    tamnaCetka,
                    x,
                    y);

                y += 32;

                g.DrawString(
                    "ISPORUČENE PORUDŽBINE: " +
                    lblBrojIsporucenih.Text,
                    tekstFont,
                    tamnaCetka,
                    x,
                    y);

                y += 28;

                g.DrawString(
                    "STORNIRANE PORUDŽBINE: " +
                    lblBrojStorniranih.Text,
                    tekstFont,
                    tamnaCetka,
                    x,
                    y);

                y += 28;

                g.DrawString(
                    "UKUPAN PROMET: " +
                    lblUkupanPromet.Text,
                    podnaslovFont,
                    rozeCetka,
                    x,
                    y);

                y += 40;

                g.DrawLine(
                    linija,
                    x,
                    y,
                    x + sirina,
                    y);

                y += 25;

                // NASLOV TABELE

                g.DrawString(
                    "DETALJAN PREGLED PORUDŽBINA",
                    podnaslovFont,
                    tamnaCetka,
                    x,
                    y);

                y += 35;

                // KOLONE

                float[] sirine =
                {
                    sirina * 0.15f,
                    sirina * 0.25f,
                    sirina * 0.18f,
                    sirina * 0.20f,
                    sirina * 0.22f
                };

                string[] kolone =
                {
                    "Broj porudžbine",
                    "Kupac",
                    "Datum",
                    "Iznos",
                    "Status"
                };

                float visinaReda = 34;

                // ZAGLAVLJE TABELE

                float trenutniX = x;

                g.FillRectangle(
                    rozeCetka,
                    x,
                    y,
                    sirina,
                    visinaReda);

                for (int i = 0; i < kolone.Length; i++)
                {
                    RectangleF pravougaonik =
                        new RectangleF(
                            trenutniX + 5,
                            y + 7,
                            sirine[i] - 10,
                            visinaReda - 10);

                    g.DrawString(
                        kolone[i],
                        tekstBold,
                        belaCetka,
                        pravougaonik);

                    trenutniX += sirine[i];
                }

                y += visinaReda;

                // REDOVI TABELE

                while (redZaStampu < podaciIzvestaja.Rows.Count)
                {
                    if (y + visinaReda >
                        e.MarginBounds.Bottom - 25)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    DataRow red =
                        podaciIzvestaja.Rows[redZaStampu];

                    trenutniX = x;

                    string iznos = "0,00";

                    if (red["Iznos"] != DBNull.Value)
                    {
                        iznos = Convert.ToDecimal(
                            red["Iznos"]).ToString("N2");
                    }

                    string[] vrednosti =
                    {
                        red["Broj porudžbine"].ToString(),
                        red["Kupac"].ToString(),
                        red["Datum"].ToString(),
                        iznos,
                        red["Status"].ToString()
                    };

                    // Naizmenična pozadina redova

                    if (redZaStampu % 2 == 0)
                    {
                        using (SolidBrush pozadina =
                            new SolidBrush(
                                Color.FromArgb(250, 240, 245)))
                        {
                            g.FillRectangle(
                                pozadina,
                                x,
                                y,
                                sirina,
                                visinaReda);
                        }
                    }

                    for (int i = 0; i < vrednosti.Length; i++)
                    {
                        RectangleF pravougaonik =
                            new RectangleF(
                                trenutniX + 5,
                                y + 7,
                                sirine[i] - 10,
                                visinaReda - 10);

                        g.DrawString(
                            vrednosti[i],
                            tekstFont,
                            tamnaCetka,
                            pravougaonik);

                        trenutniX += sirine[i];
                    }

                    g.DrawLine(
                        linija,
                        x,
                        y + visinaReda,
                        x + sirina,
                        y + visinaReda);

                    y += visinaReda;

                    redZaStampu++;
                }

                e.HasMorePages = false;
            }
        }
    }
}
