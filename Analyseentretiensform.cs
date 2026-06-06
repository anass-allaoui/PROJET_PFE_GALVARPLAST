using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GALVARPLAST
{
    public class AnalyseEntretiensForm : Form
    {
        public AnalyseEntretiensForm()
        {
            this.Text = "STATISTIQUE";
            this.Size = new Size(780, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 255);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitre = new Label();
            lblTitre.Text = "STATISTIQUE";
            lblTitre.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitre.ForeColor = Color.FromArgb(70, 50, 150);
            lblTitre.Location = new Point(20, 15);
            lblTitre.AutoSize = true;
            Controls.Add(lblTitre);

             

            var sep = new Label();
            sep.Location = new Point(0, 70);
            sep.Size = new Size(780, 2);
            sep.BackColor = Color.FromArgb(70, 50, 150);
            Controls.Add(sep);

            Panel pnlScroll = new Panel();
            pnlScroll.Location = new Point(15, 80);
            pnlScroll.Size = new Size(740, 430);
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = Color.FromArgb(245, 245, 255);
            Controls.Add(pnlScroll);

            try
            {
                var analyse = ChargerAnalyse();
                AfficherAnalyse(pnlScroll, analyse);
            }
            catch (Exception ex)
            {
                var lblErr = new Label();
                lblErr.Text = "Erreur connexion SQL : " + ex.Message;
                lblErr.ForeColor = Color.Red;
                lblErr.Location = new Point(10, 10);
                lblErr.AutoSize = true;
                pnlScroll.Controls.Add(lblErr);
            }

            var btnFermer = new Button();
            btnFermer.Text = "Fermer";
            btnFermer.Location = new Point(620, 520);
            btnFermer.Size = new Size(120, 38);
            btnFermer.BackColor = Color.FromArgb(70, 50, 150);
            btnFermer.ForeColor = Color.White;
            btnFermer.FlatStyle = FlatStyle.Flat;
            btnFermer.FlatAppearance.BorderSize = 0;
            btnFermer.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnFermer.Cursor = Cursors.Hand;
            btnFermer.Click += (s, e) => Close();
            Controls.Add(btnFermer);
        }

        private AnalyseData ChargerAnalyse()
        {
            var data = new AnalyseData();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                data.Total = Convert.ToInt32(
                    new SqlCommand("SELECT COUNT(*) FROM Entretiens", conn).ExecuteScalar());

                var cmd2 = new SqlCommand(
                    "SELECT Resultat, COUNT(*) AS nb FROM Entretiens GROUP BY Resultat", conn);
                var r2 = cmd2.ExecuteReader();
                while (r2.Read())
                {
                    if (r2["Resultat"].ToString() == "Accepte") data.Acceptes = (int)r2["nb"];
                    else if (r2["Resultat"].ToString() == "Refuse") data.Refuses = (int)r2["nb"];
                }
                r2.Close();

                var cmd3 = new SqlCommand(@"
                    SELECT TOP 1 MONTH(DateEntretien) AS Mois, YEAR(DateEntretien) AS Annee, COUNT(*) AS nb
                    FROM Entretiens
                    GROUP BY MONTH(DateEntretien), YEAR(DateEntretien)
                    ORDER BY nb DESC", conn);
                var r3 = cmd3.ExecuteReader();
                if (r3.Read())
                {
                    data.MoisActif = (int)r3["Mois"];
                    data.AnneeActif = (int)r3["Annee"];
                    data.NbMoisActif = (int)r3["nb"];
                }
                r3.Close();

                var cmd4 = new SqlCommand(@"
                    SELECT MONTH(DateEntretien) AS Mois, YEAR(DateEntretien) AS Annee, COUNT(*) AS nb
                    FROM Entretiens
                    GROUP BY MONTH(DateEntretien), YEAR(DateEntretien)
                    ORDER BY Annee, Mois", conn);
                var r4 = cmd4.ExecuteReader();
                while (r4.Read())
                    data.ParMois.Add($"{(int)r4["Mois"]:00}/{r4["Annee"]}", (int)r4["nb"]);
                r4.Close();

                var cmd5 = new SqlCommand(
                    "SELECT TOP 1 Nom, Prenom, DateEntretien FROM Entretiens ORDER BY DateEntretien DESC", conn);
                var r5 = cmd5.ExecuteReader();
                if (r5.Read())
                {
                    data.DernierNom = r5["Nom"].ToString();
                    data.DernierPrenom = r5["Prenom"].ToString();
                    data.DerniereDate = Convert.ToDateTime(r5["DateEntretien"]);
                }
                r5.Close();
            }
            return data;
        }

        private void AfficherAnalyse(Panel panel, AnalyseData data)
        {
            int y = 10;

            void Section(string titre)
            {
                var lbl = new Label
                {
                    Text = titre,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(70, 50, 150),
                    Location = new Point(10, y),
                    AutoSize = true
                };
                panel.Controls.Add(lbl);
                y += 28;
                var line = new Label
                {
                    Location = new Point(10, y),
                    Size = new Size(700, 1),
                    BackColor = Color.FromArgb(200, 190, 230)
                };
                panel.Controls.Add(line);
                y += 8;
            }

            void Info(string texte, Color? couleur = null)
            {
                var lbl = new Label
                {
                    Text = texte,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = couleur ?? Color.FromArgb(40, 40, 40),
                    Location = new Point(25, y),
                    AutoSize = true
                };
                panel.Controls.Add(lbl);
                y += 24;
            }

            void Barre(string label, int valeur, int total, Color couleur)
            {
                panel.Controls.Add(new Label
                {
                    Text = label,
                    Font = new Font("Segoe UI", 9),
                    Location = new Point(25, y + 2),
                    Size = new Size(100, 20)
                });
                int largeur = total > 0 ? (int)((valeur / (double)total) * 400) : 0;
                panel.Controls.Add(new Panel
                {
                    Location = new Point(130, y),
                    Size = new Size(Math.Max(largeur, 2), 20),
                    BackColor = couleur
                });
                panel.Controls.Add(new Label
                {
                    Text = $"{valeur} ({(total > 0 ? valeur * 100 / total : 0)}%)",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Location = new Point(540, y + 2),
                    AutoSize = true
                });
                y += 28;
            }

            // ══ 1. RÉSUMÉ ══
            Section("1.  Résumé général");
            if (data.Total == 0) { Info("Aucun entretien enregistré.", Color.Gray); return; }
            Info($"Total entretiens enregistrés : {data.Total}");
            if (data.DernierNom != null)
                Info($"Dernier entretien : {data.DernierPrenom} {data.DernierNom} — {data.DerniereDate:dd/MM/yyyy}");
            y += 6;

            // ══ 2. TAUX ACCEPTATION / REFUS ══
            Section("2.  Taux acceptation / refus");
            Barre("Acceptés", data.Acceptes, data.Total, Color.FromArgb(46, 160, 100));
            Barre("Refusés", data.Refuses, data.Total, Color.FromArgb(200, 60, 60));
            y += 6;

            // ══ 3. PÉRIODE LA PLUS ACTIVE — GRAPHIQUE CERCLE ══
            Section("3.  Période la plus active");

            if (data.MoisActif > 0)
            {
                string nomMois = new DateTime(data.AnneeActif, data.MoisActif, 1).ToString("MMMM yyyy");
                Info($"Mois le plus actif : {nomMois} avec {data.NbMoisActif} entretien(s)",
                    Color.FromArgb(70, 50, 150));
            }

            if (data.ParMois.Count > 0)
            {
                // ── Graphique camembert (PictureBox avec dessin GDI+) ──
                int pieSize = 180;
                int legendX = 290;
                int startY = y + 5;

                var pbPie = new PictureBox();
                pbPie.Location = new Point(30, startY);
                pbPie.Size = new Size(pieSize, pieSize);
                pbPie.BackColor = Color.Transparent;

                // Couleurs pour les tranches
                Color[] colors = {
                    Color.FromArgb(70,  130, 220),
                    Color.FromArgb(46,  160, 100),
                    Color.FromArgb(220,  80,  80),
                    Color.FromArgb(240, 160,  40),
                    Color.FromArgb(150,  80, 200),
                    Color.FromArgb( 80, 200, 200),
                    Color.FromArgb(200, 120,  80),
                    Color.FromArgb(100, 180,  80),
                    Color.FromArgb(200,  80, 160),
                    Color.FromArgb( 80, 120, 200),
                    Color.FromArgb(160, 200,  80),
                    Color.FromArgb(200, 160,  80)
                };

                int total = 0;
                foreach (var kv in data.ParMois) total += kv.Value;

                pbPie.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    float startAngle = -90f;
                    int idx = 0;

                    foreach (var kv in data.ParMois)
                    {
                        float sweep = total > 0 ? (kv.Value / (float)total) * 360f : 0f;
                        using (var brush = new SolidBrush(colors[idx % colors.Length]))
                            e.Graphics.FillPie(brush, 5, 5, pieSize - 10, pieSize - 10, startAngle, sweep);
                        using (var pen = new Pen(Color.White, 1.5f))
                            e.Graphics.DrawPie(pen, 5, 5, pieSize - 10, pieSize - 10, startAngle, sweep);

                        // Pourcentage sur la tranche si assez grande
                        if (sweep > 15)
                        {
                            float mid = startAngle + sweep / 2f;
                            float rad = (float)(mid * Math.PI / 180);
                            float cx = (pieSize / 2f) + (float)Math.Cos(rad) * (pieSize / 4f);
                            float cy = (pieSize / 2f) + (float)Math.Sin(rad) * (pieSize / 4f);
                            string pct = $"{(int)Math.Round(kv.Value * 100.0 / total)}%";
                            using (var font = new Font("Segoe UI", 7, FontStyle.Bold))
                            using (var brush = new SolidBrush(Color.White))
                            {
                                var sz = e.Graphics.MeasureString(pct, font);
                                e.Graphics.DrawString(pct, font, brush,
                                    cx - sz.Width / 2, cy - sz.Height / 2);
                            }
                        }

                        startAngle += sweep;
                        idx++;
                    }
                };
                panel.Controls.Add(pbPie);

                // ── Légende à droite du cercle ──
                int legendY = startY;
                int idx2 = 0;
                foreach (var kv in data.ParMois)
                {
                    // Carré couleur
                    var square = new Label();
                    square.Location = new Point(legendX, legendY + 2);
                    square.Size = new Size(14, 14);
                    square.BackColor = colors[idx2 % colors.Length];
                    panel.Controls.Add(square);

                    // Texte
                    int pct = total > 0 ? (int)Math.Round(kv.Value * 100.0 / total) : 0;
                    var lblLeg = new Label();
                    lblLeg.Text = $"{kv.Key}  —  {kv.Value} entretien(s)  ({pct}%)";
                    lblLeg.Font = new Font("Segoe UI", 8);
                    lblLeg.ForeColor = Color.FromArgb(40, 40, 40);
                    lblLeg.Location = new Point(legendX + 20, legendY);
                    lblLeg.AutoSize = true;
                    panel.Controls.Add(lblLeg);

                    legendY += 20;
                    idx2++;
                }

                y = Math.Max(startY + pieSize + 10, legendY + 10);
            }

            panel.AutoScrollMinSize = new Size(0, y + 20);
        }

        private class AnalyseData
        {
            public int Total { get; set; }
            public int Acceptes { get; set; }
            public int Refuses { get; set; }
            public int MoisActif { get; set; }
            public int AnneeActif { get; set; }
            public int NbMoisActif { get; set; }
            public string DernierNom { get; set; }
            public string DernierPrenom { get; set; }
            public DateTime DerniereDate { get; set; }
            public Dictionary<string, int> ParMois { get; set; } = new Dictionary<string, int>();
        }
    }
}