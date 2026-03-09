using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace dsHairSystem.Database
{
    public static class DatabaseConnection
    {
        private static string caminhoDb =
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dsHairSystem.db");

        private static string connectionString =
            $"Data Source={caminhoDb};Mode=ReadWrite;";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static bool TestarConexao()
        {

            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("Deu certo");
                    MessageBox.Show(DatabaseConnection.localBanco());
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro SQLite");
                return false;
            }
        }

        public static bool ValidarLogin(string email, string senha)
        {
            //TestarConexao();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT 1 
                FROM usuarios 
                WHERE email = @email AND senha = @senha
                LIMIT 1;
            ";

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@senha", senha);

                        var result = cmd.ExecuteScalar();
                        return result != null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro Login");
                return false;
            }
        }

       public static string localBanco()
        {
            return caminhoDb;
        }

    }
}
