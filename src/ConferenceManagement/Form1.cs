using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void MnuRes_Click(object sender, EventArgs e)
        {
            Resultados r = new Resultados();
            r.ShowDialog();
        }

        private void MnuConArt_Click(object sender, EventArgs e)
        {
            Consulta c = new Consulta();
            c.Show();
            
        }

        private void MnuRegArt_Click(object sender, EventArgs e)
        {
            Registros r = new Registros();
            r.ShowDialog();
            
        }
    }
}
