using InventarioMM.Desktop.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventarioMM.Desktop.Vistas
{
    public partial class KardexForm : Form
    {
        private readonly long _productoId;
        private readonly string _codigoInicial;
        private readonly string _articuloInicial;

        private Label lblTitulo;
        private Label lblFechas;
        private DataGridView dgvKardex;
        private Label lblResumenEntradas;
        private Label lblResumenSalidas;
        private Label lblValorTotal;

        public KardexForm(long productoId, string codigo, string articulo)
        {
            InitializeComponent();
            _productoId = productoId;
            _codigoInicial = codigo ?? "";
            _articuloInicial = articulo ?? "";

            ConstruirInterfaz();
            ConfigurarColumnas();
            _ = CargarKardexAsync();
        }

        private void ConstruirInterfaz()
        {
            this.Text = $"Kardex - {_codigoInicial} {_articuloInicial}".Trim();
            this.Size = new Size(1060, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 250);

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 86,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(20, 14, 20, 14)
            };
            this.Controls.Add(panelTop);

            lblTitulo = new Label
            {
                Text = $"Kardex: [{_codigoInicial}] {_articuloInicial}",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 14),
                AutoSize = true
            };
            panelTop.Controls.Add(lblTitulo);

            lblFechas = new Label
            {
                Text = "Fecha de creación: Cargando...  |  Fecha de baja: —",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(210, 216, 224),
                Location = new Point(20, 48),
                AutoSize = true
            };
            panelTop.Controls.Add(lblFechas);

            var panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.FromArgb(235, 240, 245),
                Padding = new Padding(20, 16, 20, 16)
            };
            this.Controls.Add(panelBottom);

            lblResumenEntradas = new Label
            {
                Text = "Entradas: 0",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 135, 84),
                Location = new Point(20, 20),
                AutoSize = true
            };
            panelBottom.Controls.Add(lblResumenEntradas);

            lblResumenSalidas = new Label
            {
                Text = "Salidas: 0",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69),
                Location = new Point(210, 20),
                AutoSize = true
            };
            panelBottom.Controls.Add(lblResumenSalidas);

            lblValorTotal = new Label
            {
                Text = "Valor total de inventario: $0.00",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Location = new Point(430, 19),
                AutoSize = true
            };
            panelBottom.Controls.Add(lblValorTotal);

            var panelGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 14, 16, 14),
                BackColor = Color.FromArgb(245, 247, 250)
            };
            this.Controls.Add(panelGrid);
            panelGrid.BringToFront();

            dgvKardex = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 38
            };
            dgvKardex.RowTemplate.Height = 30;
            dgvKardex.RowsDefaultCellStyle.BackColor = Color.White;
            dgvKardex.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 248);
            dgvKardex.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvKardex.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvKardex.DataBindingComplete += (s, e) => dgvKardex.ClearSelection();
            panelGrid.Controls.Add(dgvKardex);
        }

        private void ConfigurarColumnas()
        {
            dgvKardex.Columns.Clear();

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "fecha",
                DataPropertyName = "fecha",
                HeaderText = "Fecha y Hora",
                Width = 175,
                DefaultCellStyle = { Format = "dd/MM/yyyy hh:mm tt", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "usuario",
                DataPropertyName = "usuario",
                HeaderText = "Usuario",
                Width = 130,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "evento",
                DataPropertyName = "evento",
                HeaderText = "Evento",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cantidad",
                DataPropertyName = "cantidad",
                HeaderText = "Cantidad",
                Width = 95,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "costo_actual",
                DataPropertyName = "costo_actual",
                HeaderText = "Costo Actual",
                Width = 125,
                DefaultCellStyle = { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "total",
                DataPropertyName = "total",
                HeaderText = "Total",
                Width = 125,
                DefaultCellStyle = { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvKardex.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "detalle",
                DataPropertyName = "detalle",
                HeaderText = "Detalle",
                Width = 320,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private async Task CargarKardexAsync()
        {
            try
            {
                var supabase = await SupabaseService.GetInstanceAsync();

                var prodResp = await supabase.From<Producto>()
                    .Where(p => p.Id == _productoId)
                    .Get();
                var producto = prodResp.Models.FirstOrDefault();

                int stockActual = producto?.Stock ?? 0;
                string creadoTxt = producto?.CreadoEn.HasValue == true
                    ? producto.CreadoEn.Value.ToLocalTime().ToString("dd/MM/yyyy hh:mm tt")
                    : "No disponible";
                string bajaTxt = producto?.FechaBaja.HasValue == true
                    ? producto.FechaBaja.Value.ToLocalTime().ToString("dd/MM/yyyy hh:mm tt")
                    : (producto?.Activo == false ? "Dado de baja" : "Activo");

                lblFechas.Text = $"Fecha de creación: {creadoTxt}  |  Estado/Baja: {bajaTxt}  |  Existencia: {stockActual}";

                decimal costoActual = 0m;
                try
                {
                    var costoResp = await supabase.From<ProductoCosto>()
                        .Where(c => c.ProductoId == _productoId)
                        .Get();
                    var costoObj = costoResp.Models.FirstOrDefault();
                    if (costoObj != null)
                        costoActual = costoObj.CostoActual > 0 ? costoObj.CostoActual : costoObj.PrecioBase;
                }
                catch { }

                Dictionary<string, string> perfiles = new Dictionary<string, string>();
                try
                {
                    var perfResp = await supabase.From<Perfil>().Get();
                    perfiles = perfResp.Models
                        .GroupBy(p => p.Id)
                        .ToDictionary(
                            g => g.Key,
                            g =>
                            {
                                var u = g.First().Usuario ?? "Sistema";
                                return u.Contains("_") ? u.Split('_')[0] : u;
                            });
                }
                catch { }

                var audResp = await supabase.From<Auditoria>()
                    .Order("fecha", Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                string idStr = _productoId.ToString();
                var registros = audResp.Models
                    .Where(a =>
                        (a.Tabla == "productos" && (a.Codigo == _codigoInicial || a.Articulo == _articuloInicial))
                        || (a.Tabla == "productos_costos" && ExtraerProductoId(a.Detalles) == idStr))
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("fecha", typeof(DateTime));
                dt.Columns.Add("usuario", typeof(string));
                dt.Columns.Add("evento", typeof(string));
                dt.Columns.Add("cantidad", typeof(int));
                dt.Columns.Add("costo_actual", typeof(decimal));
                dt.Columns.Add("total", typeof(decimal));
                dt.Columns.Add("detalle", typeof(string));

                int totalEntradas = 0;
                int totalSalidas = 0;
                decimal sumaTotalEntradas = 0m;
                decimal sumaTotalSalidas = 0m;

                foreach (var reg in registros)
                {
                    if (EsSoloCambioTecnico(reg)) continue;

                    DateTime fecha = DateTime.TryParse(reg.Fecha, out var f) ? f.ToLocalTime() : DateTime.Now;
                    string usuario = !string.IsNullOrEmpty(reg.UsuarioId) && perfiles.TryGetValue(reg.UsuarioId, out var u)
                        ? u
                        : "Sistema";

                    int cantidad = 0;
                    string evento = FormatearEvento(reg, out cantidad);
                    string detalle = FormatearDetalle(reg);

                    bool esMovimiento = reg.Accion == "MOVIMIENTO_ENTRADA" || reg.Accion == "MOVIMIENTO_SALIDA";
                    if (!esMovimiento && string.IsNullOrWhiteSpace(detalle) && evento == "Edición")
                        continue;

                    decimal costoFila = costoActual;
                    decimal totalFila = 0m;

                    if (esMovimiento)
                    {
                        var datosMov = ExtraerDatosMovimiento(reg.Detalles, costoActual);
                        cantidad = datosMov.cantidad;
                        costoFila = datosMov.costo;
                        totalFila = datosMov.total;

                        if (reg.Accion == "MOVIMIENTO_ENTRADA")
                        {
                            totalEntradas += cantidad;
                            sumaTotalEntradas += totalFila;
                        }
                        else
                        {
                            totalSalidas += cantidad;
                            sumaTotalSalidas += totalFila;
                        }
                    }

                    bool esDuplicadoReciente = dt.AsEnumerable().Any(r =>
                        r.Field<string>("evento") == evento &&
                        r.Field<string>("detalle") == detalle &&
                        Math.Abs((r.Field<DateTime>("fecha") - fecha).TotalSeconds) <= 3);

                    if (esDuplicadoReciente) continue;

                    dt.Rows.Add(fecha, usuario, evento, cantidad, costoFila, totalFila, detalle);
                }

                decimal valorTotalInventario = sumaTotalEntradas - sumaTotalSalidas;

                dgvKardex.DataSource = dt;
                lblResumenEntradas.Text = $"Entradas: {totalEntradas}";
                lblResumenSalidas.Text = $"Salidas: {totalSalidas}";
                lblValorTotal.Text = $"Valor total de inventario: {valorTotalInventario:C2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el Kardex:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ExtraerProductoId(object detalles)
        {
            if (detalles == null) return "";
            try
            {
                var j = JObject.Parse(JsonConvert.SerializeObject(detalles));
                return j["nuevos"]?["producto_id"]?.ToString()
                    ?? j["anteriores"]?["producto_id"]?.ToString()
                    ?? "";
            }
            catch { return ""; }
        }

        private string FormatearEvento(Auditoria reg, out int cantidad)
        {
            cantidad = 0;
            switch ((reg.Accion ?? "").ToUpperInvariant())
            {
                case "MOVIMIENTO_ENTRADA":
                    cantidad = ExtraerEntero(reg.Detalles, "cantidad");
                    return "Entrada";
                case "MOVIMIENTO_SALIDA":
                    cantidad = ExtraerEntero(reg.Detalles, "cantidad");
                    return "Salida";
                case "INSERT":
                    return reg.Tabla == "productos" ? "Creación" : "Alta de costos";
                case "DELETE":
                    return "Baja / Eliminación";
                case "UPDATE":
                    return InterpretarCambioUpdate(reg.Detalles);
                default:
                    return reg.Accion ?? "Evento";
            }
        }

        private int ExtraerEntero(object detalles, string campo)
        {
            if (detalles == null) return 0;
            try
            {
                var j = JObject.Parse(JsonConvert.SerializeObject(detalles));
                return int.TryParse(j[campo]?.ToString(), out int v) ? v : 0;
            }
            catch { return 0; }
        }

        private string InterpretarCambioUpdate(object detalles)
        {
            if (detalles == null) return "Edición";
            try
            {
                var j = JObject.Parse(JsonConvert.SerializeObject(detalles));
                var ant = j["anteriores"] as JObject;
                var nue = j["nuevos"] as JObject;
                if (ant == null || nue == null) return "Edición";

                if (nue["activo"]?.ToString()?.ToLower() == "false" && ant["activo"]?.ToString()?.ToLower() != "false")
                    return "Baja lógica";

                var cambios = new List<string>();
                if (ant["articulo"]?.ToString() != nue["articulo"]?.ToString()) cambios.Add("Nombre");
                if (ant["codigo"]?.ToString() != nue["codigo"]?.ToString()) cambios.Add("Código");
                if (ant["costo_actual"]?.ToString() != nue["costo_actual"]?.ToString()) cambios.Add("Costo Actual");
                if (ant["precio_base"]?.ToString() != nue["precio_base"]?.ToString()) cambios.Add("Precio Ref.");

                return cambios.Count > 0 ? "Edición: " + string.Join(", ", cambios) : "Edición";
            }
            catch { return "Edición"; }
        }

        private string FormatearDetalle(Auditoria reg)
        {
            if (reg.Detalles == null) return string.Empty;
            try
            {
                var j = JObject.Parse(JsonConvert.SerializeObject(reg.Detalles));
                if (reg.Accion == "MOVIMIENTO_ENTRADA" || reg.Accion == "MOVIMIENTO_SALIDA")
                    return $"Motivo: {j["motivo"]} | Stock: {j["stock_anterior"]} -> {j["stock_nuevo"]}";

                var ant = j["anteriores"] as JObject;
                var nue = j["nuevos"] as JObject;
                if (ant != null && nue != null)
                {
                    var partes = new List<string>();
                    foreach (var campo in new[] { "codigo", "articulo", "categoria", "costo_actual", "precio_base", "activo" })
                    {
                        var vAnt = ant[campo]?.ToString();
                        var vNue = nue[campo]?.ToString();
                        if (vAnt != vNue)
                            partes.Add($"{campo}: {vAnt ?? "—"} -> {vNue ?? "—"}");
                    }
                    if (partes.Count > 0) return string.Join(" | ", partes);
                }
                return string.Empty;
            }
            catch { return string.Empty; }
        }

        private static bool EsSoloCambioTecnico(Auditoria reg)
        {
            if (!string.Equals(reg.Accion, "UPDATE", StringComparison.OrdinalIgnoreCase) || reg.Detalles == null)
                return false;

            try
            {
                var j = JObject.Parse(JsonConvert.SerializeObject(reg.Detalles));
                var ant = j["anteriores"] as JObject;
                var nue = j["nuevos"] as JObject;
                if (ant == null || nue == null) return true;

                var camposRelevantes = new[] { "codigo", "articulo", "categoria", "costo_actual", "precio_base", "activo" };
                bool hayCambioRelevante = camposRelevantes.Any(c => ant[c]?.ToString() != nue[c]?.ToString());
                return !hayCambioRelevante;
            }
            catch { return false; }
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
    }
}