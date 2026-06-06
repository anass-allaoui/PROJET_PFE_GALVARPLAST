using System;
using System.Drawing;
using System.Windows.Forms;

namespace GALVARPLAST
{
    public partial class AjouterEmployeForm : Form
    {
        public string[] Valeurs { get; private set; }

        private TextBox txtMat = new TextBox();
        private ComboBox cmbSexe = new ComboBox();
        private TextBox txtNom = new TextBox();
        private TextBox txtCateg = new TextBox();
        private TextBox txtSalaire = new TextBox();
        private DateTimePicker dtNaissance = new DateTimePicker();
        private ComboBox cmbSituation = new ComboBox();
        private TextBox txtEnfants = new TextBox();
        private TextBox txtDeduction = new TextBox();
        private TextBox txtCIN = new TextBox();
        private TextBox txtCNSS = new TextBox();
        private DateTimePicker dtEntree = new DateTimePicker();
        private DateTimePicker dtDebut = new DateTimePicker();
        private DateTimePicker dtFin = new DateTimePicker();
        private TextBox txtFonction = new TextBox();
        private TextBox txtService = new TextBox();
        private TextBox txtCDC = new TextBox();
        private TextBox txtCategorie = new TextBox();
        private TextBox txtAdresse = new TextBox();
        private TextBox txtBanque = new TextBox();
        private TextBox txtRIB = new TextBox();
        private TextBox txtTelephone = new TextBox();
        private TextBox txtDiplome = new TextBox();
        private TextBox txtSituation = new TextBox();

        private Button btnAjouter = new Button();
        private Button btnAnnuler = new Button();

        public AjouterEmployeForm()
        {
            this.Text = "Ajouter un employe";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 248, 255);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Size = new Size(980, 560);

            // ===== PANEL SCROLL =====
            Panel pnlScroll = new Panel();
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = Color.FromArgb(240, 248, 255);

            // ===== COMBOS =====
            cmbSexe.Items.AddRange(new object[] { "M", "F" });
            cmbSexe.SelectedIndex = 0;
            cmbSexe.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbSituation.Items.AddRange(new object[] { "Celibataire", "Marie(e)", "Divorce(e)", "Veuf/Veuve" });
            cmbSituation.SelectedIndex = 0;
            cmbSituation.DropDownStyle = ComboBoxStyle.DropDownList;

            // ── Dimensions 2 colonnes ──
            // Colonne gauche : label x=10, champ x=160
            // Colonne droite : label x=500, champ x=650
            int lw = 135, fw = 170, sp = 42;
            int lx1 = 10, cx1 = 150;   // colonne gauche
            int lx2 = 490, cx2 = 630;   // colonne droite

            int yL = 38; // y courant colonne gauche
            int yR = 38; // y courant colonne droite

            void AddLabel(Panel p, string text, int x, int y)
            {
                var lbl = new Label();
                lbl.Text = text;
                lbl.Location = new Point(x, y + 3);
                lbl.Size = new Size(lw, 22);
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lbl.ForeColor = Color.FromArgb(0, 80, 50);
                lbl.TextAlign = ContentAlignment.MiddleRight;
                p.Controls.Add(lbl);
            }

            void AddCtrl(Panel p, Control ctrl, int x, int y)
            {
                ctrl.Location = new Point(x, y);
                ctrl.Width = fw;
                ctrl.Font = new Font("Segoe UI", 10);
                if (ctrl is DateTimePicker dtp)
                    dtp.Format = DateTimePickerFormat.Short;
                p.Controls.Add(ctrl);
            }

            void RowLeft(string label, Control ctrl)
            {
                AddLabel(pnlScroll, label, lx1, yL);
                AddCtrl(pnlScroll, ctrl, cx1, yL);
                yL += sp;
            }

            void RowRight(string label, Control ctrl)
            {
                AddLabel(pnlScroll, label, lx2, yR);
                AddCtrl(pnlScroll, ctrl, cx2, yR);
                yR += sp;
            }

            // ── SÉPARATEUR VERTICAL ──
            var sep = new Label();
            sep.Location = new Point(462, 5);
            sep.Size = new Size(2, 460);
            sep.BackColor = Color.FromArgb(180, 220, 200);
            pnlScroll.Controls.Add(sep);

            // ── TITRE COLONNE GAUCHE ──
            var lblTitreG = new Label();
            lblTitreG.Text = "Informations personnelles";
            lblTitreG.Location = new Point(10, 8);
            lblTitreG.AutoSize = true;
            lblTitreG.Font = new Font("Segoe UI", 9, FontStyle.Bold | FontStyle.Underline);
            lblTitreG.ForeColor = Color.FromArgb(0, 112, 78);
            pnlScroll.Controls.Add(lblTitreG);

            // ── TITRE COLONNE DROITE ──
            var lblTitreD = new Label();
            lblTitreD.Text = "Informations professionnelles";
            lblTitreD.Location = new Point(490, 8);
            lblTitreD.AutoSize = true;
            lblTitreD.Font = new Font("Segoe UI", 9, FontStyle.Bold | FontStyle.Underline);
            lblTitreD.ForeColor = Color.FromArgb(0, 112, 78);
            pnlScroll.Controls.Add(lblTitreD);

            // ══════════════════════════════
            // COLONNE GAUCHE — 12 champs
            // ══════════════════════════════
            RowLeft("Matricule :", txtMat);
            RowLeft("Sexe :", cmbSexe);
            RowLeft("Employe(e) :", txtNom);
            RowLeft("Categ :", txtCateg);
            RowLeft("Salaire Tx Hor. :", txtSalaire);
            RowLeft("Date Naissance :", dtNaissance);
            RowLeft("Situation famille :", cmbSituation);
            RowLeft("Nbre d'enfant :", txtEnfants);
            RowLeft("Deduction :", txtDeduction);
            RowLeft("N CIN :", txtCIN);
            RowLeft("N CNSS :", txtCNSS);
            RowLeft("Date d'entree :", dtEntree);

            // ══════════════════════════════
            // COLONNE DROITE — 12 champs
            // ══════════════════════════════
            RowRight("Date Debut Contrat :", dtDebut);
            RowRight("Date Fin Contrat :", dtFin);
            RowRight("Fonction :", txtFonction);
            RowRight("Service :", txtService);
            RowRight("CDC :", txtCDC);
            RowRight("Categorie :", txtCategorie);
            RowRight("Adresse :", txtAdresse);
            RowRight("Banque :", txtBanque);
            RowRight("RIB :", txtRIB);
            RowRight("Telephone :", txtTelephone);
            RowRight("Niveau & Diplomes :", txtDiplome);
            RowRight("Situation :", txtSituation);

            int maxY = Math.Max(yL, yR);
            pnlScroll.AutoScrollMinSize = new Size(0, maxY + 10);

            // ===== PANEL BOUTONS =====
            Panel pnlBottom = new Panel();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 60;
            pnlBottom.BackColor = Color.FromArgb(220, 240, 228);

            btnAjouter.Text = "Ajouter";
            btnAjouter.Size = new Size(140, 38);
            btnAjouter.Location = new Point(330, 11);
            btnAjouter.BackColor = Color.FromArgb(0, 112, 78);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAjouter.Cursor = Cursors.Hand;
            btnAjouter.Click += BtnAjouter_Click;
            pnlBottom.Controls.Add(btnAjouter);

            btnAnnuler.Text = "Annuler";
            btnAnnuler.Size = new Size(140, 38);
            btnAnnuler.Location = new Point(490, 11);
            btnAnnuler.BackColor = Color.FromArgb(180, 40, 40);
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.FlatAppearance.BorderSize = 0;
            btnAnnuler.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAnnuler.Cursor = Cursors.Hand;
            btnAnnuler.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnlBottom.Controls.Add(btnAnnuler);

            // ===== ORDRE AJOUT =====
            this.Controls.Add(pnlScroll);
            this.Controls.Add(pnlBottom);
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtCIN.Text))
            {
                MessageBox.Show("Employe(e) et N CIN sont obligatoires !",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Valeurs = new string[]
            {
                txtMat.Text.Trim(),
                cmbSexe.SelectedItem?.ToString() ?? "",
                txtNom.Text.Trim(),
                txtCateg.Text.Trim(),
                txtSalaire.Text.Trim(),
                dtNaissance.Value.ToString("dd/MM/yyyy"),
                cmbSituation.SelectedItem?.ToString() ?? "",
                txtEnfants.Text.Trim(),
                txtDeduction.Text.Trim(),
                txtCIN.Text.Trim(),
                txtCNSS.Text.Trim(),
                dtEntree.Value.ToString("dd/MM/yyyy"),
                dtDebut.Value.ToString("dd/MM/yyyy"),
                dtFin.Value.ToString("dd/MM/yyyy"),
                txtFonction.Text.Trim(),
                txtService.Text.Trim(),
                txtCDC.Text.Trim(),
                txtCategorie.Text.Trim(),
                txtAdresse.Text.Trim(),
                txtBanque.Text.Trim(),
                txtRIB.Text.Trim(),
                txtTelephone.Text.Trim(),
                txtDiplome.Text.Trim(),
                txtSituation.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}