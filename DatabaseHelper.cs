using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public class DatabaseHelper
{
    private static string _conn =
        "Server=localhost\\SQLEXPRESS;Database=GALVARPLAST;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(_conn);
    }

    // ===== HASH MOT DE PASSE =====
    public static string HashMotDePasse(string motDePasse)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(motDePasse));
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    // ===== VÉRIFIER UTILISATEUR =====
    public static bool VerifierUtilisateur(string login, string motDePasse)
    {
        string hash = HashMotDePasse(motDePasse);

        using (SqlConnection conn = GetConnection())
        {
            conn.Open();
            string query = @"SELECT COUNT(1) 
                             FROM dbo.Utilisateurs 
                             WHERE Login = @login 
                               AND MotDePasse = @hash 
                               AND Actif = 1";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", hash);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}