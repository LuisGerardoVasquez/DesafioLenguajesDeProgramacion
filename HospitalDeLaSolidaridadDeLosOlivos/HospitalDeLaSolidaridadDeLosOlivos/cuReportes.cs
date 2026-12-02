using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    // Módulo de reportes (RF-07). Se arma por código, sin diseñador, para no depender de archivos .Designer
    [DesignerCategory("Code")]
    public class cuReportes : UserControl
    {
        private const int UmbralStockBajo = 20;

        private readonly ReporteService reportes = new ReporteService(ConexionBDManager.ObtenerInstancia());
        private readonly TextBox txtReporte = new TextBox();
        private readonly Button btnActualizar = new Button();

        public cuReportes()
        {
            btnActualizar.Text = "Actualizar reporte";
            btnActualizar.Dock = DockStyle.Top;
            btnActualizar.Height = 45;
            btnActualizar.Font = new Font("Arial", 11F);
            btnActualizar.Click += btnActualizar_Click;

            txtReporte.Multiline = true;
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Vertical;
            txtReporte.Dock = DockStyle.Fill;
            txtReporte.Font = new Font("Consolas", 11F);
            txtReporte.BackColor = Color.White;

            Controls.Add(txtReporte);
            Controls.Add(btnActualizar);
            Dock = DockStyle.Fill;

            Actualizar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void Actualizar()
        {
            try
            {
                txtReporte.Text = reportes.GenerarResumen(UmbralStockBajo);
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar el reporte.", "Reportes",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
