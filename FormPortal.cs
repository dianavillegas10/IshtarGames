using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IshtarGames
{
    public class FormPortal : Form
    {
        // Variables para almacenar el usuario actual
        private string usuarioActual;
        private Panel panelCentral;
        private Panel panelLateral;
        private Panel panelSuperior;
        private Label lblUsuario;

        // Lista de juegos por categoría
        private Dictionary<string, List<Juego>> juegosPorCategoria;

        // CONSTRUCTOR
        public FormPortal(string usuario)
        {
            usuarioActual = usuario;
            juegosPorCategoria = new Dictionary<string, List<Juego>>();

            // Inicializar juegos
            InicializarJuegos();

            // Configurar formulario
            SetupForm();
            CrearPanelSuperior();
            CrearPanelLateral();
            CrearPanelCentral();
            MostrarJuegosDestacados(); // Mostrar juegos por defecto
        }

       
        private void SetupForm()
        {
            this.Text = $"🎮 Ishtar Games - Portal de {usuarioActual}";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18); // Fondo negro estilo Steam
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 700);
        }

      
        private void CrearPanelSuperior()
        {
            panelSuperior = new Panel();
            panelSuperior.BackColor = Color.FromArgb(34, 34, 34);
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Size = new Size(this.ClientSize.Width, 50);
            panelSuperior.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // LOGO ISHTAR
            Label lblLogo = new Label();
            lblLogo.Text = "ISHTAR";
            lblLogo.Font = new Font("Arial", 24, FontStyle.Bold);
            lblLogo.ForeColor = Color.Cyan;
            lblLogo.Location = new Point(20, 5);
            lblLogo.Size = new Size(150, 40);
            panelSuperior.Controls.Add(lblLogo);

            // BOTÓN TIENDA
            Button btnTienda = CrearBotonMenu("🛒 TIENDA", 180, Color.FromArgb(62, 126, 180));
            btnTienda.Click += (s, e) => MostrarTienda();
            panelSuperior.Controls.Add(btnTienda);

            // BOTÓN BIBLIOTECA
            Button btnBiblioteca = CrearBotonMenu("📚 BIBLIOTECA", 280, Color.FromArgb(94, 152, 217));
            btnBiblioteca.Click += (s, e) => MostrarBiblioteca();
            panelSuperior.Controls.Add(btnBiblioteca);

            // BOTÓN COMUNIDAD
            Button btnComunidad = CrearBotonMenu("👥 COMUNIDAD", 380, Color.FromArgb(114, 137, 218));
            btnComunidad.Click += (s, e) => MostrarComunidad();
            panelSuperior.Controls.Add(btnComunidad);

            // BOTÓN SOPORTE
            Button btnSoporte = CrearBotonMenu("🆘 SOPORTE", 480, Color.FromArgb(137, 218, 137));
            btnSoporte.Click += (s, e) => MostrarSoporte();
            panelSuperior.Controls.Add(btnSoporte);

            // PANEL DEL USUARIO (derecha)
            Panel panelUsuario = new Panel();
            panelUsuario.BackColor = Color.FromArgb(45, 45, 45);
            panelUsuario.Location = new Point(950, 5);
            panelUsuario.Size = new Size(230, 40);
            panelUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Nombre de usuario
            lblUsuario = new Label();
            lblUsuario.Text = $"👤 {usuarioActual}";
            lblUsuario.Font = new Font("Arial", 10, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(10, 10);
            lblUsuario.Size = new Size(120, 20);
            panelUsuario.Controls.Add(lblUsuario);

            // Botón menú usuario
            Button btnMenuUsuario = new Button();
            btnMenuUsuario.Text = "▼";
            btnMenuUsuario.Font = new Font("Arial", 12, FontStyle.Bold);
            btnMenuUsuario.BackColor = Color.FromArgb(62, 126, 180);
            btnMenuUsuario.ForeColor = Color.White;
            btnMenuUsuario.Location = new Point(140, 5);
            btnMenuUsuario.Size = new Size(30, 30);
            btnMenuUsuario.FlatStyle = FlatStyle.Flat;
            btnMenuUsuario.FlatAppearance.BorderSize = 0;
            btnMenuUsuario.Click += MostrarMenuUsuario;
            panelUsuario.Controls.Add(btnMenuUsuario);

            panelSuperior.Controls.Add(panelUsuario);
            this.Controls.Add(panelSuperior);
        }

       
        private Button CrearBotonMenu(string texto, int x, Color color)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Location = new Point(x, 10);
            btn.Size = new Size(90, 30);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            // Efecto hover
            Color colorOriginal = btn.BackColor;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(
                Math.Min(color.R + 30, 255),
                Math.Min(color.G + 30, 255),
                Math.Min(color.B + 30, 255));
            btn.MouseLeave += (s, e) => btn.BackColor = colorOriginal;

            return btn;
        }

        
        private void CrearPanelLateral()
        {
            panelLateral = new Panel();
            panelLateral.BackColor = Color.FromArgb(27, 40, 56);
            panelLateral.Location = new Point(0, 50);
            panelLateral.Size = new Size(200, this.ClientSize.Height - 50);
            panelLateral.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            // Título del panel lateral
            Label lblMenu = new Label();
            lblMenu.Text = "MENÚ PRINCIPAL";
            lblMenu.Font = new Font("Arial", 12, FontStyle.Bold);
            lblMenu.ForeColor = Color.FromArgb(147, 184, 219);
            lblMenu.Location = new Point(10, 20);
            lblMenu.Size = new Size(180, 25);
            lblMenu.TextAlign = ContentAlignment.MiddleLeft;
            panelLateral.Controls.Add(lblMenu);

            
            int yPos = 60;

            
            Button btnMisJuegos = CrearBotonLateral("🎮 MIS JUEGOS", yPos);
            btnMisJuegos.Click += (s, e) => MostrarMisJuegos();
            panelLateral.Controls.Add(btnMisJuegos);
            yPos += 45;

            
            Button btnDestacados = CrearBotonLateral("⭐ DESTACADOS", yPos);
            btnDestacados.Click += (s, e) => MostrarJuegosDestacados();
            panelLateral.Controls.Add(btnDestacados);
            yPos += 45;

           
            Button btnConfig = CrearBotonLateral("⚙️ CONFIGURACIÓN", yPos);
            btnConfig.Click += (s, e) => MostrarConfiguracion();
            panelLateral.Controls.Add(btnConfig);
            yPos += 45;

            
            Button btnEstadisticas = CrearBotonLateral("📊 ESTADÍSTICAS", yPos);
            btnEstadisticas.Click += (s, e) => MostrarEstadisticas();
            panelLateral.Controls.Add(btnEstadisticas);
            yPos += 45;

            
            Panel separador = new Panel();
            separador.BackColor = Color.FromArgb(40, 40, 40);
            separador.Location = new Point(10, yPos);
            separador.Size = new Size(180, 2);
            panelLateral.Controls.Add(separador);
            yPos += 20;

            
            Label lblCategorias = new Label();
            lblCategorias.Text = "CATEGORÍAS";
            lblCategorias.Font = new Font("Arial", 10, FontStyle.Bold);
            lblCategorias.ForeColor = Color.FromArgb(147, 184, 219);
            lblCategorias.Location = new Point(10, yPos);
            lblCategorias.Size = new Size(180, 25);
            panelLateral.Controls.Add(lblCategorias);
            yPos += 30;

           
            string[] categorias = { "Acción", "Aventura", "RPG", "Estrategia", "Indie", "Multijugador" };

            foreach (string categoria in categorias)
            {
                Button btnCat = CrearBotonCategoria(categoria, yPos);
                btnCat.Click += (s, e) => MostrarJuegosPorCategoria(categoria);
                panelLateral.Controls.Add(btnCat);
                yPos += 35;
            }

            this.Controls.Add(panelLateral);
        }

        
        private Button CrearBotonLateral(string texto, int y)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Arial", 10, FontStyle.Regular);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 60, 80);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Location = new Point(0, y);
            btn.Size = new Size(200, 40);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

        private Button CrearBotonCategoria(string categoria, int y)
        {
            Button btn = new Button();
            btn.Text = $"  • {categoria}";
            btn.Font = new Font("Arial", 9, FontStyle.Regular);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(180, 180, 180);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 70, 90);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Location = new Point(10, y);
            btn.Size = new Size(180, 30);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

        
        private void CrearPanelCentral()
        {
            panelCentral = new Panel();
            panelCentral.BackColor = Color.FromArgb(23, 23, 23);
            panelCentral.Location = new Point(200, 50);
            panelCentral.Size = new Size(this.ClientSize.Width - 200, this.ClientSize.Height - 50);
            panelCentral.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelCentral.AutoScroll = true;

            this.Controls.Add(panelCentral);
        }

        
        private void InicializarJuegos()
        {
            
            juegosPorCategoria["Acción"] = new List<Juego>
            {
                new Juego("Doom Eternal", "idSoftware", 59.99m, 95, "Combate demoníaco intenso"),
                new Juego("Cyberpunk 2077", "CD Projekt Red", 49.99m, 78, "Futuro distópico"),
                new Juego("Call of Duty: Warzone", "Infinity Ward", 0.00m, 85, "Battle Royale gratuito"),
                new Juego("Devil May Cry 5", "Capcom", 39.99m, 88, "Estilo y acción"),
                new Juego("Halo Infinite", "343 Industries", 59.99m, 87, "Épica espacial")
            };

           
            juegosPorCategoria["Aventura"] = new List<Juego>
            {
                new Juego("The Legend of Zelda: Tears", "Nintendo", 59.99m, 96, "Exploración épica"),
                new Juego("God of War: Ragnarok", "Santa Monica", 69.99m, 94, "Mitología nórdica"),
                new Juego("Uncharted 4", "Naughty Dog", 39.99m, 93, "Aventura cinematográfica"),
                new Juego("Hollow Knight", "Team Cherry", 14.99m, 90, "Metroidvania oscuro"),
                new Juego("Stray", "BlueTwelve", 29.99m, 84, "Gato en ciudad cyberpunk")
            };

            
            juegosPorCategoria["RPG"] = new List<Juego>
            {
                new Juego("Elden Ring", "FromSoftware", 59.99m, 96, "Mundo abierto desafiante"),
                new Juego("The Witcher 3", "CD Projekt Red", 39.99m, 93, "Fantasía épica"),
                new Juego("Final Fantasy VII Remake", "Square Enix", 69.99m, 87, "Clásico renovado"),
                new Juego("Divinity: Original Sin 2", "Larian", 44.99m, 93, "RPG táctico"),
                new Juego("Persona 5 Royal", "Atlus", 59.99m, 95, "RPG japonés único")
            };

            
            juegosPorCategoria["Estrategia"] = new List<Juego>
            {
                new Juego("Civilization VI", "Firaxis", 59.99m, 88, "Construye un imperio"),
                new Juego("XCOM 2", "Firaxis", 49.99m, 88, "Tácticas por turnos"),
                new Juego("Total War: Warhammer 3", "Creative Assembly", 59.99m, 86, "Estrategia épica"),
                new Juego("Starcraft II", "Blizzard", 0.00m, 90, "Estrategia en tiempo real"),
                new Juego("Age of Empires IV", "Relic", 59.99m, 82, "Clásico renovado")
            };

          
            juegosPorCategoria["Indie"] = new List<Juego>
            {
                new Juego("Hades", "Supergiant", 24.99m, 93, "Roguelike mitológico"),
                new Juego("Celeste", "Maddy Makes", 19.99m, 92, "Plataformas desafiante"),
                new Juego("Stardew Valley", "ConcernedApe", 14.99m, 89, "Granja relajante"),
                new Juego("Undertale", "Toby Fox", 9.99m, 92, "RPG único"),
                new Juego("Cuphead", "Studio MDHR", 19.99m, 88, "Dibujos animados 30s")
            };

           
            juegosPorCategoria["Multijugador"] = new List<Juego>
            {
                new Juego("Valorant", "Riot Games", 0.00m, 83, "Shooter táctico"),
                new Juego("Among Us", "InnerSloth", 4.99m, 85, "Trabajo en equipo"),
                new Juego("Rocket League", "Psyonix", 0.00m, 86, "Fútbol con coches"),
                new Juego("Fall Guys", "Mediatonic", 19.99m, 80, "Battle Royale divertido"),
                new Juego("Sea of Thieves", "Rare", 39.99m, 79, "Piratas multijugador")
            };
        }

    
        private void MostrarJuegosDestacados()
        {
            LimpiarPanelCentral();

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "🎯 JUEGOS DESTACADOS";
            lblTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Size = new Size(500, 40);
            panelCentral.Controls.Add(lblTitulo);

            // Descripción
            Label lblDesc = new Label();
            lblDesc.Text = "Los juegos más populares y mejor valorados de la plataforma";
            lblDesc.Font = new Font("Arial", 11, FontStyle.Italic);
            lblDesc.ForeColor = Color.Gray;
            lblDesc.Location = new Point(25, 70);
            lblDesc.Size = new Size(500, 25);
            panelCentral.Controls.Add(lblDesc);

            // Mostrar juegos destacados (mezcla de categorías)
            int yPos = 120;

            // Crear un panel para la cuadrícula de juegos
            Panel cuadricula = new Panel();
            cuadricula.Location = new Point(20, yPos);
            cuadricula.Size = new Size(panelCentral.Width - 40, 600);
            cuadricula.AutoScroll = false;

            // Mostrar 2 juegos de cada categoría
            int xPos = 0;
            int itemY = 0;
            int itemWidth = 250;
            int itemHeight = 320;
            int margin = 20;

            foreach (var categoria in juegosPorCategoria.Keys)
            {
                for (int i = 0; i < Math.Min(2, juegosPorCategoria[categoria].Count); i++)
                {
                    Juego juego = juegosPorCategoria[categoria][i];

                    Panel juegoPanel = CrearPanelJuego(juego, categoria);
                    juegoPanel.Location = new Point(xPos, itemY);
                    juegoPanel.Size = new Size(itemWidth, itemHeight);
                    cuadricula.Controls.Add(juegoPanel);

                    xPos += itemWidth + margin;

                    if (xPos + itemWidth > cuadricula.Width)
                    {
                        xPos = 0;
                        itemY += itemHeight + margin;
                    }
                }
            }

            panelCentral.Controls.Add(cuadricula);
        }

       
        private Panel CrearPanelJuego(Juego juego, string categoria)
        {
            Panel panel = new Panel();
            panel.BackColor = Color.FromArgb(40, 40, 40);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Cursor = Cursors.Hand;

            // Imagen del juego (simulada)
            PictureBox img = new PictureBox();
            img.BackColor = Color.FromArgb(62, 126, 180);
            img.Location = new Point(10, 10);
            img.Size = new Size(230, 120);

            // Dibujar "imagen" del juego
            img.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.FillRectangle(new SolidBrush(Color.FromArgb(30, 30, 30)), 0, 0, img.Width, img.Height);

                // Nombre del juego en la "imagen"
                Font font = new Font("Arial", 14, FontStyle.Bold);
                g.DrawString(juego.Nombre, font, Brushes.White, 10, 40);
            };

            panel.Controls.Add(img);

            // Nombre del juego
            Label lblNombre = new Label();
            lblNombre.Text = juego.Nombre;
            lblNombre.Font = new Font("Arial", 12, FontStyle.Bold);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(10, 140);
            lblNombre.Size = new Size(230, 25);
            panel.Controls.Add(lblNombre);

            // Desarrollador
            Label lblDev = new Label();
            lblDev.Text = $"Desarrollador: {juego.Desarrollador}";
            lblDev.Font = new Font("Arial", 9);
            lblDev.ForeColor = Color.Gray;
            lblDev.Location = new Point(10, 170);
            lblDev.Size = new Size(230, 20);
            panel.Controls.Add(lblDev);

            // Categoría
            Label lblCat = new Label();
            lblCat.Text = $"Categoría: {categoria}";
            lblCat.Font = new Font("Arial", 9);
            lblCat.ForeColor = Color.FromArgb(147, 184, 219);
            lblCat.Location = new Point(10, 190);
            lblCat.Size = new Size(230, 20);
            panel.Controls.Add(lblCat);

            // Puntuación
            Label lblScore = new Label();
            lblScore.Text = $"⭐ {juego.Puntuacion}/100";
            lblScore.Font = new Font("Arial", 10, FontStyle.Bold);
            lblScore.ForeColor = Color.Gold;
            lblScore.Location = new Point(10, 210);
            lblScore.Size = new Size(100, 20);
            panel.Controls.Add(lblScore);

            // Precio
            Label lblPrecio = new Label();
            lblPrecio.Text = juego.Precio == 0 ? "GRATIS" : $"${juego.Precio}";
            lblPrecio.Font = new Font("Arial", 14, FontStyle.Bold);
            lblPrecio.ForeColor = juego.Precio == 0 ? Color.LightGreen : Color.FromArgb(114, 137, 218);
            lblPrecio.Location = new Point(150, 210);
            lblPrecio.Size = new Size(90, 25);
            lblPrecio.TextAlign = ContentAlignment.MiddleRight;
            panel.Controls.Add(lblPrecio);

            // Descripción
            Label lblDesc = new Label();
            lblDesc.Text = juego.Descripcion;
            lblDesc.Font = new Font("Arial", 8);
            lblDesc.ForeColor = Color.LightGray;
            lblDesc.Location = new Point(10, 240);
            lblDesc.Size = new Size(230, 40);
            panel.Controls.Add(lblDesc);

            
            Button btnVerMas = new Button();
            btnVerMas.Text = "VER DETALLES";
            btnVerMas.Font = new Font("Arial", 9, FontStyle.Bold);
            btnVerMas.BackColor = Color.FromArgb(62, 126, 180);
            btnVerMas.ForeColor = Color.White;
            btnVerMas.Location = new Point(10, 285);
            btnVerMas.Size = new Size(230, 25);
            btnVerMas.FlatStyle = FlatStyle.Flat;
            btnVerMas.FlatAppearance.BorderSize = 0;
            btnVerMas.Tag = juego; // Guardar juego en el botón
            btnVerMas.Click += (s, e) =>
            {
                Button btn = (Button)s;
                Juego j = (Juego)btn.Tag;
                MostrarDetallesJuego(j, categoria);
            };
            panel.Controls.Add(btnVerMas);

            // hover
            panel.MouseEnter += (s, e) => panel.BackColor = Color.FromArgb(50, 50, 50);
            panel.MouseLeave += (s, e) => panel.BackColor = Color.FromArgb(40, 40, 40);

            return panel;
        }

        
        private void MostrarJuegosPorCategoria(string categoria)
        {
            LimpiarPanelCentral();

            if (!juegosPorCategoria.ContainsKey(categoria))
                return;

            
            Label lblTitulo = new Label();
            lblTitulo.Text = $"🎮 {categoria.ToUpper()}";
            lblTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Size = new Size(500, 40);
            panelCentral.Controls.Add(lblTitulo);

            // Mostrar juegos en cuadrícula mas ordenao que antes
            int xPos = 20;
            int yPos = 80;
            int margin = 20;

            foreach (Juego juego in juegosPorCategoria[categoria])
            {
                Panel juegoPanel = CrearPanelJuego(juego, categoria);
                juegoPanel.Location = new Point(xPos, yPos);
                panelCentral.Controls.Add(juegoPanel);

                xPos += 270; // Ancho del panel + margen

                if (xPos + 250 > panelCentral.Width)
                {
                    xPos = 20;
                    yPos += 340;
                }
            }
        }

        
        private void LimpiarPanelCentral()
        {
            panelCentral.Controls.Clear();
        }

      
        private void MostrarMenuUsuario(object sender, EventArgs e)
        {
            ContextMenuStrip menuUsuario = new ContextMenuStrip();

            menuUsuario.Items.Add("👤 Mi Perfil", null, (s, ev) => MostrarMiPerfil());
            menuUsuario.Items.Add("✏️ Editar Perfil", null, (s, ev) => EditarPerfil());
            menuUsuario.Items.Add(new ToolStripSeparator());
            menuUsuario.Items.Add("⚙️ Configuración de Cuenta", null, (s, ev) => ConfigurarCuenta());
            menuUsuario.Items.Add("🔒 Privacidad", null, (s, ev) => MostrarPrivacidad());
            menuUsuario.Items.Add(new ToolStripSeparator());
            menuUsuario.Items.Add("🚪 Cerrar Sesión", null, (s, ev) => CerrarSesion());
            menuUsuario.Items.Add("❌ Salir de Ishtar", null, (s, ev) => SalirAplicacion());

            Control btn = (Control)sender;
            menuUsuario.Show(btn, new Point(0, btn.Height));
        }

    
        private void MostrarMiPerfil()
        {
            LimpiarPanelCentral();

            Label lbl = new Label();
            lbl.Text = $"👤 PERFIL DE {usuarioActual.ToUpper()}";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);

            // Estadísticas del perfil
            string[] estadisticas = {
                $"🎮 Juegos en biblioteca: 24",
                $"⏱️ Horas jugadas: 156",
                $"🏆 Logros desbloqueados: 87",
                $"👥 Amigos: 42",
                $"📅 Miembro desde: Enero 2024",
                $"⭐ Valoración media: 4.7/5"
            };

            int yPos = 80;
            foreach (string stat in estadisticas)
            {
                Label lblStat = new Label();
                lblStat.Text = stat;
                lblStat.Font = new Font("Arial", 12);
                lblStat.ForeColor = Color.LightGray;
                lblStat.Location = new Point(40, yPos);
                lblStat.Size = new Size(400, 30);
                panelCentral.Controls.Add(lblStat);
                yPos += 35;
            }
        }

        private void EditarPerfil()
        {
            MessageBox.Show("Funcionalidad de edición de perfil en desarrollo",
                          "Editar Perfil",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void ConfigurarCuenta()
        {
            MessageBox.Show("Configuración de cuenta en desarrollo",
                          "Configuración",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void MostrarPrivacidad()
        {
            MessageBox.Show("Opciones de privacidad en desarrollo",
                          "Privacidad",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void CerrarSesion()
        {
            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close(); // Esto volverá al FormLogin
            }
        }

        private void SalirAplicacion()
        {
            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea salir de Ishtar Games?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

      
        private void MostrarTienda()
        {
            LimpiarPanelCentral();
            Label lbl = new Label();
            lbl.Text = "🛒 TIENDA ISHTAR - Próximamente";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);
        }

        private void MostrarBiblioteca()
        {
            MostrarMisJuegos();
        }

        private void MostrarMisJuegos()
        {
            LimpiarPanelCentral();

            Label lbl = new Label();
            lbl.Text = "📚 MIS JUEGOS";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);

            // Juegos "adquiridos"
            string[] misJuegos = {
                "Elden Ring - 156 horas",
                "Cyberpunk 2077 - 89 horas",
                "Hades - 67 horas",
                "Stardew Valley - 124 horas",
                "Valorant - 234 horas",
                "Rocket League - 187 horas"
            };

            int yPos = 80;
            foreach (string juego in misJuegos)
            {
                Label lblJuego = new Label();
                lblJuego.Text = $"🎮 {juego}";
                lblJuego.Font = new Font("Arial", 12);
                lblJuego.ForeColor = Color.LightGray;
                lblJuego.Location = new Point(40, yPos);
                lblJuego.Size = new Size(400, 30);
                panelCentral.Controls.Add(lblJuego);
                yPos += 40;
            }
        }

        private void MostrarComunidad()
        {
            LimpiarPanelCentral();
            Label lbl = new Label();
            lbl.Text = "👥 COMUNIDAD - Próximamente";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);
        }

        private void MostrarSoporte()
        {
            LimpiarPanelCentral();

            Label lbl = new Label();
            lbl.Text = "🆘 CENTRO DE SOPORTE";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);

            string[] opciones = {
                "📞 Contactar soporte técnico",
                "❓ Preguntas frecuentes",
                "🐛 Reportar un error",
                "💡 Sugerir una función",
                "📖 Guías y tutoriales"
            };

            int yPos = 80;
            foreach (string opcion in opciones)
            {
                Button btn = new Button();
                btn.Text = opcion;
                btn.Font = new Font("Arial", 11);
                btn.BackColor = Color.FromArgb(62, 126, 180);
                btn.ForeColor = Color.White;
                btn.Location = new Point(40, yPos);
                btn.Size = new Size(300, 40);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                panelCentral.Controls.Add(btn);
                yPos += 50;
            }
        }

        private void MostrarConfiguracion()
        {
            LimpiarPanelCentral();

            Label lbl = new Label();
            lbl.Text = "⚙️ CONFIGURACIÓN";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);

            // Opciones de configuración
            string[] configs = {
                "🔊 Ajustes de audio",
                "🎮 Configuración de controles",
                "🖥️ Calidad gráfica",
                "🌐 Idioma y región",
                "🔔 Notificaciones",
                "🔗 Conexión de red"
            };

            int yPos = 80;
            foreach (string config in configs)
            {
                CheckBox chk = new CheckBox();
                chk.Text = config;
                chk.Font = new Font("Arial", 12);
                chk.ForeColor = Color.LightGray;
                chk.Location = new Point(40, yPos);
                chk.Size = new Size(300, 30);
                chk.Checked = true;
                panelCentral.Controls.Add(chk);
                yPos += 40;
            }
        }

        private void MostrarEstadisticas()
        {
            LimpiarPanelCentral();

            Label lbl = new Label();
            lbl.Text = "📊 ESTADÍSTICAS DE JUEGO";
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(20, 20);
            lbl.Size = new Size(500, 40);
            panelCentral.Controls.Add(lbl);

            // Gráfico simple 
            PictureBox grafico = new PictureBox();
            grafico.BackColor = Color.FromArgb(40, 40, 40);
            grafico.Location = new Point(40, 80);
            grafico.Size = new Size(400, 200);
            grafico.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Dibujar ejes
                g.DrawLine(Pens.White, 30, 30, 30, 170);
                g.DrawLine(Pens.White, 30, 170, 370, 170);

                // Datos de ejemplo (horas por día)
                int[] horas = { 3, 5, 2, 6, 4, 8, 3 };
                string[] dias = { "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom" };

                for (int i = 0; i < horas.Length; i++)
                {
                    int x = 50 + (i * 45);
                    int altura = horas[i] * 15;
                    int y = 170 - altura;

                    // Barra del gráfico
                    g.FillRectangle(new SolidBrush(Color.FromArgb(62, 126, 180)),
                                   x, y, 30, altura);

                    // Etiqueta del día
                    g.DrawString(dias[i], new Font("Arial", 8), Brushes.White, x, 175);

                    // Valor
                    g.DrawString(horas[i].ToString(), new Font("Arial", 8),
                                Brushes.Yellow, x + 5, y - 15);
                }

                g.DrawString("Horas jugadas por día", new Font("Arial", 10, FontStyle.Bold),
                           Brushes.Cyan, 120, 10);
            };

            panelCentral.Controls.Add(grafico);
        }

        
        private void MostrarDetallesJuego(Juego juego, string categoria)
        {
            LimpiarPanelCentral();

            // Panel de detalles
            Panel detalles = new Panel();
            detalles.BackColor = Color.FromArgb(35, 35, 35);
            detalles.Location = new Point(20, 20);
            detalles.Size = new Size(panelCentral.Width - 40, 400);
            detalles.BorderStyle = BorderStyle.FixedSingle;

            // Imagen grande
            PictureBox imgGrande = new PictureBox();
            imgGrande.BackColor = Color.FromArgb(62, 126, 180);
            imgGrande.Location = new Point(20, 20);
            imgGrande.Size = new Size(300, 180);
            imgGrande.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.FillRectangle(new SolidBrush(Color.FromArgb(20, 20, 20)),
                               0, 0, imgGrande.Width, imgGrande.Height);
                g.DrawString(juego.Nombre, new Font("Arial", 20, FontStyle.Bold),
                           Brushes.White, 30, 70);
            };
            detalles.Controls.Add(imgGrande);

            // Información del juego
            int infoX = 340;

            Label lblTitulo = new Label();
            lblTitulo.Text = juego.Nombre;
            lblTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(infoX, 20);
            lblTitulo.Size = new Size(400, 40);
            detalles.Controls.Add(lblTitulo);

            Label lblDev = new Label();
            lblDev.Text = $"Desarrollador: {juego.Desarrollador}";
            lblDev.Font = new Font("Arial", 12);
            lblDev.ForeColor = Color.Gray;
            lblDev.Location = new Point(infoX, 70);
            lblDev.Size = new Size(400, 25);
            detalles.Controls.Add(lblDev);

            Label lblCat = new Label();
            lblCat.Text = $"Categoría: {categoria}";
            lblCat.Font = new Font("Arial", 12);
            lblCat.ForeColor = Color.FromArgb(147, 184, 219);
            lblCat.Location = new Point(infoX, 100);
            lblCat.Size = new Size(400, 25);
            detalles.Controls.Add(lblCat);

            Label lblPuntuacion = new Label();
            lblPuntuacion.Text = $"Puntuación: ⭐ {juego.Puntuacion}/100";
            lblPuntuacion.Font = new Font("Arial", 14, FontStyle.Bold);
            lblPuntuacion.ForeColor = Color.Gold;
            lblPuntuacion.Location = new Point(infoX, 130);
            lblPuntuacion.Size = new Size(400, 30);
            detalles.Controls.Add(lblPuntuacion);

            Label lblPrecio = new Label();
            lblPrecio.Text = $"Precio: {(juego.Precio == 0 ? "GRATIS" : $"${juego.Precio}")}";
            lblPrecio.Font = new Font("Arial", 18, FontStyle.Bold);
            lblPrecio.ForeColor = juego.Precio == 0 ? Color.LightGreen : Color.FromArgb(114, 137, 218);
            lblPrecio.Location = new Point(infoX, 170);
            lblPrecio.Size = new Size(200, 30);
            detalles.Controls.Add(lblPrecio);

            Label lblDesc = new Label();
            lblDesc.Text = juego.Descripcion;
            lblDesc.Font = new Font("Arial", 10);
            lblDesc.ForeColor = Color.LightGray;
            lblDesc.Location = new Point(infoX, 210);
            lblDesc.Size = new Size(400, 60);
            detalles.Controls.Add(lblDesc);

            // Botones de acción
            Button btnComprar = new Button();
            btnComprar.Text = juego.Precio == 0 ? "OBTENER GRATIS" : $"COMPRAR (${juego.Precio})";
            btnComprar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnComprar.BackColor = juego.Precio == 0 ? Color.Green : Color.FromArgb(62, 126, 180);
            btnComprar.ForeColor = Color.White;
            btnComprar.Location = new Point(infoX, 280);
            btnComprar.Size = new Size(200, 40);
            btnComprar.Click += (s, e) => MessageBox.Show(
                $"¡{juego.Nombre} agregado a tu biblioteca!",
                "Compra exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            detalles.Controls.Add(btnComprar);

            Button btnAgregarLista = new Button();
            btnAgregarLista.Text = "➕ AGREGAR A LISTA DE DESEOS";
            btnAgregarLista.Font = new Font("Arial", 10, FontStyle.Bold);
            btnAgregarLista.BackColor = Color.FromArgb(114, 137, 218);
            btnAgregarLista.ForeColor = Color.White;
            btnAgregarLista.Location = new Point(infoX, 330);
            btnAgregarLista.Size = new Size(200, 35);
            detalles.Controls.Add(btnAgregarLista);

            panelCentral.Controls.Add(detalles);

            // Botón volver
            Button btnVolver = new Button();
            btnVolver.Text = "← VOLVER A LA LISTA";
            btnVolver.Font = new Font("Arial", 10, FontStyle.Bold);
            btnVolver.BackColor = Color.FromArgb(80, 80, 80);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(20, 440);
            btnVolver.Size = new Size(200, 35);
            btnVolver.Click += (s, e) => MostrarJuegosPorCategoria(categoria);
            panelCentral.Controls.Add(btnVolver);
        }

        
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panelSuperior != null)
            {
                panelSuperior.Width = this.ClientSize.Width;
            }

            if (panelLateral != null)
            {
                panelLateral.Height = this.ClientSize.Height - 50;
            }

            if (panelCentral != null)
            {
                panelCentral.Size = new Size(
                    this.ClientSize.Width - 200,
                    this.ClientSize.Height - 50);
            }
        }
    }

    
    public class Juego
    {
        public string Nombre { get; set; }
        public string Desarrollador { get; set; }
        public decimal Precio { get; set; }
        public int Puntuacion { get; set; }
        public string Descripcion { get; set; }

        public Juego(string nombre, string desarrollador, decimal precio, int puntuacion, string descripcion)
        {
            Nombre = nombre;
            Desarrollador = desarrollador;
            Precio = precio;
            Puntuacion = puntuacion;
            Descripcion = descripcion;
        }
    }
}