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
    public partial class cuPacientes : UserControl
    {
        List<Paciente> pacientes = ConexionBDManager.ObtenerInstancia().Pacientes;
        HospitalService servicio = new HospitalService(ConexionBDManager.ObtenerInstancia());

        public cuPacientes()
        {
            InitializeComponent();
            //Configuración inicial de la tabla
            dgvPacientes.AllowUserToResizeRows = false;
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPacientes.RowHeadersVisible = false;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.MultiSelect = false;
            dgvPacientes.ReadOnly = true;
            ActualizarTabla();
            //Comfiguración inicial del ComboBox del tipo de sangre
            cmbPaciente_Sangre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaciente_Sangre.Items.AddRange(Paciente.TiposSangreValidos);
            cmbPaciente_Sangre.SelectedIndex = -1;
            // Configuración inicial del DataTimePicker de la fecha de nacimiento
            dtpPaciente_Nacimiento.Format = DateTimePickerFormat.Short;
            dtpPaciente_Nacimiento.MaxDate = DateTime.Today;
        }

        // METODOS
        private void ActualizarTabla()
        {
            dgvPacientes.Columns.Clear();
            dgvPacientes.Rows.Clear();
            dgvPacientes.Columns.Add("id", "ID");
            dgvPacientes.Columns.Add("historia", "Historia");
            dgvPacientes.Columns.Add("nombre", "Nombre");
            dgvPacientes.Columns.Add("dni", "DNI");
            dgvPacientes.Columns.Add("telefono", "Teléfono");
            dgvPacientes.Columns.Add("nacimiento", "Nacimiento");
            dgvPacientes.Columns.Add("sangre", "Sangre");

            string texto = txtPaciente_Buscar.Text.Trim().ToLower();

            foreach (Paciente p in pacientes)
            {

                if (!p.Nombre.ToLower().Contains(texto))
                    continue;
                dgvPacientes.Rows.Add(
                    p.IdPersona, p.NumeroHistoriaClinica, p.Nombre,
                    p.ObtenerIdentificadorSeguro(), p.Telefono,
                    p.FechaNacimiento.ToString("dd/MM/yyyy"), p.TipoSangre);
            }
        }
        // EVENTOS
        private void btnPacientes_Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.RegistrarPaciente(
                    txtPaciente_Nombre.Text,
                    txtPaciente_DNI.Text,
                    txtPaciente_Telefono.Text,
                    dtpPaciente_Nacimiento.Value,
                    cmbPaciente_Sangre.Text);
                ActualizarTabla();

                txtPaciente_Nombre.Clear();
                txtPaciente_DNI.Clear();
                txtPaciente_Telefono.Clear();
                cmbPaciente_Sangre.SelectedIndex = -1;
                dtpPaciente_Nacimiento.Value = DateTime.Today;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPacientes_Eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string id = dgvPacientes.SelectedRows[0].Cells[0].Value.ToString();
                servicio.EliminarPaciente(id);
                ActualizarTabla();
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show(
                    "Seleccione un paciente de la tabla.",
                    "Selección inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "No se puede eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPaciente_Buscar_Click(object sender, EventArgs e)
        {
            ActualizarTabla();
            if (dgvPacientes.Rows.Count == 0 && txtPaciente_Buscar.Text.Trim() != "")
            {
                MessageBox.Show("No se encontró ningún paciente registrado con ese nombre.",
                    "Busqueda", 
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
