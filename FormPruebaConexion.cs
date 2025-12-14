using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace IshtarGames
{
    public class FormPruebaConexion : Form
    {
        public FormPruebaConexion()
        {
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Prueba de Conexión MySQL";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 40);

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "🔧 CONFIGURACIÓN DE CONEXIÓN MYSQL";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Cyan;
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Size = new Size(460, 40);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitulo);

            // Botón Probar Conexión
            Button btnProbar = new Button();
            btnProbar.Text = "🔍 PROBAR CONEXIÓN ACTUAL";
            btnProbar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnProbar.BackColor = Color.FromArgb(0, 100, 200);
            btnProbar.ForeColor = Color.White;
            btnProbar.Location = new Point(50, 80);
            btnProbar.Size = new Size(400, 50);
            btnProbar.Click += (s, e) => ProbarConexion();
            this.Controls.Add(btnProbar);

            // Botón Crear Base de Datos
            Button btnCrearDB = new Button();
            btnCrearDB.Text = "🗄️ CREAR BASE DE DATOS";
            btnCrearDB.Font = new Font("Arial", 12, FontStyle.Bold);
            btnCrearDB.BackColor = Color.FromArgb(0, 150, 0);
            btnCrearDB.ForeColor = Color.White;
            btnCrearDB.Location = new Point(50, 150);
            btnCrearDB.Size = new Size(400, 50);
            btnCrearDB.Click += (s, e) => CrearBaseDatos();
            this.Controls.Add(btnCrearDB);

            // Botón Continuar sin BD
            Button btnContinuar = new Button();
            btnContinuar.Text = "🎮 CONTINUAR EN MODO DEMO";
            btnContinuar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnContinuar.BackColor = Color.FromArgb(150, 0, 0);
            btnContinuar.ForeColor = Color.White;
            btnContinuar.Location = new Point(50, 220);
            btnContinuar.Size = new Size(400, 50);
            btnContinuar.Click += (s, e) =>
            {
                this.Hide();
                new FormLogin().ShowDialog();
                this.Close();
            };
            this.Controls.Add(btnContinuar);

            // Área de resultados
            TextBox txtResultado = new TextBox();
            txtResultado.Multiline = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Location = new Point(50, 290);
            txtResultado.Size = new Size(400, 80);
            txtResultado.BackColor = Color.Black;
            txtResultado.ForeColor = Color.White;
            txtResultado.Font = new Font("Consolas", 9);
            txtResultado.ReadOnly = true;
            txtResultado.Name = "txtResultado";
            this.Controls.Add(txtResultado);
        }

        private void ProbarConexion()
        {
            var txtResultado = this.Controls["txtResultado"] as TextBox;
            txtResultado.Text = "Probando conexión...\n";
            Application.DoEvents();

            bool exito = DatabaseConnection.TestConnection();
            txtResultado.Text += exito
                ? "✅ Conexión exitosa."
                : "❌ No se pudo conectar a la base de datos.";
        }

        private void CrearBaseDatos()
        {
            var txtResultado = this.Controls["txtResultado"] as TextBox;

            try
            {
                using (var conn = new MySqlConnection(
                    "Server=localhost;Uid=root;Pwd=;Port=3306;"))
                {
                    conn.Open();

                    // Crear base de datos
                    string[] queries = {
                        "CREATE DATABASE IF NOT EXISTS IshtarGamesDB;",
                        "USE IshtarGamesDB;",
                        @"CREATE TABLE IF NOT EXISTS Users (
                            UserID INT PRIMARY KEY AUTO_INCREMENT,
                            Username VARCHAR(50) UNIQUE NOT NULL,
                            Password VARCHAR(100) NOT NULL,
                            IsBlocked BOOLEAN DEFAULT FALSE,
                            BlockedUntil DATETIME NULL,
                            FailedAttempts INT DEFAULT 0,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        );",
                        @"INSERT IGNORE INTO Users (Username, Password) VALUES 
                          ('admin', 'admin123'),
                          ('usuario', 'clave123'),
                          ('gamer', 'juegos2024');"
                    };

                    txtResultado.Text = "Creando base de datos...\n";

                    foreach (var query in queries)
                    {
                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        txtResultado.Text += "✓ Comando ejecutado\n";
                    }

                    txtResultado.Text += "\n✅ BASE DE DATOS CREADA EXITOSAMENTE";
                }
            }
            catch (Exception ex)
            {
                txtResultado.Text += $"\n❌ ERROR: {ex.Message}";
            }
        }
    }
}