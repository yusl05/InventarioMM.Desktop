using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using InventarioMM.Desktop.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InventarioMM.Desktop.Vistas
{
    public partial class MovimientosForm : Form
    {
        private DataGridView dgvMovimientos;
        private TextBox txtBuscar;
        private Label lblRangoFechas;
        private Button btnExportarExcel;
        private Button btnActualizar;

        private DataTable tablaMovimientosCache;
        private bool columnasConfiguradas = false;
        private const string PLACEHOLDER_BUSQUEDA = "Buscar por código o artículo...";

        public MovimientosForm()
        {
            InitializeComponent();
            ConfigurarInterfazMovimientos();
            ConfigurarColumnasGrid();
            _ = CargarHistorialAuditoriaAsync();
        }

        private void ConfigurarInterfazMovimientos()
        {
            this.Text = "InventarioMM - Historial de Movimientos";
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;

            var panelTopActions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(20, 15, 20, 15)
            };
            this.Controls.Add(panelTopActions);

            var panelBusqueda = new Panel
            {
                Location = new Point(20, 16),
                Size = new Size(350, 38),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelTopActions.Controls.Add(panelBusqueda);

            var lblLupa = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Location = new Point(8, 8),
                Size = new Size(25, 25)
            };
            panelBusqueda.Controls.Add(lblLupa);

            txtBuscar = new TextBox
            {
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                Location = new Point(35, 7),
                Size = new Size(305, 25),
                BorderStyle = BorderStyle.None,
                Text = PLACEHOLDER_BUSQUEDA,
                ForeColor = Color.Gray
            };
            txtBuscar.Enter += TxtBuscar_Enter;
            txtBuscar.Leave += TxtBuscar_Leave;
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            panelBusqueda.Controls.Add(txtBuscar);

            lblRangoFechas = new Label
            {
                Text = "Rango de fechas: Cargando...",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(390, 24),
                AutoSize = true
            };
            panelTopActions.Controls.Add(lblRangoFechas);

            var flowAcciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            panelTopActions.Controls.Add(flowAcciones);

            btnActualizar = CrearBotonAccion("🔄 Actualizar", Color.FromArgb(13, 110, 253));
            btnExportarExcel = CrearBotonAccion("📊 Exportar Excel", Color.FromArgb(40, 167, 69));

            flowAcciones.Controls.Add(btnActualizar);
            flowAcciones.Controls.Add(btnExportarExcel);

            btnActualizar.Click += async (s, e) => await CargarHistorialAuditoriaAsync();
            btnExportarExcel.Click += (s, e) => ExportarExcel();

            var panelGridContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 15, 20, 20),
                BackColor = Color.FromArgb(245, 247, 250)
            };
            this.Controls.Add(panelGridContainer);
            panelGridContainer.BringToFront();

            dgvMovimientos = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 40
            };
            dgvMovimientos.RowTemplate.Height = 32;

            dgvMovimientos.RowsDefaultCellStyle.BackColor = Color.White;
            dgvMovimientos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 248);
            dgvMovimientos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvMovimientos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 235, 240);
            dgvMovimientos.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            dgvMovimientos.DataBindingComplete += (s, e) => dgvMovimientos.ClearSelection();
            panelGridContainer.Controls.Add(dgvMovimientos);
        }

        private Button CrearBotonAccion(string texto, Color colorFondo)
        {
            var btn = new Button
            {
                Text = texto,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = colorFondo,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(140, 38),
                Margin = new Padding(8, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ConfigurarColumnasGrid()
        {
            if (columnasConfiguradas) return;

            dgvMovimientos.Columns.Clear();

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id",
                DataPropertyName = "id",
                Visible = false
            });

            var colFecha = new DataGridViewTextBoxColumn
            {
                Name = "fecha",
                DataPropertyName = "fecha",
                HeaderText = "Fecha y Hora",
                Width = 185,
                Resizable = DataGridViewTriState.False
            };
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            colFecha.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMovimientos.Columns.Add(colFecha);

            var colUsuario = new DataGridViewTextBoxColumn
            {
                Name = "usuario",
                DataPropertyName = "usuario",
                HeaderText = "Usuario",
                Width = 135,
                Resizable = DataGridViewTriState.False
            };
            colUsuario.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMovimientos.Columns.Add(colUsuario);

            var colAccion = new DataGridViewTextBoxColumn
            {
                Name = "accion",
                DataPropertyName = "accion",
                HeaderText = "Acción",
                Width = 120,
                Resizable = DataGridViewTriState.False
            };
            colAccion.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMovimientos.Columns.Add(colAccion);

            var colCodigo = new DataGridViewTextBoxColumn
            {
                Name = "codigo",
                DataPropertyName = "codigo",
                HeaderText = "Código",
                Width = 125,
                Resizable = DataGridViewTriState.False
            };
            colCodigo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMovimientos.Columns.Add(colCodigo);

            var colArticulo = new DataGridViewTextBoxColumn
            {
                Name = "articulo",
                DataPropertyName = "articulo",
                HeaderText = "Artículo",
                Width = 280,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Resizable = DataGridViewTriState.False
            };
            dgvMovimientos.Columns.Add(colArticulo);

            var colCantidad = new DataGridViewTextBoxColumn
            {
                Name = "cantidad",
                DataPropertyName = "cantidad",
                HeaderText = "Cantidad",
                Width = 105,
                Resizable = DataGridViewTriState.False
            };
            colCantidad.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMovimientos.Columns.Add(colCantidad);

            var colCostoActual = new DataGridViewTextBoxColumn
            {
                Name = "costo_actual",
                DataPropertyName = "costo_actual",
                HeaderText = "Costo Actual",
                Width = 135,
                Resizable = DataGridViewTriState.False
            };
            colCostoActual.DefaultCellStyle.Format = "C2";
            colCostoActual.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvMovimientos.Columns.Add(colCostoActual);

            var colTotal = new DataGridViewTextBoxColumn
            {
                Name = "total",
                DataPropertyName = "total",
                HeaderText = "Total",
                Width = 145,
                Resizable = DataGridViewTriState.False
            };
            colTotal.DefaultCellStyle.Format = "C2";
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvMovimientos.Columns.Add(colTotal);

            columnasConfiguradas = true;
        }

        private async Task CargarHistorialAuditoriaAsync()
        {
            try
            {
                var supabase = await SupabaseService.GetInstanceAsync();

                var responseAuditoria = await supabase.From<Auditoria>()
                    .Order("fecha", Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                // Solo entradas y salidas de artículos
                var movimientosES = responseAuditoria.Models
                    .Where(a => string.Equals(a.Accion, "MOVIMIENTO_ENTRADA", StringComparison.OrdinalIgnoreCase)
                             || string.Equals(a.Accion, "MOVIMIENTO_SALIDA", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Resolver nombres de usuario
                Dictionary<string, string> diccionarioPerfiles = new Dictionary<string, string>();
                try
                {
                    var responsePerfiles = await supabase.From<Perfil>().Get();
                    diccionarioPerfiles = responsePerfiles.Models
                        .GroupBy(p => p.Id)
                        .ToDictionary(
                            g => g.Key,
                            g =>
                            {
                                string nombreCompleto = g.First().Usuario ?? "Sistema";
                                return nombreCompleto.Contains("_")
                                    ? nombreCompleto.Split('_')[0]
                                    : nombreCompleto;
                            });
                }
                catch { }

                // Mapa de productos por código para obtener id si no viene en detalles
                Dictionary<string, long> idPorCodigo = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                try
                {
                    var responseProductos = await supabase.From<Producto>().Get();
                    idPorCodigo = responseProductos.Models
                        .Where(p => !string.IsNullOrWhiteSpace(p.Codigo))
                        .GroupBy(p => p.Codigo.Trim(), StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);
                }
                catch { }

                // Mapa de costos actuales por producto_id (fallback para registros viejos sin snapshot)
                Dictionary<long, decimal> costoPorProducto = new Dictionary<long, decimal>();
                try
                {
                    var responseCostos = await supabase.From<ProductoCosto>().Get();
                    costoPorProducto = responseCostos.Models
                        .GroupBy(c => c.ProductoId)
                        .ToDictionary(
                            g => g.Key,
                            g =>
                            {
                                var c = g.First();
                                return c.CostoActual > 0 ? c.CostoActual : c.PrecioBase;
                            });
                }
                catch { }

                if (tablaMovimientosCache == null)
                {
                    tablaMovimientosCache = new DataTable();
                    tablaMovimientosCache.Columns.Add("id", typeof(long));
                    tablaMovimientosCache.Columns.Add("fecha", typeof(DateTime));
                    tablaMovimientosCache.Columns.Add("usuario", typeof(string));
                    tablaMovimientosCache.Columns.Add("accion", typeof(string));
                    tablaMovimientosCache.Columns.Add("codigo", typeof(string));
                    tablaMovimientosCache.Columns.Add("articulo", typeof(string));
                    tablaMovimientosCache.Columns.Add("cantidad", typeof(int));
                    tablaMovimientosCache.Columns.Add("costo_actual", typeof(decimal));
                    tablaMovimientosCache.Columns.Add("total", typeof(decimal));
                }
                else
                {
                    tablaMovimientosCache.Clear();
                }

                foreach (var item in movimientosES)
                {
                    DateTime fechaParsed = DateTime.TryParse(item.Fecha, out var parsed) ? parsed : DateTime.Now;

                    string nombreUsuario = "Sistema";
                    if (!string.IsNullOrEmpty(item.UsuarioId))
                    {
                        nombreUsuario = diccionarioPerfiles.TryGetValue(item.UsuarioId, out var perfilLimpio)
                            ? perfilLimpio
                            : item.UsuarioId.Substring(0, Math.Min(6, item.UsuarioId.Length)) + "...";
                    }

                    string accionAmigable = string.Equals(item.Accion, "MOVIMIENTO_ENTRADA", StringComparison.OrdinalIgnoreCase)
                        ? "Entrada"
                        : "Salida";

                    long productoId = ExtraerProductoId(item.Detalles);

                    if (productoId <= 0 && !string.IsNullOrWhiteSpace(item.Codigo) && idPorCodigo.TryGetValue(item.Codigo.Trim(), out var idEncontrado))
                        productoId = idEncontrado;

                    decimal costoFallback = costoPorProducto.TryGetValue(productoId, out var costo) ? costo : 0m;
                    var (cantidad, costoActual, total) = ExtraerDatosMovimiento(item.Detalles, costoFallback);

                    tablaMovimientosCache.Rows.Add(
                        item.Id,
                        fechaParsed.ToLocalTime(),
                        nombreUsuario,
                        accionAmigable,
                        item.Codigo ?? "N/A",
                        item.Articulo ?? "N/A",
                        cantidad,
                        costoActual,
                        total
                    );
                }

                if (dgvMovimientos.DataSource != tablaMovimientosCache)
                    dgvMovimientos.DataSource = tablaMovimientosCache;

                ActualizarRangoFechas(movimientosES);
                FiltrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el historial de movimientos:\n" + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static (int cantidad, decimal costo, decimal total) ExtraerDatosMovimiento(
            object detallesObj,
            decimal costoFallback)
        {
            int cantidad = 0;
            decimal costo = costoFallback;
            decimal? totalGuardado = null;

            if (detallesObj != null)
            {
                try
                {
                    var jObj = JObject.Parse(JsonConvert.SerializeObject(detallesObj));
                    int.TryParse(jObj["cantidad"]?.ToString(), out cantidad);

                    if (decimal.TryParse(jObj["costo_actual"]?.ToString(), out var costoSnap))
                        costo = costoSnap;

                    if (decimal.TryParse(jObj["total"]?.ToString(), out var totalSnap))
                        totalGuardado = totalSnap;
                }
                catch { }
            }

            decimal total = totalGuardado ?? (cantidad * costo);
            return (cantidad, costo, total);
        }

        private long ExtraerProductoId(object detallesObj)
        {
            if (detallesObj == null) return 0L;
            try
            {
                var jObj = JObject.Parse(JsonConvert.SerializeObject(detallesObj));
                string raw = jObj["producto_id"]?.ToString() ?? jObj["ProductoId"]?.ToString();
                return long.TryParse(raw, out long id) ? id : 0L;
            }
            catch { return 0L; }
        }

        private void ActualizarRangoFechas(List<Auditoria> lista)
        {
            if (lista == null || lista.Count == 0)
            {
                lblRangoFechas.Text = "Rango: Sin entradas/salidas";
                return;
            }

            var fechasValidas = lista
                .Select(a => DateTime.TryParse(a.Fecha, out var f) ? f : DateTime.Now)
                .ToList();

            var fechaMin = fechasValidas.Min().ToLocalTime().ToString("dd/MM/yyyy");
            var fechaMax = fechasValidas.Max().ToLocalTime().ToString("dd/MM/yyyy");

            lblRangoFechas.Text = fechaMin == fechaMax ? $"Rango: {fechaMin}" : $"Rango: del {fechaMin} al {fechaMax}";
        }

        private void TxtBuscar_Enter(object sender, EventArgs e)
        {
            if (txtBuscar.Text == PLACEHOLDER_BUSQUEDA)
            {
                txtBuscar.Text = "";
                txtBuscar.ForeColor = Color.Black;
            }
        }

        private void TxtBuscar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = PLACEHOLDER_BUSQUEDA;
                txtBuscar.ForeColor = Color.Gray;
                FiltrarDatos();
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text != PLACEHOLDER_BUSQUEDA)
                FiltrarDatos();
        }

        private void FiltrarDatos()
        {
            if (tablaMovimientosCache == null) return;

            string busqueda = txtBuscar.Text.Trim().Replace("'", "''");
            if (string.IsNullOrWhiteSpace(busqueda) || txtBuscar.Text == PLACEHOLDER_BUSQUEDA)
            {
                tablaMovimientosCache.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                tablaMovimientosCache.DefaultView.RowFilter =
                    $"articulo LIKE '%{busqueda}%' OR codigo LIKE '%{busqueda}%' OR accion LIKE '%{busqueda}%' OR usuario LIKE '%{busqueda}%'";
            }
        }

        private void ExportarExcel()
        {
            if (dgvMovimientos.Rows.Count == 0)
            {
                MessageBox.Show("No hay registros en el historial para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Archivos de Excel (*.xlsx)|*.xlsx";
                saveDialog.Title = "Guardar Reporte de Movimientos";
                saveDialog.FileName = $"Reporte_Movimientos_{DateTime.Now:ddMMyyyy_HHmmss}.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var hoja = workbook.Worksheets.Add("Entradas y Salidas");

                            hoja.Cell(1, 1).Value = "Fecha y Hora";
                            hoja.Cell(1, 2).Value = "Usuario";
                            hoja.Cell(1, 3).Value = "Acción";
                            hoja.Cell(1, 4).Value = "Código";
                            hoja.Cell(1, 5).Value = "Artículo";
                            hoja.Cell(1, 6).Value = "Cantidad";
                            hoja.Cell(1, 7).Value = "Costo Actual";
                            hoja.Cell(1, 8).Value = "Total";

                            var header = hoja.Row(1);
                            header.Style.Font.Bold = true;
                            header.Style.Font.FontName = "Segoe UI";
                            header.Style.Font.FontSize = 11;
                            header.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 225, 230);

                            int filaExcel = 2;
                            foreach (DataGridViewRow row in dgvMovimientos.Rows)
                            {
                                if (row.IsNewRow) continue;

                                hoja.Cell(filaExcel, 1).Value = row.Cells["fecha"].Value?.ToString();
                                hoja.Cell(filaExcel, 2).Value = row.Cells["usuario"].Value?.ToString();
                                hoja.Cell(filaExcel, 3).Value = row.Cells["accion"].Value?.ToString();
                                hoja.Cell(filaExcel, 4).Value = row.Cells["codigo"].Value?.ToString();
                                hoja.Cell(filaExcel, 5).Value = row.Cells["articulo"].Value?.ToString();
                                hoja.Cell(filaExcel, 6).Value = Convert.ToInt32(row.Cells["cantidad"].Value ?? 0);
                                hoja.Cell(filaExcel, 7).Value = Convert.ToDecimal(row.Cells["costo_actual"].Value ?? 0m);
                                hoja.Cell(filaExcel, 8).Value = Convert.ToDecimal(row.Cells["total"].Value ?? 0m);

                                hoja.Row(filaExcel).Style.Font.FontName = "Segoe UI";
                                hoja.Row(filaExcel).Style.Font.FontSize = 10;
                                filaExcel++;
                            }

                            hoja.Columns().AdjustToContents();
                            workbook.SaveAs(saveDialog.FileName);
                        }

                        MessageBox.Show("El reporte de Excel se generó correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al generar el archivo Excel:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}