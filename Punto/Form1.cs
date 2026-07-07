using MySql.Data.MySqlClient;
using Punto.Forms;
using System;
using System.Windows.Forms;

namespace Punto
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }
            try
            {
                Conexion conexion = new Conexion();

                using (MySqlConnection conn = conexion.AbrirConexion())
                {
                    string consulta = "SELECT nombre_completo FROM usuarios WHERE username = @usuario AND password = @password";

                    MySqlCommand comando = new MySqlCommand(consulta, conn);
                    comando.Parameters.AddWithValue("@usuario", txtUser.Text);
                    comando.Parameters.AddWithValue("@password", txtPassword.Text);

                    object resultado = comando.ExecuteScalar();

                    if (resultado != null)
                    {
                        MessageBox.Show("Bienvenido " + resultado.ToString());

                        frmPrincipal principal = new frmPrincipal();
                        this.Hide();
                        principal.Show();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        }
    }
}