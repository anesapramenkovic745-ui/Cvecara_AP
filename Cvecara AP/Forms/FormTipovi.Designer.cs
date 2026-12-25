
namespace Cvecara_AP.Forms
{
    partial class FormTipovi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblNaslov = new System.Windows.Forms.Label();
            this.dgvTipovi = new System.Windows.Forms.DataGridView();
            this.lblNaziv = new System.Windows.Forms.Label();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.btnIzmeni = new System.Windows.Forms.Button();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.btnOcisti = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTipovi)).BeginInit();
            this.SuspendLayout();

            // NASLOV
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font =
                new System.Drawing.Font(
                    "Georgia",
                    24F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblNaslov.ForeColor =
                System.Drawing.Color.FromArgb(176, 42, 96);

            this.lblNaslov.Location =
                new System.Drawing.Point(300, 22);

            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Text = "Upravljanje tipovima cveća";

            // TABELA
            this.dgvTipovi.AllowUserToAddRows = false;
            this.dgvTipovi.AllowUserToDeleteRows = false;

            this.dgvTipovi.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvTipovi.BackgroundColor =
                System.Drawing.Color.White;

            this.dgvTipovi.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.dgvTipovi.ColumnHeadersHeight = 42;
            this.dgvTipovi.EnableHeadersVisualStyles = false;

            this.dgvTipovi.Location =
                new System.Drawing.Point(30, 110);

            this.dgvTipovi.MultiSelect = false;
            this.dgvTipovi.Name = "dgvTipovi";

            this.dgvTipovi.ReadOnly = true;
            this.dgvTipovi.RowHeadersVisible = false;

            this.dgvTipovi.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvTipovi.Size =
                new System.Drawing.Size(750, 600);

            // LABEL NAZIV
            this.lblNaziv.AutoSize = true;

            this.lblNaziv.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblNaziv.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblNaziv.Location =
                new System.Drawing.Point(820, 135);

            this.lblNaziv.Name = "lblNaziv";
            this.lblNaziv.Text = "Naziv tipa";

            // TEXTBOX NAZIV
            this.txtNaziv.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtNaziv.Location =
                new System.Drawing.Point(820, 165);

            this.txtNaziv.Name = "txtNaziv";

            this.txtNaziv.Size =
                new System.Drawing.Size(300, 30);

            // DUGME DODAJ
            this.btnDodaj.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);

            this.btnDodaj.FlatAppearance.BorderSize = 0;

            this.btnDodaj.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnDodaj.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnDodaj.ForeColor =
                System.Drawing.Color.White;

            this.btnDodaj.Location =
                new System.Drawing.Point(820, 225);

            this.btnDodaj.Name = "btnDodaj";

            this.btnDodaj.Size =
                new System.Drawing.Size(140, 44);

            this.btnDodaj.Text = "Dodaj";
            this.btnDodaj.UseVisualStyleBackColor = false;

            // DUGME IZMENI
            this.btnIzmeni.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);

            this.btnIzmeni.FlatAppearance.BorderSize = 0;

            this.btnIzmeni.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnIzmeni.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnIzmeni.ForeColor =
                System.Drawing.Color.White;

            this.btnIzmeni.Location =
                new System.Drawing.Point(972, 225);

            this.btnIzmeni.Name = "btnIzmeni";

            this.btnIzmeni.Size =
                new System.Drawing.Size(140, 44);

            this.btnIzmeni.Text = "Izmeni";
            this.btnIzmeni.UseVisualStyleBackColor = false;

            // DUGME OBRISI
            this.btnObrisi.BackColor =
                System.Drawing.Color.FromArgb(135, 110, 120);

            this.btnObrisi.FlatAppearance.BorderSize = 0;

            this.btnObrisi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnObrisi.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnObrisi.ForeColor =
                System.Drawing.Color.White;

            this.btnObrisi.Location =
                new System.Drawing.Point(820, 283);

            this.btnObrisi.Name = "btnObrisi";

            this.btnObrisi.Size =
                new System.Drawing.Size(140, 44);

            this.btnObrisi.Text = "Obriši";
            this.btnObrisi.UseVisualStyleBackColor = false;

            // DUGME OCISTI
            this.btnOcisti.BackColor =
                System.Drawing.Color.FromArgb(135, 110, 120);

            this.btnOcisti.FlatAppearance.BorderSize = 0;

            this.btnOcisti.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnOcisti.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnOcisti.ForeColor =
                System.Drawing.Color.White;

            this.btnOcisti.Location =
                new System.Drawing.Point(972, 283);

            this.btnOcisti.Name = "btnOcisti";

            this.btnOcisti.Size =
                new System.Drawing.Size(140, 44);

            this.btnOcisti.Text = "Očisti";
            this.btnOcisti.UseVisualStyleBackColor = false;

            // FORMA
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(253, 240, 245);

            this.ClientSize =
                new System.Drawing.Size(1200, 760);

            this.Controls.Add(this.btnOcisti);
            this.Controls.Add(this.btnObrisi);
            this.Controls.Add(this.btnIzmeni);
            this.Controls.Add(this.btnDodaj);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.lblNaziv);
            this.Controls.Add(this.dgvTipovi);
            this.Controls.Add(this.lblNaslov);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;

            this.MaximizeBox = true;
            this.MinimizeBox = true;

            this.MinimumSize =
                new System.Drawing.Size(900, 650);

            this.Name = "FormTipovi";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "Cvećara - Upravljanje tipovima cveća";

            ((System.ComponentModel.ISupportInitialize)(this.dgvTipovi)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.DataGridView dgvTipovi;
        private System.Windows.Forms.Label lblNaziv;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnIzmeni;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnOcisti;
    }
}
