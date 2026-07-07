using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoftLogicApp
{
    public partial class Form1 : Form
    {
        SqlConnection cn = new SqlConnection("Data Source=BRANS1LAPTOP\\SQLEXPRESS;Initial Catalog=softlogic_gestion;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string clave = txtContrasena.Text;

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("falta llenar usuario o contraseña");
                return;
            }

            try
            {
                cn.Open();
                string sql = "select * from usuarios where nombre_usuario = '" + usuario + "' and contrasena = '" + clave + "'";
                SqlCommand cmd = new SqlCommand(sql, cn);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("bienvenido " + usuario);
                    frmMenu menu = new frmMenu();
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("usuario o contraseña mal escrita o erronea");
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("algo fallo: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }
    }
}
