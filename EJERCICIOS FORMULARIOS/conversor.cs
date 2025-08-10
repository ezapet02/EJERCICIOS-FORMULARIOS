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
    public partial class conversor : Form
    {
        public conversor()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(valorIngresado.Text, out double temperatura))
            {
                errorProvider1.SetError(valorIngresado, "Por favor, Ingrese un número válido.");
                return;
            }
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione una opción Válida.");
                return;
            }
            double resultado = 0;

     
            if (comboBox1.SelectedItem.ToString() == "Celsius a Fahrenheit")
            {
                resultado = (temperatura * 9 / 5) + 32;
            }
            else if (comboBox1.SelectedItem.ToString() == "Fahrenheit a Celsius")
            {
                resultado = (temperatura - 32) * 5 / 9;
            }


            label3.Text = $"Resultado: {resultado}";

        }
    }
}
