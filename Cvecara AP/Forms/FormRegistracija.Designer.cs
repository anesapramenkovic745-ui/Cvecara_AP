namespace Cvecara_AP.Forms
{
    partial class FormRegistracija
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
            this.lblKorisnickoIme = new System.Windows.Forms.Label();
            this.txtKorisnickoIme = new System.Windows.Forms.TextBox();
            this.lblLozinka = new System.Windows.Forms.Label();
            this.txtLozinka = new System.Windows.Forms.TextBox();
            this.lblPotvrda = new System.Windows.Forms.Label();
            this.txtPotvrda = new System.Windows.Forms.TextBox();
            this.btnRegistruj = new System.Windows.Forms.Button();
            this.btnOtkazi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNaslov
            // 
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(214, 51, 108);
            this.lblNaslov.Location = new System.Drawing.Point(30, 20);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Registracija kupca";
            // 
            // lblIme
            // 
            this.lblIme.AutoSize = true;
            this.lblIme.Location = new System.Drawing.Point(30, 75);
            this.lblIme.Name = "lblIme";
            this.lblIme.TabIndex = 1;
            this.lblIme.Text = "Ime *";
            // 
            // txtIme
            // 
            this.txtIme.Location = new System.Drawing.Point(30, 97);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(250, 22);
            this.txtIme.TabIndex = 2;
            // 
            // lblPrezime
            // 
            this.lblPrezime.AutoSize = true;
            this.lblPrezime.Location = new System.Drawing.Point(310, 75);
            this.lblPrezime.Name = "lblPrezime";
            this.lblPrezime.TabIndex = 3;
            this.lblPrezime.Text = "Prezime *";
            // 
            // txtPrezime
            // 
            this.txtPrezime.Location = new System.Drawing.Point(310, 97);
            this.txtPrezime.Name = "txtPrezime";
            this.txtPrezime.Size = new System.Drawing.Size(250, 22);
            this.txtPrezime.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(30, 135);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(30, 157);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 22);
            this.txtEmail.TabIndex = 6;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(310, 135);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.TabIndex = 7;
            this.lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(310, 157);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(250, 22);
            this.txtTelefon.TabIndex = 8;
            // 
            // lblAdresa
            // 
            this.lblAdresa.AutoSize = true;
            this.lblAdresa.Location = new System.Drawing.Point(30, 195);
            this.lblAdresa.Name = "lblAdresa";
            this.lblAdresa.TabIndex = 9;
            this.lblAdresa.Text = "Adresa";
            // 
            // txtAdresa
            // 
            this.txtAdresa.Location = new System.Drawing.Point(30, 217);
            this.txtAdresa.Name = "txtAdresa";
            this.txtAdresa.Size = new System.Drawing.Size(530, 22);
            this.txtAdresa.TabIndex = 10;
            // 
            // lblKorisnickoIme
            // 
            this.lblKorisnickoIme.AutoSize = true;
            this.lblKorisnickoIme.Location = new System.Drawing.Point(30, 265);
            this.lblKorisnickoIme.Name = "lblKorisnickoIme";
            this.lblKorisnickoIme.TabIndex = 11;
            this.lblKorisnickoIme.Text = "Korisničko ime *";
            // 
            // txtKorisnickoIme
            // 
            this.txtKorisnickoIme.Location = new System.Drawing.Point(30, 287);
            this.txtKorisnickoIme.Name = "txtKorisnickoIme";
            this.txtKorisnickoIme.Size = new System.Drawing.Size(530, 22);
            this.txtKorisnickoIme.TabIndex = 12;
            // 
            // lblLozinka
            // 
            this.lblLozinka.AutoSize = true;
            this.lblLozinka.Location = new System.Drawing.Point(30, 325);
            this.lblLozinka.Name = "lblLozinka";
            this.lblLozinka.TabIndex = 13;
            this.lblLozinka.Text = "Lozinka * (najmanje 4 znaka)";
            // 
            // txtLozinka
            // 
            this.txtLozinka.Location = new System.Drawing.Point(30, 347);
            this.txtLozinka.Name = "txtLozinka";
            this.txtLozinka.Size = new System.Drawing.Size(250, 22);
            this.txtLozinka.TabIndex = 14;
            this.txtLozinka.UseSystemPasswordChar = true;
            // 
            // lblPotvrda
            // 
            this.lblPotvrda.AutoSize = true;
            this.lblPotvrda.Location = new System.Drawing.Point(310, 325);
            this.lblPotvrda.Name = "lblPotvrda";
            this.lblPotvrda.TabIndex = 15;
            this.lblPotvrda.Text = "Potvrda lozinke *";
            // 
            // txtPotvrda
            // 
            this.txtPotvrda.Location = new System.Drawing.Point(310, 347);
            this.txtPotvrda.Name = "txtPotvrda";
            this.txtPotvrda.Size = new System.Drawing.Size(250, 22);
            this.txtPotvrda.TabIndex = 16;
            this.txtPotvrda.UseSystemPasswordChar = true;
            // 
            // btnRegistruj
            // 
            this.btnRegistruj.BackColor = System.Drawing.Color.FromArgb(214, 51, 108);
            this.btnRegistruj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistruj.FlatAppearance.BorderSize = 0;
            this.btnRegistruj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistruj.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegistruj.ForeColor = System.Drawing.Color.White;
            this.btnRegistruj.Location = new System.Drawing.Point(30, 400);
            this.btnRegistruj.Name = "btnRegistruj";
            this.btnRegistruj.Size = new System.Drawing.Size(250, 45);
            this.btnRegistruj.TabIndex = 17;
            this.btnRegistruj.Text = "REGISTRUJ SE";
            this.btnRegistruj.UseVisualStyleBackColor = false;
            // 
            // btnOtkazi
            // 
            this.btnOtkazi.BackColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnOtkazi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOtkazi.FlatAppearance.BorderSize = 0;
            this.btnOtkazi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOtkazi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOtkazi.ForeColor = System.Drawing.Color.White;
            this.btnOtkazi.Location = new System.Drawing.Point(310, 400);
            this.btnOtkazi.Name = "btnOtkazi";
            this.btnOtkazi.Size = new System.Drawing.Size(250, 45);
            this.btnOtkazi.TabIndex = 18;
            this.btnOtkazi.Text = "OTKAŽI";
            this.btnOtkazi.UseVisualStyleBackColor = false;
            // 
            // FormRegistracija
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
            this.ClientSize = new System.Drawing.Size(590, 475);
            this.Controls.Add(this.btnOtkazi);
            this.Controls.Add(this.btnRegistruj);
            this.Controls.Add(this.txtPotvrda);
            this.Controls.Add(this.lblPotvrda);
            this.Controls.Add(this.txtLozinka);
            this.Controls.Add(this.lblLozinka);
            this.Controls.Add(this.txtKorisnickoIme);
            this.Controls.Add(this.lblKorisnickoIme);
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
            this.Controls.Add(this.lblNaslov);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormRegistracija";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registracija";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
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
        private System.Windows.Forms.Label lblKorisnickoIme;
        private System.Windows.Forms.TextBox txtKorisnickoIme;
        private System.Windows.Forms.Label lblLozinka;
        private System.Windows.Forms.TextBox txtLozinka;
        private System.Windows.Forms.Label lblPotvrda;
        private System.Windows.Forms.TextBox txtPotvrda;
        private System.Windows.Forms.Button btnRegistruj;
        private System.Windows.Forms.Button btnOtkazi;
    }
}