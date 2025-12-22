using System;
using System.Drawing;
using System.Windows.Forms;
using Biblioteca.VISTA;

namespace Biblioteca
{
    public partial class Gestor : Form
    {
        public Gestor()
        {
            InitializeComponent();

            // Hacemos que Gestor sea un MDI Container
            this.IsMdiContainer = true;
        }

        // Método para insertar un formulario dentro del Gestor
        private void InsertarFormulario(Form formulario)
        {
            // Oculta cualquier formulario MDI activo
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }

            formulario.MdiParent = this;       // Lo hacemos hijo MDI
            formulario.Dock = DockStyle.Fill;  // Ocupa todo el espacio del Gestor
            formulario.Show();                 // Mostrarlo
        }

        // Evento Load del Gestor
        private void Gestor_Load(object sender, EventArgs e)
        {
            // Crear instancia de Home
            var home = new Home();             // Tu formulario de inicio
            InsertarFormulario(home);          // Se incrusta dentro del Gestor
        }

        private void tbMenu_Paint(object sender, PaintEventArgs e)
        {
            // Aquí puedes personalizar la barra de navegación si quieres
        }
    }
}
