using System;
using System.Windows.Forms;

namespace _3NLITDS_JonathanGamboa_04C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Opcional: mensaje de bienvenida
            this.Text = "Formulario de Registro";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string Nombre = tbNombre.Text.Trim();
            string Apellido = tbApellido.Text.Trim();
            string Edad = tbEdad.Text.Trim();
            string Estatura = tbEstatura.Text.Trim();
            string Tel = tbTelefono.Text.Trim();
            string Genero = "";

            if (rbMasculino.Checked)
            {
                Genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                Genero = "Femenino";
            }

            if (Nombre == "" || Apellido == "" || Edad == "" || Estatura == "" || Tel == "" || Genero == "")
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string datos = $"Nombre: {Nombre}\r\nApellidos: {Apellido}\r\n" +
            $"Edad: {Edad}\r\nEstatura: {Estatura}\r\nTeléfono: {Tel}\r\n" +
            $"Género: {Genero}\r\n";

            MessageBox.Show(datos, "Valores Registrados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellido.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
