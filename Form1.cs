using AgendaContactos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app_de_agenda
{
    public partial class Form1 : Form
    {
        private ContactoDAL contactoDAL = new ContactoDAL();
        private int contactoSeleccionadoId = 0;

        public Form1()
        {
            InitializeComponent();
            CargarContactos();
            ConfigurarDataGridView();
        }

        // Configurar apariencia del DataGridView
        private void ConfigurarDataGridView()
        {
            dgvContactos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContactos.MultiSelect = false;
            dgvContactos.ReadOnly = true;
            dgvContactos.AllowUserToAddRows = false;
            dgvContactos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContactos.BackgroundColor = System.Drawing.Color.White;
        }

        // Cargar todos los contactos en el DataGridView
        private void CargarContactos()
        {
            DataTable dt = contactoDAL.ObtenerContactos();
            dgvContactos.DataSource = dt;

            if (dgvContactos.Columns.Contains("Id"))
            {
                dgvContactos.Columns["Id"].Visible = false; // Ocultar columna ID
            }

            LimpiarCampos();
        }

        // Limpiar todos los campos del formulario
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtInstagram.Clear();
            txtFacebook.Clear();
            txtLinkedIn.Clear();
            contactoSeleccionadoId = 0;
            txtNombre.Focus();
        }

        // Botón GUARDAR
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Los campos Nombre y Teléfono son obligatorios",
                               "Validación",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            // Insertar contacto
            bool resultado = contactoDAL.InsertarContacto(
                txtNombre.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtDireccion.Text.Trim(),
                txtInstagram.Text.Trim(),
                txtFacebook.Text.Trim(),
                txtLinkedIn.Text.Trim()
            );

            if (resultado)
            {
                MessageBox.Show("¡Contacto guardado exitosamente!",
                               "Éxito",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                CargarContactos();
            }
        }

        // Cuando haces clic en una fila del DataGridView
        private void dgvContactos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvContactos.Rows[e.RowIndex];

                // Cargar datos en los TextBox
                contactoSeleccionadoId = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
                txtDireccion.Text = row.Cells["Direccion"].Value?.ToString() ?? "";
                txtInstagram.Text = row.Cells["Instagram"].Value?.ToString() ?? "";
                txtFacebook.Text = row.Cells["Facebook"].Value?.ToString() ?? "";
                txtLinkedIn.Text = row.Cells["LinkedIn"].Value?.ToString() ?? "";
            }
        }

        // Botón EDITAR
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (contactoSeleccionadoId == 0)
            {
                MessageBox.Show("Por favor, selecciona un contacto de la lista",
                               "Advertencia",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Los campos Nombre y Teléfono son obligatorios",
                               "Validación",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            bool resultado = contactoDAL.ActualizarContacto(
                contactoSeleccionadoId,
                txtNombre.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtDireccion.Text.Trim(),
                txtInstagram.Text.Trim(),
                txtFacebook.Text.Trim(),
                txtLinkedIn.Text.Trim()
            );

            if (resultado)
            {
                MessageBox.Show("¡Contacto actualizado exitosamente!",
                               "Éxito",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                CargarContactos();
            }
        }

        // Botón ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (contactoSeleccionadoId == 0)
            {
                MessageBox.Show("Por favor, selecciona un contacto de la lista",
                               "Advertencia",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Estás seguro de que deseas eliminar este contacto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                bool resultado = contactoDAL.EliminarContacto(contactoSeleccionadoId);

                if (resultado)
                {
                    MessageBox.Show("¡Contacto eliminado exitosamente!",
                                   "Éxito",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                    CargarContactos();
                }
            }
        }

        // Botón BUSCAR
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                CargarContactos(); // Si está vacío, mostrar todos
            }
            else
            {
                DataTable dt = contactoDAL.BuscarContactos(txtBuscar.Text.Trim());
                dgvContactos.DataSource = dt;
            }
        }

        // Búsqueda en tiempo real mientras escribes
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            btnBuscar_Click(sender, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panelFormulario_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        // Agregar después del constructor Form1()

        // Efectos hover para btnGuardar
        private void btnGuardar_MouseEnter(object sender, EventArgs e)
        {
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
        }

        private void btnGuardar_MouseLeave(object sender, EventArgs e)
        {
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
        }

        // Efectos hover para btnEditar
        private void btnEditar_MouseEnter(object sender, EventArgs e)
        {
            btnEditar.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        }

        private void btnEditar_MouseLeave(object sender, EventArgs e)
        {
            btnEditar.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
        }

        // Efectos hover para btnEliminar
        private void btnEliminar_MouseEnter(object sender, EventArgs e)
        {
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(38, 50, 56);
        }

        private void btnEliminar_MouseLeave(object sender, EventArgs e)
        {
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(69, 90, 100);
        }

        // Efectos hover para btnBuscar
        private void btnBuscar_MouseEnter(object sender, EventArgs e)
        {
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
        }

        private void btnBuscar_MouseLeave(object sender, EventArgs e)
        {
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(84, 110, 122);
        }
    }
}