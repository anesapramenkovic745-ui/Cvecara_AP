
namespace Cvecara_AP.Forms
{
    partial class FormCvece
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
            this.lblSortiranje = new System.Windows.Forms.Label();
            this.cmbSortiranje = new System.Windows.Forms.ComboBox();
            this.dgvCvece = new System.Windows.Forms.DataGridView();
            this.lblNaziv = new System.Windows.Forms.Label();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.lblBoja = new System.Windows.Forms.Label();
            this.txtBoja = new System.Windows.Forms.TextBox();
            this.lblCena = new System.Windows.Forms.Label();
            this.nudCena = new System.Windows.Forms.NumericUpDown();
            this.lblKolicina = new System.Windows.Forms.Label();
            this.nudKolicina = new System.Windows.Forms.NumericUpDown();
            this.lblDobavljac = new System.Windows.Forms.Label();
            this.cmbDobavljac = new System.Windows.Forms.ComboBox();
            this.lblTipovi = new System.Windows.Forms.Label();
            this.clbTipovi = new System.Windows.Forms.CheckedListBox();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.btnIzmeni = new System.Windows.Forms.Button();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.btnOcisti = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCvece)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCena)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKolicina)).BeginInit();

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
            this.lblNaslov.Text = "Upravljanje cvećem";

            // SORTIRANJE
            this.lblSortiranje.AutoSize = true;

            this.lblSortiranje.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblSortiranje.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblSortiranje.Location =
                new System.Drawing.Point(30, 100);

            this.lblSortiranje.Name = "lblSortiranje";
            this.lblSortiranje.Text = "Sortiraj cveće:";

            // COMBO SORTIRANJE
            this.cmbSortiranje.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbSortiranje.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.cmbSortiranje.FormattingEnabled = true;

            this.cmbSortiranje.Location =
                new System.Drawing.Point(155, 95);

            this.cmbSortiranje.Name = "cmbSortiranje";

            this.cmbSortiranje.Size =
                new System.Drawing.Size(250, 30);

            // TABELA CVEĆA
            this.dgvCvece.AllowUserToAddRows = false;
            this.dgvCvece.AllowUserToDeleteRows = false;

            this.dgvCvece.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvCvece.BackgroundColor =
                System.Drawing.Color.White;

            this.dgvCvece.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.dgvCvece.ColumnHeadersHeight = 42;
            this.dgvCvece.EnableHeadersVisualStyles = false;

            this.dgvCvece.Location =
                new System.Drawing.Point(30, 145);

            this.dgvCvece.MultiSelect = false;
            this.dgvCvece.Name = "dgvCvece";

            this.dgvCvece.ReadOnly = true;
            this.dgvCvece.RowHeadersVisible = false;

            this.dgvCvece.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvCvece.Size =
                new System.Drawing.Size(700, 550);

            // NAZIV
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
                new System.Drawing.Point(760, 150);

            this.lblNaziv.Name = "lblNaziv";
            this.lblNaziv.Text = "Naziv cveća";

            this.txtNaziv.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtNaziv.Location =
                new System.Drawing.Point(760, 175);

            this.txtNaziv.Name = "txtNaziv";

            this.txtNaziv.Size =
                new System.Drawing.Size(350, 30);

            // BOJA
            this.lblBoja.AutoSize = true;

            this.lblBoja.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblBoja.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblBoja.Location =
                new System.Drawing.Point(760, 214);

            this.lblBoja.Name = "lblBoja";
            this.lblBoja.Text = "Boja";

            this.txtBoja.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtBoja.Location =
                new System.Drawing.Point(760, 239);

            this.txtBoja.Name = "txtBoja";

            this.txtBoja.Size =
                new System.Drawing.Size(350, 30);

            // CENA
            this.lblCena.AutoSize = true;

            this.lblCena.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblCena.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblCena.Location =
                new System.Drawing.Point(760, 278);

            this.lblCena.Name = "lblCena";
            this.lblCena.Text = "Cena (RSD)";

            this.nudCena.DecimalPlaces = 2;

            this.nudCena.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.nudCena.Location =
                new System.Drawing.Point(760, 303);

            this.nudCena.Maximum =
                new decimal(new int[] {
                    1000000, 0, 0, 0
                });

            this.nudCena.Name = "nudCena";

            this.nudCena.Size =
                new System.Drawing.Size(350, 30);

            // KOLIČINA
            this.lblKolicina.AutoSize = true;

            this.lblKolicina.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblKolicina.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblKolicina.Location =
                new System.Drawing.Point(760, 342);

            this.lblKolicina.Name = "lblKolicina";
            this.lblKolicina.Text = "Količina na stanju";

            this.nudKolicina.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.nudKolicina.Location =
                new System.Drawing.Point(760, 367);

            this.nudKolicina.Maximum =
                new decimal(new int[] {
                    100000, 0, 0, 0
                });

            this.nudKolicina.Name = "nudKolicina";

            this.nudKolicina.Size =
                new System.Drawing.Size(350, 30);

            // DOBAVLJAČ
            this.lblDobavljac.AutoSize = true;

            this.lblDobavljac.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblDobavljac.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblDobavljac.Location =
                new System.Drawing.Point(760, 406);

            this.lblDobavljac.Name = "lblDobavljac";
            this.lblDobavljac.Text = "Dobavljač";

            this.cmbDobavljac.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbDobavljac.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.cmbDobavljac.Location =
                new System.Drawing.Point(760, 431);

            this.cmbDobavljac.Name = "cmbDobavljac";

            this.cmbDobavljac.Size =
                new System.Drawing.Size(350, 30);

            // TIPOVI CVEĆA
            this.lblTipovi.AutoSize = true;

            this.lblTipovi.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblTipovi.ForeColor =
                System.Drawing.Color.FromArgb(90, 55, 70);

            this.lblTipovi.Location =
                new System.Drawing.Point(760, 470);

            this.lblTipovi.Name = "lblTipovi";
            this.lblTipovi.Text = "Tipovi cveća (može više)";

            this.clbTipovi.CheckOnClick = true;

            this.clbTipovi.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.clbTipovi.Location =
                new System.Drawing.Point(760, 495);

            this.clbTipovi.Name = "clbTipovi";

            this.clbTipovi.Size =
                new System.Drawing.Size(350, 100);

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
                new System.Drawing.Point(760, 610);

            this.btnDodaj.Name = "btnDodaj";

            this.btnDodaj.Size =
                new System.Drawing.Size(165, 42);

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
                new System.Drawing.Point(945, 610);

            this.btnIzmeni.Name = "btnIzmeni";

            this.btnIzmeni.Size =
                new System.Drawing.Size(165, 42);

            this.btnIzmeni.Text = "Izmeni";
            this.btnIzmeni.UseVisualStyleBackColor = false;

            // DUGME OBRIŠI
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
                new System.Drawing.Point(760, 662);

            this.btnObrisi.Name = "btnObrisi";

            this.btnObrisi.Size =
                new System.Drawing.Size(165, 42);

            this.btnObrisi.Text = "Obriši";
            this.btnObrisi.UseVisualStyleBackColor = false;

            // DUGME OČISTI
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
                new System.Drawing.Point(945, 662);

            this.btnOcisti.Name = "btnOcisti";

            this.btnOcisti.Size =
                new System.Drawing.Size(165, 42);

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
            this.Controls.Add(this.clbTipovi);
            this.Controls.Add(this.lblTipovi);
            this.Controls.Add(this.cmbDobavljac);
            this.Controls.Add(this.lblDobavljac);
            this.Controls.Add(this.nudKolicina);
            this.Controls.Add(this.lblKolicina);
            this.Controls.Add(this.nudCena);
            this.Controls.Add(this.lblCena);
            this.Controls.Add(this.txtBoja);
            this.Controls.Add(this.lblBoja);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.lblNaziv);
            this.Controls.Add(this.dgvCvece);
            this.Controls.Add(this.cmbSortiranje);
            this.Controls.Add(this.lblSortiranje);
            this.Controls.Add(this.lblNaslov);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;

            this.MaximizeBox = true;
            this.MinimizeBox = true;

            this.MinimumSize =
                new System.Drawing.Size(1000, 650);

            this.Name = "FormCvece";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "Cvećara - Upravljanje cvećem";

            ((System.ComponentModel.ISupportInitialize)(this.dgvCvece)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCena)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKolicina)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblSortiranje;
        private System.Windows.Forms.ComboBox cmbSortiranje;
        private System.Windows.Forms.DataGridView dgvCvece;
        private System.Windows.Forms.Label lblNaziv;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label lblBoja;
        private System.Windows.Forms.TextBox txtBoja;
        private System.Windows.Forms.Label lblCena;
        private System.Windows.Forms.NumericUpDown nudCena;
        private System.Windows.Forms.Label lblKolicina;
        private System.Windows.Forms.NumericUpDown nudKolicina;
        private System.Windows.Forms.Label lblDobavljac;
        private System.Windows.Forms.ComboBox cmbDobavljac;
        private System.Windows.Forms.Label lblTipovi;
        private System.Windows.Forms.CheckedListBox clbTipovi;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnIzmeni;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnOcisti;
    }
}
