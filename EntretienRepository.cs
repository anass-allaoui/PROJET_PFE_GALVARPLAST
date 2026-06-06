using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace GALVARPLAST
{
    public class Entretien
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateEntretien { get; set; }
        public string Resultat { get; set; }
        public string Commentaire { get; set; }
    }

    public class EntretienRepository
    {
        // ── Tous les entretiens ──
        public List<Entretien> GetAll()
        {
            var list = new List<Entretien>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT * FROM Entretiens ORDER BY DateEntretien DESC", conn);
                var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(Map(r));
            }
            return list;
        }

        // ── Recherche par nom/prenom ──
        public List<Entretien> Search(string filtre)
        {
            var list = new List<Entretien>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT * FROM Entretiens
                    WHERE Nom LIKE @f OR Prenom LIKE @f
                    ORDER BY DateEntretien DESC", conn);
                cmd.Parameters.AddWithValue("@f", "%" + filtre + "%");
                var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(Map(r));
            }
            return list;
        }

        // ── Inserer ──
        public void Insert(Entretien e)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO Entretiens (Nom, Prenom, DateEntretien, Resultat, Commentaire)
                    VALUES (@nom, @prenom, @date, @res, @comment)", conn);
                cmd.Parameters.AddWithValue("@nom", e.Nom);
                cmd.Parameters.AddWithValue("@prenom", e.Prenom);
                cmd.Parameters.AddWithValue("@date", e.DateEntretien);
                cmd.Parameters.AddWithValue("@res", e.Resultat);
                cmd.Parameters.AddWithValue("@comment", e.Commentaire ?? "");
                cmd.ExecuteNonQuery();
            }
        }
         
        // ── Supprimer ──
        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "DELETE FROM Entretiens WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ── Mapper ──
        private Entretien Map(SqlDataReader r) => new Entretien
        {
            Id = (int)r["Id"],
            Nom = r["Nom"].ToString(),
            Prenom = r["Prenom"].ToString(),
            DateEntretien = Convert.ToDateTime(r["DateEntretien"]),
            Resultat = r["Resultat"].ToString(),
            Commentaire = r["Commentaire"].ToString()
        };
    }
}