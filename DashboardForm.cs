using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ClosedXML.Excel;

using DrawingSize = System.Drawing.Size;
using DrawingColor = System.Drawing.Color;
using DrawingPoint = System.Drawing.Point;
using DrawingPadding = System.Windows.Forms.Padding;

namespace GALVARPLAST
{
    public class DashboardForm : Form
    {
        private DataGridView dataGrid;
        private FlowLayoutPanel topPanel;
        private Panel searchPanel;
        private TextBox txtSearch;
        private Button btnSearch;

        private Button btnChargerExcel;
        private Button btnEnregistrerExcel;
        private Button btnAjouterLigne;
        private Button btnEntretien;
        private Button btnListeEntretiens;
        private Button btnAttestation;
        private Button btnAnalyse;

        private DataTable table = new DataTable();
        private string excelFilePath = "";

        public DashboardForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "GALVARPLAST - Dashboard";
            this.Size = new DrawingSize(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = DrawingColor.FromArgb(230, 255, 240);
            CreateTopPanel();
            CreateDataGrid();
            CreateSearchPanel();
        }

        // ===== BARRE DE RECHERCHE =====
        private void CreateSearchPanel()
        {
            searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 45;
            searchPanel.BackColor = DrawingColor.FromArgb(210, 245, 225);

            var lbl = new Label()
            {
                Text = "Rechercher :",
                Location = new DrawingPoint(15, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = DrawingColor.FromArgb(0, 80, 50)
            };

            txtSearch = new TextBox();
            txtSearch.Location = new DrawingPoint(115, 10);
            txtSearch.Width = 280;
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.PlaceholderText = "Nom, Prenom, CIN, Fonction...";
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) FiltrerTableau(); };

            btnSearch = new Button();
            btnSearch.Text = "Rechercher";
            btnSearch.Location = new DrawingPoint(410, 8);
            btnSearch.Size = new DrawingSize(110, 28);
            btnSearch.BackColor = DrawingColor.FromArgb(0, 120, 80);
            btnSearch.ForeColor = DrawingColor.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += (s, e) => FiltrerTableau();

            var btnReset = new Button();
            btnReset.Text = "Effacer";
            btnReset.Location = new DrawingPoint(530, 8);
            btnReset.Size = new DrawingSize(80, 28);
            btnReset.BackColor = DrawingColor.FromArgb(150, 150, 150);
            btnReset.ForeColor = DrawingColor.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnReset.Cursor = Cursors.Hand;
            btnReset.Click += (s, e) => {
                txtSearch.Text = "";
                dataGrid.DataSource = table;
                UpdateTitle();
            };

            searchPanel.Controls.AddRange(new Control[] { lbl, txtSearch, btnSearch, btnReset });
            Controls.Add(searchPanel);
        }

        // ===== FILTRER =====
        private void FiltrerTableau()
        {
            string filtre = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtre))
            {
                dataGrid.DataSource = table;
                UpdateTitle();
                return;
            }

            DataTable filtered = table.Clone();
            foreach (DataRow row in table.Rows)
                foreach (var item in row.ItemArray)
                    if (item.ToString().ToLower().Contains(filtre))
                    { filtered.ImportRow(row); break; }

            dataGrid.DataSource = filtered;
            this.Text = $"GALVARPLAST - Dashboard  [{filtered.Rows.Count} resultat(s)]";
        }

        // ===== PANEL BOUTONS =====
        private void CreateTopPanel()
        {
            topPanel = new FlowLayoutPanel();
            topPanel.Dock = DockStyle.Bottom;
            topPanel.Height = 65;
            topPanel.Padding = new DrawingPadding(10);
            topPanel.BackColor = DrawingColor.FromArgb(0, 120, 80);

            // ── Créer tous les boutons AVANT d'assigner les events ──
            btnChargerExcel = CreateButton("Charger Excel");
            btnEnregistrerExcel = CreateButton("Enregistrer Excel");
            btnAjouterLigne = CreateButton("+ Ajouter ligne");
            btnEntretien = CreateButton("Ajouter Entretien");
            btnListeEntretiens = CreateButton("Liste Entretiens");
            btnAttestation = CreateButton("Attestation");

            btnAnalyse = CreateButton("Statistique");
            btnAnalyse.BackColor = DrawingColor.FromArgb(70, 50, 150);
            btnAnalyse.MouseEnter += (s, e) => btnAnalyse.BackColor = DrawingColor.FromArgb(100, 70, 200);
            btnAnalyse.MouseLeave += (s, e) => btnAnalyse.BackColor = DrawingColor.FromArgb(70, 50, 150);

            // ── Events ──
            btnChargerExcel.Click += BtnChargerExcel_Click;
            btnEnregistrerExcel.Click += BtnEnregistrerExcel_Click;
            btnAjouterLigne.Click += BtnAjouterLigne_Click;
            btnEntretien.Click += BtnEntretien_Click;
            btnListeEntretiens.Click += BtnListeEntretiens_Click;
            btnAttestation.Click += BtnAttestation_Click;
            btnAnalyse.Click += (s, e) => new AnalyseEntretiensForm().ShowDialog();

            topPanel.Controls.AddRange(new Control[]
            {
                btnChargerExcel, btnEnregistrerExcel, btnAjouterLigne,
                btnEntretien, btnListeEntretiens, btnAttestation, btnAnalyse
            });

            Controls.Add(topPanel);
        }

        private Button CreateButton(string text)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = 148;
            btn.Height = 38;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = DrawingColor.FromArgb(0, 160, 100);
            btn.ForeColor = DrawingColor.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = DrawingColor.FromArgb(0, 200, 120);
            btn.MouseLeave += (s, e) => btn.BackColor = DrawingColor.FromArgb(0, 160, 100);
            return btn;
        }

        // ===== GRID =====
        private void CreateDataGrid()
        {
            dataGrid = new DataGridView();
            dataGrid.Dock = DockStyle.Fill;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.ScrollBars = ScrollBars.Both;
            dataGrid.BackgroundColor = DrawingColor.White;
            dataGrid.BorderStyle = BorderStyle.None;
            dataGrid.EnableHeadersVisualStyles = false;
            dataGrid.ColumnHeadersDefaultCellStyle.BackColor = DrawingColor.FromArgb(0, 120, 80);
            dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = DrawingColor.White;
            dataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGrid.DefaultCellStyle.SelectionBackColor = DrawingColor.FromArgb(0, 200, 120);
            dataGrid.RowHeadersVisible = false;
            Controls.Add(dataGrid);
        }

        // ===== CHARGER EXCEL =====
        private void BtnChargerExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel Files|*.xlsx";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                excelFilePath = ofd.FileName;
                LoadExcel(excelFilePath);
            }
        }

        private void LoadExcel(string path)
        {
            table = new DataTable();
            using (var wb = new XLWorkbook(path))
            {
                var ws = wb.Worksheet(1);
                var range = ws.RangeUsed();
                if (range == null) { MessageBox.Show("Fichier vide !"); return; }

                int totalRows = range.RowCount();
                int totalCols = range.ColumnCount();

                for (int c = 1; c <= totalCols; c++)
                {
                    string name = ws.Cell(1, c).GetValue<string>();
                    if (string.IsNullOrEmpty(name)) name = "Col" + c;
                    table.Columns.Add(name);
                }

                for (int r = 2; r <= totalRows; r++)
                {
                    DataRow dr = table.NewRow();
                    for (int c = 1; c <= totalCols; c++)
                        dr[c - 1] = ws.Cell(r, c).GetValue<string>();
                    table.Rows.Add(dr);
                }
            }

            txtSearch.Text = "";
            dataGrid.DataSource = table;
            UpdateTitle();
        }

        // ===== AJOUTER LIGNE =====
        private void BtnAjouterLigne_Click(object sender, EventArgs e)
        {
            if (table.Columns.Count == 0)
            {
                string[] cols = {
                    "Mat", "Sexe", "Employe(e)", "categ", "Salaire-Tx Hor.",
                    "Date de Naissance", "Situation de famille", "Nbre D'enfant",
                    "deduction", "N CIN", "N CNSS", "Date d'entree",
                    "Date Debut Contrat", "Date Fin Contrats", "FONCTION",
                    "Service", "CDC", "Categorie", "Adresse",
                    "Banque", "RIB", "Telephone", "Niveau diplomes", "Situation"
                };
                foreach (var col in cols)
                    table.Columns.Add(col);
                dataGrid.DataSource = table;
            }

            using (var form = new AjouterEmployeForm())
            {
                if (form.ShowDialog() == DialogResult.OK && form.Valeurs != null)
                {
                    DataRow dr = table.NewRow();
                    for (int i = 0; i < form.Valeurs.Length && i < table.Columns.Count; i++)
                        dr[i] = form.Valeurs[i];
                    table.Rows.Add(dr);

                    dataGrid.FirstDisplayedScrollingRowIndex = dataGrid.RowCount - 1;
                    UpdateTitle();

                    MessageBox.Show("Ligne ajoutee ! N'oubliez pas d'enregistrer Excel.",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ===== ENREGISTRER EXCEL =====
        private void BtnEnregistrerExcel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(excelFilePath))
            {
                var sfd = new SaveFileDialog();
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = "Employes.xlsx";
                sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (sfd.ShowDialog() != DialogResult.OK) return;
                excelFilePath = sfd.FileName;
            }

            using (var wb = new XLWorkbook(excelFilePath))
            {
                var ws = wb.Worksheet(1);
                for (int c = 0; c < table.Columns.Count; c++)
                    ws.Cell(1, c + 1).Value = table.Columns[c].ColumnName;
                for (int r = 0; r < table.Rows.Count; r++)
                    for (int c = 0; c < table.Columns.Count; c++)
                        ws.Cell(r + 2, c + 1).Value = table.Rows[r][c].ToString();
                wb.Save();
            }
            MessageBox.Show("Modifications enregistrees !", "Succes",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateTitle()
        {
            this.Text = $"GALVARPLAST - Dashboard  [{table.Rows.Count} ligne(s)]";
        }

        // ===== ATTESTATION =====
        private void BtnAttestation_Click(object sender, EventArgs e)
        {
            using (Form form = new Form())
            {
                form.Text = "Choisir document";
                form.Size = new DrawingSize(420, 500);
                form.StartPosition = FormStartPosition.CenterParent;
                form.BackColor = DrawingColor.FromArgb(240, 248, 255);
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;

                form.Controls.Add(new Label()
                {
                    Text = "Selectionnez le type de document :",
                    Location = new DrawingPoint(20, 15),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = DrawingColor.FromArgb(0, 100, 60)
                });

                string[] types = {
                    "Attestation de stage", "Attestation de travail",
                    "Attestation de travail et salaire", "Certificat de travail",
                    "Contrat operateur four", "Contrat operateur CDD",
                    "Fin de contrat", "Domiciliation"
                };

                int y = 50;
                var radios = new List<RadioButton>();
                foreach (var t in types)
                {
                    var rb = new RadioButton()
                    {
                        Text = t,
                        Location = new DrawingPoint(30, y),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 10)
                    };
                    radios.Add(rb);
                    form.Controls.Add(rb);
                    y += 33;
                }
                radios[0].Checked = true;

                Button btnOk = new Button()
                {
                    Text = "Continuer",
                    Location = new DrawingPoint(130, y + 15),
                    Size = new DrawingSize(140, 38),
                    BackColor = DrawingColor.FromArgb(0, 160, 100),
                    ForeColor = DrawingColor.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnOk.FlatAppearance.BorderSize = 0;

                btnOk.Click += (s, ev) => {
                    form.Hide();
                    if (radios[0].Checked) new AttestationStageForm().ShowDialog();
                    else if (radios[1].Checked) new AttestationTravailForm().ShowDialog();
                    else if (radios[2].Checked) new AttestationTravailSalaireForm().ShowDialog();
                    else if (radios[3].Checked) new CertificatTravailForm().ShowDialog();
                    else if (radios[4].Checked) new ContratCDDFourForm().ShowDialog();
                    else if (radios[5].Checked) new ContratCDDForm().ShowDialog();
                    else if (radios[6].Checked) new FinContratForm().ShowDialog();
                    else if (radios[7].Checked) new DomiciliationForm().ShowDialog();
                    form.Close();
                };

                form.Controls.Add(btnOk);
                form.ShowDialog();
            }
        }

        private void BtnEntretien_Click(object sender, EventArgs e)
            => new EntretienForm().ShowDialog();

        private void BtnListeEntretiens_Click(object sender, EventArgs e)
            => new ListeEntretiensForm().ShowDialog();
    }
}