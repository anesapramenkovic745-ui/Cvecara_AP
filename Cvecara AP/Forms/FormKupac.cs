using Cvecara_AP.Data;
using System;
using System.Windows.Forms;

namespace Cvecara_AP.Forms
{
    public partial class FormKupac : Form
    {
        private FormLogin loginForma;

        public FormKupac(FormLogin login)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            loginForma = login;

            lblDobrodosli.Text = "Dobrodošli, " + Sesija.TrenutniKorisnik.KorisnickoIme + "!";

            // meni, ikonice i kartice otvaraju iste forme
            btnPonuda.Click += (s, e) => OtvoriPonudu();
            lblIkonaPonuda.Click += (s, e) => OtvoriPonudu();
            btnKarticaPonuda.Click += (s, e) => OtvoriPonudu();

            btnMojePorudzbine.Click += (s, e) => OtvoriPorudzbine();
            lblIkonaPorudzbine.Click += (s, e) => OtvoriPorudzbine();
            btnKarticaPorudzbine.Click += (s, e) => OtvoriPorudzbine();

            btnOdjava.Click += btnOdjava_Click;
            lblIkonaOdjava.Click += btnOdjava_Click;

            this.FormClosed += FormKupac_FormClosed;
        }

        private void OtvoriPonudu()
        {
            new FormPonuda().ShowDialog();
        }

        private void OtvoriPorudzbine()
        {
            new FormMojePorudzbine().ShowDialog();
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            Sesija.TrenutniKorisnik = null;
            loginForma.OcistiPolja();
            loginForma.Show();
            this.Hide();
        }

        // Ako se prozor zatvori na X, gasi se cela aplikacija
        private void FormKupac_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}