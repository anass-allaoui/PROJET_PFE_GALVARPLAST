using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace GALVARPLAST
{
    public partial class Form1 : Form
    {
        TextBox txtEmail;
        TextBox txtPassword;
        Button btnLogin;
        Label lblTitle;
        Label lblSubTitle;
        PictureBox pbLogo;
        Panel loginPanel;
        Panel rightPanel;

        public Form1()
        {
            BuildInterface();
        }

        private void BuildInterface()
        {
            // ===== FORM =====
            this.Text = "GALVARPLAST – Connexion";
            this.Size = new Size(1000, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ===== PANEL LOGIN =====
            loginPanel = new Panel();
            loginPanel.Size = new Size(420, 470);
            loginPanel.Location = new Point(60, 30);
            loginPanel.BackColor = Color.White;
            loginPanel.Paint += RoundedPanel;

            // ===== LOGO =====
            pbLogo = new PictureBox();
            pbLogo.Size = new Size(90, 90);
            pbLogo.Location = new Point(160, 25);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            LoadLogo();

            // ===== TITLE =====
            lblTitle = new Label();
            lblTitle.Text = "Bienvenue";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 120, 90);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(125, 120);

            lblSubTitle = new Label();
            lblSubTitle.Text = "Connectez-vous à votre compte";
            lblSubTitle.Font = new Font("Segoe UI", 10);
            lblSubTitle.ForeColor = Color.Gray;
            lblSubTitle.AutoSize = true;
            lblSubTitle.Location = new Point(105, 160);

            // ===== EMAIL =====
            txtEmail = CreateTextBox("Login", 70, 220);

            // ===== PASSWORD =====
            txtPassword = CreateTextBox("Mot de passe", 70, 285);
            txtPassword.UseSystemPasswordChar = true;

            // ===== BUTTON =====
            btnLogin = new Button();
            btnLogin.Text = "SE CONNECTER";
            btnLogin.Size = new Size(280, 45);
            btnLogin.Location = new Point(70, 355);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Paint += GradientButton;
            btnLogin.Click += BtnLogin_Click;

            // ===== ADD CONTROLS TO LOGIN PANEL =====
            loginPanel.Controls.Add(pbLogo);
            loginPanel.Controls.Add(lblTitle);
            loginPanel.Controls.Add(lblSubTitle);
            loginPanel.Controls.Add(txtEmail);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(btnLogin);

            // ===== RIGHT PANEL =====
            rightPanel = new Panel();
            rightPanel.Size = new Size(430, 470);
            rightPanel.Location = new Point(500, 30);
            rightPanel.Paint += RightPanelPaint;

            // ===== ADD TO FORM =====
            this.Controls.Add(loginPanel);
            this.Controls.Add(rightPanel);

            this.AcceptButton = btnLogin;
        }

        // ===== CREATE TEXTBOX =====
        private TextBox CreateTextBox(string placeholder, int x, int y)
        {
            TextBox txt = new TextBox();
            txt.PlaceholderText = placeholder;
            txt.Size = new Size(280, 38);
            txt.Location = new Point(x, y);
            txt.Font = new Font("Segoe UI", 10);
            txt.BorderStyle = BorderStyle.FixedSingle;
            return txt;
        }

        // ===== ROUNDED PANEL =====
        private void RoundedPanel(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(panel.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(panel.Width - 20, panel.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, panel.Height - 20, 20, 20, 90, 90);
            path.CloseFigure();
            panel.Region = new Region(path);
        }

        // ===== GRADIENT BUTTON =====
        private void GradientButton(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;

            LinearGradientBrush brush = new LinearGradientBrush(
                btn.ClientRectangle,
                Color.FromArgb(0, 180, 130),
                Color.FromArgb(0, 110, 90),
                0f);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(brush, btn.ClientRectangle);

            TextRenderer.DrawText(
                e.Graphics,
                btn.Text,
                btn.Font,
                btn.ClientRectangle,
                Color.White,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);
        }

        // ===== RIGHT PANEL DESIGN =====
        private void RightPanelPaint(object sender, PaintEventArgs e)
        {
            LinearGradientBrush brush = new LinearGradientBrush(
                rightPanel.ClientRectangle,
                Color.FromArgb(0, 170, 130),
                Color.FromArgb(0, 90, 70),
                45f);

            e.Graphics.FillRectangle(brush, rightPanel.ClientRectangle);

            if (rightPanel.Controls.Count == 0)
            {
                // ===== TITRE PRINCIPAL =====
                Label lblApp = new Label();
                lblApp.Text = "GALVARPLAST RH";
                lblApp.ForeColor = Color.White;
                lblApp.Font = new Font("Segoe UI", 22, FontStyle.Bold);
                lblApp.AutoSize = true;
                lblApp.BackColor = Color.Transparent;
                lblApp.Location = new Point(40, 160);

                // ===== SOUS TITRE =====
                Label lblDesc = new Label();
                lblDesc.Text = "Gestion des Ressources Humaines";
                lblDesc.ForeColor = Color.FromArgb(200, 255, 240);
                lblDesc.Font = new Font("Segoe UI", 11);
                lblDesc.AutoSize = true;
                lblDesc.BackColor = Color.Transparent;
                lblDesc.Location = new Point(40, 210);

                // ===== LIGNE DÉCORATIVE =====
                Label lblLine = new Label();
                lblLine.Size = new Size(200, 2);
                lblLine.Location = new Point(40, 250);
                lblLine.BackColor = Color.FromArgb(150, 255, 255, 255);

                // ===== VERSION =====
                Label lblVersion = new Label();
                lblVersion.Text = "v1.0 – 2026";
                lblVersion.ForeColor = Color.FromArgb(180, 255, 255, 255);
                lblVersion.Font = new Font("Segoe UI", 9);
                lblVersion.AutoSize = true;
                lblVersion.BackColor = Color.Transparent;
                lblVersion.Location = new Point(40, 265);

                rightPanel.Controls.Add(lblApp);
                rightPanel.Controls.Add(lblDesc);
                rightPanel.Controls.Add(lblLine);
                rightPanel.Controls.Add(lblVersion);
            }
        }

        // ===== LOAD LOGO =====
        private void LoadLogo()
        {
            try
            {
                string[] basePaths = {
                    Application.StartupPath,
                    AppDomain.CurrentDomain.BaseDirectory,
                    Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)
                };

                foreach (string basePath in basePaths)
                {
                    string icoPath = Path.Combine(basePath, "Resources", "rh_icon.ico");
                    if (File.Exists(icoPath))
                    {
                        this.Icon = new Icon(icoPath);
                        break;
                    }
                }

                foreach (string basePath in basePaths)
                {
                    string logoPath = Path.Combine(basePath, "Resources", "logo galvar.jpeg");
                    if (File.Exists(logoPath))
                    {
                        pbLogo.Image = Image.FromFile(logoPath);
                        pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
                        break;
                    }
                }
            }
            catch { }
        }

        // ===== LOGIN AVEC SQL SERVER =====
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtEmail.Text.Trim();
            string motDePasse = txtPassword.Text.Trim();

            // ===== VALIDATION CHAMPS VIDES =====
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(motDePasse))
            {
                MessageBox.Show(
                    "Veuillez remplir tous les champs.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ===== VÉRIFICATION EN BASE DE DONNÉES =====
                if (DatabaseHelper.VerifierUtilisateur(login, motDePasse))
                {
                    DashboardForm dashboard = new DashboardForm();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Login ou mot de passe incorrect.",
                        "Erreur de connexion",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de connexion à la base de données :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}