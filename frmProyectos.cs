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
    public partial class frmProyectos : Form
    {
        SqlConnection cn = new SqlConnection("Data Source=BRANS1LAPTOP\\SQLEXPRESS;Initial Catalog=softlogic_gestion;Integrated Security=True");
        string idSeleccionado = "";

        public frmProyectos()
        {
            InitializeComponent();
        }

        private void frmProyectos_Load(object sender, EventArgs e)
        {
            cboEstado.Items.Add("analisis");
            cboEstado.Items.Add("diseño");
            cboEstado.Items.Add("desarrollo");
            cboEstado.Items.Add("pruebas");
            cboEstado.Items.Add("entregado");

            cargarClientes();
            cargarGrid();
        }

        void cargarClientes()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("select id_cliente, nombre_empresa from clientes", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboCliente.DataSource = dt;
                cboCliente.DisplayMember = "nombre_empresa";
                cboCliente.ValueMember = "id_cliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se pudo cargar los clientes: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }

        void cargarGrid()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("select * from proyectos", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProyectos.DataSource = dt;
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


        void limpiarCampos()
        {
            idSeleccionado = "";
            txtNombreProyecto.Text = "";
            txtDescripcion.Text = "";
            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaEntrega.Value = DateTime.Now;
            cboEstado.Text = "";
            if (cboCliente.Items.Count > 0) cboCliente.SelectedIndex = 0;
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (txtNombreProyecto.Text == "")
            {
                MessageBox.Show("ponele nombre al proyecto primero");
                return;
            }

            try
            {
                cn.Open();
                string sql = "insert into proyectos (id_cliente, id_usuario, nombre_proyecto, descripcion, fecha_inicio, fecha_entrega_estimada, estado_proyecto) values (" +
                    cboCliente.SelectedValue + "," + Sesion.idUsuarioActual + ",'" +
                    txtNombreProyecto.Text + "','" + txtDescripcion.Text + "','" +
                    dtpFechaInicio.Value.ToString("yyyy-MM-dd") + "','" +
                    dtpFechaEntrega.Value.ToString("yyyy-MM-dd") + "','" +
                    cboEstado.Text + "')";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("proyecto guardado");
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
                MessageBox.Show("primero seleccione un proyecto de la tabla");
                return;
            }

            try
            {
                cn.Open();
                string sql = "update proyectos set id_cliente=" + cboCliente.SelectedValue +
                    ", nombre_proyecto='" + txtNombreProyecto.Text +
                    "', descripcion='" + txtDescripcion.Text +
                    "', fecha_inicio='" + dtpFechaInicio.Value.ToString("yyyy-MM-dd") +
                    "', fecha_entrega_estimada='" + dtpFechaEntrega.Value.ToString("yyyy-MM-dd") +
                    "', estado_proyecto='" + cboEstado.Text +
                    "' where id_proyecto=" + idSeleccionado;

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("proyecto actualizado");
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
                MessageBox.Show("seleccione un proyecto primero");
                return;
            }

            DialogResult r = MessageBox.Show("seguro que quiere eliminar este proyecto?", "eliminar", MessageBoxButtons.YesNo);
            if (r == DialogResult.No) return;

            try
            {
                cn.Open();
                string sql = "delete from proyectos where id_proyecto=" + idSeleccionado;
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("proyecto eliminado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se pudo eliminar, seguro tiene requerimientos o pagos asociados: " + ex.Message);
            }
            finally
            {
                cn.Close();
            }

            cargarGrid();
            limpiarCampos();
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        private void dgvProyectos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvProyectos.Rows[e.RowIndex];
            idSeleccionado = fila.Cells["id_proyecto"].Value.ToString();

            cboCliente.SelectedValue = fila.Cells["id_cliente"].Value;
            txtNombreProyecto.Text = fila.Cells["nombre_proyecto"].Value.ToString();
            txtDescripcion.Text = fila.Cells["descripcion"].Value.ToString();
            dtpFechaInicio.Value = Convert.ToDateTime(fila.Cells["fecha_inicio"].Value);
            dtpFechaEntrega.Value = Convert.ToDateTime(fila.Cells["fecha_entrega_estimada"].Value);
            cboEstado.Text = fila.Cells["estado_proyecto"].Value.ToString();
        }
    }
}