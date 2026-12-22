namespace Cvecara_AP.Forms
{
    partial class FormKupci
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
            this.dgvKupci = new System.Windows.Forms.DataGridView();

            this.lblIme = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();

            this.lblPrezime = new System.Windows.Forms.Label();
            this.txtPrezime = new System.Windows.Forms.TextBox();

            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();

            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();

            this.lblAdresa = new System.Windows.Forms.Label();
            this.txtAdresa = new System.Windows.Forms.TextBox();

            this.btnDodaj = new System.Windows.Forms.Button();
            this.btnIzmeni = new System.Windows.Forms.Button();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.btnOcisti = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvKupci)).BeginInit();
            this.SuspendLayout();

            // 
            // lblNaslov
            // 
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font(
                "Georgia", 20F, System.Drawing.FontStyle.Bold);

            this.lblNaslov.ForeColor =
                System.Drawing.Color.FromArgb(176, 42, 96);

            this.lblNaslov.Location =
                new System.Drawing.Point(20, 15);

            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Upravljanje kupcima";

            // 
            // dgvKupci
            // 
            this.dgvKupci.AllowUserToAddRows = false;
            this.dgvKupci.AllowUserToDeleteRows = false;

            this.dgvKupci.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvKupci.BackgroundColor =
                System.Drawing.Color.White;

            this.dgvKupci.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.dgvKupci.CellBorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvKupci.ColumnHeadersHeight = 42;

            this.dgvKupci.EnableHeadersVisualStyles = false;

            this.dgvKupci.GridColor =
                System.Drawing.Color.FromArgb(245, 220, 230);

            this.dgvKupci.Location =
                new System.Drawing.Point(20, 70);

            this.dgvKupci.MultiSelect = false;
            this.dgvKupci.Name = "dgvKupci";
            this.dgvKupci.ReadOnly = true;
            this.dgvKupci.RowHeadersVisible = false;

            this.dgvKupci.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvKupci.Size =
                new System.Drawing.Size(640, 450);

            this.dgvKupci.TabIndex = 1;

            // 
            // lblIme
            // 
            this.lblIme.AutoSize = true;

            this.lblIme.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblIme.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);

            this.lblIme.Location =
                new System.Drawing.Point(690, 70);

            this.lblIme.Name = "lblIme";
            this.lblIme.TabIndex = 2;
            this.lblIme.Text = "Ime";

            // 
            // txtIme
            // 
            this.txtIme.BackColor =
                System.Drawing.Color.White;

            this.txtIme.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtIme.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtIme.Location =
                new System.Drawing.Point(690, 92);

            this.txtIme.Name = "txtIme";

            this.txtIme.Size =
                new System.Drawing.Size(260, 25);

            this.txtIme.TabIndex = 3;

            // 
            // lblPrezime
            // 
            this.lblPrezime.AutoSize = true;

            this.lblPrezime.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblPrezime.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);

            this.lblPrezime.Location =
                new System.Drawing.Point(690, 125);

            this.lblPrezime.Name = "lblPrezime";
            this.lblPrezime.TabIndex = 4;
            this.lblPrezime.Text = "Prezime";

            // 
            // txtPrezime
            // 
            this.txtPrezime.BackColor =
                System.Drawing.Color.White;

            this.txtPrezime.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtPrezime.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtPrezime.Location =
                new System.Drawing.Point(690, 147);

            this.txtPrezime.Name = "txtPrezime";

            this.txtPrezime.Size =
                new System.Drawing.Size(260, 25);

            this.txtPrezime.TabIndex = 5;

            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;

            this.lblEmail.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblEmail.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);

            this.lblEmail.Location =
                new System.Drawing.Point(690, 180);

            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email";

            // 
            // txtEmail
            // 
            this.txtEmail.BackColor =
                System.Drawing.Color.White;

            this.txtEmail.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtEmail.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtEmail.Location =
                new System.Drawing.Point(690, 202);

            this.txtEmail.Name = "txtEmail";

            this.txtEmail.Size =
                new System.Drawing.Size(260, 25);

            this.txtEmail.TabIndex = 7;

            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;

            this.lblTelefon.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblTelefon.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);

            this.lblTelefon.Location =
                new System.Drawing.Point(690, 235);

            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.TabIndex = 8;
            this.lblTelefon.Text = "Telefon";

            // 
            // txtTelefon
            // 
            this.txtTelefon.BackColor =
                System.Drawing.Color.White;

            this.txtTelefon.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtTelefon.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtTelefon.Location =
                new System.Drawing.Point(690, 257);

            this.txtTelefon.Name = "txtTelefon";

            this.txtTelefon.Size =
                new System.Drawing.Size(260, 25);

            this.txtTelefon.TabIndex = 9;

            // 
            // lblAdresa
            // 
            this.lblAdresa.AutoSize = true;

            this.lblAdresa.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblAdresa.ForeColor =
                System.Drawing.Color.FromArgb(100, 65, 80);

            this.lblAdresa.Location =
                new System.Drawing.Point(690, 290);

            this.lblAdresa.Name = "lblAdresa";
            this.lblAdresa.TabIndex = 10;
            this.lblAdresa.Text = "Adresa";

            // 
            // txtAdresa
            // 
            this.txtAdresa.BackColor =
                System.Drawing.Color.White;

            this.txtAdresa.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtAdresa.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtAdresa.Location =
                new System.Drawing.Point(690, 312);

            this.txtAdresa.Name = "txtAdresa";

            this.txtAdresa.Size =
                new System.Drawing.Size(260, 25);

            this.txtAdresa.TabIndex = 11;

            // 
            // btnDodaj
            // 
            this.btnDodaj.BackColor =
                System.Drawing.Color.FromArgb(176, 42, 96);

            this.btnDodaj.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnDodaj.FlatAppearance.BorderSize = 0;
            this.btnDodaj.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnDodaj.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.btnDodaj.ForeColor =
                System.Drawing.Color.White;

            this.btnDodaj.Location =
                new System.Drawing.Point(690, 360);

            this.btnDodaj.Name = "btnDodaj";

            this.btnDodaj.Size =
                new System.Drawing.Size(125, 38);

            this.btnDodaj.TabIndex = 12;
            this.btnDodaj.Text = "Dodaj";
            this.btnDodaj.UseVisualStyleBackColor = false;

            // 
            // btnIzmeni
            // 
            this.btnIzmeni.BackColor =
                System.Drawing.Color.FromArgb(200, 80, 128);

            this.btnIzmeni.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnIzmeni.FlatAppearance.BorderSize = 0;
            this.btnIzmeni.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnIzmeni.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.btnIzmeni.ForeColor =
                System.Drawing.Color.White;

            this.btnIzmeni.Location =
                new System.Drawing.Point(825, 360);

            this.btnIzmeni.Name = "btnIzmeni";

            this.btnIzmeni.Size =
                new System.Drawing.Size(125, 38);

            this.btnIzmeni.TabIndex = 13;
            this.btnIzmeni.Text = "Izmeni";
            this.btnIzmeni.UseVisualStyleBackColor = false;

            // 
            // btnObrisi
            // 
            this.btnObrisi.BackColor =
                System.Drawing.Color.FromArgb(120, 80, 95);

            this.btnObrisi.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnObrisi.FlatAppearance.BorderSize = 0;
            this.btnObrisi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnObrisi.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.btnObrisi.ForeColor =
                System.Drawing.Color.White;

            this.btnObrisi.Location =
                new System.Drawing.Point(690, 408);

            this.btnObrisi.Name = "btnObrisi";

            this.btnObrisi.Size =
                new System.Drawing.Size(125, 38);

            this.btnObrisi.TabIndex = 14;
            this.btnObrisi.Text = "Obriši";
            this.btnObrisi.UseVisualStyleBackColor = false;

            // 
            // btnOcisti
            // 
            this.btnOcisti.BackColor =
                System.Drawing.Color.FromArgb(145, 115, 128);

            this.btnOcisti.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnOcisti.FlatAppearance.BorderSize = 0;
            this.btnOcisti.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnOcisti.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.btnOcisti.ForeColor =
                System.Drawing.Color.White;

            this.btnOcisti.Location =
                new System.Drawing.Point(825, 408);

            this.btnOcisti.Name = "btnOcisti";

            this.btnOcisti.Size =
                new System.Drawing.Size(125, 38);

            this.btnOcisti.TabIndex = 15;
            this.btnOcisti.Text = "Očisti";
            this.btnOcisti.UseVisualStyleBackColor = false;

            // 
            // FormKupci
            // 
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(253, 240, 245);

            this.ClientSize =
                new System.Drawing.Size(980, 545);

            this.Controls.Add(this.btnOcisti);
            this.Controls.Add(this.btnObrisi);
            this.Controls.Add(this.btnIzmeni);
            this.Controls.Add(this.btnDodaj);

            this.Controls.Add(this.txtAdresa);
            this.Controls.Add(this.lblAdresa);

            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblTelefon);

            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);

            this.Controls.Add(this.txtPrezime);
            this.Controls.Add(this.lblPrezime);

            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.lblIme);

            this.Controls.Add(this.dgvKupci);
            this.Controls.Add(this.lblNaslov);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            this.MinimumSize =
                new System.Drawing.Size(1000, 600);

            this.Name = "FormKupci";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "Cvećara - Upravljanje kupcima";

            ((System.ComponentModel.ISupportInitialize)(this.dgvKupci)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.DataGridView dgvKupci;

        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.TextBox txtIme;

        private System.Windows.Forms.Label lblPrezime;
        private System.Windows.Forms.TextBox txtPrezime;

        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;

        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;

        private System.Windows.Forms.Label lblAdresa;
        private System.Windows.Forms.TextBox txtAdresa;

        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnIzmeni;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnOcisti;
    }
}