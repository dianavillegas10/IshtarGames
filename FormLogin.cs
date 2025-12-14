using System;
using System.Drawing;
using System.Windows.Forms;

namespace IshtarGames
{
    public class FormLogin : Form
    {
        
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnNuevoUsuario;
        private Button btnSalir;
        private Label lblMensaje;
        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblPassword;
        private PictureBox picLogo;

        private AuthService authService;

        
        public FormLogin()
        {
            authService = new AuthService();
            InitializeForm();
            CreateControls();
            SetupEvents();
        }

        // configuracion del form base
        private void InitializeForm()
        {
            this.Text = "🎮 Ishtar Games - Portal de Videojuegos";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 35); // Fondo oscuro estilo gamer
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;


            LoadCustomIcon();

            // lo centramos en pantalla
            this.CenterToScreen();
        }

        private void LoadCustomIcon()
        {
            try
            {
                // intentar cargar el icon
                string[] possibleIconPaths = {
            "ishtar.ico",
            "logo.ico",
            @"Resources\ishtar.ico",
            @"..\..\ishtar.ico",
            @"C:\Users\TuUsuario\Desktop\ishtar.ico"  // Ruta específica
        };

                foreach (string path in possibleIconPaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        this.Icon = new Icon(path);
                        Console.WriteLine($"✅ Icono cargado: {path}");
                        return;
                    }
                }

                
                this.Icon = SystemIcons.Application;
                Console.WriteLine("⚠️ Usando icono por defecto (ishtar.ico no encontrado)");
            }
            catch (Exception ex)
            {
                this.Icon = SystemIcons.Application;
                Console.WriteLine($"❌ Error cargando icono: {ex.Message}");
            }
        }

        // controle visuales
        private void CreateControls()
        {
          
            lblTitulo = new Label();
            lblTitulo.Text = "🎮 ISHTAR GAMES PORTAL 🎮";
            lblTitulo.Font = new Font("Arial", 22, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Cyan;
            lblTitulo.Location = new Point(50, 30);
            lblTitulo.Size = new Size(400, 40);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitulo);

            
            picLogo = new PictureBox();
            picLogo.Location = new Point(175, 90);
            picLogo.Size = new Size(150, 150);
            picLogo.BackColor = Color.FromArgb(40, 40, 60);
            picLogo.BorderStyle = BorderStyle.FixedSingle;

            
            picLogo.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                
                g.FillEllipse(new SolidBrush(Color.DarkCyan), 30, 30, 90, 90);

                
                Font logoFont = new Font("Arial", 32, FontStyle.Bold);
                g.DrawString("IG", logoFont, Brushes.White, 45, 50);
            };

            this.Controls.Add(picLogo);

            
            lblUsuario = new Label();
            lblUsuario.Text = "Usuario:";
            lblUsuario.Font = new Font("Arial", 11, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(100, 260);
            lblUsuario.Size = new Size(100, 25);
            this.Controls.Add(lblUsuario);

            
            txtUsuario = new TextBox();
            txtUsuario.Location = new Point(100, 285);
            txtUsuario.Size = new Size(300, 30);
            txtUsuario.Font = new Font("Arial", 11);
            txtUsuario.BackColor = Color.FromArgb(50, 50, 70);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.TabIndex = 0; // Primero en el tab order
            this.Controls.Add(txtUsuario);

            lblPassword = new Label();
            lblPassword.Text = "Contraseña:";
            lblPassword.Font = new Font("Arial", 11, FontStyle.Bold);
            lblPassword.ForeColor = Color.White;
            lblPassword.Location = new Point(100, 325);
            lblPassword.Size = new Size(100, 25);
            this.Controls.Add(lblPassword);

            
            txtPassword = new TextBox();
            txtPassword.Location = new Point(100, 350);
            txtPassword.Size = new Size(300, 30);
            txtPassword.Font = new Font("Arial", 11);
            txtPassword.BackColor = Color.FromArgb(50, 50, 70);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '•'; // Carácter más bonito que '*'
            txtPassword.TabIndex = 1; // Segundo en el tab order
            this.Controls.Add(txtPassword);

            
            btnLogin = new Button();
            btnLogin.Text = "🎮 INICIAR SESIÓN";
            btnLogin.Font = new Font("Arial", 12, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(0, 100, 200); // Azul gamer
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(100, 400);
            btnLogin.Size = new Size(300, 45);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.TabIndex = 2; // Tercero en el tab order
            this.Controls.Add(btnLogin);

            
            btnNuevoUsuario = new Button();
            btnNuevoUsuario.Text = "➕ NUEVO USUARIO";
            btnNuevoUsuario.Font = new Font("Arial", 10, FontStyle.Bold);
            btnNuevoUsuario.BackColor = Color.FromArgb(0, 150, 0); // Verde
            btnNuevoUsuario.ForeColor = Color.White;
            btnNuevoUsuario.Location = new Point(100, 460);
            btnNuevoUsuario.Size = new Size(145, 35);
            btnNuevoUsuario.FlatStyle = FlatStyle.Flat;
            btnNuevoUsuario.FlatAppearance.BorderSize = 0;
            btnNuevoUsuario.Cursor = Cursors.Hand;
            btnNuevoUsuario.TabIndex = 3;
            this.Controls.Add(btnNuevoUsuario);

            
            btnSalir = new Button();
            btnSalir.Text = "❌ SALIR";
            btnSalir.Font = new Font("Arial", 10, FontStyle.Bold);
            btnSalir.BackColor = Color.FromArgb(200, 0, 0); // Rojo
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(255, 460);
            btnSalir.Size = new Size(145, 35);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.TabIndex = 4;
            this.Controls.Add(btnSalir);

            
            lblMensaje = new Label();
            lblMensaje.Text = "Ingrese sus credenciales";
            lblMensaje.Font = new Font("Arial", 9, FontStyle.Italic);
            lblMensaje.ForeColor = Color.Yellow;
            lblMensaje.Location = new Point(100, 505);
            lblMensaje.Size = new Size(300, 20);
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblMensaje);

            
            AddHoverEffects();
        } //no le he metido la foto ni nada porque no me daba tiempo a meterme con la parte visual (comencé de 0), para la siguiente práctica estará bonito!!! 

        // Le añadimos los hovers a los botones
        private void AddHoverEffects()
        {
            // login
            btnLogin.MouseEnter += (sender, e) =>
                btnLogin.BackColor = Color.FromArgb(0, 120, 220);
            btnLogin.MouseLeave += (sender, e) =>
                btnLogin.BackColor = Color.FromArgb(0, 100, 200);

            // usuario nuevoi
            btnNuevoUsuario.MouseEnter += (sender, e) =>
                btnNuevoUsuario.BackColor = Color.FromArgb(0, 170, 0);
            btnNuevoUsuario.MouseLeave += (sender, e) =>
                btnNuevoUsuario.BackColor = Color.FromArgb(0, 150, 0);

            // salir
            btnSalir.MouseEnter += (sender, e) =>
                btnSalir.BackColor = Color.FromArgb(220, 0, 0);
            btnSalir.MouseLeave += (sender, e) =>
                btnSalir.BackColor = Color.FromArgb(200, 0, 0);
        }

        // Configurar eventos 
        private void SetupEvents()
        {
           
            btnLogin.Click += BtnLogin_Click;

        
            btnNuevoUsuario.Click += BtnNuevoUsuario_Click;

            btnSalir.Click += BtnSalir_Click;

            
            txtPassword.KeyPress += TxtPassword_KeyPress;

           
            this.Load += FormLogin_Load;
        }

        
        private void FormLogin_Load(object sender, EventArgs e)
        {
            
            txtUsuario.Focus();

            
            lblMensaje.Text = "Bienvenido al portal Ishtar Games";
            lblMensaje.ForeColor = Color.LightCyan;
        }

        
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            ProcesarLogin();
        }

        
        private void ProcesarLogin()
        {
            
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            
            if (string.IsNullOrEmpty(usuario))
            {
                MostrarError("⚠️ Ingrese un nombre de usuario", txtUsuario);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MostrarError("⚠️ Ingrese una contraseña", txtPassword);
                return;
            }

            
            lblMensaje.Text = "🔍 Verificando credenciales...";
            lblMensaje.ForeColor = Color.Yellow;

            
            Application.DoEvents();

            try
            {
                
                LoginResult resultado = authService.LoginV2(usuario, password);

                if (resultado.Success)
                {
                    
                    MostrarExito("✅ " + resultado.Message);

                    
                    EfectoLoginExitoso();

                    
                    Timer timer = new Timer();
                    timer.Interval = 1500;
                    timer.Tick += (s, ev) =>
                    {
                        timer.Stop();
                        AbrirPortalPrincipal(resultado.Username);
                    };
                    timer.Start();
                }
                else
                {
                   
                    MostrarError(resultado.Message, txtPassword);

                   
                    EfectoLoginFallido();

                    
                    txtPassword.Text = "";
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MostrarError("💥 Error: " + ex.Message, null);
            }
        }

        
        private void BtnNuevoUsuario_Click(object sender, EventArgs e)
        {
           
            MostrarMensaje("👤 Abriendo registro de usuario...", Color.Yellow);

            
            FormRegistro registro = new FormRegistro();

            
            if (registro.ShowDialog() == DialogResult.OK)
            {
                
                MostrarMensaje("✅ Usuario registrado exitosamente. Ahora puede iniciar sesión.", Color.LightGreen);

               
                txtUsuario.Text = "";
                txtPassword.Text = "";
                txtUsuario.Focus();
            }

            
            txtUsuario.Focus();
        }

        
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea salir del portal Ishtar Games?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2); // No por defecto

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        
        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                ProcesarLogin();
                e.Handled = true; 
            }
        }

        
        private void MostrarExito(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.LightGreen;
        }

        
        private void MostrarError(string mensaje, Control controlConError)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.Red;

            if (controlConError != null)
            {
              
                Color originalColor = controlConError.BackColor;
                controlConError.BackColor = Color.FromArgb(80, 0, 0);

                Timer timer = new Timer();
                timer.Interval = 500; 
                timer.Tick += (s, e) =>
                {
                    controlConError.BackColor = originalColor;
                    timer.Stop();
                };
                timer.Start();
            }
        }

        
        private void MostrarMensaje(string mensaje, Color color)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = color;
        }

        
        private void EfectoLoginExitoso()
        {
            
            Color originalColor = btnLogin.BackColor;
            btnLogin.BackColor = Color.FromArgb(0, 150, 0);
            btnLogin.Text = "✅ ACCESO CONCEDIDO";

            
            Timer timer = new Timer();
            timer.Interval = 1500;
            timer.Tick += (s, e) =>
            {
                btnLogin.BackColor = originalColor;
                btnLogin.Text = "🎮 INICIAR SESIÓN";
                timer.Stop();
            };
            timer.Start();
        }

        
        private void EfectoLoginFallido()
        {
           
            Point originalLocation = this.Location;
            Random rnd = new Random();

            Timer vibracionTimer = new Timer();
            vibracionTimer.Interval = 30;
            int vibraciones = 0;

            vibracionTimer.Tick += (s, e) =>
            {
                if (vibraciones < 10)
                {
                    int offsetX = rnd.Next(-5, 5);
                    int offsetY = rnd.Next(-5, 5);
                    this.Location = new Point(
                        originalLocation.X + offsetX,
                        originalLocation.Y + offsetY
                    );
                    vibraciones++;
                }
                else
                {
                    this.Location = originalLocation;
                    vibracionTimer.Stop();
                }
            };
            vibracionTimer.Start();
        }

        
        private void AbrirPortalPrincipal(string usuario)
        {
            
            this.Hide();

            
            FormPortal portal = new FormPortal(usuario);

           
            portal.FormClosed += (s, args) =>
            {
                
                txtPassword.Text = "";
                lblMensaje.Text = "Sesión cerrada. Ingrese nuevamente.";
                lblMensaje.ForeColor = Color.Yellow;
                this.Show();
                txtUsuario.Focus();
            };

            portal.Show();
        }
    }
}