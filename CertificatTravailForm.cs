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
    public partial class CertificatTravailForm : Form
    {
        private TextBox txtCINRecherche;
        private Button btnRecherche;
        private ComboBox cbCivilite;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtCIN;
        private TextBox txtCNSS;
        private TextBox txtQualite;
        private DateTimePicker dateDebut;
        private DateTimePicker dateFin;
        private DateTimePicker dateDelivrance;
        private Button btnGenerate;

        private const string COMPANY_NAME = "GALVARPLAST MAROC";
        private const string COMPANY_GROUP = "ILPEA GROUP";
        private const string COMPANY_ADDRESS = "Tangier Free Zone, Ilot 25B";
        private const string COMPANY_CITY = "90000 Tanger (Morocco)";
        private const string COMPANY_PHONE = "T. +212 539 395 348";
        private const string COMPANY_WEBSITE = "www.ilpeagalvarplast.com";

        public CertificatTravailForm()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            this.Text = "Certificat de Travail";
            this.Size = new System.Drawing.Size(600, 710);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            InitializeControls();
        }

        private void InitializeControls()
        {
            // ═══════════════════════════════════════
            // BARRE RECHERCHE CIN EN HAUT
            // ═══════════════════════════════════════
            var pnlRecherche = new System.Windows.Forms.Panel();
            pnlRecherche.Location = new System.Drawing.Point(0, 0);
            pnlRecherche.Size = new System.Drawing.Size(600, 50);
            pnlRecherche.BackColor = System.Drawing.Color.FromArgb(210, 245, 225);
            Controls.Add(pnlRecherche);

            var lblCINR = new Label();
            lblCINR.Text = "Rechercher par CIN :";
            lblCINR.Location = new System.Drawing.Point(10, 14);
            lblCINR.AutoSize = true;
            lblCINR.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            lblCINR.ForeColor = System.Drawing.Color.FromArgb(0, 80, 50);
            pnlRecherche.Controls.Add(lblCINR);

            txtCINRecherche = new TextBox();
            txtCINRecherche.Location = new System.Drawing.Point(165, 12);
            txtCINRecherche.Size = new System.Drawing.Size(180, 25);
            txtCINRecherche.Font = new System.Drawing.Font("Segoe UI", 10);
            txtCINRecherche.PlaceholderText = "Ex: KB147427";
            txtCINRecherche.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RechercherParCIN(); };
            pnlRecherche.Controls.Add(txtCINRecherche);

            btnRecherche = new Button();
            btnRecherche.Text = "Rechercher";
            btnRecherche.Location = new System.Drawing.Point(358, 10);
            btnRecherche.Size = new System.Drawing.Size(100, 28);
            btnRecherche.BackColor = System.Drawing.Color.FromArgb(0, 112, 78);
            btnRecherche.ForeColor = System.Drawing.Color.White;
            btnRecherche.FlatStyle = FlatStyle.Flat;
            btnRecherche.FlatAppearance.BorderSize = 0;
            btnRecherche.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            btnRecherche.Cursor = Cursors.Hand;
            btnRecherche.Click += (s, e) => RechercherParCIN();
            pnlRecherche.Controls.Add(btnRecherche);

            // ═══════════════════════════════════════
            // CHAMPS DU FORMULAIRE
            // ═══════════════════════════════════════
            int yPos = 65, spacing = 45, labelWidth = 150, controlWidth = 300, labelX = 40, controlX = 200;

            void AddLabel(string text, int y)
            {
                Controls.Add(new Label
                {
                    Text = text,
                    Location = new System.Drawing.Point(labelX, y),
                    Size = new System.Drawing.Size(labelWidth, 25),
                    Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight
                });
            }

            // Civilite
            AddLabel("Civilité :", yPos);
            cbCivilite = new ComboBox
            {
                Location = new System.Drawing.Point(controlX, yPos),
                Size = new System.Drawing.Size(controlWidth, 25),
                Font = new System.Drawing.Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbCivilite.Items.AddRange(new string[] { "M.", "Mme", "Mlle" });
            cbCivilite.SelectedIndex = 0;
            Controls.Add(cbCivilite);
            yPos += spacing;

            AddLabel("Nom :", yPos);
            txtNom = new TextBox { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10) };
            Controls.Add(txtNom);
            yPos += spacing;

            AddLabel("Prénom :", yPos);
            txtPrenom = new TextBox { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10) };
            Controls.Add(txtPrenom);
            yPos += spacing;

            AddLabel("CIN :", yPos);
            txtCIN = new TextBox { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10), PlaceholderText = "Ex: KB147427" };
            Controls.Add(txtCIN);
            yPos += spacing;

            AddLabel("N° CNSS :", yPos);
            txtCNSS = new TextBox { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10), PlaceholderText = "Ex: 191946646" };
            Controls.Add(txtCNSS);
            yPos += spacing;

            AddLabel("Qualité / Poste :", yPos);
            txtQualite = new TextBox { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10), PlaceholderText = "Ex: Ingénieur Process" };
            Controls.Add(txtQualite);
            yPos += spacing;

            AddLabel("Date début :", yPos);
            dateDebut = new DateTimePicker { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Format = DateTimePickerFormat.Short, Font = new System.Drawing.Font("Segoe UI", 10) };
            Controls.Add(dateDebut);
            yPos += spacing;

            AddLabel("Date fin :", yPos);
            dateFin = new DateTimePicker { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Format = DateTimePickerFormat.Short, Font = new System.Drawing.Font("Segoe UI", 10), Value = DateTime.Now };
            Controls.Add(dateFin);
            yPos += spacing;

            AddLabel("Date délivrance :", yPos);
            dateDelivrance = new DateTimePicker { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Format = DateTimePickerFormat.Short, Font = new System.Drawing.Font("Segoe UI", 10), Value = DateTime.Now };
            Controls.Add(dateDelivrance);
            yPos += spacing + 10;

            btnGenerate = new Button
            {
                Text = "Générer et Télécharger PDF",
                Location = new System.Drawing.Point(150, yPos),
                Size = new System.Drawing.Size(280, 45),
                BackColor = System.Drawing.Color.FromArgb(0, 112, 78),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += (s, e) => GeneratePDF(cbCivilite.SelectedItem.ToString());
            Controls.Add(btnGenerate);
        }

        // ═══════════════════════════════════════
        // RECHERCHE PAR CIN
        // ═══════════════════════════════════════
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
                        txtCNSS.Text = r["CNSS"].ToString();
                        txtQualite.Text = r["Poste"].ToString();

                        MessageBox.Show($"Salarié trouvé : {r["Prenom"]} {r["Nom"]}",
                            "Trouvé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        txtCIN.Text = cin;
                        MessageBox.Show("CIN introuvable. Remplissez les champs manuellement.",
                            "Non trouvé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur SQL : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════
        // SAUVEGARDER DANS dbo.Salaries
        // ═══════════════════════════════════════
        private void SauvegarderSalarie(string nom, string prenom, string cin, string cnss, string qualite)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM Salaries WHERE CIN = @cin)
                            UPDATE Salaries SET Nom=@nom, Prenom=@prenom, CNSS=@cnss, Poste=@poste WHERE CIN=@cin
                        ELSE
                            INSERT INTO Salaries (CIN, Nom, Prenom, CNSS, Poste)
                            VALUES (@cin, @nom, @prenom, @cnss, @poste)", conn);
                    cmd.Parameters.AddWithValue("@cin", cin);
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@prenom", prenom);
                    cmd.Parameters.AddWithValue("@cnss", cnss);
                    cmd.Parameters.AddWithValue("@poste", qualite);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private byte[] GetLogoBytes()
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("logo galvar.jpeg"));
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

        private void GeneratePDF(string civilite)
        {
            string nom = txtNom.Text.Trim().ToUpper();
            string prenom = txtPrenom.Text.Trim().ToUpper();
            string cin = txtCIN.Text.Trim();
            string cnss = txtCNSS.Text.Trim();
            string qualite = txtQualite.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(prenom) ||
                string.IsNullOrEmpty(cin) || string.IsNullOrEmpty(cnss) ||
                string.IsNullOrEmpty(qualite))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires !",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SauvegarderSalarie(nom, prenom, cin, cnss, qualite);

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Certificat_Travail_{nom}_{prenom}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (sfd.ShowDialog() == DialogResult.OK)
                {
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
                                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                                page.Header().Column(headerCol =>
                                {
                                    headerCol.Item().Row(row =>
                                    {
                                        row.RelativeItem(1).Column(leftCol =>
                                        {
                                            if (logoBytes != null)
                                                leftCol.Item().Width(110).Height(65).Image(logoBytes, ImageScaling.FitWidth);
                                            else
                                                leftCol.Item().Text("[Logo introuvable]").FontSize(8).FontColor(Colors.Red.Medium);
                                            leftCol.Item().PaddingTop(4).Text(COMPANY_NAME).FontSize(13).Bold().FontColor(Colors.Green.Darken3);
                                            leftCol.Item().Text(COMPANY_GROUP).FontSize(11).Bold().FontColor(Colors.Grey.Darken2);
                                            leftCol.Item().PaddingTop(2).Text(COMPANY_ADDRESS).FontSize(9);
                                            leftCol.Item().Text(COMPANY_CITY).FontSize(9);
                                            leftCol.Item().Text(COMPANY_PHONE).FontSize(9);
                                            leftCol.Item().Text(COMPANY_WEBSITE).FontSize(9).Underline();
                                        });
                                        row.RelativeItem(1).Column(_ => { });
                                    });
                                });

                                page.Content().PaddingLeft(30).Column(col =>
                                {
                                    col.Item().PaddingTop(30).AlignCenter()
                                        .Text("CERTIFICAT DE TRAVAIL").FontSize(16).Bold().Underline();

                                    col.Item().PaddingTop(20).Text("");

                                    col.Item().PaddingTop(5).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("Nous soussignées Société ").FontSize(11);
                                        t.Span(COMPANY_NAME).FontSize(11).Bold();
                                        t.Span(", fabricant des pièces pour l´industrie automobile sise à Tanger Free Zone I lot 25 B,").FontSize(11);
                                    });

                                    col.Item().PaddingTop(8).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("Nous Attestons par la présente que ").FontSize(11);
                                        t.Span($"M(m)e {prenom} {nom}").FontSize(11).Bold();
                                        t.Span(" titulaire de la CIN Nº ").FontSize(11);
                                        t.Span(cin).FontSize(11).Bold();
                                        t.Span(" et immatriculé(e) en CNSS sous le Nº ").FontSize(11);
                                        t.Span(cnss).FontSize(11).Bold();
                                        t.Span(" a été employé(e) au sein de notre société en qualité d'").FontSize(11);
                                        t.Span(qualite).FontSize(11).Bold();
                                        t.Span(" du ").FontSize(11);
                                        t.Span($"{dateDebut.Value:dd/MM/yyyy}").FontSize(11).Bold();
                                        t.Span(" au ").FontSize(11);
                                        t.Span($"{dateFin.Value:dd/MM/yyyy}").FontSize(11).Bold();
                                        t.Span(".").FontSize(11);
                                    });

                                    col.Item().PaddingTop(8).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("A la date du ").FontSize(11);
                                        t.Span($"{dateFin.Value:dd/MM/yyyy}").FontSize(11).Bold();
                                        t.Span(", M(me) ").FontSize(11);
                                        t.Span($"{prenom} {nom}").FontSize(11).Bold();
                                        t.Span(" demeure libre de tout engagement envers la société.").FontSize(11);
                                    });

                                    col.Item().PaddingTop(15).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("Cette attestation est délivrée à l´intéressé(e) pour servir et valoir ce que de droit.").FontSize(11);
                                    });

                                    col.Item().PaddingTop(10).Text("");

                                    col.Item().PaddingTop(5).PaddingLeft(20)
                                        .Text($"Fait à Tanger le : {dateDelivrance.Value:dd/MM/yyyy}").FontSize(11);

                                    col.Item().PaddingTop(40).AlignRight()
                                        .Text("HR&HSE Manager").FontSize(11).Bold();
                                });

                                page.Footer().Column(footerCol =>
                                {
                                    footerCol.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                                    footerCol.Item().PaddingTop(4).Text(t =>
                                    {
                                        t.DefaultTextStyle(s => s.FontSize(6.5f).FontFamily("Arial").FontColor(Colors.Grey.Darken2));
                                        t.Span("Le informamos que los datos personales, que pueden constar en esta comunicación, están incorporados en un fichero cuyo responsable es ");
                                        t.Span("INDUSTRIE ILPEA ESPAÑA, S.A.,").Bold();
                                        t.Span("con la finalidad de gestionar la relación negocial e informarle sobre nuestros productos y servicios. Si desea ejercitar los derechos de acceso, rectificación, cancelación u oposición, deberá dirigirse por escrito a: GALVARPLAST MAROC. Tanger (Morocco) Tangier Free Zone, ilot 25b -90000-Tel. +212 539 395 348. ");
                                        t.Span("SUCCURSALE DU INDUSTRIE ILPEA ESPAÑA, S.A.").Bold();
                                        t.Span("Reg. Merc. de Barcelona, Tomo 31407, Folio 0042. Sección General, Hoja 188627-N.I.F. ES A-61876645 Sociedad Unipersonal.");
                                    });
                                });
                            });
                        }).GeneratePdf(sfd.FileName);

                        MessageBox.Show($"Certificat généré !\n\n{sfd.FileName}", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (MessageBox.Show("Ouvrir le fichier PDF ?", "Ouvrir",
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
}