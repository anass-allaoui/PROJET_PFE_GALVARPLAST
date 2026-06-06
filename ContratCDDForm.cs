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
    public partial class ContratCDDForm : Form
    {
        private TextBox txtCINRecherche;
        private Button btnRecherche;
        private TextBox txtNom;
        private TextBox txtCIN;
        private TextBox txtAdresse;
        private TextBox txtSalaire;
        private DateTimePicker dateDebut;
        private DateTimePicker dateFin;
        private DateTimePicker dateEtablissement;
        private RadioButton rbMasculin;
        private RadioButton rbFeminin;
        private Button btnGenerate;

        private const string COMPANY_NAME = "GALVARPLAST MAROC";
        private const string COMPANY_ADDRESS = "lot.25b, Zone Franche d'Exportation de Tanger, Aéroport Boukhalef";
        private const string COMPANY_CITY = "90000 Tanger (Morocco)";
        private const string COMPANY_PHONE = "T. +212 539 395 348";
        private const string COMPANY_WEBSITE = "www.ilpeagalvarplast.com";
        private const string DG = "Mr. Josep Vila Gardella";
        private const string DIR_USINE = "Mr. Boukayoua Rachid";
        private const string RRH = "Mme Bouagfa Aziza";

        public ContratCDDForm()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            this.Text = "Contrat CDD – Opérateur / Opératrice Montage";
            this.Size = new System.Drawing.Size(580, 670);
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
            pnlRecherche.Size = new System.Drawing.Size(580, 50);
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
            txtCINRecherche.PlaceholderText = "Ex: AB123456";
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
            int yPos = 65, spacing = 45, labelWidth = 140, controlWidth = 290, labelX = 40, controlX = 190;

            void AddRow(string label, out TextBox box, string placeholder = "")
            {
                Controls.Add(new Label
                {
                    Text = label,
                    Location = new System.Drawing.Point(labelX, yPos),
                    Size = new System.Drawing.Size(labelWidth, 25),
                    Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight
                });
                box = new TextBox
                {
                    Location = new System.Drawing.Point(controlX, yPos),
                    Size = new System.Drawing.Size(controlWidth, 25),
                    Font = new System.Drawing.Font("Segoe UI", 10),
                    PlaceholderText = placeholder
                };
                Controls.Add(box);
                yPos += spacing;
            }

            void AddDateRow(string label, out DateTimePicker dtp, bool isNow = false)
            {
                Controls.Add(new Label
                {
                    Text = label,
                    Location = new System.Drawing.Point(labelX, yPos),
                    Size = new System.Drawing.Size(labelWidth, 25),
                    Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight
                });
                dtp = new DateTimePicker
                {
                    Location = new System.Drawing.Point(controlX, yPos),
                    Size = new System.Drawing.Size(controlWidth, 25),
                    Format = DateTimePickerFormat.Short,
                    Font = new System.Drawing.Font("Segoe UI", 10)
                };
                if (isNow) dtp.Value = DateTime.Now;
                Controls.Add(dtp);
                yPos += spacing;
            }

            // Genre
            Controls.Add(new Label
            {
                Text = "Genre :",
                Location = new System.Drawing.Point(labelX, yPos),
                Size = new System.Drawing.Size(labelWidth, 25),
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            });
            rbMasculin = new RadioButton { Text = "Masculin (M. – Opérateur)", Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(200, 25), Font = new System.Drawing.Font("Segoe UI", 10), Checked = true };
            rbFeminin = new RadioButton { Text = "Féminin (Mme – Opératrice)", Location = new System.Drawing.Point(controlX + 205, yPos), Size = new System.Drawing.Size(210, 25), Font = new System.Drawing.Font("Segoe UI", 10) };
            Controls.Add(rbMasculin);
            Controls.Add(rbFeminin);
            yPos += spacing;

            AddRow("Nom et Prénom :", out txtNom, "Ex : ALAMI Mohammed");
            AddRow("CIN :", out txtCIN, "Ex : AB123456");
            AddRow("Adresse :", out txtAdresse, "Ex : 12 Rue Ibn Battouta, Tanger");
            AddRow("Salaire horaire (dhs) :", out txtSalaire, "17,92");
            txtSalaire.Text = "17,92";

            AddDateRow("Date de début :", out dateDebut);
            AddDateRow("Date de fin :", out dateFin);
            AddDateRow("Date d'établissement :", out dateEtablissement, isNow: true);

            btnGenerate = new Button
            {
                Text = "Générer et Télécharger PDF",
                Location = new System.Drawing.Point(150, yPos + 10),
                Size = new System.Drawing.Size(260, 45),
                BackColor = System.Drawing.Color.FromArgb(0, 112, 78),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += GeneratePDF;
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
                        string nom = r["Nom"].ToString();
                        string prenom = r["Prenom"].ToString();
                        txtNom.Text = $"{nom} {prenom}".Trim();
                        txtCIN.Text = r["CIN"].ToString();
                        txtAdresse.Text = r["Adresse"].ToString();

                        MessageBox.Show($"Salarié trouvé : {prenom} {nom}",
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
        private void SauvegarderSalarie(string nom, string cin, string adresse, string salaire)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM Salaries WHERE CIN = @cin)
                            UPDATE Salaries SET Nom=@nom, Adresse=@adresse, Salaire=@sal WHERE CIN=@cin
                        ELSE
                            INSERT INTO Salaries (CIN, Nom, Prenom, Adresse, Salaire)
                            VALUES (@cin, @nom, '', @adresse, @sal)", conn);
                    cmd.Parameters.AddWithValue("@cin", cin);
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@adresse", adresse);
                    cmd.Parameters.AddWithValue("@sal", salaire);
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

        private void GeneratePDF(object sender, EventArgs e)
        {
            string nom = txtNom.Text.Trim().ToUpper();
            string cin = txtCIN.Text.Trim().ToUpper();
            string adresse = txtAdresse.Text.Trim();
            string salaire = txtSalaire.Text.Trim();

            bool isFemme = rbFeminin.Checked;
            string civilite = isFemme ? "Mme" : "M.";
            string fonction = isFemme ? "Opératrice Montage" : "Opérateur Montage";
            string pronoun = isFemme ? "elle" : "il";

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(cin) || string.IsNullOrEmpty(adresse))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires !", "Champs manquants",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SauvegarderSalarie(nom, cin, adresse, salaire);

            string dateDebutStr = dateDebut.Value.ToString("dd/MM/yyyy");
            string dateFinStr = dateFin.Value.ToString("dd/MM/yyyy");
            string dateEtabStr = dateEtablissement.Value.ToString("dd/MM/yyyy");

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Contrat_CDD_{nom}_{dateDebut.Value:yyyyMMdd}.pdf";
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
                            page.MarginLeft(40); page.MarginRight(40);
                            page.MarginTop(30); page.MarginBottom(30);
                            page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                            page.Header().Column(hdr =>
                            {
                                hdr.Item().Row(row =>
                                {
                                    row.RelativeItem(1).Column(left =>
                                    {
                                        if (logoBytes != null)
                                            left.Item().Width(110).Height(65).Image(logoBytes, ImageScaling.FitWidth);
                                        else
                                            left.Item().Text("[Logo]").FontSize(8).FontColor(Colors.Red.Medium);
                                        left.Item().PaddingTop(4).Text(COMPANY_NAME).FontSize(12).Bold().FontColor(Colors.Green.Darken3);
                                        left.Item().Text(COMPANY_ADDRESS).FontSize(8);
                                        left.Item().Text(COMPANY_CITY).FontSize(8);
                                        left.Item().Text(COMPANY_PHONE).FontSize(8);
                                        left.Item().Text(COMPANY_WEBSITE).FontSize(8).Underline();
                                    });
                                    row.RelativeItem(1).Column(_ => { });
                                });
                            });

                            page.Content().PaddingTop(10).Column(col =>
                            {
                                col.Item().PaddingTop(10).AlignCenter()
                                    .Text("CONTRAT DE TRAVAIL À DURÉE DÉTERMINÉE").FontSize(13).Bold().Underline();

                                col.Item().PaddingTop(14).Text("Entre les soussignés :").FontSize(10);

                                col.Item().PaddingTop(6).Text(t =>
                                {
                                    t.DefaultTextStyle(s => s.FontSize(10));
                                    t.Span("La société "); t.Span(COMPANY_NAME).Bold();
                                    t.Span($", sise à {COMPANY_ADDRESS}, représentée par ");
                                    t.Span(DG).Bold(); t.Span(" agissant en qualité d'Administrateur et Directeur Général et ");
                                    t.Span(DIR_USINE).Bold(); t.Span(" agissant en qualité de Directeur d'usine et ");
                                    t.Span(RRH).Bold(); t.Span(" en qualité de responsable des ressources humaines.");
                                });

                                col.Item().PaddingTop(4).AlignCenter()
                                    .Text("Ci-après dénommée la SOCIETE — D'UNE PART").FontSize(10).Bold();

                                col.Item().PaddingTop(8).Text("ET").FontSize(10).Bold();

                                col.Item().PaddingTop(6).Text(t =>
                                { t.DefaultTextStyle(s => s.FontSize(10)); t.Span($"{civilite} ").Bold(); t.Span(nom).Bold(); });
                                col.Item().Text(t =>
                                { t.DefaultTextStyle(s => s.FontSize(10)); t.Span("CIN : ").Bold(); t.Span(cin); });
                                col.Item().Text(t =>
                                { t.DefaultTextStyle(s => s.FontSize(10)); t.Span("Résident(e) à : ").Bold(); t.Span(adresse); });

                                col.Item().PaddingTop(4).AlignCenter()
                                    .Text("Ci-après dénommé(e) LE SALARIÉ — D'AUTRE PART").FontSize(10).Bold();

                                col.Item().PaddingTop(10).Text("Il a été convenu et arrêté ce qui suit :").FontSize(10).Italic();

                                void Article(string titre, string texte)
                                {
                                    col.Item().PaddingTop(8).Text(titre).FontSize(10).Bold();
                                    col.Item().PaddingTop(2).Text(texte).FontSize(10).Justify();
                                }

                                Article("ARTICLE 1 : OBJET",
                                    $"Le présent contrat a pour objet l'embauche {(isFemme ? "de la SALARIÉE" : "du SALARIÉ")} {nom} " +
                                    "qui se déclare libre de tout engagement, par LA SOCIETE sous réserve des résultats de la visite médicale, aux fonctions et aux conditions stipulées ci-après.");
                                Article("ARTICLE 2 : FONCTION",
                                    $"LE SALARIÉ est employé(e) en tant qu'{fonction}, sachant que l'entreprise préserve le droit de lui changer sa fonction en cas de nécessité et besoin.");
                                Article("ARTICLE 3 : DURÉE",
                                    $"Le présent contrat est conclu pour une durée déterminée de 6 mois renouvelable une seule fois et prendra cours de ce fait le {dateDebutStr} et terminera le {dateFinStr}.");
                                Article("ARTICLE 4 : PÉRIODE D'ESSAI",
                                    "Le présent contrat prendra effet après une période d'essai de 15 jours renouvelable une seule fois.");
                                Article("ARTICLE 5 : RÉMUNÉRATION & AVANTAGES",
                                    $"En contrepartie de l'accomplissement de ses fonctions, LE SALARIÉ percevra un salaire horaire de {salaire} dhs, payable au début de la première semaine du mois suivant. Sur ce salaire seront opérées les déductions de sécurité sociale et de prévoyance selon la législation marocaine en vigueur. LE SALARIÉ, après avoir passé 24 mois dans la Société, bénéficiera automatiquement de la mutuelle.");
                                Article("ARTICLE 6 : CONGÉS",
                                    "Conformément à la législation marocaine de travail, LE SALARIÉ a droit aux congés payés, soit 1,5 jour (un jour et demi) par mois travaillé.");
                                Article("ARTICLE 7 : EXCLUSIVITÉ",
                                    $"LE SALARIÉ consacrera les soins les plus diligents à l'accomplissement des différentes missions lui incombant en application du présent contrat. LE SALARIÉ sera considéré(e) démissionnaire dans le cas où {pronoun} se livrerait à toute autre activité lucrative sans autorisation préalable de LA SOCIETE.");
                                Article("ARTICLE 8 : MOBILITÉ",
                                    "LE SALARIÉ s'engage à accepter tout changement de fonction et/ou affectation géographique désigné par LA SOCIETE.");
                                Article("ARTICLE 9 : ABSENCE ET INDISPONIBILITÉ",
                                    "En cas d'empêchement, LE SALARIÉ est tenu d'en aviser LA SOCIETE dans un délai ne dépassant pas 48 heures. Toute absence injustifiée peut donner lieu à un licenciement après 04 jours (Article 39 du code du travail).");
                                Article("ARTICLE 10 : HORAIRE DE TRAVAIL",
                                    "LE SALARIÉ s'engage à observer les horaires de travail de LA SOCIETE et à effectuer des heures supplémentaires dans le cadre de la législation marocaine du travail.");
                                Article("ARTICLE 11 : PRESTATIONS",
                                    "LE SALARIÉ s'engage à se conformer au code du travail, au règlement intérieur, et à observer une discrétion absolue concernant toutes les informations dont il/elle a eu connaissance dans l'exercice de ses fonctions.");
                                Article("ARTICLE 12 : RÉSILIATION ET PRÉAVIS",
                                    "Ce contrat peut être résilié moyennant un préavis de 08 jours ouvrables. LA SOCIETE se réserve le droit de résilier sans préavis ni indemnité en cas de faute grave, violation du contrat ou manquement à la discipline.");
                                Article("ARTICLE 13 : CLAUSE DE NON-RÉTABLISSEMENT",
                                    "En cas de rupture du contrat, LE SALARIÉ s'engage à ne pas entrer au service d'une société concurrente pendant 2 ans dans un périmètre de 50 km.");
                                Article("ARTICLE 14 : POUVOIRS DE SIGNATURE",
                                    "Le présent contrat peut être signé par l'un ou les deux représentants de la société nommés ci-dessus.");
                                Article("ARTICLE 15 : LITIGES ET COMPÉTENCES",
                                    "Toutes contestations ou litiges nés du présent contrat seront portés devant les tribunaux de Tanger.");
                                Article("ARTICLE 16 : ÉLECTION DE DOMICILE",
                                    "Les parties élisent domicile en leurs adresses susvisées.");

                                col.Item().PaddingTop(10).Text(t =>
                                { t.DefaultTextStyle(s => s.FontSize(10)); t.Span($"Établi le {dateEtabStr}, en double exemplaire, signé et légalisé par le Salarié et la Société."); });
                                col.Item().PaddingTop(2).Text("À précéder de la mention « Lu et Approuvé »").FontSize(10).Italic();

                                col.Item().PaddingTop(20).Row(sigRow =>
                                {
                                    sigRow.RelativeItem(1).Column(left =>
                                    { left.Item().Text("LE SALARIÉ").FontSize(10).Bold(); left.Item().PaddingTop(2).Text(nom).FontSize(10); });
                                    sigRow.RelativeItem(1).Column(right =>
                                    {
                                        right.Item().AlignRight().Text("GALVARPLAST MAROC S.A.R.L.").FontSize(10).Bold();
                                        right.Item().AlignRight().PaddingTop(2).Text("Responsable RH").FontSize(10);
                                        right.Item().AlignRight().Text(RRH).FontSize(10).Bold();
                                    });
                                });
                            });

                            page.Footer().Column(ftr =>
                            {
                                ftr.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                                ftr.Item().PaddingTop(4).Text(t =>
                                {
                                    t.DefaultTextStyle(s => s.FontSize(6.5f).FontFamily("Arial").FontColor(Colors.Grey.Darken2));
                                    t.Span("Le informamos que los datos personales, que pueden constar en esta comunicación, están incorporados en un fichero cuyo responsable es ");
                                    t.Span("INDUSTRIE ILPEA ESPAÑA, S.A.,").Bold();
                                    t.Span(" con la finalidad de gestionar la relación negocial e informarle sobre nuestros productos y servicios. Si desea ejercitar los derechos de acceso, rectificación, cancelación u oposición, deberá dirigirse por escrito a: GALVARPLAST MAROC. Tanger (Morocco) Tangier Free Zone, ilot 25b -90000- Tel. +212 539 395 348. ");
                                    t.Span("SUCCURSALE DU INDUSTRIE ILPEA ESPAÑA, S.A.").Bold();
                                    t.Span(" Reg. Merc. de Barcelona, Tomo 31407, Folio 0042. Sección General, Hoja 188627-N.I.F. ES A-61876645 Sociedad Unipersonal.");
                                });
                            });
                        });
                    }).GeneratePdf(sfd.FileName);

                    MessageBox.Show($"Contrat généré !\n\n{sfd.FileName}", "Succès",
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