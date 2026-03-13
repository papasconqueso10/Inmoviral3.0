// EN: propiedadinfo2.cs

using System;
using System.Windows.Forms;

namespace Inmoviral3._0
{
    public partial class propiedadinfo2 : Form
    {
        // Variables miembro para guardar TODO
        private propiedadinfo1 ownerForm;
        private Usuarios usuarioLogueado;
        private string tipoPropiedad;
        private string tipoOperacion;
        private string municipio;
        private string calleyNumero;
        private string numExterior;
        private string colonia;
        private string cp;
        private string coordenadas;

        // --- ¡ESTE ES EL NUEVO CONSTRUCTOR! ---
        public propiedadinfo2(
            propiedadinfo1 owner,
            Usuarios usuario,
            string tipoProp,
            string tipoOp,
            string municipio,
            string calleyNumero,
            string numExterior,
            string colonia,
            string cp,
            string coordenadas)
        {
            InitializeComponent();

            // Guarda todos los datos recibidos
            this.ownerForm = owner;
            this.usuarioLogueado = usuario;
            this.tipoPropiedad = tipoProp;
            this.tipoOperacion = tipoOp;
            this.municipio = municipio;
            this.calleyNumero = calleyNumero;
            this.numExterior = numExterior;
            this.colonia = colonia;
            this.cp = cp;
            this.coordenadas = coordenadas;

            // (Aquí puedes usar los datos, ej: mostrar el usuario)
            if (this.usuarioLogueado != null)
            {
                // labelnombreuser.Text = "Hola, " + this.usuarioLogueado.Usuario;
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {
            if (this.ownerForm != null)
            {
                this.ownerForm.Show();
            }
            this.Close();
        }

        // ... resto de tu código de propiedadinfo2 ...
    }
}