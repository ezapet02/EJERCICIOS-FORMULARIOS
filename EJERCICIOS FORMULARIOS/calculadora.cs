using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace EJERCICIOS_FORMULARIOS
{
    public partial class calculadora : Form
    {
        public calculadora()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double num1, out double num2))
            {
                if (num2 == 0)
                {
                    errorProvider1.SetError(textBox2, "No se puede dividir entre cero.");
                    return;
                }
                label4.Text = $"Resultado: {num1 / num2}";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void textBox2_TextChanged(object sender, EventArgs e)

        {

        }
        private bool ValidarEntradas(out double num1, out double num2)
        {

            bool esValido = true;


            if (!double.TryParse(textBox1.Text, out num1))
            {
                errorProvider1.SetError(textBox1, "Ingrese un número válido.");
                esValido = false;
            }


            if (!double.TryParse(textBox2.Text, out num2))
            {
                errorProvider1.SetError(textBox2, "Ingrese un número válido.");
                esValido = false;
            }

            return esValido;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double num1, out double num2))
                label4.Text = $"Resultado: {num1 + num2}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double num1, out double num2))
                label4.Text = $"Resultado: {num1 - num2}";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double num1, out double num2))
                label4.Text = $"Resultado: {num1 * num2}";
        }
    }
}
