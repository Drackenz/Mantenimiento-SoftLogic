using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoftLogicApp
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmClientes f = new frmClientes();
            f.Show();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnProyectos_Click(object sender, EventArgs e)
        {
            frmProyectos f = new frmProyectos();
            f.Show();
        }

        private void btnDesarrolladores_Click(object sender, EventArgs e)
        {
            frmDesarrolladores f = new frmDesarrolladores();
            f.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("seguro que quiere salir?", "salir", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
