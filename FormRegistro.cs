using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace IshtarGames
{
    public class FormRegistro : Form
    {
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private TextBox txtConfirmar;
        private Button btnRegistrar;
        private Button btnCancelar;
        private Label lblMensaje;

        public FormRegistro()
        {
            SetupForm();
            CreateControls();
            SetupEvents();
        }

        
        private void SetupForm()
        {
            this.Text = "📝 Registro de Usuario - Ishtar Games";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 45);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void CreateControls()
        {
            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "CREAR NUEVA CUENTA";
            lblTitulo.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Cyan;
            lblTitulo.Location = new Point(50, 20);
            lblTitulo.Size = new Size(400, 40);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitulo);

            // Campo: Usuario
            Label lblUsuario = new Label();
            lblUsuario.Text = "Nombre de usuario:";
            lblUsuario.Font = new Font("Arial", 11, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(50, 80);
            lblUsuario.Size = new Size(200, 25);
            this.Controls.Add(lblUsuario);

            txtUsuario = new TextBox();
            txtUsuario.Location = new Point(50, 110);
            txtUsuario.Size = new Size(400, 30);
            txtUsuario.Font = new Font("Arial", 11);
            txtUsuario.BackColor = Color.FromArgb(50, 50, 70);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtUsuario);

            // Campo: Contraseña
            Label lblPassword = new Label();
            lblPassword.Text = "Contraseña:";
            lblPassword.Font = new Font("Arial", 11, FontStyle.Bold);
            lblPassword.ForeColor = Color.White;
            lblPassword.Location = new Point(50, 150);
            lblPassword.Size = new Size(200, 25);
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(50, 180);
            txtPassword.Size = new Size(400, 30);
            txtPassword.Font = new Font("Arial", 11);
            txtPassword.BackColor = Color.FromArgb(50, 50, 70);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '•';
            this.Controls.Add(txtPassword);

            // Campo: Confirmar Contraseña
            Label lblConfirmar = new Label();
            lblConfirmar.Text = "Confirmar contraseña:";
            lblConfirmar.Font = new Font("Arial", 11, FontStyle.Bold);
            lblConfirmar.ForeColor = Color.White;
            lblConfirmar.Location = new Point(50, 220);
            lblConfirmar.Size = new Size(200, 25);
            this.Controls.Add(lblConfirmar);

            txtConfirmar = new TextBox();
            txtConfirmar.Location = new Point(50, 250);
            txtConfirmar.Size = new Size(400, 30);
            txtConfirmar.Font = new Font("Arial", 11);
            txtConfirmar.BackColor = Color.FromArgb(50, 50, 70);
            txtConfirmar.ForeColor = Color.White;
            txtConfirmar.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmar.PasswordChar = '•';
            this.Controls.Add(txtConfirmar);

            // Botón Registrar
            btnRegistrar = new Button();
            btnRegistrar.Text = "✅ REGISTRAR CUENTA";
            btnRegistrar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnRegistrar.BackColor = Color.FromArgb(0, 150, 0);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(50, 300);
            btnRegistrar.Size = new Size(400, 45);
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnRegistrar);

            // Botón Cancelar
            btnCancelar = new Button();
            btnCancelar.Text = "❌ CANCELAR";
            btnCancelar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnCancelar.BackColor = Color.FromArgb(150, 0, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(50, 360);
            btnCancelar.Size = new Size(400, 40);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnCancelar);

            // Label para mensajes
            lblMensaje = new Label();
            lblMensaje.Text = "";
            lblMensaje.Font = new Font("Arial", 9, FontStyle.Italic);
            lblMensaje.ForeColor = Color.Yellow;
            lblMensaje.Location = new Point(50, 410);
            lblMensaje.Size = new Size(400, 25);
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblMensaje);

            // Efectos hover
            btnRegistrar.MouseEnter += (s, e) => btnRegistrar.BackColor = Color.FromArgb(0, 180, 0);
            btnRegistrar.MouseLeave += (s, e) => btnRegistrar.BackColor = Color.FromArgb(0, 150, 0);

            btnCancelar.MouseEnter += (s, e) => btnCancelar.BackColor = Color.FromArgb(180, 0, 0);
            btnCancelar.MouseLeave += (s, e) => btnCancelar.BackColor = Color.FromArgb(150, 0, 0);
        }

        private void SetupEvents()
        {
            btnRegistrar.Click += BtnRegistrar_Click;
            btnCancelar.Click += (s, e) => this.Close();

            
            txtConfirmar.KeyPress += (sender, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    BtnRegistrar_Click(sender, e);
                    e.Handled = true;
                }
            };
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;
            string confirmar = txtConfirmar.Text;


            // Validoar los campos
            if (string.IsNullOrEmpty(usuario))
            {
                MostrarMensaje("⚠️ Ingrese un nombre de usuario", Color.Orange);
                txtUsuario.Focus();
                return;
            }

            if (usuario.Length < 3)
            {
                MostrarMensaje("⚠️ El usuario debe tener al menos 3 caracteres", Color.Orange);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MostrarMensaje("⚠️ Ingrese una contraseña", Color.Orange);
                txtPassword.Focus();
                return;
            }

            if (password.Length < 6)
            {
                MostrarMensaje("⚠️ La contraseña debe tener al menos 6 caracteres", Color.Orange);
                txtPassword.Focus();
                return;
            }

            if (password != confirmar)
            {
                MostrarMensaje("⚠️ Las contraseñas no coinciden", Color.Orange);
                txtConfirmar.Text = "";
                txtConfirmar.Focus();
                return;
            }

            // Intentar registrar en la base de datos
            MostrarMensaje("🔍 Registrando usuario...", Color.Yellow);
            Application.DoEvents();

            try
            {
                bool registrado = RegistrarUsuarioEnBD(usuario, password);

                if (registrado)
                {
                    MostrarMensaje("✅ Usuario registrado exitosamente!", Color.LightGreen);

                   
                    Timer timer = new Timer();
                    timer.Interval = 1500;
                    timer.Tick += (s, ev) =>
                    {
                        timer.Stop();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    };
                    timer.Start();
                }
                else
                {
                    MostrarMensaje("❌ El nombre de usuario ya existe", Color.Red);
                    txtUsuario.Focus();
                    txtUsuario.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"💥 Error: {ex.Message}", Color.Red);
            }
        }

        private bool RegistrarUsuarioEnBD(string usuario, string password)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                // 1. Verificar si el usuario ya existe si no funciona me mato
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                using (var cmdCheck = new MySqlCommand(checkQuery, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@username", usuario);
                    int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                    if (existe > 0)
                    {
                        return false; // lanza si el usuario ya existe
                    }
                }

                
                string insertQuery = @"
                    INSERT INTO Users (Username, Password, IsBlocked, FailedAttempts, CreatedAt) 
                    VALUES (@username, @password, false, 0, NOW())";

                using (var cmdInsert = new MySqlCommand(insertQuery, conn))
                {
                    cmdInsert.Parameters.AddWithValue("@username", usuario);
                    cmdInsert.Parameters.AddWithValue("@password", password);

                    int rows = cmdInsert.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        private void MostrarMensaje(string mensaje, Color color)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = color;
        }
    }
}