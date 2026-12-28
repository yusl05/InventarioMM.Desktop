using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventarioMM.Desktop.Models;

namespace InventarioMM.Desktop.Vistas
{
    public partial class LoginForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private PictureBox picLogo;
        private Label lblSubtitle;

        public LoginForm()
        {
            InitializeComponent();
            ConfigurarDiseñoModerno();
        }

        private void ConfigurarDiseñoModerno()
        {
            // Configuración general de la ventana
            this.Text = "InventarioMM - Iniciar Sesión";
            this.Size = new Size(420, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            int anchoCliente = this.ClientSize.Width;

            // PictureBox para el logotipo (mm.png) - Centrado dinámicamente
            int logoAncho = 200;
            int logoAlto = 85;
            picLogo = new PictureBox();
            picLogo.Location = new Point((anchoCliente - logoAncho) / 2, 25);
            picLogo.Size = new Size(logoAncho, logoAlto);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            // Cargar la imagen desde la carpeta Images
            string rutaImagen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "mm.png");
            if (File.Exists(rutaImagen))
            {
                picLogo.Image = Image.FromFile(rutaImagen);
            }
            this.Controls.Add(picLogo);

            // Subtítulo - Centrado con ancho fijo y alineación al centro
            lblSubtitle = new Label();
            lblSubtitle.Text = "Inicia sesión para acceder al sistema";
            lblSubtitle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Size = new Size(340, 25);
            lblSubtitle.Location = new Point((anchoCliente - 340) / 2, 100);
            this.Controls.Add(lblSubtitle);

            // Campo Usuario
            var lblEmail = CrearLabel("Usuario", 145);
            txtEmail = CrearTextBox(170);

            // Campo Contraseña
            var lblPassword = CrearLabel("Contraseña", 235);
            txtPassword = CrearTextBox(260, true);

            // Botón de Login moderno
            btnLogin = new Button();
            btnLogin.Text = "Acceder";
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(13, 110, 253);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Location = new Point(40, 340);
            btnLogin.Size = new Size(325, 45);
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
        }

        private Label CrearLabel(string texto, int y)
        {
            var lbl = new Label();
            lbl.Text = texto;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(73, 80, 87);
            lbl.Location = new Point(40, y);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox CrearTextBox(int y, bool esPassword = false)
        {
            var txt = new TextBox();
            txt.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            txt.Location = new Point(40, y);
            txt.Size = new Size(325, 30);
            txt.UseSystemPasswordChar = esPassword;
            txt.KeyDown += TextBox_KeyDown;
            this.Controls.Add(txt);
            return txt;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            string userInput = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(userInput) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor, ingresa tu usuario y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string emailParaSupabase = userInput.Contains("@") ? userInput : $"{userInput}@test.com";

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Verificando...";

                var supabase = await SupabaseService.GetInstanceAsync();
                var session = await supabase.Auth.SignIn(emailParaSupabase, password);

                if (session != null && session.User != null)
                {
                    string userId = session.User.Id;

                    var perfilResponse = await supabase
                        .From<PerfilUsuario>()
                        .Where(x => x.Id == userId)
                        .Get();

                    var perfil = perfilResponse.Model;

                    if (perfil != null && perfil.EsAdmin)
                    {
                        MessageBox.Show($"¡Bienvenido administrador, {perfil.Usuario}!", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        var mainForm = new MainForm();
                        this.Hide();
                        mainForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Acceso denegado: Esta cuenta no cuenta con privilegios de administrador.", "No autorizado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        await supabase.Auth.SignOut();
                    }
                }
            }
            catch (Exception ex)
            {
                string mensajeError = ex.Message;

                if (mensajeError.Contains("invalid_credentials") || mensajeError.Contains("Invalid login credentials"))
                {
                    MessageBox.Show("Usuario o contraseña incorrectos. Por favor, verifica tus datos e intenta de nuevo.", "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Ocurrió un error al intentar conectar con el servidor:\n" + mensajeError, "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Acceder";
            }
        }
    }
}