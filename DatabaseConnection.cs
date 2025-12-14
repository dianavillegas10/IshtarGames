using MySql.Data.MySqlClient;
using System;

namespace IshtarGames
{
    public class DatabaseConnection
    {
        
        private static string connectionString =
            "server=localhost;" +
            "database=ishtargamesdb;" +  
            "uid=root;" +                
            "password=;" +
            "port=3306;";

        

        public static MySqlConnection GetConnection()
        {
            try
            {
                return new MySqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear conexión MySQL: {ex.Message}\n" +
                                   $"Cadena usada: {connectionString}");
            }
        }

        public static bool TestConnection()
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    return true;
                }
                catch (Exception ex)
                {
                  
                    Console.WriteLine($"Error MySQL: {ex.Message}");
                    return false;
                }
            }
        }

        
        public static string TestConnectionDetailed()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();

                    
                    using (var cmd = new MySqlCommand("SELECT VERSION()", conn))
                    {
                        string version = cmd.ExecuteScalar().ToString();
                        return $"✅ CONEXIÓN EXITOSA\nVersión MySQL: {version}";
                    }
                }
            }
            catch (MySqlException mysqlEx)
            {
                return $"❌ ERROR MySQL (Código: {mysqlEx.Number}): {mysqlEx.Message}";
            }
            catch (Exception ex)
            {
                return $"❌ ERROR: {ex.Message}";
            }
        }
    }
}