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
    public partial class frmDesarrolladores : Form
    {
        SqlConnection cn = new SqlConnection("Data Source=BRANS1LAPTOP\\SQLEXPRESS;Initial Catalog=softlogic_gestion;Integrated Security=True");
        string idSeleccionado = "";

        public frmDesarrolladores()
        {
            InitializeComponent();
        }

        private void frmDesarrolladores_Load(object sender, EventArgs e)
        {
            cargarGrid();
        }

        void cargarGrid()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("select * from desarrolladores", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDesarrolladores.DataSource = dt;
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

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
          
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
        
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        void limpiarCampos()
        {
            idSeleccionado = "";
            txtNombreDesarrollador.Text = "";
            txtEspecialidad.Text = "";
            txtTelefono.Text = "";
        }

        private void dgvDesarrolladores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvDesarrolladores.Rows[e.RowIndex];
            idSeleccionado = fila.Cells["id_desarrollador"].Value.ToString();
            txtNombreDesarrollador.Text = fila.Cells["nombre_desarrollador"].Value.ToString();
            txtEspecialidad.Text = fila.Cells["especialidad"].Value.ToString();
            txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (txtNombreDesarrollador.Text == "")
            {
                MessageBox.Show("ponele el nombre al desarrollador primero");
                return;
            }

            try
            {
                cn.Open();
                string sql = "insert into desarrolladores (nombre_desarrollador, especialidad, telefono) values ('" +
                    txtNombreDesarrollador.Text + "','" + txtEspecialidad.Text + "','" + txtTelefono.Text + "')";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("desarrollador guardado");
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

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == "")
            {
                MessageBox.Show("primero seleccione un desarrollador de la tabla");
                return;
            }

            try
            {
                cn.Open();
                string sql = "update desarrolladores set nombre_desarrollador='" + txtNombreDesarrollador.Text +
                    "', especialidad='" + txtEspecialidad.Text +
                    "', telefono='" + txtTelefono.Text +
                    "' where id_desarrollador=" + idSeleccionado;

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("desarrollador actualizado");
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

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == "")
            {
                MessageBox.Show("seleccione un desarrollador primero");
                return;
            }

            DialogResult r = MessageBox.Show("seguro que quiere eliminar este desarrollador?", "eliminar", MessageBoxButtons.YesNo);
            if (r == DialogResult.No) return;

            try
            {
                cn.Open();
                string sql = "delete from desarrolladores where id_desarrollador=" + idSeleccionado;
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("desarrollador eliminado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se pudo eliminar, seguro esta asignado a algun proyecto: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }

            cargarGrid();
            limpiarCampos();
        }
    }
}