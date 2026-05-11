namespace Proyecto2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCorrecto = new Button();
            textBox1 = new TextBox();
            cboCarrera = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtCorrelativo = new TextBox();
            lblCorrelativo = new Label();
            label4 = new Label();
            label3 = new Label();
            txtFecha = new TextBox();
            btnIncorrecto = new Button();
            picQR = new PictureBox();
            txtVectorControl = new TextBox();
            txtCodigoFinal = new TextBox();
            label5 = new Label();
            lblEstado = new Label();
            label6 = new Label();
            txtDigito = new TextBox();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            SuspendLayout();
            // 
            // btnCorrecto
            // 
            btnCorrecto.Location = new Point(84, 249);
            btnCorrecto.Name = "btnCorrecto";
            btnCorrecto.Size = new Size(114, 27);
            btnCorrecto.TabIndex = 0;
            btnCorrecto.Text = "Generar Correcto";
            btnCorrecto.UseVisualStyleBackColor = true;
            btnCorrecto.Click += btnCorrecto_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(-936, 166);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // cboCarrera
            // 
            cboCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCarrera.FormattingEnabled = true;
            cboCarrera.Items.AddRange(new object[] { "07 Electronica", "08 Sistemas", "14 Telecomunicaciones" });
            cboCarrera.Location = new Point(85, 73);
            cboCarrera.Name = "cboCarrera";
            cboCarrera.Size = new Size(114, 23);
            cboCarrera.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 55);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 3;
            label1.Text = "Carrera";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 99);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 4;
            label2.Text = "Correlativo";
            // 
            // txtCorrelativo
            // 
            txtCorrelativo.Location = new Point(84, 117);
            txtCorrelativo.Name = "txtCorrelativo";
            txtCorrelativo.Size = new Size(114, 23);
            txtCorrelativo.TabIndex = 5;
            // 
            // lblCorrelativo
            // 
            lblCorrelativo.AutoSize = true;
            lblCorrelativo.Location = new Point(156, 99);
            lblCorrelativo.Name = "lblCorrelativo";
            lblCorrelativo.Size = new Size(104, 15);
            lblCorrelativo.TabIndex = 8;
            lblCorrelativo.Text = "(Ultimos 3 digitos)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(84, 143);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 9;
            label4.Text = "Vector Control";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(84, 11);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 10;
            label3.Text = "Fecha";
            // 
            // txtFecha
            // 
            txtFecha.Location = new Point(84, 29);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(100, 23);
            txtFecha.TabIndex = 11;
            // 
            // btnIncorrecto
            // 
            btnIncorrecto.Location = new Point(204, 249);
            btnIncorrecto.Name = "btnIncorrecto";
            btnIncorrecto.Size = new Size(124, 27);
            btnIncorrecto.TabIndex = 12;
            btnIncorrecto.Text = "Generar Incorrecto";
            btnIncorrecto.UseVisualStyleBackColor = true;
            btnIncorrecto.Click += btnIncorrecto_Click;
            // 
            // picQR
            // 
            picQR.Location = new Point(84, 326);
            picQR.Name = "picQR";
            picQR.Size = new Size(258, 254);
            picQR.TabIndex = 13;
            picQR.TabStop = false;
            // 
            // txtVectorControl
            // 
            txtVectorControl.Location = new Point(86, 161);
            txtVectorControl.Name = "txtVectorControl";
            txtVectorControl.Size = new Size(113, 23);
            txtVectorControl.TabIndex = 14;
            // 
            // txtCodigoFinal
            // 
            txtCodigoFinal.Location = new Point(86, 297);
            txtCodigoFinal.Name = "txtCodigoFinal";
            txtCodigoFinal.Size = new Size(100, 23);
            txtCodigoFinal.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(86, 279);
            label5.Name = "label5";
            label5.Size = new Size(98, 15);
            label5.TabIndex = 16;
            label5.Text = "Vector Resultante";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(237, 297);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(10, 15);
            lblEstado.TabIndex = 17;
            lblEstado.Text = ".";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(86, 187);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 18;
            label6.Text = "Digito Verificador";
            // 
            // txtDigito
            // 
            txtDigito.Location = new Point(84, 205);
            txtDigito.Name = "txtDigito";
            txtDigito.ReadOnly = true;
            txtDigito.Size = new Size(100, 23);
            txtDigito.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(84, 231);
            label7.Name = "label7";
            label7.Size = new Size(109, 15);
            label7.TabIndex = 20;
            label7.Text = "Generar Codigo QR";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(284, 29);
            label8.Name = "label8";
            label8.Size = new Size(396, 32);
            label8.TabIndex = 21;
            label8.Text = "Proyecto 2 Verificador De Codigo";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(719, 592);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtDigito);
            Controls.Add(label6);
            Controls.Add(lblEstado);
            Controls.Add(label5);
            Controls.Add(txtCodigoFinal);
            Controls.Add(txtVectorControl);
            Controls.Add(picQR);
            Controls.Add(btnIncorrecto);
            Controls.Add(txtFecha);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(lblCorrelativo);
            Controls.Add(txtCorrelativo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboCarrera);
            Controls.Add(textBox1);
            Controls.Add(btnCorrecto);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCorrecto;
        private TextBox textBox1;
        private ComboBox cboCarrera;
        private Label label1;
        private Label label2;
        private TextBox txtCorrelativo;
        private Label lblCorrelativo;
        private Label label4;
        private Label label3;
        private TextBox txtFecha;
        private Button btnIncorrecto;
        private PictureBox picQR;
        private TextBox txtVectorControl;
        private TextBox txtCodigoFinal;
        private Label label5;
        private Label lblEstado;
        private Label label6;
        private TextBox txtDigito;
        private Label label7;
        private Label label8;
    }
}
