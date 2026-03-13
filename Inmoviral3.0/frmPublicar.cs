using System;
using System.Drawing;
using System.Windows.Forms;

namespace Inmoviral3._0
{
    public partial class frmPublicar : Form
    {
        private frmMenuPrincipal menuPrincipalOwner;
        private Usuarios usuarioLogueado;

        public frmPublicar(frmMenuPrincipal owner, Usuarios usuario)
        {
            InitializeComponent();
            this.menuPrincipalOwner = owner;
            this.usuarioLogueado = usuario;

            if (usuarioLogueado != null)
            {
                labelnombreuser.Text = "Hola, " + usuarioLogueado.Usuario;
            }

            // Opcional: Asegúrate que tu panel de avatar esté oculto al inicio
            if (panel2 != null)
            {
                panel2.Visible = false;
            }
        }

        // --- MÉTODO MODIFICADO ---
        // Ahora solo navega, sin guardar en la BD
        private void AbrirVentaRenta(string tipoSeleccionado)
        {
            if (usuarioLogueado == null)
            {
                MessageBox.Show("Error: No se ha detectado un usuario.", "Error");
                return;
            }

            // --- ¡YA NO HAY LLAMADA A LA BASE DE DATOS! ---
            // --- ¡YA NO SE CREA EL 'idBorrador'! ---

            // 1. Ahora llamamos al NUEVO constructor de ventayrenta (con 3 argumentos)
            // Le pasamos 'this' (frmPublicar), el usuario, y el tipo de propiedad
            ventayrenta formVentaRenta = new ventayrenta(this, this.usuarioLogueado, tipoSeleccionado);

            // 2. Mostramos el siguiente formulario
            formVentaRenta.Show();
            this.Hide();
        }

        // --- Eventos de Botón (Estos están bien) ---
        private void btncasa_Click(object sender, EventArgs e)
        {
            AbrirVentaRenta("Casa");
        }

        private void btnterreno_Click(object sender, EventArgs e)
        {
            AbrirVentaRenta("Terreno");
        }

        private void btndepa_Click_1(object sender, EventArgs e)
        {
            AbrirVentaRenta("Departamento");
        }

        // --- BOTONES DE NAVEGACIÓN Y PERFIL ---

        // Este es el botón de "atrás" (flecha)
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (menuPrincipalOwner != null)
            {
                menuPrincipalOwner.Show();
            }
            this.Close();
        }

        // Este es el OTRO botón de "atrás" (label10)
        // Ambos hacen lo mismo: regresar al Menú Principal
        private void label10_Click(object sender, EventArgs e)
        {
            if (menuPrincipalOwner != null)
            {
                menuPrincipalOwner.Show();
            }
            this.Close();
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {
            Point screenPoint = picAvatar.PointToScreen(Point.Empty);
            Point formPoint = this.PointToClient(screenPoint);

            panel2.Left = formPoint.X - panel2.Width + picAvatar.Width;
            panel2.Top = formPoint.Y + picAvatar.Height;
            panel2.Visible = !panel2.Visible; // Muestra/Oculta el panel
            panel2.BringToFront();
        }

        private void labelcerrarsesion_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal menuPrincipalNuevo = new frmMenuPrincipal();
            menuPrincipalNuevo.Show();
            this.Close();
        }

        // (Otros eventos como btnlogin_Click, frmPublicar_Load)
        private void btnlogin_Click(object sender, EventArgs e)
        {
            frmLogin formLogin = new frmLogin();
            formLogin.Show();
            this.Hide();
        }

        private void frmPublicar_Load(object sender, EventArgs e)
        {
            // (Vacío)
        }
    }
}