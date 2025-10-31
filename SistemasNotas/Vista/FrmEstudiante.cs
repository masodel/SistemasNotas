using SistemasNotas.Controlador;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemasNotas.Vista
{
    public partial class FrmEstudiante : Form
    {
        EstudianteController lista = new EstudianteController();
        public FrmEstudiante()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            lista.Agregar(tbNombre.Text, tbCodigo.Text);
            Lista();

            tbNombre.Clear();
            tbCodigo.Clear();
            tbNombre.Focus();

        }

        private void Lista()
        {
            dgvRegistros.DataSource = null;
            dgvRegistros.DataSource = lista.GetEstudiantes();
            dgvRegistros.Refresh();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            lista.Eliminar(tbNombre.Text, tbCodigo.Text);
            Lista();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            dgvRegistros.DataSource = null;
            dgvRegistros.DataSource = lista.GetEstudiantes(tbDato.Text);
            dgvRegistros.Refresh();
        }

        private void dgvRegistros_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRegistros.Rows[e.RowIndex];
                tbNombre.Text = row.Cells[0].Value.ToString();
                tbCodigo.Text = row.Cells[1].Value.ToString();
            }
        }
    }
}
