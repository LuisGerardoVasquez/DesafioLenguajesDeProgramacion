using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public partial class cuReportes : UserControl
    {
        private readonly HospitalService servicio = new HospitalService();

        public cuReportes()
        {
            InitializeComponent();

            btnReporte_Actualizar.Click += btnReporte_Actualizar_Click;
            txtReporte.Multiline = true;
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Vertical;

            Controls.Add(txtReporte);
            Controls.Add(btnReporte_Actualizar);

            MostrarReporte();
        }

        private void MostrarReporte()
        {
            txtReporte.Text = servicio.GenerarReporte();
        }

        private void btnReporte_Actualizar_Click(object sender, EventArgs e)
        {
            MostrarReporte();
        }
    }
}