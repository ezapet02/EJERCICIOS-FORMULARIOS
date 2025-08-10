namespace EJERCICIOS_FORMULARIOS
{
    partial class conversor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            valorIngresado = new TextBox();
            label2 = new Label();
            comboBox1 = new ComboBox();
            button1 = new Button();
            errorProvider1 = new ErrorProvider(components);
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(133, 34);
            label1.Name = "label1";
            label1.Size = new Size(283, 15);
            label1.TabIndex = 0;
            label1.Text = "Buen día, por favor ingrese la temperatura en grados";
            // 
            // valorIngresado
            // 
            valorIngresado.Location = new Point(157, 68);
            valorIngresado.Name = "valorIngresado";
            valorIngresado.Size = new Size(236, 23);
            valorIngresado.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Location = new Point(157, 109);
            label2.Name = "label2";
            label2.Size = new Size(239, 15);
            label2.TabIndex = 2;
            label2.Text = "Seleccione la opción de conversión a utilizar";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Celsius a Fahrenheit", "Fahrenheit a Celsius" });
            comboBox1.Location = new Point(191, 145);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(160, 23);
            comboBox1.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(221, 184);
            button1.Name = "button1";
            button1.Size = new Size(93, 23);
            button1.TabIndex = 4;
            button1.Text = "CONVERTIR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(235, 234);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 5;
            // 
            // conversor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 258);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(valorIngresado);
            Controls.Add(label1);
            Name = "conversor";
            Text = "conversor";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox valorIngresado;
        private Label label2;
        private ComboBox comboBox1;
        private Button button1;
        private ErrorProvider errorProvider1;
        private Label label3;
    }
}