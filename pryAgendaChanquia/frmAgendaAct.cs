using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryAgendaChanquia
{
    public partial class frmAgendaAct : Form
    {
        public frmAgendaAct()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmActividades frmActividades = new frmActividades();
            frmActividades.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAgendaAct_Load(object sender, EventArgs e)
        {
            clsConexionBD clsConexionBD_V2 = new clsConexionBD();
            clsConexionBD_V2.ConectarBD();
            

        }
    }
}
