using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GALVARPLAST
{
    public class DomiciliationForm : Form
    {
        private TextBox txtCINRecherche;
        private Button btnRecherche;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtCIN;
        private TextBox txtAdresse;
        private TextBox txtQualite;
        private TextBox txtSalaire;
        private TextBox txtBanque;
        private TextBox txtAgence;
        private TextBox txtCodeBanque;
        private TextBox txtCodeVille;
        private TextBox txtNumeroCompte;
        private TextBox txtCle;
        private TextBox txtRIB;
        private DateTimePicker dateEmbauche;
        private DateTimePicker dateDelivrance;
        private Button btnGenerate;

        private const string COMPANY_NAME = "GALVARPLAST MAROC";
        private const string COMPANY_GROUP = "ILPEA GROUP";
        private const string COMPANY_ADDRESS = "Tangier Free Zone, Ilot 25B";
        private const string COMPANY_CITY = "90000 Tanger (Morocco)";
        private const string COMPANY_PHONE = "T. +212 539 395 348";
        private const string COMPANY_WEBSITE = "www.ilpeagalvarplast.com";
        private const string COMPANY_RC = "RC N54697";
        private const string COMPANY_FULL = "GALVAR PLAST TFZ, LLOT25B TANGER, MAROC";
        private const string COMPANY_RH = "AZIZA BOUAGFA";

        public DomiciliationForm()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            this.Text = "Engagement de Domiciliation";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildForm();
        }

        private void BuildForm()
        {
            // ── Bouton bas (ajouté EN PREMIER pour Dock.Bottom) ──
            Panel pnlBottom = new Panel();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 60;
            pnlBottom.BackColor = System.Drawing.Color.FromArgb(0, 112, 78);
            this.Controls.Add(pnlBottom);

            btnGenerate = new Button();
            btnGenerate.Text = "Generer PDF";
            btnGenerate.Size = new System.Drawing.Size(200, 38);
            btnGenerate.Location = new System.Drawing.Point(350, 11);
            btnGenerate.BackColor = System.Drawing.Color.White;
            btnGenerate.ForeColor = System.Drawing.Color.FromArgb(0, 112, 78);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.FlatAppearance.BorderColor = System.Drawing.Color.White;
            btnGenerate.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.Click += GeneratePDF;
            pnlBottom.Controls.Add(btnGenerate);

            // ── Barre recherche CIN (Dock.Top) ──
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = System.Drawing.Color.FromArgb(210, 245, 225);
            this.Controls.Add(pnlTop);

            pnlTop.Controls.Add(new Label
            {
                Text = "Rechercher par CIN :",
                Location = new System.Drawing.Point(10, 14),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 80, 50)
            });

            txtCINRecherche = new TextBox
            {
                Location = new System.Drawing.Point(165, 12),
                Width = 180,
                Font = new System.Drawing.Font("Segoe UI", 10),
                PlaceholderText = "Ex: CB331274"
            };
            txtCINRecherche.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RechercherParCIN(); };
            pnlTop.Controls.Add(txtCINRecherche);

            btnRecherche = new Button
            {
                Text = "Rechercher",
                Location = new System.Drawing.Point(358, 10),
                Size = new System.Drawing.Size(100, 28),
                BackColor = System.Drawing.Color.FromArgb(0, 112, 78),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRecherche.FlatAppearance.BorderSize = 0;
            btnRecherche.Click += (s, e) => RechercherParCIN();
            pnlTop.Controls.Add(btnRecherche);

            // ── Zone centrale avec les champs (Dock.Fill — ajouté EN DERNIER) ──
            Panel pnlCenter = new Panel();
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.Controls.Add(pnlCenter);

            // ── Séparateur vertical ──
            pnlCenter.Controls.Add(new Label
            {
                Location = new System.Drawing.Point(440, 10),
                Size = new System.Drawing.Size(2, 500),
                BackColor = System.Drawing.Color.FromArgb(180, 220, 200)
            });

            // ── Titres ──
            pnlCenter.Controls.Add(new Label
            {
                Text = "Informations salarié",
                Location = new System.Drawing.Point(10, 20),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline),
                ForeColor = System.Drawing.Color.FromArgb(0, 112, 78)
            });
            pnlCenter.Controls.Add(new Label
            {
                Text = "Informations bancaires",
                Location = new System.Drawing.Point(460, 20),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline),
                ForeColor = System.Drawing.Color.FromArgb(0, 112, 78)
            });

            // ── Helper pour ajouter une ligne ──
            int lw = 145, fw = 175, sp = 36;
            int yL = 55, yR = 55;

            void RowLeft(string label, Control ctrl)
            {
                pnlCenter.Controls.Add(new Label
                {
                    Text = label,
                    Location = new System.Drawing.Point(10, yL + 3),
                    Size = new System.Drawing.Size(lw, 22),
                    Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(0, 80, 50),
                    TextAlign = ContentAlignment.MiddleRight
                });
                ctrl.Location = new System.Drawing.Point(160, yL);
                ctrl.Width = fw;
                ctrl.Font = new System.Drawing.Font("Segoe UI", 10);
                if (ctrl is DateTimePicker dtp) dtp.Format = DateTimePickerFormat.Short;
                pnlCenter.Controls.Add(ctrl);
                yL += sp;
            }

            void RowRight(string label, Control ctrl)
            {
                pnlCenter.Controls.Add(new Label
                {
                    Text = label,
                    Location = new System.Drawing.Point(460, yR + 3),
                    Size = new System.Drawing.Size(lw, 22),
                    Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(0, 80, 50),
                    TextAlign = ContentAlignment.MiddleRight
                });
                ctrl.Location = new System.Drawing.Point(610, yR);
                ctrl.Width = fw;
                ctrl.Font = new System.Drawing.Font("Segoe UI", 10);
                if (ctrl is DateTimePicker dtp) dtp.Format = DateTimePickerFormat.Short;
                pnlCenter.Controls.Add(ctrl);
                yR += sp;
            }

            // ── Initialiser les champs ──
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtCIN = new TextBox();
            txtAdresse = new TextBox();
            txtQualite = new TextBox();
            txtSalaire = new TextBox();
            dateEmbauche = new DateTimePicker();
            dateDelivrance = new DateTimePicker();
            dateDelivrance.Value = DateTime.Now;

            txtBanque = new TextBox();
            txtAgence = new TextBox();
            txtCodeBanque = new TextBox();
            txtCodeVille = new TextBox();
            txtNumeroCompte = new TextBox();
            txtCle = new TextBox();
            txtRIB = new TextBox();

            // ── Colonne gauche ──
            RowLeft("Civilite + Nom :", txtNom);
            RowLeft("Prenom :", txtPrenom);
            RowLeft("CIN :", txtCIN);
            RowLeft("Adresse :", txtAdresse);
            RowLeft("Qualite / Poste :", txtQualite);
            RowLeft("Salaire de base (DH) :", txtSalaire);
            RowLeft("Date d'embauche :", dateEmbauche);
            RowLeft("Date delivrance :", dateDelivrance);

            // ── Colonne droite ──
            RowRight("Banque :", txtBanque);
            RowRight("Agence :", txtAgence);
            RowRight("Code banque :", txtCodeBanque);
            RowRight("Code ville :", txtCodeVille);
            RowRight("Numero de compte :", txtNumeroCompte);
            RowRight("Cle :", txtCle);
            RowRight("R.I.B :", txtRIB);
        }

        private void RechercherParCIN()
        {
            string cin = txtCINRecherche.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(cin)) return;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT * FROM Salaries WHERE CIN = @cin", conn);
                    cmd.Parameters.AddWithValue("@cin", cin);
                    var r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        txtNom.Text = r["Nom"].ToString();
                        txtPrenom.Text = r["Prenom"].ToString();
                        txtCIN.Text = r["CIN"].ToString();
                        txtAdresse.Text = r["Adresse"].ToString();
                        txtQualite.Text = r["Poste"].ToString();
                        txtSalaire.Text = r["Salaire"].ToString();
                        txtBanque.Text = r["Banque"].ToString();
                        txtRIB.Text = r["RIB"].ToString();
                        MessageBox.Show($"Salarie trouve : {r["Prenom"]} {r["Nom"]}",
                            "Trouve", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        txtCIN.Text = cin;
                        MessageBox.Show("CIN introuvable. Remplissez manuellement.",
                            "Non trouve", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erreur SQL : " + ex.Message); }
        }

        private void SauvegarderSalarie(string nom, string prenom, string cin, string adresse,
            string qualite, string salaire, string banque, string rib)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM Salaries WHERE CIN=@cin)
                            UPDATE Salaries SET Nom=@nom,Prenom=@prenom,Adresse=@adr,
                                Poste=@poste,Salaire=@sal,Banque=@banque,RIB=@rib WHERE CIN=@cin
                        ELSE
                            INSERT INTO Salaries(CIN,Nom,Prenom,Adresse,Poste,Salaire,Banque,RIB)
                            VALUES(@cin,@nom,@prenom,@adr,@poste,@sal,@banque,@rib)", conn);
                    cmd.Parameters.AddWithValue("@cin", cin);
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@prenom", prenom);
                    cmd.Parameters.AddWithValue("@adr", adresse);
                    cmd.Parameters.AddWithValue("@poste", qualite);
                    cmd.Parameters.AddWithValue("@sal", salaire);
                    cmd.Parameters.AddWithValue("@banque", banque);
                    cmd.Parameters.AddWithValue("@rib", rib);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private byte[] GetLogoBytes()
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            var resourceName = assembly.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith("logo galvar.jpeg"));
            if (resourceName == null) return null;
            using var stream = assembly.GetManifestResourceStream(resourceName);
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return RemoveGrayBackground(ms.ToArray());
        }

        private byte[] RemoveGrayBackground(byte[] imageBytes)
        {
            using var ms = new MemoryStream(imageBytes);
            using var original = new System.Drawing.Bitmap(ms);
            var result = new System.Drawing.Bitmap(original.Width, original.Height);
            result.SetResolution(original.HorizontalResolution, original.VerticalResolution);
            using (var g = System.Drawing.Graphics.FromImage(result))
            { g.Clear(System.Drawing.Color.White); g.DrawImage(original, 0, 0); }
            using var outMs = new MemoryStream();
            result.Save(outMs, System.Drawing.Imaging.ImageFormat.Png);
            return outMs.ToArray();
        }

        private void GeneratePDF(object sender, EventArgs e)
        {
            string nom = txtNom.Text.Trim().ToUpper();
            string prenom = txtPrenom.Text.Trim().ToUpper();
            string cin = txtCIN.Text.Trim();
            string adresse = txtAdresse.Text.Trim();
            string qualite = txtQualite.Text.Trim().ToLower();
            string salaire = txtSalaire.Text.Trim();
            string banque = txtBanque.Text.Trim().ToUpper();
            string agence = txtAgence.Text.Trim();
            string codeBanque = txtCodeBanque.Text.Trim();
            string codeVille = txtCodeVille.Text.Trim();
            string numeroCompte = txtNumeroCompte.Text.Trim();
            string cle = txtCle.Text.Trim();
            string rib = txtRIB.Text.Trim();
            string nomComplet = $"{prenom} {nom}".Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(cin) ||
                string.IsNullOrEmpty(salaire) || string.IsNullOrEmpty(banque))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires !",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(salaire, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal salaireDecimal))
            {
                MessageBox.Show("Salaire invalide (ex: 3533.13)",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SauvegarderSalarie(nom, prenom, cin, adresse, qualite, salaire, banque, rib);

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Domiciliation_{nom}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    byte[] logoBytes = GetLogoBytes();
                    Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.MarginLeft(35); page.MarginRight(50);
                            page.MarginTop(50); page.MarginBottom(50);
                            page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                            page.Header().Column(h =>
                            {
                                h.Item().Row(row =>
                                {
                                    row.RelativeItem(1).Column(l =>
                                    {
                                        if (logoBytes != null)
                                            l.Item().Width(110).Height(65).Image(logoBytes, ImageScaling.FitWidth);
                                        l.Item().PaddingTop(4).Text(COMPANY_NAME).FontSize(13).Bold().FontColor(Colors.Green.Darken3);
                                        l.Item().Text(COMPANY_GROUP).FontSize(11).Bold().FontColor(Colors.Grey.Darken2);
                                        l.Item().PaddingTop(2).Text(COMPANY_ADDRESS).FontSize(9);
                                        l.Item().Text(COMPANY_CITY).FontSize(9);
                                        l.Item().Text(COMPANY_PHONE).FontSize(9);
                                        l.Item().Text(COMPANY_WEBSITE).FontSize(9).Underline();
                                    });
                                    row.RelativeItem(1).Column(_ => { });
                                });
                            });

                            page.Content().PaddingLeft(20).Column(col =>
                            {
                                col.Item().PaddingTop(20).AlignCenter()
                                    .Text("ENGAGEMENT DE DOMICILIATION IRREVOCABLE DE SALARIE")
                                    .FontSize(13).Bold().Underline();

                                col.Item().PaddingTop(14).Text("Nous soussignes,").FontSize(10);

                                col.Item().PaddingTop(6).Text(t =>
                                {
                                    t.Justify();
                                    t.Span($"Societe {COMPANY_FULL}, {COMPANY_RC}, Representee par ").FontSize(10);
                                    t.Span(COMPANY_RH).FontSize(10).Bold();
                                    t.Span(" en sa qualite de Responsable RH :").FontSize(10);
                                });

                                col.Item().PaddingTop(8).Text(t =>
                                {
                                    t.Justify();
                                    t.Span("M(me). ").FontSize(10); t.Span(nomComplet).FontSize(10).Bold();
                                    t.Span(" titulaire CIN ").FontSize(10); t.Span(cin).FontSize(10).Bold();
                                    t.Span(" Adresse ").FontSize(10); t.Span(adresse).FontSize(10).Bold();
                                    t.Span(" employe(e) depuis le ").FontSize(10);
                                    t.Span($"{dateEmbauche.Value:dd/MM/yyyy}").FontSize(10).Bold();
                                    t.Span(", en qualite de ").FontSize(10); t.Span(qualite).FontSize(10).Bold();
                                    t.Span(".").FontSize(10);
                                });

                                col.Item().PaddingTop(8).Text(t =>
                                {
                                    t.Justify();
                                    t.Span("M(me). ").FontSize(10); t.Span(nomComplet).FontSize(10).Bold();
                                    t.Span(" percoit un salaire mensuel de ").FontSize(10);
                                    t.Span($"{salaireDecimal:0.00} DH").FontSize(10).Bold();
                                    t.Span(".").FontSize(10);
                                });

                                col.Item().PaddingTop(8).Text(t =>
                                {
                                    t.Justify();
                                    t.Span("Nous engageons a virer le salaire de M(me). ").FontSize(10);
                                    t.Span(nomComplet).FontSize(10).Bold();
                                    t.Span(" sur son compte aupres du ").FontSize(10);
                                    t.Span(banque).FontSize(10).Bold();
                                    t.Span(" sous les references :").FontSize(10);
                                });

                                col.Item().PaddingTop(12).PaddingLeft(10).Table(t =>
                                {
                                    t.ColumnsDefinition(c =>
                                    { c.RelativeColumn(2); c.RelativeColumn(1); c.RelativeColumn(1); c.RelativeColumn(3); c.RelativeColumn(1); });

                                    void H(string v) => t.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium).Background(Colors.Grey.Lighten2).Padding(4).AlignCenter().Text(v).FontSize(8).Bold();
                                    void C(string v) => t.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(4).AlignCenter().Text(v).FontSize(9);

                                    H("AGENCE"); H("Code banque"); H("Code ville"); H("Numero compte"); H("Cle");
                                    C(agence); C(codeBanque); C(codeVille); C(numeroCompte); C(cle);
                                });

                                col.Item().PaddingTop(8).PaddingLeft(10).Text(t =>
                                { t.Span("R.I.B : ").FontSize(10).Bold(); t.Span(rib).FontSize(10); });

                                col.Item().PaddingTop(20).AlignRight()
                                    .Text($"Fait a TANGER, le {dateDelivrance.Value:dd/MM/yyyy}").FontSize(10);
                                col.Item().PaddingTop(30).AlignRight()
                                    .Text("HR&HSE Manager").FontSize(10).Bold();
                            });

                            page.Footer().Column(f =>
                            {
                                f.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                                f.Item().PaddingTop(4).Text(t =>
                                {
                                    t.DefaultTextStyle(s => s.FontSize(6.5f).FontFamily("Arial").FontColor(Colors.Grey.Darken2));
                                    t.Span("Le informamos que los datos personales están incorporados en un fichero cuyo responsable es ");
                                    t.Span("INDUSTRIE ILPEA ESPAÑA, S.A.,").Bold();
                                    t.Span(" GALVARPLAST MAROC. Tanger Free Zone, ilot 25b -90000- Tel. +212 539 395 348. ");
                                    t.Span("SUCCURSALE DU INDUSTRIE ILPEA ESPAÑA, S.A.").Bold();
                                    t.Span(" Reg. Merc. Barcelona, Tomo 31407, Hoja 188627-N.I.F. ES A-61876645.");
                                });
                            });
                        });
                    }).GeneratePdf(sfd.FileName);

                    MessageBox.Show($"Domiciliation generee !\n\n{sfd.FileName}", "Succes",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (MessageBox.Show("Ouvrir ?", "Ouvrir",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        System.Diagnostics.Process.Start(
                            new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur :\n\n{ex.Message}", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}