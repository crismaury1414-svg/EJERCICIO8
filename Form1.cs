using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIO8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncontar_Click(object sender, EventArgs e)
        {
            string oracion = txtOracion.Text.Trim();

            if (string.IsNullOrWhiteSpace(oracion))
            {
                lblResultado.Text = "Por favor, escribe una oración.";
                return;
            }

            // Dividir por espacios y eliminar elementos vacíos
            string[] palabras = oracion.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int cantidad = palabras.Length;

            lblResultado.Text = $"La oración contiene {cantidad} palabra(s).";
        }
    }
}
        
    

