using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void suma_Click(object sender, EventArgs e)
        {
            num3.Text = (Convert.ToDouble(num1.Text) + Convert.ToDouble(num2.Text)).ToString();
        }

        // Botón Resta
        private void btnResta_Click(object sender, EventArgs e)
        {
            num3.Text = (Convert.ToDouble(num1.Text) - Convert.ToDouble(num2.Text)).ToString();
        }

        // Botón Producto
        private void btnProducto_Click(object sender, EventArgs e)
        {
            num3.Text = (Convert.ToDouble(num1.Text) * Convert.ToDouble(num2.Text)).ToString();
        }

        // Botón División
        private void btnDivision_Click(object sender, EventArgs e)
        {
            double n2 = Convert.ToDouble(num2.Text);
            if (n2 == 0) { num3.Text = "Error"; }
            else { num3.Text = (Convert.ToDouble(num1.Text) / n2).ToString(); }
        }
    }
}



