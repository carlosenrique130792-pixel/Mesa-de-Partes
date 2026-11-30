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
        private Button btnResumen;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnEstadisticas;

        // Tabla de resultados
        private DataGridView dgvExpedientes;

        public Form1()
        {
            servicio = new ExpedienteService();
            InicializarComponentes();
            CargarTabla(servicio.ObtenerTodos());

            if (servicio.ErrorCarga != null)
            {
                MessageBox.Show(servicio.ErrorCarga + " El archivo original se conservará y no se guardarán cambios.", "Error al cargar expedientes");
            }
        }

        // Crea los controles básicos de la ventana
        private void InicializarComponentes()
        {
            this.Text = "Registro de Expedientes";
            this.ClientSize = new Size(1100, 700);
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

            btnOrdenar = new Button { Text = "Ordenar A-Z", Location = new Point(520, 145), Size = new Size(120, 28) };
            btnOrdenar.Click += BtnOrdenar_Click;

            btnResumen = new Button { Text = "Resumen", Location = new Point(650, 145), Size = new Size(95, 28) };
            btnResumen.Click += BtnResumen_Click;

            btnEditar = new Button { Text = "Editar", Location = new Point(750, 145), Size = new Size(80, 28) };
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(835, 145), Size = new Size(85, 28) };
            btnEliminar.Click += BtnEliminar_Click;

            btnEstadisticas = new Button { Text = "Estadísticas", Location = new Point(925, 145), Size = new Size(120, 28) };
            btnEstadisticas.Click += BtnEstadisticas_Click;

            dgvExpedientes = new DataGridView
            {
                Location = new Point(20, 190),
                Size = new Size(1060, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvExpedientes.CellClick += DgvExpedientes_CellClick;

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
                btnResumen, btnEditar, btnEliminar, btnEstadisticas,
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
            try
            {
                string error = servicio.Registrar(txtNombre.Text, txtDni.Text, cmbTipo.Text, txtAsunto.Text);

                if (error != "")
                {
                    MessageBox.Show(error, "Error");
                    return;
                }

                CargarTabla(servicio.ObtenerTodos());
                LimpiarCampos();
                MessageBox.Show("Expediente registrado correctamente.", "Aviso");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Error al guardar");
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            // busca el expediente por codigo y lo muestra en la tabla si existe
            Expediente encontrado = servicio.BuscarPorCodigo(txtBuscar.Text.Trim());

            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese el código del expediente que desea buscar.", "Búsqueda");
                return;
            }

            if (encontrado != null)
            {
                CargarTabla(new List<Expediente> { encontrado });
            }
            else
            {
                MessageBox.Show("No se encontró un expediente con ese código.", "Búsqueda");
            }
        }


        private void BtnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarTabla(servicio.ObtenerTodos());
        }
         
        private void BtnOrdenar_Click(object sender, EventArgs e)
        {
            // Ordena los expedientes alfabéticamente por nombre y actualiza la tabla.
            servicio.OrdenarPorNombre();
            CargarTabla(servicio.ObtenerTodos());
        }

        private string ObtenerCodigoSeleccionado()
        {
            if (dgvExpedientes.SelectedRows.Count > 0)
            {
                return dgvExpedientes.SelectedRows[0].Cells[0].Value?.ToString() ?? "";
            }

            return txtBuscar.Text.Trim();
        }

        // Al seleccionar una fila, carga sus datos para facilitar la edición.
        private void DgvExpedientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow fila = dgvExpedientes.Rows[e.RowIndex];
            txtBuscar.Text = fila.Cells[0].Value?.ToString() ?? "";
            txtNombre.Text = fila.Cells[1].Value?.ToString() ?? "";
            txtDni.Text = fila.Cells[2].Value?.ToString() ?? "";
            cmbTipo.SelectedItem = fila.Cells[3].Value?.ToString();
            txtAsunto.Text = fila.Cells[4].Value?.ToString() ?? "";
        }

        private void BtnResumen_Click(object sender, EventArgs e)
        {
            servicio.ObtenerArreglosParalelos(out string[] codigos, out string[] nombres);
            string resumen = "Total de expedientes: " + codigos.Length;

            if (codigos.Length > 0)
            {
                resumen += "\n\nÚltimos registros:";
                int inicio = Math.Max(0, codigos.Length - 5);
                for (int i = inicio; i < codigos.Length; i++)
                {
                    resumen += "\n" + codigos[i] + " - " + nombres[i];
                }
            }

            MessageBox.Show(resumen, "Resumen de expedientes");
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            string codigo = ObtenerCodigoSeleccionado();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Seleccione un expediente o ingrese su código.", "Editar expediente");
                return;
            }

            try
            {
                string error = servicio.Modificar(codigo, txtNombre.Text, txtDni.Text, cmbTipo.Text, txtAsunto.Text);
                if (error != "")
                {
                    MessageBox.Show(error, "No se pudo editar");
                    return;
                }

                CargarTabla(servicio.ObtenerTodos());
                MessageBox.Show("Expediente actualizado correctamente.", "Editar expediente");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Error al guardar");
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            string codigo = ObtenerCodigoSeleccionado();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Seleccione un expediente o ingrese su código.", "Eliminar expediente");
                return;
            }

            Expediente encontrado = servicio.BuscarPorCodigo(codigo);
            if (encontrado == null)
            {
                MessageBox.Show("No se encontró un expediente con ese código.", "Eliminar expediente");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar el expediente " + encontrado.Codigo + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                servicio.Eliminar(codigo);
                CargarTabla(servicio.ObtenerTodos());
                txtBuscar.Clear();
                LimpiarCampos();
                MessageBox.Show("Expediente eliminado correctamente.", "Eliminar expediente");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Error al guardar");
            }
        }

        private void BtnEstadisticas_Click(object sender, EventArgs e)
        {
            int[,] estadisticas = servicio.ObtenerEstadisticas();
            string[] estados = { "Registrado", "En proceso", "Atendido", "Rechazado" };
            string texto = "Tipo de documento | " + string.Join(" | ", estados);

            for (int fila = 0; fila < Validador.Tipos.Length; fila++)
            {
                texto += "\n" + Validador.Tipos[fila];
                for (int columna = 0; columna < estados.Length; columna++)
                {
                    texto += " | " + estadisticas[fila, columna];
                }
            }

            MessageBox.Show(texto, "Estadísticas");
        }
    }
}
