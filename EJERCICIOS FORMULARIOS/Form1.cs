namespace EJERCICIOS_FORMULARIOS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Presionar_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"¡Hola, WinForms!");

            Presionar.Enabled = false;
        }
    }
}
