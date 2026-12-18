namespace caso_4__control_de_inventario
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
            components = new System.ComponentModel.Container();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            this.txtCodigo = new TextBox();
            label1 = new Label();
            fileSystemWatcher1 = new FileSystemWatcher();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtCosto = new TextBox();
            this.txtMovimiento = new TextBox();
            this.txtProducto = new TextBox();
            this.txtExistencia = new TextBox();
            this.txtMinimo = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            label8 = new Label();
            label9 = new Label();
            errorProvider2 = new ErrorProvider(components);
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Location = new Point(34, 441);
            button1.Name = "button1";
            button1.Size = new Size(153, 41);
            button1.TabIndex = 0;
            button1.Text = "Registrar";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveBorder;
            button2.Location = new Point(224, 441);
            button2.Name = "button2";
            button2.Size = new Size(145, 41);
            button2.TabIndex = 1;
            button2.Text = "Aplicar";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveBorder;
            button3.Location = new Point(428, 441);
            button3.Name = "button3";
            button3.Size = new Size(174, 41);
            button3.TabIndex = 2;
            button3.Text = "Nuevo producto";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveBorder;
            button4.Location = new Point(869, 452);
            button4.Name = "button4";
            button4.Size = new Size(151, 41);
            button4.TabIndex = 3;
            button4.Text = "Salir";
            button4.UseVisualStyleBackColor = false;
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new Point(180, 84);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new Size(213, 31);
            this.txtCodigo.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 18);
            label1.Name = "label1";
            label1.Size = new Size(312, 25);
            label1.TabIndex = 5;
            label1.Text = "Almacen La Economica- Inventario ";
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 84);
            label2.Name = "label2";
            label2.Size = new Size(75, 25);
            label2.TabIndex = 6;
            label2.Text = "Codigo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 145);
            label3.Name = "label3";
            label3.Size = new Size(63, 25);
            label3.TabIndex = 7;
            label3.Text = "Costo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 223);
            label4.Name = "label4";
            label4.Size = new Size(112, 25);
            label4.TabIndex = 8;
            label4.Text = "Movimiento:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(458, 90);
            label5.Name = "label5";
            label5.Size = new Size(89, 25);
            label5.TabIndex = 9;
            label5.Text = "Producto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(458, 145);
            label6.Name = "label6";
            label6.Size = new Size(91, 25);
            label6.TabIndex = 10;
            label6.Text = "Existencia:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(789, 148);
            label7.Name = "label7";
            label7.Size = new Size(77, 25);
            label7.TabIndex = 11;
            label7.Text = "Minimo:";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(180, 142);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(213, 31);
            txtCosto.TabIndex = 13;
            // 
            // txtMovimiento
            // 
            this.txtMovimiento.Location = new Point(180, 217);
            this.txtMovimiento.Name = "txtMovimiento";
            this.txtMovimiento.Size = new Size(213, 31);
            this.txtMovimiento.TabIndex = 14;
            // 
            // txtProducto
            // 
            this.txtProducto.Location = new Point(544, 90);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.Size = new Size(213, 31);
            this.txtProducto.TabIndex = 15;
            // 
            // txtExistencia
            // 
            this.txtExistencia.Location = new Point(544, 145);
            this.txtExistencia.Name = "txtExistencia";
            this.txtExistencia.Size = new Size(213, 31);
            this.txtExistencia.TabIndex = 16;
            // 
            // txtMinimo
            // 
            this.txtMinimo.Location = new Point(898, 145);
            this.txtMinimo.Name = "txtMinimo";
            this.txtMinimo.Size = new Size(112, 31);
            this.txtMinimo.TabIndex = 17;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.Tag = "()Entrada ()Salida";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(34, 361);
            label8.Name = "label8";
            label8.Size = new Size(164, 25);
            label8.TabIndex = 18;
            label8.Text = "Existencia actual: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(336, 361);
            label9.Name = "label9";
            label9.Size = new Size(224, 25);
            label9.TabIndex = 19;
            label9.Text = "Valor del inventario: RD$";
            // 
            // errorProvider2
            // 
            errorProvider2.ContainerControl = this;
            errorProvider2.Tag = "()Entrada ()Salida";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(483, 223);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(97, 29);
            radioButton1.TabIndex = 20;
            radioButton1.TabStop = true;
            radioButton1.Text = "Entrada";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(601, 223);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(84, 29);
            radioButton2.TabIndex = 21;
            radioButton2.TabStop = true;
            radioButton2.Text = "Salida";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 549);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(this.txtMinimo);
            Controls.Add(this.txtExistencia);
            Controls.Add(this.txtProducto);
            Controls.Add(this.txtMovimiento);
            Controls.Add(txtCosto);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(this.txtCodigo);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private TextBox txtCodigo;
        private Label label1;
        private FileSystemWatcher fileSystemWatcher1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtMovimiento;
        private TextBox txtProducto;
        private TextBox txtExistencia;
        private TextBox txtMinimo;
        private TextBox txtCosto;
        private Label label9;
        private Label label8;
        private ErrorProvider errorProvider1;
        private ErrorProvider errorProvider2;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
    }
}
