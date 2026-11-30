using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Windows.Forms;
using SistemaExpedientes.Models;
using SistemaExpedientes.Services;

namespace SistemaExpedientes.Forms
{
    public class Form1 : Form
    {
        private ExpedienteService servicio;

        // Cajas de texto y botones del formulario
        private TextBox txtNombre;
        private TextBox txtDni;
        private ComboBox cmbTipo;
        private TextBox txtAsunto;
        private Button btnRegistrar;
        private Button btnLimpiar;

        // Controles para búsqueda y ordenamiento
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnMostrarTodos;
        private Button btnOrdenar;

        // Tabla de resultados
        private DataGridView dgvExpedientes;

        public Form1()
        {
            servicio = new ExpedienteService();
            InicializarComponentes();
            CargarTabla(servicio.ObtenerTodos());
        }

        // Crea los controles básicos de la ventana
        private void InicializarComponentes()
        {
            this.Text = "Registro de Expedientes";
            this.Size = new Size(850, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblNombre = new Label { Text = "Nombre completo:", Location = new Point(20, 20), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(20, 42), Size = new Size(260, 25) };

            Label lblDni = new Label { Text = "DNI:", Location = new Point(300, 20), AutoSize = true };
            txtDni = new TextBox { Location = new Point(300, 42), Size = new Size(130, 25) };

            Label lblTipo = new Label { Text = "Tipo de documento:", Location = new Point(450, 20), AutoSize = true };
            cmbTipo = new ComboBox
            {
                Location = new Point(450, 42),
                Size = new Size(160, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipo.Items.AddRange(Validador.Tipos);
            cmbTipo.SelectedIndex = 0;

            Label lblAsunto = new Label { Text = "Asunto:", Location = new Point(20, 80), AutoSize = true };
            txtAsunto = new TextBox { Location = new Point(20, 102), Size = new Size(590, 25) };

            btnRegistrar = new Button { Text = "Registrar", Location = new Point(640, 40), Size = new Size(160, 35) };
            btnRegistrar.Click += BtnRegistrar_Click;

            btnLimpiar = new Button { Text = "Limpiar", Location = new Point(640, 95), Size = new Size(160, 32) };
            btnLimpiar.Click += BtnLimpiar_Click;

            Label lblBuscar = new Label { Text = "Código a buscar:", Location = new Point(20, 150), AutoSize = true };
            txtBuscar = new TextBox { Location = new Point(130, 147), Size = new Size(170, 25) };

            btnBuscar = new Button { Text = "Buscar", Location = new Point(310, 145), Size = new Size(90, 28) };
            btnBuscar.Click += BtnBuscar_Click;

            btnMostrarTodos = new Button { Text = "Ver Todos", Location = new Point(410, 145), Size = new Size(95, 28) };
            btnMostrarTodos.Click += BtnMostrarTodos_Click;

            btnOrdenar = new Button { Text = "Ordenar A-Z", Location = new Point(640, 145), Size = new Size(160, 28) };
            btnOrdenar.Click += BtnOrdenar_Click;

            dgvExpedientes = new DataGridView
            {
                Location = new Point(20, 190),
                Size = new Size(780, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Columnas de la tabla
            dgvExpedientes.Columns.Add("Codigo", "Código");
            dgvExpedientes.Columns.Add("Nombre", "Nombre");
            dgvExpedientes.Columns.Add("Dni", "DNI");
            dgvExpedientes.Columns.Add("Tipo", "Tipo");
            dgvExpedientes.Columns.Add("Asunto", "Asunto");
            dgvExpedientes.Columns.Add("Fecha", "Fecha");
            dgvExpedientes.Columns.Add("Estado", "Estado");

            this.Controls.AddRange(new Control[]
            {
                lblNombre, txtNombre,
                lblDni, txtDni,
                lblTipo, cmbTipo,
                lblAsunto, txtAsunto,
                btnRegistrar, btnLimpiar,
                lblBuscar, txtBuscar, btnBuscar, btnMostrarTodos, btnOrdenar,
                dgvExpedientes
            });
        }

        // Muestra la lista de expedientes en la tabla
        private void CargarTabla(List<Expediente> lista)
        {
            dgvExpedientes.Rows.Clear();

            foreach (Expediente exp in lista)
            {
                dgvExpedientes.Rows.Add(
                    exp.Codigo,
                    exp.NombreCompleto,
                    exp.Dni,
                    exp.TipoDocumento,
                    exp.Asunto,
                    exp.FechaRegistro,
                    exp.Estado
                );
            }
        }

        // Limpia las cajas de texto del formulario
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDni.Clear();
            cmbTipo.SelectedIndex = 0;
            txtAsunto.Clear();
            txtNombre.Focus();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            string error = servicio.Registrar(txtNombre.Text, txtDni.Text, cmbTipo.Text, txtAsunto.Text);

            if (error != "")
            {
                MessageBox.Show(error, "Error");
                return;
            }

            CargarTabla(servicio.ObtenerTodos());
            // limpia los campos del formulario despues de registrar
            LimpiarCampos();

            MessageBox.Show("Expediente registrado correctamente.", "Aviso");
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscar.Text.Trim();
        
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingrese un código de expediente.", "Aviso");
                return;
            }
        
            Expediente? encontrado = servicio.BuscarRecursivo(codigo);
        
            if (encontrado != null)
            {
                CargarTabla(new List<Expediente> { encontrado });
            }
            else
            {
                CargarTabla(new List<Expediente>());
        
                MessageBox.Show("No se encontró el expediente.", "Búsqueda");
            }
        }


        private void BtnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarTabla(servicio.ObtenerTodos());
        }
         
        private void BtnOrdenar_Click(object sender, EventArgs e)
        {
            // ordena los expedientes alfabeticamente por nombre y actualiza la tabla
            servicio.OrdenarPorNombre();
            CargarTabla(servicio.ObtenerTodos());

        }
    }
}
