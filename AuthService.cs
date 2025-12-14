using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace IshtarGames
{
    public class AuthService
    {
      
        private const int MAX_ATTEMPTS = 3;
        private const int BLOCK_TIME_SECONDS = 15;

        
        public LoginResult Login(string username, string password)
        {
            var result = new LoginResult();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    
                    string userQuery = @"
                        SELECT UserID, Username, Password, IsBlocked, BlockedUntil, FailedAttempts 
                        FROM Users 
                        WHERE Username = @username";

                    using (var cmd = new MySqlCommand(userQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        
                        using (var reader = cmd.ExecuteReader())
                        {
                          
                            if (!reader.HasRows)
                            {
                                result.Success = false;
                                result.Message = "❌ Usuario no encontrado";
                                return result;
                            }

                            
                            reader.Read();

                            
                            int userId = reader.GetInt32("UserID");
                            string dbUsername = reader.GetString("Username");
                            string dbPassword = reader.GetString("Password");
                            bool isBlocked = reader.GetBoolean("IsBlocked");
                            int failedAttempts = reader.GetInt32("FailedAttempts");

                            
                            DateTime? blockedUntil = null;
                            if (!reader.IsDBNull(reader.GetOrdinal("BlockedUntil")))
                            {
                                blockedUntil = reader.GetDateTime("BlockedUntil");
                            }

                           
                            reader.Close();

                            // verificar bloqueado
                            if (isBlocked && blockedUntil.HasValue)
                            {
                                if (DateTime.Now < blockedUntil.Value)
                                {
                                    TimeSpan remaining = blockedUntil.Value - DateTime.Now;
                                    result.Success = false;
                                    result.Message = $"⏳ Usuario bloqueado. Espere {remaining.Seconds} segundos";
                                    return result;
                                }
                                else
                                {
                                    // Desbloquear si el tiempo ya pasó
                                    UnblockUser(username, conn);
                                    isBlocked = false;
                                    failedAttempts = 0;
                                }
                            }

                           
                            if (dbPassword == password)
                            {
                               
                                result.Success = true;
                                result.Message = "✅ Login exitoso!";
                                result.UserID = userId;
                                result.Username = dbUsername;

                                
                                ResetFailedAttempts(username, conn);
                            }
                            else
                            {
                                
                                result.Success = false;

                                
                                failedAttempts++;
                                IncrementFailedAttempts(username, conn);

                                result.Message = $"❌ Contraseña incorrecta. Intentos: {failedAttempts}/{MAX_ATTEMPTS}";

                               
                                if (failedAttempts >= MAX_ATTEMPTS)
                                {
                                    BlockUser(username, conn);
                                    result.Message = "🚫 Demasiados intentos. Bloqueado por 15 segundos.";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "⚠️ Error: " + ex.Message;
            }

            return result;
        }

        
        public LoginResult LoginV2(string username, string password)
        {
            var result = new LoginResult();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    
                    string query = @"
                        SELECT UserID, Username, Password, IsBlocked, BlockedUntil, FailedAttempts 
                        FROM Users 
                        WHERE Username = @username";

                    DataTable dt = new DataTable();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }

                    // Verificar si existe el usuario
                    if (dt.Rows.Count == 0)
                    {
                        result.Success = false;
                        result.Message = "❌ Usuario no encontrado";
                        return result;
                    }

                    // Obtener datos de la primera fila
                    DataRow row = dt.Rows[0];

                    int userId = Convert.ToInt32(row["UserID"]);
                    string dbUsername = row["Username"].ToString();
                    string dbPassword = row["Password"].ToString();
                    bool isBlocked = Convert.ToBoolean(row["IsBlocked"]);
                    int failedAttempts = Convert.ToInt32(row["FailedAttempts"]);

                    
                    DateTime? blockedUntil = null;
                    if (row["BlockedUntil"] != DBNull.Value)
                    {
                        blockedUntil = Convert.ToDateTime(row["BlockedUntil"]);
                    }

                    // 2. Verificar bloqueo
                    if (isBlocked && blockedUntil.HasValue)
                    {
                        if (DateTime.Now < blockedUntil.Value)
                        {
                            TimeSpan remaining = blockedUntil.Value - DateTime.Now;
                            result.Success = false;
                            result.Message = $"⏳ Usuario bloqueado. Espere {remaining.Seconds} segundos";
                            return result;
                        }
                        else
                        {
                            // Desbloquear
                            UnblockUser(username, conn);
                            isBlocked = false;
                            failedAttempts = 0;
                        }
                    }

                    // 3. Verificar contraseña
                    if (dbPassword == password)
                    {
                        
                        result.Success = true;
                        result.Message = "✅ Login exitoso!";
                        result.UserID = userId;
                        result.Username = dbUsername;

                        ResetFailedAttempts(username, conn);
                    }
                    else
                    {
                        
                        result.Success = false;

                        failedAttempts++;
                        IncrementFailedAttempts(username, conn);

                        result.Message = $"❌ Contraseña incorrecta. Intentos: {failedAttempts}/{MAX_ATTEMPTS}";

                        if (failedAttempts >= MAX_ATTEMPTS)
                        {
                            BlockUser(username, conn);
                            result.Message = "🚫 Demasiados intentos. Bloqueado por 15 segundos.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "⚠️ Error: " + ex.Message;
            }

            return result;
        }

     
        private void UnblockUser(string username, MySqlConnection conn)
        {
            string query = @"
                UPDATE Users 
                SET IsBlocked = false, 
                    BlockedUntil = NULL,
                    FailedAttempts = 0 
                WHERE Username = @username";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.ExecuteNonQuery();
            }
        }

        private void ResetFailedAttempts(string username, MySqlConnection conn)
        {
            string query = "UPDATE Users SET FailedAttempts = 0 WHERE Username = @username";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.ExecuteNonQuery();
            }
        }

        private void IncrementFailedAttempts(string username, MySqlConnection conn)
        {
            string query = @"
                UPDATE Users 
                SET FailedAttempts = FailedAttempts + 1 
                WHERE Username = @username";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.ExecuteNonQuery();
            }
        }

        private int GetFailedAttempts(string username, MySqlConnection conn)
        {
            string query = "SELECT FailedAttempts FROM Users WHERE Username = @username";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                var result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }

                return 0;
            }
        }

        private void BlockUser(string username, MySqlConnection conn)
        {
            DateTime blockUntil = DateTime.Now.AddSeconds(BLOCK_TIME_SECONDS);

            string query = @"
                UPDATE Users 
                SET IsBlocked = true, 
                    BlockedUntil = @blockUntil
                WHERE Username = @username";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@blockUntil", blockUntil);
                cmd.ExecuteNonQuery();
            }
        }

        
        public bool RegistrarUsuario(string username, string password)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Verificar si el usuario ya existe
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                    using (var cmdCheck = new MySqlCommand(checkQuery, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@username", username);
                        int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (existe > 0)
                        {
                            return false; // Usuario ya existe
                        }
                    }

                   
                    string insertQuery = @"
                        INSERT INTO Users (Username, Password, IsBlocked, FailedAttempts, CreatedAt) 
                        VALUES (@username, @password, false, 0, NOW())";

                    using (var cmdInsert = new MySqlCommand(insertQuery, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@username", username);
                        cmdInsert.Parameters.AddWithValue("@password", password);

                        int rows = cmdInsert.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error registrando usuario: {ex.Message}");
                return false;
            }
        }
    }
}