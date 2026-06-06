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
    public partial class FinContratForm : Form
    {
        private TextBox txtCINRecherche;
        private Button btnRecherche;
        private TextBox txtNom;
        private TextBox txtMatricule;
        private TextBox txtCIN;
        private DateTimePicker dateDocument;
        private DateTimePicker dateDebutContrat;
        private DateTimePicker dateFinContrat;
        private DateTimePicker dateEcheance;
        private Button btnGenerate;

        private const string COMPANY_NAME = "GALVAR PLAST MAROC";
        private const string COMPANY_GROUP = "ILPEA GROUP";
        private const string COMPANY_ADDRESS = "Tangier Free Zone, Ilot 25B";
        private const string COMPANY_CITY = "90000 Tanger (Morocco)";
        private const string COMPANY_PHONE = "T. +212 539 395 348";
        private const string COMPANY_WEBSITE = "www.ilpeagalvarplast.com";

        public FinContratForm()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            this.Text = "Fin de Contrat";
            this.Size = new System.Drawing.Size(580, 590);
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
            txtCINRecherche.PlaceholderText = "Ex: GB279505";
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
            int yPos = 65, spacing = 38, labelWidth = 160, controlWidth = 290, labelX = 40, controlX = 210;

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

            AddRow("Nom (عربي) :", out txtNom, "Ex: بوخاري بلال");
            AddRow("N° Matricule :", out txtMatricule, "Ex: 3111");
            AddRow("CIN :", out txtCIN, "Ex: GB279505");
            AddDateRow("Date du document :", out dateDocument, isNow: true);
            AddDateRow("Date début contrat :", out dateDebutContrat);
            AddDateRow("Date fin contrat :", out dateFinContrat);
            AddDateRow("Date d'échéance :", out dateEcheance);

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
                        // Nom en arabe stocké dans le champ Nom
                        txtNom.Text = r["Nom"].ToString();
                        txtMatricule.Text = r["Mat"] == DBNull.Value ? "" : r["Mat"].ToString();
                        txtCIN.Text = r["CIN"].ToString();

                        MessageBox.Show($"Salarié trouvé : {r["Nom"]}",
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
            string nom = txtNom.Text.Trim();
            string matricule = txtMatricule.Text.Trim();
            string cin = txtCIN.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(matricule) || string.IsNullOrEmpty(cin))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires !",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dateDoc = dateDocument.Value.ToString("dd/MM/yyyy");
            string dateDebut = dateDebutContrat.Value.ToString("dd/MM/yyyy");
            string dateFin = dateFinContrat.Value.ToString("dd/MM/yyyy");
            string dateEch = dateEcheance.Value.ToString("yyyy/MM/dd");

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                sfd.FileName = $"FinContrat_{matricule}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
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
                                page.MarginLeft(40); page.MarginRight(40);
                                page.MarginTop(30); page.MarginBottom(40);
                                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                                page.Header().Column(headerCol =>
                                {
                                    headerCol.Item().Row(row =>
                                    {
                                        row.RelativeItem(2).Column(leftCol =>
                                        {
                                            leftCol.Item().Text(COMPANY_NAME).FontSize(11).Bold().FontColor(Colors.Black);
                                            leftCol.Item().Text(COMPANY_GROUP).FontSize(10).FontColor(Colors.Grey.Darken2);
                                            leftCol.Item().Text(COMPANY_ADDRESS).FontSize(9);
                                            leftCol.Item().Text(COMPANY_CITY).FontSize(9);
                                            leftCol.Item().Text(COMPANY_PHONE).FontSize(9);
                                            leftCol.Item().Text(COMPANY_WEBSITE).FontSize(9).Underline().FontColor(Colors.Blue.Medium);
                                        });
                                        row.RelativeItem(1).Column(rightCol =>
                                        {
                                            if (logoBytes != null)
                                                rightCol.Item().AlignRight().Width(120).Height(70).Image(logoBytes, ImageScaling.FitWidth);
                                            else
                                                rightCol.Item().AlignRight().Text("[Logo]").FontSize(8).FontColor(Colors.Red.Medium);
                                        });
                                    });
                                });

                                page.Content().PaddingTop(10).Column(col =>
                                {
                                    col.Item().PaddingTop(10).AlignRight()
                                        .Text($"طنجة في : {dateDoc}").FontSize(11).FontFamily("Arial");

                                    col.Item().PaddingTop(8).AlignRight().Text(t =>
                                    { t.Span($"{nom}  ").FontSize(11).Bold().FontFamily("Arial"); t.Span(":الى السيد(ة)").FontSize(11).FontFamily("Arial"); });

                                    col.Item().PaddingTop(4).AlignRight().Text(t =>
                                    { t.Span($"{matricule}  ").FontSize(11).Bold().FontFamily("Arial"); t.Span(":الرقم الترتيبي").FontSize(11).FontFamily("Arial"); });

                                    col.Item().PaddingTop(4).AlignRight().Text(t =>
                                    { t.Span($"{cin}  ").FontSize(11).Bold().FontFamily("Arial"); t.Span(":رقم البطاقة الوطنية").FontSize(11).FontFamily("Arial"); });

                                    col.Item().PaddingTop(20).AlignRight().Text(t =>
                                    {
                                        t.Span("الموضوع: ").FontSize(12).Bold().FontFamily("Arial");
                                        t.Span("انهاء عقد عمل").FontSize(12).Bold().FontFamily("Arial");
                                        t.Span(" (المادة 33 من مدونة الشغل)").FontSize(11).FontFamily("Arial");
                                    });

                                    col.Item().PaddingTop(16).AlignRight().Text("السيد/السيدة،").FontSize(11).FontFamily("Arial");
                                    col.Item().PaddingTop(8).AlignRight().Text("تحية طيبة وبعد،").FontSize(11).FontFamily("Arial");

                                    col.Item().PaddingTop(12).AlignRight().Text(t =>
                                    {
                                        t.Span("كما في علمكم، فإنكم مرتبطون مع شركتنا بعقد شغل محددة مدته في ستة أشهر يسري مفعوله من تاريخ ").FontSize(11).FontFamily("Arial");
                                        t.Span($"{dateDebut} الى {dateFin}").FontSize(11).Bold().FontFamily("Arial");
                                    });

                                    col.Item().PaddingTop(10).AlignRight()
                                        .Text("ومعلوم أن عقد الشغل المحدد المدة ينتهي بحلول الأجل المحدد للعقد وذلك حسب ما تقضي به مدونة الشغل بصريح مقتضيات المادة 33 منها.")
                                        .FontSize(11).FontFamily("Arial");

                                    col.Item().PaddingTop(10).AlignRight()
                                        .Text("إننا وإن كنا غير ملزمين بتذكيركم بهذا المقتضى، إلا أننا، ودرءًا لأي لبس أو إشكال، نود تذكيركم بمدة العقد الذي يربطنا وتاريخ انتهائه.")
                                        .FontSize(11).FontFamily("Arial");

                                    col.Item().PaddingTop(10).AlignRight().Text(t =>
                                    {
                                        t.Span("من هذا المنطلق، نعلمكم بأن عقدكم سينتهي بحلول ").FontSize(11).FontFamily("Arial");
                                        t.Span("تاريخ ").FontSize(11).FontFamily("Arial");
                                        t.Span($"{dateEch}.").FontSize(11).Bold().FontFamily("Arial");
                                    });

                                    col.Item().PaddingTop(10).AlignRight()
                                        .Text("ولكل غاية مفيدة، ندعوكم لربط الاتصال بمصلحة الموارد البشرية.")
                                        .FontSize(11).FontFamily("Arial");

                                    col.Item().PaddingTop(10).AlignRight()
                                        .Text("وإذ نشكركم على ما أسديتموه من خدمات للشركة، ندعوكم لتقبل فائق تقديرنا واحترامنا.")
                                        .FontSize(11).FontFamily("Arial");

                                    col.Item().PaddingTop(40).Row(sigRow =>
                                    {
                                        sigRow.RelativeItem().AlignRight().Text("عن الموارد البشرية").FontSize(11).FontFamily("Arial");
                                        sigRow.ConstantItem(80).Text("");
                                        sigRow.RelativeItem().AlignLeft().Text("امضاء الأجير").FontSize(11).FontFamily("Arial");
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

                        MessageBox.Show($"Document généré !\n\n{sfd.FileName}", "Succès",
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