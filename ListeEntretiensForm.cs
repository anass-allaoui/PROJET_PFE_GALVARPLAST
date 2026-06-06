using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GALVARPLAST
{
    public class ListeEntretiensForm : Form
    {
        private DataGridView grid = new DataGridView();
        private DataTable tableComplete = new DataTable();
        private TextBox txtSearch = new TextBox();
        private Button btnSearch = new Button();
        private Button btnDelete = new Button();

        private readonly EntretienRepository _repo = new EntretienRepository();

        public ListeEntretiensForm()
        {
            this.Text = "Liste des Entretiens";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblSearch = new Label()
            {
                Text = "Rechercher (Nom) :",
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtSearch.Location = new Point(180, 18);
            txtSearch.Width = 250;

            btnSearch.Text = "Rechercher";
            btnSearch.Location = new Point(450, 15);
            btnSearch.Size = new Size(120, 30);
            btnSearch.BackColor = Color.Black;
            btnSearch.ForeColor = Color.White;
            btnSearch.Click += (s, e) => LoadData(txtSearch.Text.Trim());

            btnDelete.Text = "Supprimer";
            btnDelete.Location = new Point(590, 15);
            btnDelete.Size = new Size(120, 30);
            btnDelete.BackColor = Color.FromArgb(180, 40, 40);
            btnDelete.ForeColor = Color.White;
            btnDelete.Click += BtnDelete_Click;

            grid.Location = new Point(20, 60);
            grid.Size = new Size(840, 380);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 80);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(grid);

            LoadData();
        }

        private void LoadData(string filtre = "")
        {
            tableComplete = new DataTable();
            tableComplete.Columns.Add("Id");
            tableComplete.Columns.Add("Nom");
            tableComplete.Columns.Add("Prenom");
            tableComplete.Columns.Add("Date");
            tableComplete.Columns.Add("Resultat");
            tableComplete.Columns.Add("Commentaire");

            // ── Plus de JOIN - lecture directe depuis Entretiens ──
            var list = string.IsNullOrEmpty(filtre)
                ? _repo.GetAll()
                : _repo.Search(filtre);

            foreach (var e in list)
            {
                tableComplete.Rows.Add(
                    e.Id,
                    e.Nom,
                    e.Prenom,
                    e.DateEntretien.ToShortDateString(),
                    e.Resultat,
                    e.Commentaire
                );
            }

            grid.DataSource = tableComplete;

            // Masquer colonne Id
            if (grid.Columns["Id"] != null)
                grid.Columns["Id"].Visible = false;
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectionnez un entretien a supprimer.",
                    "Aucune selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = grid.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["Id"].Value);
            string nom = row.Cells["Nom"].Value?.ToString();

            if (MessageBox.Show($"Supprimer l'entretien de {nom} ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _repo.Delete(id);
                LoadData(txtSearch.Text.Trim());
                MessageBox.Show("Entretien supprime.", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}