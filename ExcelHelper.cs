using ClosedXML.Excel;
using System;
using System.Collections.Generic;

namespace GALVARPLAST
{
    public class ExcelHelper
    {
        public static void Export(List<Entretien> data, string path)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Entretiens");

                // En-tetes
                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Nom";
                ws.Cell(1, 3).Value = "Prenom";
                ws.Cell(1, 4).Value = "Date";
                ws.Cell(1, 5).Value = "Resultat";
                ws.Cell(1, 6).Value = "Commentaire";

                // Style en-tetes
                var header = ws.Range("A1:F1");
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.FromArgb(0, 120, 80);
                header.Style.Font.FontColor = XLColor.White;

                // Donnees
                int row = 2;
                foreach (var e in data)
                {
                    ws.Cell(row, 1).Value = e.Id;
                    ws.Cell(row, 2).Value = e.Nom;
                    ws.Cell(row, 3).Value = e.Prenom;
                    ws.Cell(row, 4).Value = e.DateEntretien.ToString("dd/MM/yyyy");
                    ws.Cell(row, 5).Value = e.Resultat;
                    ws.Cell(row, 6).Value = e.Commentaire;

                    // Couleur selon resultat
                    var cell = ws.Cell(row, 5);
                    if (e.Resultat == "Accepte")
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(198, 239, 206);
                    else if (e.Resultat == "Refuse")
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 199, 206);

                    row++;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(path);
            }
        }
    }
}