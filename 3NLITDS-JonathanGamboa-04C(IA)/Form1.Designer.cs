namespace _3NLITDS_JonathanGamboa_04C
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.lblEstatura = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();

            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbApellido = new System.Windows.Forms.TextBox();
            this.tbEdad = new System.Windows.Forms.TextBox();
            this.tbEstatura = new System.Windows.Forms.TextBox();
            this.tbTelefono = new System.Windows.Forms.TextBox();

            this.groupBoxGenero = new System.Windows.Forms.GroupBox();
            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.rbFemenino = new System.Windows.Forms.RadioButton();

            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();

            this.groupBoxGenero.SuspendLayout();
            this.SuspendLayout();

            // 
            // Labels
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(30, 30);
            this.lblNombre.Text = "Nombre:";

            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(30, 70);
            this.lblApellido.Text = "Apellido:";

            this.lblEdad.AutoSize = true;
            this.lblEdad.Location = new System.Drawing.Point(30, 110);
            this.lblEdad.Text = "Edad:";

            this.lblEstatura.AutoSize = true;
            this.lblEstatura.Location = new System.Drawing.Point(30, 150);
            this.lblEstatura.Text = "Estatura:";

            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(30, 190);
            this.lblTelefono.Text = "Teléfono:";

            this.lblGenero.AutoSize = true;
            this.lblGenero.Location = new System.Drawing.Point(30, 230);
            this.lblGenero.Text = "Género:";

            // 
            // TextBox
            // 
            this.tbNombre.Location = new System.Drawing.Point(120, 30);
            this.tbNombre.Size = new System.Drawing.Size(200, 20);

            this.tbApellido.Location = new System.Drawing.Point(120, 70);
            this.tbApellido.Size = new System.Drawing.Size(200, 20);

            this.tbEdad.Location = new System.Drawing.Point(120, 110);
            this.tbEdad.Size = new System.Drawing.Size(200, 20);

            this.tbEstatura.Location = new System.Drawing.Point(120, 150);
            this.tbEstatura.Size = new System.Drawing.Size(200, 20);

            this.tbTelefono.Location = new System.Drawing.Point(120, 190);
            this.tbTelefono.Size = new System.Drawing.Size(200, 20);

            // 
            // GroupBox Género
            // 
            this.groupBoxGenero.Controls.Add(this.rbMasculino);
            this.groupBoxGenero.Controls.Add(this.rbFemenino);
            this.groupBoxGenero.Location = new System.Drawing.Point(120, 220);
            this.groupBoxGenero.Size = new System.Drawing.Size(200, 60);
            this.groupBoxGenero.Text = "Seleccione";

            this.rbMasculino.AutoSize = true;
            this.rbMasculino.Location = new System.Drawing.Point(10, 25);
            this.rbMasculino.Text = "Masculino";

            this.rbFemenino.AutoSize = true;
            this.rbFemenino.Location = new System.Drawing.Point(100, 25);
            this.rbFemenino.Text = "Femenino";

            // 
            // Buttons
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(30, 300);
            this.btnRegistrar.Size = new System.Drawing.Size(90, 30);
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.btnLimpiar.Location = new System.Drawing.Point(140, 300);
            this.btnLimpiar.Size = new System.Drawing.Size(90, 30);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.btnSalir.Location = new System.Drawing.Point(250, 300);
            this.btnSalir.Size = new System.Drawing.Size(90, 30);
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(400, 360);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.lblEstatura);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.tbApellido);
            this.Controls.Add(this.tbEdad);
            this.Controls.Add(this.tbEstatura);
            this.Controls.Add(this.tbTelefono);
            this.Controls.Add(this.groupBoxGenero);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnSalir);
            this.Name = "Form1";
            this.Text = "Formulario de Registro";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.groupBoxGenero.ResumeLayout(false);
            this.groupBoxGenero.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblEstatura;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbApellido;
        private System.Windows.Forms.TextBox tbEdad;
        private System.Windows.Forms.TextBox tbEstatura;
        private System.Windows.Forms.TextBox tbTelefono;
        private System.Windows.Forms.GroupBox groupBoxGenero;
        private System.Windows.Forms.RadioButton rbMasculino;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}


