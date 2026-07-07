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
    public partial class frmClientes : Form
    {
        SqlConnection cn = new SqlConnection("Data Source=BRANS1LAPTOP\\SQLEXPRESS;Initial Catalog=softlogic_gestion;Integrated Security=True");
        string idSeleccionado = "";

        public frmClientes()
        {
            InitializeComponent();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            cargarGrid();
        }

        void cargarGrid()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("select * from clientes", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvClientes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se pudo cargar la tabla: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            idSeleccionado = fila.Cells["id_cliente"].Value.ToString();
            txtNombreEmpresa.Text = fila.Cells["nombre_empresa"].Value.ToString();
            txtRubro.Text = fila.Cells["rubro"].Value.ToString();
            txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
            txtDireccion.Text = fila.Cells["direccion"].Value.ToString();
            txtCorreo.Text = fila.Cells["correo"].Value.ToString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombreEmpresa.Text == "")
            {
                MessageBox.Show("ponle nombre a la empresa primero");
                return;
            }

            try
            {
                cn.Open();
                string sql = "insert into clientes (nombre_empresa, rubro, telefono, direccion, correo) values ('" +
                    txtNombreEmpresa.Text + "','" + txtRubro.Text + "','" + txtTelefono.Text + "','" +
                    txtDireccion.Text + "','" + txtCorreo.Text + "')";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("cliente guardado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se guardo: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }

            cargarGrid();
            limpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == "")
            {
                MessageBox.Show("primero seleccione un cliente de la tabla");
                return;
            }

            try
            {
                cn.Open();
                string sql = "update clientes set nombre_empresa='" + txtNombreEmpresa.Text +
                    "', rubro='" + txtRubro.Text + "', telefono='" + txtTelefono.Text +
                    "', direccion='" + txtDireccion.Text + "', correo='" + txtCorreo.Text +
                    "' where id_cliente=" + idSeleccionado;

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("cliente actualizado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se pudo editar: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }

            cargarGrid();
            limpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == "")
            {
                MessageBox.Show("seleccione un cliente primero");
                return;
            }

            DialogResult r = MessageBox.Show("seguro que quiere eliminar este cliente?", "eliminar", MessageBoxButtons.YesNo);
            if (r == DialogResult.No) return;

            try
            {
                cn.Open();
                string sql = "delete from clientes where id_cliente=" + idSeleccionado;
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("cliente eliminado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se pudo eliminar, seguro tiene proyectos asociados: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }

            cargarGrid();
            limpiarCampos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        void limpiarCampos()
        {
            idSeleccionado = "";
            txtNombreEmpresa.Text = "";
            txtRubro.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            txtCorreo.Text = "";
        }
    }
}

