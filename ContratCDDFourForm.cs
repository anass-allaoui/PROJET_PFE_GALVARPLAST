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
    public partial class ContratCDDFourForm : Form
    {
        private TextBox txtCINRecherche;
        private Button btnRecherche;
        private TextBox txtNom;
        private TextBox txtCIN;
        private TextBox txtAdresse;
        private TextBox txtTauxHoraire;
        private DateTimePicker dateDebut;
        private DateTimePicker dateFin;
        private DateTimePicker dateEtablissement;
        private Button btnGenerate;

        private const string COMPANY_NAME = "GALVARPLAST MAROC";
        private const string COMPANY_ADDRESS = "lot.25b, Zone Franche d'Exportation de Tanger, Aéroport Boukhalef";
        private const string COMPANY_REP = "Mr. Josep Vila Gardella agissant en qualité d'Administrateur et Directeur Général et Mr. Boukayoua Rachid agissant en qualité de Directeur d'usine et Mme Bouagfa Aziza en qualité de responsable des ressources humaines";
        private const string COMPANY_GROUP = "ILPEA GROUP";
        private const string COMPANY_CITY = "90000 Tanger (Morocco)";
        private const string COMPANY_PHONE = "T. +212 539 395 348";
        private const string COMPANY_WEBSITE = "www.ilpeagalvarplast.com";

        public ContratCDDFourForm()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            this.Text = "Contrat CDD - Opérateur Four";
            this.Size = new System.Drawing.Size(600, 570);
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
            txtCINRecherche.PlaceholderText = "Ex: CD686822";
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
            int yPos = 65, spacing = 40, labelWidth = 160, controlWidth = 300, labelX = 40, controlX = 210;

            void AddRow(string label, out TextBox box, string placeholder = "")
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(labelX, yPos), Size = new System.Drawing.Size(labelWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight });
                box = new TextBox { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10), PlaceholderText = placeholder };
                Controls.Add(box);
                yPos += spacing;
            }

            void AddDateRow(string label, out DateTimePicker dtp, bool isNow = false)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(labelX, yPos), Size = new System.Drawing.Size(labelWidth, 25), Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight });
                dtp = new DateTimePicker { Location = new System.Drawing.Point(controlX, yPos), Size = new System.Drawing.Size(controlWidth, 25), Format = DateTimePickerFormat.Short, Font = new System.Drawing.Font("Segoe UI", 10) };
                if (isNow) dtp.Value = DateTime.Now;
                Controls.Add(dtp);
                yPos += spacing;
            }

            AddRow("Nom complet :", out txtNom, "Ex: AINOUSSI KAWTAR");
            AddRow("CIN :", out txtCIN, "Ex: CD686822");
            AddRow("Adresse :", out txtAdresse, "Ex: N 1152 HAY WAHDA FES");
            AddRow("Taux horaire (DH) :", out txtTauxHoraire, "Ex: 19.16");
            AddDateRow("Date début :", out dateDebut);
            AddDateRow("Date fin :", out dateFin);
            AddDateRow("Date établissement :", out dateEtablissement, isNow: true);

            btnGenerate = new Button
            {
                Text = "Générer et Télécharger PDF",
                Location = new System.Drawing.Point(140, yPos + 10),
                Size = new System.Drawing.Size(280, 45),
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
                        txtTauxHoraire.Text = r["Salaire"].ToString();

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
            string cin = txtCIN.Text.Trim();
            string adresse = txtAdresse.Text.Trim();
            string tauxStr = txtTauxHoraire.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(cin) ||
                string.IsNullOrEmpty(adresse) || string.IsNullOrEmpty(tauxStr))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires !",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(tauxStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal taux))
            {
                MessageBox.Show("Veuillez entrer un taux horaire valide (ex: 19.16)",
                    "Taux invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SauvegarderSalarie(nom, cin, adresse, tauxStr);

            string dateDebutStr = dateDebut.Value.ToString("dd/MM/yyyy");
            string dateFinStr = dateFin.Value.ToString("dd/MM/yyyy");
            string dateEtabStr = dateEtablissement.Value.ToString("dd/MM/yyyy");

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                sfd.FileName = $"ContratCDD_Four_{nom}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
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
                                page.MarginLeft(45); page.MarginRight(45);
                                page.MarginTop(35); page.MarginBottom(40);
                                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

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
                                            leftCol.Item().PaddingTop(2).Text("Tangier Free Zone, Ilot 25B").FontSize(9);
                                            leftCol.Item().Text(COMPANY_CITY).FontSize(9);
                                            leftCol.Item().Text(COMPANY_PHONE).FontSize(9);
                                            leftCol.Item().Text(COMPANY_WEBSITE).FontSize(9).Underline();
                                        });
                                        row.RelativeItem(1).Column(_ => { });
                                    });
                                });

                                page.Content().PaddingTop(10).Column(col =>
                                {
                                    col.Item().PaddingTop(14).AlignCenter()
                                        .Text("CONTRAT DE TRAVAIL A DUREE DETERMINEE").FontSize(13).Bold().Underline();

                                    col.Item().PaddingTop(14).Text("Entre les soussignés :").FontSize(10);

                                    col.Item().PaddingTop(6).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("La société ").FontSize(10);
                                        t.Span(COMPANY_NAME).FontSize(10).Bold();
                                        t.Span($", sise à {COMPANY_ADDRESS}, représentée par {COMPANY_REP}").FontSize(10);
                                    });

                                    col.Item().PaddingTop(6).AlignRight().Text("Ci-après dénommée la SOCIETE").FontSize(10).Italic();
                                    col.Item().AlignRight().Text("D'UNE PART").FontSize(10).Bold();
                                    col.Item().PaddingTop(6).AlignCenter().Text("ET").FontSize(10).Bold();

                                    col.Item().PaddingTop(6).Text(t => { t.Span("M. ").FontSize(10); t.Span(nom).FontSize(10).Bold(); });
                                    col.Item().PaddingTop(2).Text(t => { t.Span("CIN : ").FontSize(10); t.Span(cin).FontSize(10).Bold(); });
                                    col.Item().PaddingTop(2).Text(t => { t.Span("Résident à ").FontSize(10); t.Span(adresse).FontSize(10).Bold(); });

                                    col.Item().PaddingTop(6).AlignRight().Text("Ci-après dénommé LE SALARIE").FontSize(10).Italic();
                                    col.Item().AlignRight().Text("D'AUTRE PART").FontSize(10).Bold();
                                    col.Item().PaddingTop(8).AlignCenter().Text("Il a été convenu et arrêté ce qui suit :").FontSize(10);

                                    void Article(string titre, string contenu)
                                    {
                                        col.Item().PaddingTop(10).Text(titre).FontSize(10).Bold();
                                        col.Item().PaddingTop(3).Text(contenu).FontSize(10).Justify();
                                    }

                                    Article("ARTICLE 1 : OBJET",
                                        $"Le présent contrat a pour objet l'embauche du SALARIE {nom} se déclare libre de tout engagement, par LA SOCIETE sous réserve des résultats de la visite médicale du SALARIE, aux fonctions et aux conditions qui seront stipulées ci-après.");
                                    Article("ARTICLE 2 : FONCTION",
                                        "LE SALARIE est employé en tant qu'Opérateur de Four, sachant que l'entreprise préserve le droit de lui changer sa fonction en cas de nécessité et besoin.");

                                    col.Item().PaddingTop(10).Text("ARTICLE 3 : DUREE").FontSize(10).Bold();
                                    col.Item().PaddingTop(3).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("Le présent contrat est conclu pour une durée déterminée de 6 mois renouvelable une seule fois et prendra cours de ce fait le ").FontSize(10);
                                        t.Span(dateDebutStr).FontSize(10).Bold();
                                        t.Span(" et terminera le ").FontSize(10);
                                        t.Span(dateFinStr).FontSize(10).Bold();
                                        t.Span(".").FontSize(10);
                                    });

                                    Article("ARTICLE 4 : PERIODE D'ESSAI",
                                        "Le présent contrat prendra effet après une période d'essai de 15 jours renouvelable une seule fois.");

                                    col.Item().PaddingTop(10).Text("ARTICLE 5 : REMUNERATION & AVANTAGES").FontSize(10).Bold();
                                    col.Item().PaddingTop(3).Text(t =>
                                    {
                                        t.Justify();
                                        t.Span("En contrepartie de l'accomplissement de ses fonctions, LE SALARIE percevra un salaire horaire de ").FontSize(10);
                                        t.Span($"{taux:0.00} dhs").FontSize(10).Bold();
                                        t.Span(", payable au début de la première semaine du mois suivant.").FontSize(10);
                                    });
                                    col.Item().PaddingTop(3).Text("Sur ce salaire seront opérées les déductions de sécurité sociale et de prévoyance selon la législation marocaine en vigueur et les usages de la Société.").FontSize(10).Justify();
                                    col.Item().PaddingTop(3).Text("LE SALARIE, après avoir passé 24 mois dans la Société, bénéficiera automatiquement de la mutuelle.").FontSize(10).Justify();

                                    Article("ARTICLE 6 : CONGES",
                                        "Conformément à la législation marocaine de travail, LE SALARIE a droit aux congés payés, soit 1,5 jour (un jour et demi) par mois travaillé.");
                                    Article("ARTICLE 7 : EXCLUSIVITE",
                                        "LE SALARIE consacrera les soins les plus diligents à l'accomplissement des différentes missions lui incombant en application du présent contrat.");
                                    Article("ARTICLE 8 : MOBILITE",
                                        "LE SALARIE s'engage à accepter tout changement de fonction et/ou affectation géographique désigné par LA SOCIETE.");
                                    Article("ARTICLE 9 : ABSENCE ET INDISPONIBILITE",
                                        "En cas d'empêchement, LE SALARIE est tenu d'en aviser LA SOCIETE dans un délai ne dépassant pas 48 heures. Toute absence injustifiée peut donner lieu à un licenciement après 04 jours (Article 39 du code du travail).");
                                    Article("ARTICLE 10 : HORAIRE DE TRAVAIL",
                                        "LE SALARIE s'engage à observer les horaires de travail de LA SOCIETE et à effectuer des heures supplémentaires dans le cadre de la législation marocaine du travail.");
                                    Article("ARTICLE 11 : PRESTATIONS",
                                        "LE SALARIE s'engage à se conformer au code du travail, au règlement intérieur, et à observer une discrétion absolue concernant toutes informations dont il a eu connaissance dans l'exercice de ses fonctions.");
                                    Article("ARTICLE 12 : RESILIATION ET PREAVIS",
                                        "Ce contrat peut être résilié moyennant un préavis de 08 jours ouvrables. LA SOCIETE se réserve le droit de résilier sans préavis en cas de faute grave, violation du contrat ou manquement à la discipline.");
                                    Article("ARTICLE 13 : CLAUSE DE NON-RETABLISSEMENT",
                                        "En cas de rupture du contrat, LE SALARIE s'engage à ne pas entrer au service d'une société concurrente pendant 2 ans dans un périmètre de 50 km.");
                                    Article("ARTICLE 14 : POUVOIRS DE SIGNATURE",
                                        "Le présent contrat peut être signé par l'un ou les deux représentants de la société nommés ci-dessus.");
                                    Article("ARTICLE 15 : LITIGES ET COMPETENCES",
                                        "Toutes contestations ou litiges nés du présent contrat seront portés devant les tribunaux de Tanger.");
                                    Article("ARTICLE 16 : ELECTION DE DOMICILE",
                                        "Les parties élisent domicile en leurs adresses susvisées.");

                                    col.Item().PaddingTop(12).Text(t =>
                                    {
                                        t.Span($"Établi le {dateEtabStr}").FontSize(10).Bold();
                                        t.Span(", en double exemplaire, signé et légalisé par le Salarié et la Société.").FontSize(10);
                                    });
                                    col.Item().PaddingTop(2).Text("A précéder la mention « Lu et Approuvé »").FontSize(10).Italic();

                                    col.Item().PaddingTop(40).Row(sigRow =>
                                    {
                                        sigRow.RelativeItem().AlignLeft().Column(c =>
                                        { c.Item().Text("LA SOCIETE").FontSize(10).Bold(); c.Item().PaddingTop(30).Text("_______________________").FontSize(10); });
                                        sigRow.RelativeItem().AlignRight().Column(c =>
                                        { c.Item().Text("LE SALARIE").FontSize(10).Bold(); c.Item().PaddingTop(30).Text("_______________________").FontSize(10); });
                                    });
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

                        MessageBox.Show($"Contrat généré !\n\n{sfd.FileName}", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (MessageBox.Show("Ouvrir le fichier PDF ?", "Ouvrir",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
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