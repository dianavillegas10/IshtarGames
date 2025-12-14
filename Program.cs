using System;
using System.Windows.Forms;

namespace IshtarGames
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Verificar conexión
            bool conexionOK = DatabaseConnection.TestConnection();

            if (conexionOK)
            {
               
                MessageBox.Show("✅ Conexión a MySQL establecida\n" +
                              "Base de datos: ishtargamesdb\n" +
                              "Iniciando Ishtar Games...",
                              "Conexión Exitosa",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);

                
                Application.Run(new FormLogin());
            }
            else
            {
                
                DialogResult respuesta = MessageBox.Show(
                    "No se pudo conectar a MySQL. ¿Continuar en modo demo?\n\n" +
                    "Usuarios de prueba disponibles:\n" +
                    "• admin / admin123\n" +
                    "• usuario / clave123\n" +
                    "• gamer / juegos2024",
                    "Modo Demo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    Application.Run(new FormLogin());
                }
            }
        }
    }
}
