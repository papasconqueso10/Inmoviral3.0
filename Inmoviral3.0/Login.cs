using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inmoviral3._0
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Esta línea establece el foco inicial en un botón en lugar del primer TextBox.
            // Asegúrate de que tu botón-pestaña se llame 'btnRegistroTab' o cámbialo por el nombre correcto.
            this.ActiveControl = btnRegistroTab;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Obtenemos los datos que el usuario escribió.
            string usuario = txtUsuario.Text;
            string password = txtPassword.Text;

            try
            {
                Control control = new Control();
                // Llamamos a nuestro nuevo método de login en la clase Control.
                Usuarios datosUsuario = control.ctrlLogin(usuario, password);

                // Verificamos la respuesta.
                if (datosUsuario != null)
                {
                    // Si 'datosUsuario' NO es nulo, significa que el login fue exitoso.

                    // 1. Creamos el menú principal USANDO EL CONSTRUCTOR que acepta al usuario.
                    frmMenuPrincipal menu = new frmMenuPrincipal(datosUsuario);

                    // 2. Mostramos el menú principal.
                    menu.Show();

                    // 3. Ocultamos la ventana de login actual.
                    this.Hide();
                }
                else
                {
                    // Si 'datosUsuario' es nulo, significa que el usuario no existe o la contraseña es incorrecta.
                    MessageBox.Show("Usuario y/o contraseña incorrectas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al intentar iniciar sesión: " + ex.Message, "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistroTab_Click(object sender, EventArgs e)
        {
            // 1. Creamos una nueva instancia del formulario de registro.
            frmRegistro formRegistro = new frmRegistro();

            // 2. Mostramos el nuevo formulario.
            formRegistro.Show();

            // 3. Ocultamos el formulario actual (el de login).
            this.Hide();
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textBoxActual = sender as TextBox;
            // Si el TextBox tiene su texto de ejemplo...
            if (textBoxActual.Tag != null && textBoxActual.Text == textBoxActual.Tag.ToString())
            {
                textBoxActual.Text = ""; // ...lo borramos
                textBoxActual.ForeColor = SystemColors.WindowText; // ...y cambiamos el color del texto a negro
            }
        }

        // Este método se ejecuta cuando SALES de cualquier TextBox
        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox textBoxActual = sender as TextBox;
            // Si el TextBox quedó vacío...
            if (textBoxActual.Tag != null && string.IsNullOrWhiteSpace(textBoxActual.Text))
            {
                textBoxActual.Text = textBoxActual.Tag.ToString(); // ...le devolvemos el texto de ejemplo
                textBoxActual.ForeColor = SystemColors.GrayText; // ...y cambiamos el color de nuevo a gris
            }
        }

        private void labelmenup_Click(object sender, EventArgs e)
        {
            // Creamos una instancia del formulario del menú principal.
            frmMenuPrincipal menu = new frmMenuPrincipal();

            // Mostramos el menú.
            menu.Show();

            // Ocultamos la ventana de login actual.
            this.Hide();
        }

    }
}
