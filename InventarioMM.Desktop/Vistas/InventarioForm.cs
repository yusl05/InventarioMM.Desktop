using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventarioMM.Desktop.Models;
using Newtonsoft.Json;

namespace InventarioMM.Desktop.Vistas
{
    public partial class InventarioForm : Form
    {
                private ContextMenuStrip menuContextualGrid;
        private DataGridView dgvInventario;
        private TextBox txtBuscar;
        private Panel panelTopActions;
        private Panel panelFiltros;
        private Panel panelBottomBar;

        // Botones superiores
        private Button btnActualizar;
        private Button btnRegistrar;
        private Button btnEditar;
        private Button btnEliminar;

        // Controles de la barra inferior y filtros
        private Button btnToggleFiltros;
        private Button btnEntrada;
        private Button btnSalida;
        private ComboBox cmbCategorias;
        private NumericUpDown numStockMax;
        private CheckBox chkActivarStock;
        private Button btnAplicarFiltros;
        private Button btnLimpiarFiltros;

        private DataTable tablaProductosCache;
        private bool columnasConfiguradas = false;

        public InventarioForm()
        {
            InitializeComponent();
            ConfigurarInterfazInventario();
            ConfigurarColumnasInventario();
            ConfigurarMenuContextualInventario(); 

            this.Shown += (s, e) => AjustarAnchoArticuloSinAutoSize();
            dgvInventario.DataBindingComplete += (s, e) =>
            {
                dgvInventario.ClearSelection();
                AjustarAnchoArticuloSinAutoSize();
            };

            _ = CargarDatosInventarioAsync();
        }

        private void ConfigurarInterfazInventario()
        {
            this.Text = "InventarioMM - Control de Inventarios";
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ==========================================
            // 1. CONTENEDOR CON MARGEN LATERAL + GRID
            // ==========================================
            var panelGridWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 0),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            dgvInventario = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing,
                ColumnHeadersHeight = 38
            };
            dgvInventario.RowTemplate.Height = 30;
            dgvInventario.RowsDefaultCellStyle.BackColor = Color.White;
            dgvInventario.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 248);
            dgvInventario.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvInventario.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            dgvInventario.CellDoubleClick += async (s, e) => await EditarCostoActualDesdeGridAsync(e);

            panelGridWrapper.Controls.Add(dgvInventario);
            this.Controls.Add(panelGridWrapper);

            // ==========================================
            // 2. PANEL DESPLEGABLE DE FILTROS AVANZADOS (Dock.Bottom)
            // ==========================================
            panelFiltros = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(225, 230, 238),
                Visible = false
            };
            this.Controls.Add(panelFiltros);

            var flowFiltros = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(15, 12, 15, 12),
                BackColor = Color.Transparent
            };
            panelFiltros.Controls.Add(flowFiltros);

            var lblCat = new Label { Text = "Categoría:", AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 5, 5, 0) };
            cmbCategorias = new ComboBox { Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 20, 0) };

            var lblStock = new Label { Text = "Stock máx:", AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 5, 5, 0) };
            numStockMax = new NumericUpDown { Size = new Size(70, 25), Maximum = 1000, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(0, 2, 20, 0) };

            chkActivarStock = new CheckBox { Text = "Filtrar stock", AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Margin = new Padding(0, 5, 20, 0) };

            btnAplicarFiltros = new Button { Text = "Aplicar", Size = new Size(90, 30), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Margin = new Padding(0, 0, 10, 0), Cursor = Cursors.Hand };
            btnAplicarFiltros.Click += (s, e) => AplicarFiltrosCombinados();

            btnLimpiarFiltros = new Button { Text = "Limpiar", Size = new Size(85, 30), Font = new Font("Segoe UI", 9f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnLimpiarFiltros.Click += (s, e) =>
            {
                txtBuscar.Clear();
                if (cmbCategorias.Items.Count > 0) cmbCategorias.SelectedIndex = 0;
                chkActivarStock.Checked = false;
                numStockMax.Value = 0;
                AplicarFiltrosCombinados();
            };

            flowFiltros.Controls.AddRange(new Control[] { lblCat, cmbCategorias, lblStock, numStockMax, chkActivarStock, btnAplicarFiltros, btnLimpiarFiltros });

            // ==========================================
            // 3. PANEL INFERIOR PARA FILTROS Y MOVIMIENTOS (Dock.Bottom)
            // ==========================================
            panelBottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(235, 240, 245)
            };
            this.Controls.Add(panelBottomBar);

            btnToggleFiltros = new Button
            {
                Text = "🔍 Filtros",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(20, 12),
                Size = new Size(110, 35),
                Cursor = Cursors.Hand
            };
            btnToggleFiltros.Click += (s, e) => TogglePanelFiltros();
            panelBottomBar.Controls.Add(btnToggleFiltros);

            btnSalida = new Button
            {
                Text = "⬆ Salida",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Right,
                Size = new Size(110, 60),
                Cursor = Cursors.Hand
            };
            btnSalida.FlatAppearance.BorderSize = 0;
            btnSalida.Click += async (s, e) => await EjecutarMovimientoInventarioAsync("salida");
            panelBottomBar.Controls.Add(btnSalida);

            btnEntrada = new Button
            {
                Text = "⬇ Entrada",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 167, 69),
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Right,
                Size = new Size(110, 60),
                Cursor = Cursors.Hand
            };
            btnEntrada.FlatAppearance.BorderSize = 0;
            btnEntrada.Click += async (s, e) => await EjecutarMovimientoInventarioAsync("entrada");
            panelBottomBar.Controls.Add(btnEntrada);

            // ==========================================
            // 4. PANEL SUPERIOR DE ACCIONES (Dock.Top)
            // ==========================================
            panelTopActions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(15, 12, 15, 12)
            };
            this.Controls.Add(panelTopActions);

            var panelBusqueda = new Panel
            {
                Location = new Point(20, 15),
                Size = new Size(350, 36),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelTopActions.Controls.Add(panelBusqueda);

            var lblLupa = new Label { Text = "🔍", Font = new Font("Segoe UI", 10), Location = new Point(8, 7), Size = new Size(25, 25) };
            panelBusqueda.Controls.Add(lblLupa);

            txtBuscar = new TextBox { Font = new Font("Segoe UI", 10.5f), Location = new Point(35, 6), Size = new Size(305, 25), BorderStyle = BorderStyle.None };
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            panelBusqueda.Controls.Add(txtBuscar);

            var flowAcciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            panelTopActions.Controls.Add(flowAcciones);

            btnEliminar = CrearBotonAccion("🗑 Eliminar", Color.FromArgb(220, 53, 69));
            btnEditar = CrearBotonAccion("✏️ Editar", Color.FromArgb(255, 193, 7));
            btnRegistrar = CrearBotonAccion("➕ Registrar", Color.FromArgb(40, 167, 69));
            btnActualizar = CrearBotonAccion("🔄 Actualizar", Color.FromArgb(13, 110, 253));

            flowAcciones.Controls.AddRange(new Control[] { btnEliminar, btnEditar, btnRegistrar, btnActualizar });

            btnActualizar.Click += async (s, e) => await CargarDatosInventarioAsync();

            btnRegistrar.Click += (s, e) =>
            {
                var formAgregar = new AgregarForm();
                if (formAgregar.ShowDialog() == DialogResult.OK)
                    _ = CargarDatosInventarioAsync();
            };

            btnEditar.Click += (s, e) =>
            {
                if (dgvInventario.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un producto de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = dgvInventario.SelectedRows[0];
                long id = Convert.ToInt64(row.Cells["id"].Value);
                string codigo = row.Cells["codigo"].Value?.ToString() ?? "";
                string articulo = row.Cells["articulo"].Value?.ToString() ?? "";
                string categoria = row.Cells["categoria"].Value?.ToString() ?? "";

                double precioReferencia = 0.0;
                if (row.Cells["precio_base"].Value != null && row.Cells["precio_base"].Value != DBNull.Value)
                    precioReferencia = Convert.ToDouble(row.Cells["precio_base"].Value);

                double costoActual = 0.0;
                if (row.Cells["costo_actual"].Value != null && row.Cells["costo_actual"].Value != DBNull.Value)
                    costoActual = Convert.ToDouble(row.Cells["costo_actual"].Value);

                var formEditar = new AgregarForm(id, codigo, articulo, categoria, precioReferencia, costoActual);
                if (formEditar.ShowDialog() == DialogResult.OK)
                    _ = CargarDatosInventarioAsync();
            };

            btnEliminar.Click += async (s, e) => await EliminarProductoSeleccionadoAsync();
        }

        private void ConfigurarColumnasInventario()
        {
            if (columnasConfiguradas) return;

            dgvInventario.Columns.Clear();
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvInventario.ColumnHeadersHeight = 38;
            dgvInventario.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { Name = "id", DataPropertyName = "id", Visible = false });

            dgvInventario.Columns.Add(CrearColumnaFija("codigo", "Código", 120, DataGridViewContentAlignment.MiddleLeft));
            dgvInventario.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "articulo",
                DataPropertyName = "articulo",
                HeaderText = "Artículo",
                Width = 225,
                MinimumWidth = 180,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Resizable = DataGridViewTriState.False
            });
            dgvInventario.Columns.Add(CrearColumnaFija("categoria", "Categoría", 145, DataGridViewContentAlignment.MiddleLeft));
            dgvInventario.Columns.Add(CrearColumnaFija("stock", "Existencia", 98, DataGridViewContentAlignment.MiddleCenter));
            dgvInventario.Columns.Add(CrearColumnaFija("costo_actual", "Costo Actual", 118, DataGridViewContentAlignment.MiddleRight, "C2"));
            dgvInventario.Columns.Add(CrearColumnaFija("precio_base", "Precio de Referencia", 172, DataGridViewContentAlignment.MiddleRight, "C2"));
            dgvInventario.Columns.Add(CrearColumnaFija("precio12meses", "Precio 12 Meses", 142, DataGridViewContentAlignment.MiddleRight, "C2"));
            dgvInventario.Columns.Add(CrearColumnaFija("precio3meses", "Precio 3 Meses", 142, DataGridViewContentAlignment.MiddleRight, "C2"));

            var colContado = CrearColumnaFija("precio_venta", "Precio Contado", 156, DataGridViewContentAlignment.MiddleRight, "C2");
            colContado.DefaultCellStyle.Padding = new Padding(0, 0, 8, 0);
            dgvInventario.Columns.Add(colContado);

            this.Resize -= InventarioForm_Resize;
            this.Resize += InventarioForm_Resize;
            AjustarAnchoArticuloSinAutoSize();

            columnasConfiguradas = true;
        }

        private DataGridViewTextBoxColumn CrearColumnaFija(
            string name,
            string headerText,
            int width,
            DataGridViewContentAlignment alignment,
            string format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = name,
                HeaderText = headerText,
                Width = width,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Resizable = DataGridViewTriState.False
            };
            col.DefaultCellStyle.Alignment = alignment;
            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;
            return col;
        }

        private void InventarioForm_Resize(object sender, EventArgs e)
        {
            AjustarAnchoArticuloSinAutoSize();
        }

        private void AjustarAnchoArticuloSinAutoSize()
        {
            if (dgvInventario?.Columns == null || !dgvInventario.Columns.Contains("articulo")) return;

            var colArticulo = dgvInventario.Columns["articulo"];
            if (!colArticulo.Visible) return;

            var vScroll = dgvInventario.Controls.OfType<VScrollBar>().FirstOrDefault();
            bool scrollVisible = (vScroll != null && vScroll.Visible) || (dgvInventario.RowCount > 15);
            int anchoScroll = scrollVisible ? SystemInformation.VerticalScrollBarWidth + 2 : 2;

            int anchoDisponible = dgvInventario.ClientSize.Width - anchoScroll;
            if (anchoDisponible <= 0) return;

            int anchoOtrasColumnas = 0;
            foreach (DataGridViewColumn col in dgvInventario.Columns)
            {
                if (!col.Visible || col.Name == "articulo") continue;
                anchoOtrasColumnas += col.Width;
            }

            int nuevoAncho = anchoDisponible - anchoOtrasColumnas;
            if (nuevoAncho >= 180)
                colArticulo.Width = nuevoAncho;
        }

        private Button CrearBotonAccion(string texto, Color colorFondo) => new Button
        {
            Text = texto,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = colorFondo,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
            Cursor = Cursors.Hand,
            Size = new Size(135, 38),
            Margin = new Padding(8, 2, 0, 2)
        };

        private void TogglePanelFiltros()
        {
            panelFiltros.Visible = !panelFiltros.Visible;
        }

        private async Task CargarCategoriasFiltroAsync(List<Producto> listaProductos)
        {
            try
            {
                string categoriaSeleccionadaPrevia = cmbCategorias.SelectedItem?.ToString();

                var categoriasUnicas = listaProductos
                    .Select(p => p.Categoria?.Trim().ToUpper())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                cmbCategorias.Items.Clear();
                cmbCategorias.Items.Add("TODAS LAS CATEGORIAS");
                foreach (var cat in categoriasUnicas)
                    cmbCategorias.Items.Add(cat);

                if (!string.IsNullOrEmpty(categoriaSeleccionadaPrevia) && cmbCategorias.Items.Contains(categoriaSeleccionadaPrevia))
                    cmbCategorias.SelectedItem = categoriaSeleccionadaPrevia;
                else if (cmbCategorias.Items.Count > 0)
                    cmbCategorias.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar categorías en filtro: " + ex.Message);
            }

            await Task.CompletedTask;
        }

        private async Task CargarDatosInventarioAsync()
        {
            try
            {
                var supabase = await SupabaseService.GetInstanceAsync();

                var responseProductos = await supabase.From<Producto>().Get();
                var listaProductos = responseProductos.Models;
                await CargarCategoriasFiltroAsync(listaProductos);

                var responseRpc = await supabase.Rpc("catalogo_precios", null);

                List<ProductoCosto> listaCostos = new List<ProductoCosto>();
                try
                {
                    var responseCostos = await supabase.From<ProductoCosto>().Get();
                    listaCostos = responseCostos.Models;
                }
                catch
                {
                    // Si el usuario no es admin o RLS bloquea lectura directa, quedan en 0.00
                }

                if (string.IsNullOrWhiteSpace(responseRpc?.Content)) return;

                DataTable dtRpc = JsonConvert.DeserializeObject<DataTable>(responseRpc.Content) ?? new DataTable();

                if (!dtRpc.Columns.Contains("id")) dtRpc.Columns.Add("id", typeof(long));
                if (!dtRpc.Columns.Contains("codigo")) dtRpc.Columns.Add("codigo", typeof(string));
                if (!dtRpc.Columns.Contains("articulo")) dtRpc.Columns.Add("articulo", typeof(string));
                if (!dtRpc.Columns.Contains("categoria")) dtRpc.Columns.Add("categoria", typeof(string));
                if (!dtRpc.Columns.Contains("stock")) dtRpc.Columns.Add("stock", typeof(int));
                if (!dtRpc.Columns.Contains("costo_actual")) dtRpc.Columns.Add("costo_actual", typeof(decimal));
                if (!dtRpc.Columns.Contains("precio_base")) dtRpc.Columns.Add("precio_base", typeof(decimal));
                if (!dtRpc.Columns.Contains("precio12meses")) dtRpc.Columns.Add("precio12meses", typeof(decimal));
                if (!dtRpc.Columns.Contains("precio3meses")) dtRpc.Columns.Add("precio3meses", typeof(decimal));
                if (!dtRpc.Columns.Contains("precio_venta")) dtRpc.Columns.Add("precio_venta", typeof(decimal));

                var mapaCostos = listaCostos
                    .GroupBy(c => c.ProductoId)
                    .ToDictionary(g => g.Key, g => g.First());

                foreach (DataRow row in dtRpc.Rows)
                {
                    long productoId = row["id"] != DBNull.Value ? Convert.ToInt64(row["id"]) : 0L;
                    mapaCostos.TryGetValue(productoId, out var costoObj);

                    row["costo_actual"] = costoObj != null ? costoObj.CostoActual : 0.00m;
                    row["precio_base"] = costoObj != null ? costoObj.PrecioBase : 0.00m;
                }

                tablaProductosCache = dtRpc;

                if (dgvInventario.DataSource != tablaProductosCache)
                    dgvInventario.DataSource = tablaProductosCache;

                AplicarFiltrosCombinados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el inventario: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task EditarCostoActualDesdeGridAsync(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvInventario.Columns[e.ColumnIndex].Name != "costo_actual") return;

            var fila = dgvInventario.Rows[e.RowIndex];
            long productoId = Convert.ToInt64(fila.Cells["id"].Value);
            string articulo = fila.Cells["articulo"].Value?.ToString() ?? "Producto";
            decimal actual = fila.Cells["costo_actual"].Value != null && fila.Cells["costo_actual"].Value != DBNull.Value
                ? Convert.ToDecimal(fila.Cells["costo_actual"].Value)
                : 0m;

            string entrada = Microsoft.VisualBasic.Interaction.InputBox(
                $"Nuevo Costo Actual para [{articulo}] (no modifica precios de clientes):",
                "Actualizar Costo Actual",
                actual.ToString("0.00"));

            if (string.IsNullOrWhiteSpace(entrada)) return;

            if (!decimal.TryParse(entrada.Replace("$", "").Trim(), out decimal nuevoCosto) || nuevoCosto < 0)
            {
                MessageBox.Show("Ingresa un monto válido mayor o igual a 0.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var supabase = await SupabaseService.GetInstanceAsync();
                await supabase.From<ProductoCosto>()
                    .Where(x => x.ProductoId == productoId)
                    .Set(x => x.CostoActual, nuevoCosto)
                    .Set(x => x.ActualizadoEn, DateTime.UtcNow)
                    .Update();

                MessageBox.Show("Costo Actual actualizado sin alterar los precios de clientes.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarDatosInventarioAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar el Costo Actual:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltrosCombinados();
        }

        private void AplicarFiltrosCombinados()
        {
            if (tablaProductosCache == null) return;

            List<string> filtros = new List<string>();

            string textoBusqueda = txtBuscar.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(textoBusqueda))
                filtros.Add($"(articulo LIKE '%{textoBusqueda}%' OR codigo LIKE '%{textoBusqueda}%')");

            string filtroCategoria = cmbCategorias.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(filtroCategoria) && filtroCategoria != "TODAS LAS CATEGORIAS")
                filtros.Add($"categoria = '{filtroCategoria.Replace("'", "''")}'");

            if (chkActivarStock.Checked)
            {
                int stockMax = (int)numStockMax.Value;
                filtros.Add($"stock <= {stockMax}");
            }

            tablaProductosCache.DefaultView.RowFilter = string.Join(" AND ", filtros);
        }

        private async Task EjecutarMovimientoInventarioAsync(string tipoMovimiento)
        {
            if (dgvInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long productoId = Convert.ToInt64(dgvInventario.SelectedRows[0].Cells["id"].Value);
            string articuloNombre = dgvInventario.SelectedRows[0].Cells["articulo"].Value?.ToString() ?? "Producto";

            string inputCantidad = Microsoft.VisualBasic.Interaction.InputBox(
                $"Ingresa la cantidad para la {tipoMovimiento.ToUpper()} de [{articuloNombre}]:",
                $"Movimiento - {tipoMovimiento}", "1");

            if (int.TryParse(inputCantidad, out int cantidad) && cantidad > 0)
            {
                try
                {
                    var supabase = await SupabaseService.GetInstanceAsync();
                    var parametros = new Dictionary<string, object>
                    {
                        { "p_producto_id", productoId },
                        { "p_tipo", tipoMovimiento },
                        { "p_cantidad", cantidad },
                        { "p_motivo", $"Movimiento rápido de {tipoMovimiento}" }
                    };

                    await supabase.Rpc("registrar_movimiento", parametros);
                    MessageBox.Show($"¡{tipoMovimiento.ToUpper()} registrada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarDatosInventarioAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en el movimiento:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task EliminarProductoSeleccionadoAsync()
        {
            if (dgvInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona un producto para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show("¿Estás seguro de eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    long productoId = Convert.ToInt64(dgvInventario.SelectedRows[0].Cells["id"].Value);
                    var supabase = await SupabaseService.GetInstanceAsync();

                    await supabase.From<Producto>()
                        .Where(x => x.Id == productoId)
                        .Delete();

                    MessageBox.Show("¡Producto eliminado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await CargarDatosInventarioAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar el producto:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ConfigurarMenuContextualInventario()
        {
            menuContextualGrid = new ContextMenuStrip();
            var itemKardex = new ToolStripMenuItem("Kardex");
            itemKardex.Click += (s, e) => AbrirKardexArticuloSeleccionado();
            menuContextualGrid.Items.Add(itemKardex);

            dgvInventario.ContextMenuStrip = menuContextualGrid;

            dgvInventario.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvInventario.ClearSelection();
                    dgvInventario.Rows[e.RowIndex].Selected = true;
                    dgvInventario.CurrentCell = dgvInventario.Rows[e.RowIndex].Cells["codigo"];
                }
            };
        }

        private void AbrirKardexArticuloSeleccionado()
        {
            if (dgvInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un artículo para consultar su Kardex.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvInventario.SelectedRows[0];
            long id = Convert.ToInt64(row.Cells["id"].Value);
            string codigo = row.Cells["codigo"].Value?.ToString() ?? "";
            string articulo = row.Cells["articulo"].Value?.ToString() ?? "";
            int stock = row.Cells["stock"].Value != null && row.Cells["stock"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["stock"].Value)
                : 0;
            decimal precioReferencia = row.Cells["precio_base"].Value != null && row.Cells["precio_base"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["precio_base"].Value)
                : 0m;

            using (var kardex = new KardexForm(id, codigo, articulo))
            {
                kardex.ShowDialog(this);
            }
        }
    }
}