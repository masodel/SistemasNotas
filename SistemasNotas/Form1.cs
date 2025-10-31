using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemasNotas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void carreraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Vista.FrmCarrera().Show();
        }

        private void docenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Vista.FrmProfesor().Show();
        }

        private void estudiantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Vista.FrmEstudiante().Show();
        }
    }
}
