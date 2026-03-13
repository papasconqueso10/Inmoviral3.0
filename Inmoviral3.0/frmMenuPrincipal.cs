// EN: frmMenuPrincipal.cs - CÓDIGO CORREGIDO

using System;
using System.Drawing; // Asegúrate de tener estos usings
using System.Windows.Forms;
using System.Diagnostics; // Necesario para Process.Start si usas los links de redes sociales

namespace Inmoviral3._0
{
    public partial class frmMenuPrincipal : Form
    {
        private Usuarios usuarioLogueado; // Variable para guardar los datos del usuario

        // --- CONSTRUCTOR #1 ---
        // Se usa si abres el menú directamente (sin iniciar sesión)
        public frmMenuPrincipal()
        {
            InitializeComponent();
            // Default state: Show Login button, hide Avatar
            picAvatar.Visible = false;
            btnlogin.Visible = true;

            // --- ADD THESE LINES ---
            // Show the prompt label, hide the Publish button
            label20.Visible = true;
            button1.Visible = false;
        }

        // --- CONSTRUCTOR #2 ---
        // Se usa cuando el login es exitoso y le pasas los datos del usuario
        public frmMenuPrincipal(Usuarios usuario)
        {
            InitializeComponent();
            this.usuarioLogueado = usuario;
            labelnombreuser.Text = "Hola, " + usuarioLogueado.Usuario;

            // Logged-in state: Hide Login button, show Avatar
            picAvatar.Visible = true;
            btnlogin.Visible = false;

            // --- ADD THESE LINES ---
            // Hide the prompt label, show the Publish button
            label20.Visible = false;
            button1.Visible = true;
        }

        // --- EVENTOS DE LOS CONTROLES ---

        // Evento Load del formulario (se ejecuta una vez al mostrarse)
        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {
            // Puedes poner aquí código que se ejecute al cargar el menú
        }

        // Evento para el botón "Iniciar Sesión"
        private void btnlogin_Click(object sender, EventArgs e)
        {
            frmLogin formLogin = new frmLogin();
            formLogin.Show();
            this.Hide();
        }

        // Evento para el botón "PUBLICAR" (Asegúrate que tu botón se llame 'button1')
        private void button1_Click(object sender, EventArgs e)
        {
            // Pasa 'this' y también 'usuarioLogueado' al constructor
            frmPublicar formPublicar = new frmPublicar(this, this.usuarioLogueado); // <-- CAMBIO AQUÍ
            formPublicar.Show();
            this.Hide();
        }

        private void pictureBoxTikTok_Click(object sender, EventArgs e)
        {
            // Replace "YourUsername" with the actual TikTok profile name
            Process.Start("https://www.tiktok.com/@itsreynoso");
        }

        private void pictureBoxInstagram_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.instagram.com/inmoviral.bis");
        }

        private void pictureBoxWhatsapp_Click(object sender, EventArgs e)
        {
            Process.Start("https://wa.me/6181630471");
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {
            // 1. Calcula la posición del panel (debajo y alineado a la derecha del avatar)
            Point screenPoint = picAvatar.PointToScreen(Point.Empty); // Coordenadas del avatar en la pantalla
            Point formPoint = this.PointToClient(screenPoint);      // Convierte a coordenadas del formulario

            // Ajusta la posición para que quede debajo y alineado a la derecha
            panel2.Left = formPoint.X - panel2.Width + picAvatar.Width;
            panel2.Top = formPoint.Y + picAvatar.Height;

            // 2. Muestra u oculta el panel (invierte su estado actual)
            panel2.Visible = !panel2.Visible;

            // 3. (Opcional pero recomendado) Trae el panel al frente por si hay otros controles
            panel2.BringToFront();
        }

        private void labelcerrarsesion_Click(object sender, EventArgs e)
        {
            // 1. Create an instance of the Login form.
            frmMenuPrincipal formMenuPrincipal = new frmMenuPrincipal();

            // 2. Show the Login form.
            formMenuPrincipal.Show();

            // 3. Close the current Main Menu form.
            // Use Close() here because you want to completely exit this menu instance.
            this.Close();
        }
    } // Fin de la clase frmMenuPrincipal
} // Fin del namespace