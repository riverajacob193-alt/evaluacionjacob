using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace evaluacionjacob
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
			
			int Nota1 = int.Parse(textnota1.Text);
			int Nota2 = int.Parse(textnota2.Text);
			int Nota3 = int.Parse(textnota3.Text);
			int Nota4 = int.Parse(textnota4.Text);
			int Promedio = ((Nota1 + Nota2 + Nota3) / 3);
			MessageBox.Show("El R11 es" + Promedio);
		}
    }
}
