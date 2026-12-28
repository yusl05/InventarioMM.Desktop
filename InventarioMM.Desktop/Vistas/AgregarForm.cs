using InventarioMM.Desktop.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventarioMM.Desktop.Vistas
{
    public partial class AgregarForm : Form
    {
        private TextBox txtCodigo;
        private TextBox txtArticulo;
        private ComboBox cmbCategoria;
        private NumericUpDown numPrecioCosto;
        private NumericUpDown numCostoActual;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblTituloForm;

        private bool esModoEdicion = false;
        private long productoIdEditar = 0;

        // ==========================================
        // CONSTRUCTOR 1: MODO REGISTRO (CREAR)
        // ==========================================
        public AgregarForm()
        {
            InitializeComponent();
            esModoEdicion = false;

            ConstruirInterfazBase();
            AplicarConfiguracionModo("Registrar Nuevo Producto", "Guardar Producto", Color.FromArgb(40, 167, 69));
            _ = CargarCategoriasAsync();
        }

        // ==========================================
        // CONSTRUCTOR 2: MODO EDICIÓN (5 PARÁMETROS - COMPATIBLE)
        // ==========================================
        public AgregarForm(long id, string codigo, string articulo, string categoria, double precioCosto)
            : this(id, codigo, articulo, categoria, precioCosto, precioCosto)
        {
        }

        // ==========================================
        // CONSTRUCTOR 3: MODO EDICIÓN (CON COSTO ACTUAL)
        // ==========================================
        public AgregarForm(long id, string codigo, string articulo, string categoria, double precioCosto, double costoActual)
        {
            InitializeComponent();
            esModoEdicion = true;
            productoIdEditar = id;

            ConstruirInterfazBase();
            AplicarConfiguracionModo("Editar Producto Existente", "Actualizar Cambios", Color.FromArgb(255, 193, 7));
            _ = CargarCategoriasAsync();

            txtCodigo.Text = codigo;
            txtArticulo.Text = articulo;
            cmbCategoria.Text = categoria;
            numPrecioCosto.Value = ClampNumeric(numPrecioCosto, (decimal)precioCosto);
            numCostoActual.Value = ClampNumeric(numCostoActual, (decimal)costoActual);
        }

        private decimal ClampNumeric(NumericUpDown control, decimal valor)
        {
            if (valor < control.Minimum) return control.Minimum;
            if (valor > control.Maximum) return control.Maximum;
            return valor;
        }

        // ==========================================
        // CREACIÓN ÚNICA DE LOS CONTROLES VISUALES
        // ==========================================
        private void ConstruirInterfazBase()
        {
            this.Size = new Size(460, 575);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(33, 37, 41)
            };
            this.Controls.Add(panelTop);

            lblTituloForm = new Label
            {
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };
            panelTop.Controls.Add(lblTituloForm);

            var panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.FromArgb(235, 240, 245)
            };
            this.Controls.Add(panelBottom);

            btnGuardar = new Button
            {
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(130, 40),
                Location = new Point(170, 12)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += async (s, e) => await GuardarOActualizarProductoAsync();
            panelBottom.Controls.Add(btnGuardar);

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                BackColor = Color.FromArgb(208, 214, 220),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(110, 40),
                Location = new Point(310, 12)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => this.Close();
            panelBottom.Controls.Add(btnCancelar);

            int posY = 82;

            CrearEtiqueta("Código del Producto:", 25, posY);
            txtCodigo = CrearTextBox(25, posY + 24, 395);
            posY += 68;

            CrearEtiqueta("Nombre del Artículo:", 25, posY);
            txtArticulo = CrearTextBox(25, posY + 24, 395);
            posY += 68;

            CrearEtiqueta("Categoría:", 25, posY);
            cmbCategoria = new ComboBox
            {
                Location = new Point(25, posY + 24),
                Size = new Size(395, 28),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                DropDownStyle = ComboBoxStyle.DropDown
            };
            this.Controls.Add(cmbCategoria);
            posY += 68;

            CrearEtiqueta("Precio de Referencia / Base ($):", 25, posY);
            numPrecioCosto = new NumericUpDown
            {
                Location = new Point(25, posY + 24),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Maximum = 1000000M,
                DecimalPlaces = 2
            };
            this.Controls.Add(numPrecioCosto);
            posY += 68;

            CrearEtiqueta("Costo Actual ($):", 25, posY);
            numCostoActual = new NumericUpDown
            {
                Location = new Point(25, posY + 24),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Maximum = 1000000M,
                DecimalPlaces = 2
            };
            this.Controls.Add(numCostoActual);
        }

        private async Task CargarCategoriasAsync()
        {
            try
            {
                var supabase = await SupabaseService.GetInstanceAsync();
                var response = await supabase.From<Producto>().Get();
                var productos = response.Models;

                var categoriasUnicas = productos
                    .Select(p => p.Categoria?.Trim().ToUpper())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToArray();

                cmbCategoria.Items.Clear();
                cmbCategoria.Items.AddRange(categoriasUnicas);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar categorías: " + ex.Message);
            }
        }

        private void AplicarConfiguracionModo(string tituloVentana, string textoBoton, Color colorBoton)
        {
            this.Text = "InventarioMM - " + tituloVentana;
            lblTituloForm.Text = tituloVentana;
            btnGuardar.Text = textoBoton;
            btnGuardar.BackColor = colorBoton;
        }

        private void CrearEtiqueta(string texto, int x, int y)
        {
            var lbl = new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 55, 60),
                Location = new Point(x, y),
                AutoSize = true
            };
            this.Controls.Add(lbl);
        }

        private TextBox CrearTextBox(int x, int y, int ancho)
        {
            var txt = new TextBox
            {
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Location = new Point(x, y),
                Size = new Size(ancho, 30)
            };
            this.Controls.Add(txt);
            return txt;
        }

        private async Task GuardarOActualizarProductoAsync()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtArticulo.Text))
            {
                MessageBox.Show("Por favor, completa los campos obligatorios de Código y Artículo.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var supabase = await SupabaseService.GetInstanceAsync();
                decimal precioBaseIngresado = numPrecioCosto.Value;
                decimal costoActualIngresado = numCostoActual.Value;

                if (!esModoEdicion)
                {
                    var nuevoProducto = new Producto
                    {
                        Codigo = txtCodigo.Text.Trim(),
                        Articulo = txtArticulo.Text.Trim().ToUpper(),
                        Categoria = cmbCategoria.Text.Trim().ToUpper(),
                        Stock = 0
                    };

                    await supabase.From<Producto>().Insert(nuevoProducto);

                    var responseBusqueda = await supabase.From<Producto>()
                        .Where(x => x.Codigo == txtCodigo.Text.Trim())
                        .Get();

                    var productoCreado = responseBusqueda.Models.FirstOrDefault();

                    if (productoCreado != null && productoCreado.Id > 0)
                    {
                        var nuevoCosto = new ProductoCosto
                        {
                            ProductoId = productoCreado.Id,
                            PrecioBase = precioBaseIngresado,
                            CostoActual = costoActualIngresado,
                            ActualizadoEn = DateTime.UtcNow
                        };

                        await supabase.From<ProductoCosto>().Insert(nuevoCosto);

                        MessageBox.Show("¡Producto registrado con éxito!", "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("El producto se registró, pero no se pudo asociar el costo correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    await supabase.From<Producto>()
                        .Where(x => x.Id == productoIdEditar)
                        .Set(p => p.Codigo, txtCodigo.Text.Trim())
                        .Set(p => p.Articulo, txtArticulo.Text.Trim().ToUpper())
                        .Set(p => p.Categoria, cmbCategoria.Text.Trim().ToUpper())
                        .Set(p => p.ActualizadoEn, DateTime.UtcNow)
                        .Update();

                    var costoExistente = await supabase.From<ProductoCosto>()
                        .Where(x => x.ProductoId == productoIdEditar)
                        .Get();

                    if (costoExistente.Models.Count > 0)
                    {
                        await supabase.From<ProductoCosto>()
                            .Where(x => x.ProductoId == productoIdEditar)
                            .Set(c => c.PrecioBase, precioBaseIngresado)
                            .Set(c => c.CostoActual, costoActualIngresado)
                            .Set(c => c.ActualizadoEn, DateTime.UtcNow)
                            .Update();
                    }
                    else
                    {
                        var nuevoCosto = new ProductoCosto
                        {
                            ProductoId = productoIdEditar,
                            PrecioBase = precioBaseIngresado,
                            CostoActual = costoActualIngresado,
                            ActualizadoEn = DateTime.UtcNow
                        };
                        await supabase.From<ProductoCosto>().Insert(nuevoCosto);
                    }

                    MessageBox.Show("¡Producto y costos actualizados correctamente!", "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos:\n" + ex.Message, "Error de Seguridad / Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}