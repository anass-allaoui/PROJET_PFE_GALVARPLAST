using System;
using System.Drawing;
using System.Windows.Forms;

namespace GALVARPLAST
{
    public class EntretienForm : Form
    {
        private TextBox txtNom = new TextBox();
        private TextBox txtPrenom = new TextBox();
        private DateTimePicker dateEntretien = new DateTimePicker();
        private RadioButton rbAccepter = new RadioButton();
        private RadioButton rbRefuser = new RadioButton();
        private TextBox txtCommentaire = new TextBox();
        private Button btnSave = new Button();

        private EntretienRepository _repo = new EntretienRepository();

        public EntretienForm()
        {
            this.Text = "Formulaire Entretien";
            this.Size = new Size(400, 420);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblNom = new Label() { Text = "Nom", Location = new Point(30, 30) };
            txtNom.Location = new Point(150, 30);
            txtNom.Width = 180;

            Label lblPrenom = new Label() { Text = "Prénom", Location = new Point(30, 70) };
            txtPrenom.Location = new Point(150, 70);
            txtPrenom.Width = 180;

            Label lblDate = new Label() { Text = "Date Entretien", Location = new Point(30, 110) };
            dateEntretien.Location = new Point(150, 110);
            dateEntretien.Width = 180;

            rbAccepter.Text = "Accepter";
            rbAccepter.Location = new Point(150, 150);
            rbAccepter.Checked = true;

            rbRefuser.Text = "Refuser";
            rbRefuser.Location = new Point(150, 180);

            Label lblComment = new Label() { Text = "Commentaire", Location = new Point(30, 220) };
            txtCommentaire.Location = new Point(150, 220);
            txtCommentaire.Width = 180;
            txtCommentaire.Height = 60;
            txtCommentaire.Multiline = true;
            txtCommentaire.Enabled = false;

            rbRefuser.CheckedChanged += (s, e) => {
                txtCommentaire.Enabled = rbRefuser.Checked;
            };

            btnSave.Text = "Enregistrer";
            btnSave.Location = new Point(150, 320);
            btnSave.Size = new Size(120, 40);
            btnSave.BackColor = Color.Black;
            btnSave.ForeColor = Color.White;
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[]
            {
                lblNom, txtNom,
                lblPrenom, txtPrenom,
                lblDate, dateEntretien,
                rbAccepter, rbRefuser,
                lblComment, txtCommentaire,
                btnSave
            });
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Nom et Prénom obligatoires !");
                return;
            }

            if (rbRefuser.Checked &&
                string.IsNullOrWhiteSpace(txtCommentaire.Text))
            {
                MessageBox.Show("Commentaire obligatoire !");
                return;
            }

            try
            {
                // ── SUPPRIME : plus de INSERT dans Employes ──
                // Sauvegarde directement dans Entretiens
                var entretien = new Entretien
                {
                    Nom = txtNom.Text.Trim().ToUpper(),
                    Prenom = txtPrenom.Text.Trim(),
                    DateEntretien = dateEntretien.Value,
                    Resultat = rbAccepter.Checked ? "Accepte" : "Refuse",
                    Commentaire = rbRefuser.Checked ? txtCommentaire.Text.Trim() : "-"
                };

                _repo.Insert(entretien);
                MessageBox.Show("Entretien enregistre avec succes !");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}