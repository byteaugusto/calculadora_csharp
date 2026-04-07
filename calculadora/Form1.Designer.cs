namespace Calculadora
{
    partial class frmCalculadora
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
            groupBox1 = new GroupBox();
            lblResultado = new Label();
            label3 = new Label();
            btDividir = new Button();
            btMultiplicar = new Button();
            btSubtrair = new Button();
            btSomar = new Button();
            txtNro2 = new TextBox();
            label2 = new Label();
            txtNro1 = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblResultado);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btDividir);
            groupBox1.Controls.Add(btMultiplicar);
            groupBox1.Controls.Add(btSubtrair);
            groupBox1.Controls.Add(btSomar);
            groupBox1.Controls.Add(txtNro2);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtNro1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(344, 304);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(85, 142);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(15, 17);
            lblResultado.TabIndex = 9;
            lblResultado.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 142);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 8;
            label3.Text = "Resultado: ";
            // 
            // btDividir
            // 
            btDividir.Location = new Point(257, 116);
            btDividir.Name = "btDividir";
            btDividir.Size = new Size(75, 23);
            btDividir.TabIndex = 7;
            btDividir.Text = "Dividir";
            btDividir.UseVisualStyleBackColor = true;
            btDividir.Click += btDividir_Click;
            // 
            // btMultiplicar
            // 
            btMultiplicar.Location = new Point(176, 116);
            btMultiplicar.Name = "btMultiplicar";
            btMultiplicar.Size = new Size(75, 23);
            btMultiplicar.TabIndex = 6;
            btMultiplicar.Text = "Multiplicar";
            btMultiplicar.UseVisualStyleBackColor = true;
            btMultiplicar.Click += btMultiplicar_Click;
            // 
            // btSubtrair
            // 
            btSubtrair.Location = new Point(95, 116);
            btSubtrair.Name = "btSubtrair";
            btSubtrair.Size = new Size(75, 23);
            btSubtrair.TabIndex = 5;
            btSubtrair.Text = "Subtrair";
            btSubtrair.UseVisualStyleBackColor = true;
            btSubtrair.Click += btSubtrair_Click;
            // 
            // btSomar
            // 
            btSomar.Location = new Point(14, 116);
            btSomar.Name = "btSomar";
            btSomar.Size = new Size(75, 23);
            btSomar.TabIndex = 4;
            btSomar.Text = "Somar";
            btSomar.UseVisualStyleBackColor = true;
            btSomar.Click += btSomar_Click;
            // 
            // txtNro2
            // 
            txtNro2.Location = new Point(14, 87);
            txtNro2.Name = "txtNro2";
            txtNro2.Size = new Size(100, 23);
            txtNro2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 69);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 2;
            label2.Text = "Segundo Numero";
            // 
            // txtNro1
            // 
            txtNro1.Location = new Point(14, 32);
            txtNro1.Name = "txtNro1";
            txtNro1.Size = new Size(100, 23);
            txtNro1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 14);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "Primeiro Numero";
            // 
            // frmCalculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 328);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "frmCalculadora";
            Text = "Calculadora Simples";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtNro2;
        private Label label2;
        private TextBox txtNro1;
        private Button btSubtrair;
        private Button btSomar;
        private Button btMultiplicar;
        private Label lblResultado;
        private Label label3;
        private Button btDividir;
    }
}
