using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CrearBotonReportes();
            FormClosing += Form1_FormClosing;
            //Configuración inicial de la pantalla principal
            CargarModulo(new cuPacientes());
            BotonMenuSeleccionado(btnPacientes);

        }
        // El botón de Reportes se crea por código con el mismo estilo del resto del menú
        private Button btnReportes;

        private void CrearBotonReportes()
        {
            btnReportes = new Button();
            btnReportes.BackColor = Color.FromArgb(30, 60, 90);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.Font = new Font("Arial", 12F, FontStyle.Regular);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(0, 350);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(250, 70);
            btnReportes.Text = "   Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            panelMenu.Controls.Add(btnReportes);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            BotonMenuSeleccionado(btnReportes);
            CargarModulo(new cuReportes());
        }

        // Respaldo final: guarda los datos al cerrar y avisa si algún guardado falló
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            ConexionBDManager bd = ConexionBDManager.ObtenerInstancia();
            bd.Guardar();
            if (bd.UltimoErrorGuardado != null)
            {
                MessageBox.Show("No se pudieron guardar los datos: " + bd.UltimoErrorGuardado,
                    "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarModulo(UserControl modulo)
        {
            panelContenido.Controls.Clear();
            modulo.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(modulo);
        }

        private void BotonMenuSeleccionado(Button boton)
        {
            boton.BackColor = Color.FromArgb(60, 120, 180);
            boton.Font = new Font(boton.Font, FontStyle.Bold);
            foreach (Button b in panelMenu.Controls)
            {
                if (b != boton)
                {
                    BotonMenuNoSeleccionado(b);
                }
            }
        }
        private void BotonMenuNoSeleccionado(Button boton)
        {
            boton.BackColor = Color.FromArgb(30, 60, 90);
            boton.Font = new Font(boton.Font, FontStyle.Regular);
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPacientes_Click(object sender, EventArgs e)
        {
            BotonMenuSeleccionado(btnPacientes);
            CargarModulo(new cuPacientes());
        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            BotonMenuSeleccionado(btnCitas);
            CargarModulo(new cuCitas());
        }

        private void btnPersonalDeSalud_Click(object sender, EventArgs e)
        {
            BotonMenuSeleccionado(btnPersonalDeSalud);
            CargarModulo(new cuPersonal());
        }

        private void btnMedicamentos_Click(object sender, EventArgs e)
        {
            BotonMenuSeleccionado(btnMedicamentos);
            CargarModulo(new cuMedicamentos());
        }

        private void btnAtencion_Click(object sender, EventArgs e)
        {
            BotonMenuSeleccionado(btnAtencion);
            CargarModulo(new cuAtencion());
        }
    }
}
