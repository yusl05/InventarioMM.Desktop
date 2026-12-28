using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventarioMM.Desktop.Vistas
{
    public partial class MainForm : Form
    {
        private Panel panelContenido;

        public MainForm()
        {
            InitializeComponent();
            ConfigurarVentanaPrincipal();
        }

        private void ConfigurarVentanaPrincipal()
        {
            // Configuración general
            this.Text = "InventarioMM - Panel Principal (Administrador)";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ==========================================
            // 1. BARRA SUPERIOR / NAVBAR HORIZONTAL
            // ==========================================
            var panelTop = new Panel();
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 65;
            panelTop.BackColor = Color.FromArgb(33, 37, 41);
            panelTop.Padding = new Padding(20, 15, 20, 15); // Márgenes internos generales para la barra
            this.Controls.Add(panelTop);

            // Botón Cerrar Sesión (Anclado a la extrema derecha de forma automática)
            var btnCerrarSesionTop = new Button();
            btnCerrarSesionTop.Text = "🚪 Cerrar Sesión";
            btnCerrarSesionTop.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnCerrarSesionTop.ForeColor = Color.White;
            btnCerrarSesionTop.BackColor = Color.FromArgb(220, 53, 69);
            btnCerrarSesionTop.FlatStyle = FlatStyle.Flat;
            btnCerrarSesionTop.FlatAppearance.BorderSize = 0;
            btnCerrarSesionTop.Cursor = Cursors.Hand;
            btnCerrarSesionTop.Size = new Size(130, 35);
            btnCerrarSesionTop.Dock = DockStyle.Right; // Dock a la derecha
            btnCerrarSesionTop.Click += (s, e) => CerrarSesion();
            panelTop.Controls.Add(btnCerrarSesionTop);

            // Contenedor de flujo para alinear título y botones de navegación a la izquierda sin sobreposiciones
            var flowNav = new FlowLayoutPanel();
            flowNav.Dock = DockStyle.Left;
            flowNav.AutoSize = true;
            flowNav.FlowDirection = FlowDirection.LeftToRight;
            flowNav.WrapContents = false;
            flowNav.BackColor = Color.Transparent;
            panelTop.Controls.Add(flowNav);

            // Título de la app a la izquierda dentro del flujo
            var lblTituloApp = new Label();
            lblTituloApp.Text = "InventarioMM | Admin";
            lblTituloApp.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTituloApp.ForeColor = Color.White;
            lblTituloApp.AutoSize = true;
            lblTituloApp.TextAlign = ContentAlignment.MiddleLeft;
            lblTituloApp.Margin = new Padding(0, 5, 25, 0); // Margen derecho para separar el título de los botones
            flowNav.Controls.Add(lblTituloApp);

            // Botones de navegación actualizados con el nuevo módulo de Movimientos
            CrearBotonTopNavbar(flowNav, "🏠 Inicio", (s, e) => MostrarDashboardHome());
            CrearBotonTopNavbar(flowNav, "📦 Inventario", (s, e) => AbrirControlInventario());
            CrearBotonTopNavbar(flowNav, "📊 Movimientos", (s, e) => AbrirControlMovimientos());
            CrearBotonTopNavbar(flowNav, "👥 Clientes", (s, e) => AbrirControlClientes());

            // ==========================================
            // 2. PANEL DE CONTENIDO PRINCIPAL
            // ==========================================
            panelContenido = new Panel();
            panelContenido.Location = new Point(0, 65);
            panelContenido.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 65);
            panelContenido.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContenido.BackColor = Color.FromArgb(245, 247, 250);
            this.Controls.Add(panelContenido);

            // Cargar la vista inicial de bienvenida con tarjetas
            MostrarDashboardHome();
        }

        private void CrearBotonTopNavbar(FlowLayoutPanel contenedor, string texto, EventHandler accionClick)
        {
            var btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.ForeColor = Color.FromArgb(220, 225, 230);
            btn.BackColor = Color.FromArgb(44, 52, 60);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(150, 35); // Ancho cómodo para textos e iconos
            btn.Margin = new Padding(0, 0, 10, 0); // Margen derecho para separar cada botón del siguiente
            btn.Click += accionClick;

            // Efecto Hover moderno
            btn.MouseEnter += (s, e) => {
                btn.BackColor = Color.FromArgb(13, 110, 253);
                btn.ForeColor = Color.White;
            };
            btn.MouseLeave += (s, e) => {
                btn.BackColor = Color.FromArgb(44, 52, 60);
                btn.ForeColor = Color.FromArgb(220, 225, 230);
            };

            contenedor.Controls.Add(btn);
        }

        private void MostrarDashboardHome()
        {
            panelContenido.Controls.Clear();

            var lblTituloSeccion = new Label();
            lblTituloSeccion.Text = "Panel General";
            lblTituloSeccion.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTituloSeccion.ForeColor = Color.FromArgb(33, 37, 41);
            lblTituloSeccion.Location = new Point(40, 30);
            lblTituloSeccion.AutoSize = true;
            panelContenido.Controls.Add(lblTituloSeccion);

            var lblSub = new Label();
            lblSub.Text = "Selecciona un módulo para comenzar a trabajar:";
            lblSub.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(108, 117, 125);
            lblSub.Location = new Point(44, 70);
            lblSub.AutoSize = true;
            panelContenido.Controls.Add(lblSub);

            // Tarjeta 1: Inventario
            CrearTarjetaModulo(
                "Control de Inventarios",
                "Administra productos, existencias, entradas, salidas y precios.",
                Color.FromArgb(13, 110, 253),
                40, 130,
                (s, e) => AbrirControlInventario()
            );

            // Tarjeta 2: Movimientos
            CrearTarjetaModulo(
                "Historial de Movimientos",
                "Consulta el registro de entradas y salidas de mercancía.",
                Color.FromArgb(23, 162, 184),
                440, 130,
                (s, e) => AbrirControlMovimientos()
            );

            // Tarjeta 3: Clientes
            CrearTarjetaModulo(
                "Control de Clientes",
                "Gestiona solicitudes de artículos, clientes y seguimiento de pedidos.",
                Color.FromArgb(40, 167, 69),
                840, 130,
                (s, e) => AbrirControlClientes()
            );
        }

        private void CrearTarjetaModulo(string titulo, string descripcion, Color colorBanda, int x, int y, EventHandler onClick)
        {
            var card = new Panel();
            card.Size = new Size(360, 180);
            card.Location = new Point(x, y);
            card.BackColor = Color.White;
            card.Cursor = Cursors.Hand;
            card.BorderStyle = BorderStyle.FixedSingle;

            var banda = new Panel();
            banda.Dock = DockStyle.Top;
            banda.Height = 8;
            banda.BackColor = colorBanda;
            card.Controls.Add(banda);

            var lblCardTitle = new Label();
            lblCardTitle.Text = titulo;
            lblCardTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblCardTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblCardTitle.Location = new Point(20, 30);
            lblCardTitle.AutoSize = true;
            card.Controls.Add(lblCardTitle);

            var lblCardDesc = new Label();
            lblCardDesc.Text = descripcion;
            lblCardDesc.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblCardDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblCardDesc.Location = new Point(20, 75);
            lblCardDesc.Size = new Size(320, 50);
            card.Controls.Add(lblCardDesc);

            card.Click += onClick;
            foreach (Control c in card.Controls)
            {
                c.Click += onClick;
            }

            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(248, 249, 250);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            panelContenido.Controls.Add(card);
        }

        private void AbrirControlInventario()
        {
            panelContenido.Controls.Clear();
            var formInventario = new InventarioForm();
            formInventario.TopLevel = false;
            formInventario.FormBorderStyle = FormBorderStyle.None;
            formInventario.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(formInventario);
            formInventario.Show();
        }

        private void AbrirControlMovimientos()
        {
            panelContenido.Controls.Clear();
            var formMovimientos = new MovimientosForm();
            formMovimientos.TopLevel = false;
            formMovimientos.FormBorderStyle = FormBorderStyle.None;
            formMovimientos.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(formMovimientos);
            formMovimientos.Show();
        }

        private void AbrirControlClientes()
        {
            panelContenido.Controls.Clear();
            var lbl = new Label();
            lbl.Text = "👥 Módulo de Control de Clientes y Solicitudes (Listo para conectar tu Form)";
            lbl.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(33, 37, 41);
            lbl.Location = new Point(40, 40);
            lbl.AutoSize = true;
            panelContenido.Controls.Add(lbl);
        }

        private void CerrarSesion()
        {
            var resultado = MessageBox.Show("¿Estás seguro de que deseas cerrar sesión?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                this.Hide();
                var login = new LoginForm();
                login.ShowDialog();
                this.Close();
            }
        }
    }
}