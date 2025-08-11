namespace Control
{
    partial class Agregar_Proveedores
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
                label1 = new Label();
                Proveedores = new TextBox();
                RFC = new TextBox();
                label2 = new Label();
                Direccion = new TextBox();
                label3 = new Label();
                Contacto = new TextBox();
                label4 = new Label();
                Telefono = new TextBox();
                label5 = new Label();
                label6 = new Label();
                label7 = new Label();
                pictureBox1 = new PictureBox();
                Guardar = new Button();
                buttCancel = new Button();
                ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
                SuspendLayout();
                // 
                // label1
                // 
                label1.AutoSize = true;
                label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label1.Location = new Point(46, 154);
                label1.Name = "label1";
                label1.Size = new Size(105, 22);
                label1.TabIndex = 0;
                label1.Text = "Proveedor";
                // 
                // Proveedores
                // 
                Proveedores.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
                Proveedores.Location = new Point(158, 156);
                Proveedores.Name = "Proveedores";
                Proveedores.Size = new Size(353, 26);
                Proveedores.TabIndex = 1;
                // 
                // RFC
                // 
                RFC.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
                RFC.Location = new Point(158, 198);
                RFC.Name = "RFC";
                RFC.Size = new Size(353, 26);
                RFC.TabIndex = 3;
                RFC.TextChanged += RFC_TextChanged;
                // 
                // label2
                // 
                label2.AutoSize = true;
                label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label2.Location = new Point(74, 202);
                label2.Name = "label2";
                label2.Size = new Size(49, 22);
                label2.TabIndex = 2;
                label2.Text = "RFC";
                // 
                // Direccion
                // 
                Direccion.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
                Direccion.Location = new Point(158, 239);
                Direccion.Name = "Direccion";
                Direccion.Size = new Size(353, 26);
                Direccion.TabIndex = 5;
                // 
                // label3
                // 
                label3.AutoSize = true;
                label3.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label3.Location = new Point(55, 243);
                label3.Name = "label3";
                label3.Size = new Size(97, 22);
                label3.TabIndex = 4;
                label3.Text = "Direccion";
                // 
                // Contacto
                // 
                Contacto.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
                Contacto.Location = new Point(158, 281);
                Contacto.Name = "Contacto";
                Contacto.Size = new Size(353, 26);
                Contacto.TabIndex = 7;
                // 
                // label4
                // 
                label4.AutoSize = true;
                label4.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label4.Location = new Point(59, 281);
                label4.Name = "label4";
                label4.Size = new Size(93, 22);
                label4.TabIndex = 6;
                label4.Text = "Contacto";
                // 
                // Telefono
                // 
                Telefono.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
                Telefono.Location = new Point(158, 323);
                Telefono.Name = "Telefono";
                Telefono.Size = new Size(353, 26);
                Telefono.TabIndex = 9;
                // 
                // label5
                // 
                label5.AutoSize = true;
                label5.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label5.Location = new Point(64, 323);
                label5.Name = "label5";
                label5.Size = new Size(88, 22);
                label5.TabIndex = 8;
                label5.Text = "Telefono";
                // 
                // label6
                // 
                label6.AutoSize = true;
                label6.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label6.Location = new Point(54, 37);
                label6.Name = "label6";
                label6.Size = new Size(308, 37);
                label6.TabIndex = 10;
                label6.Text = "Super La Mariposa";
                // 
                // label7
                // 
                label7.AutoSize = true;
                label7.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
                label7.Location = new Point(258, 106);
                label7.Name = "label7";
                label7.Size = new Size(161, 28);
                label7.TabIndex = 11;
                label7.Text = "Proveedores";
                // 
                // pictureBox1
                // 
                pictureBox1.Image = Control.Properties.Resources.Mariposa;
                pictureBox1.Location = new Point(411, 19);
                pictureBox1.Name = "pictureBox1";
                pictureBox1.Size = new Size(100, 74);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.TabIndex = 12;
                pictureBox1.TabStop = false;
                pictureBox1.Click += pictureBox1_Click;
                // 
                // Guardar
                // 
                Guardar.BackColor = SystemColors.AppWorkspace;
                Guardar.Location = new Point(178, 372);
                Guardar.Name = "Guardar";
                Guardar.Size = new Size(131, 33);
                Guardar.TabIndex = 13;
                Guardar.Text = "Guardar";
                Guardar.UseVisualStyleBackColor = false;
                Guardar.Click += Agregar_Click;
                // 
                // buttCancel
                // 
                buttCancel.BackColor = SystemColors.AppWorkspace;
                buttCancel.Location = new Point(364, 372);
                buttCancel.Name = "buttCancel";
                buttCancel.Size = new Size(131, 33);
                buttCancel.TabIndex = 14;
                buttCancel.Text = "Cancelar";
                buttCancel.UseVisualStyleBackColor = false;
                buttCancel.Click += button2_Click;
                // 
                // Agregar_Proveedores
                // 
                AutoScaleDimensions = new SizeF(7F, 15F);
                AutoScaleMode = AutoScaleMode.Font;
                BackColor = SystemColors.ActiveCaption;
                ClientSize = new Size(536, 434);
                Controls.Add(buttCancel);
                Controls.Add(Guardar);
                Controls.Add(pictureBox1);
                Controls.Add(label7);
                Controls.Add(label6);
                Controls.Add(Telefono);
                Controls.Add(label5);
                Controls.Add(Contacto);
                Controls.Add(label4);
                Controls.Add(Direccion);
                Controls.Add(label3);
                Controls.Add(RFC);
                Controls.Add(label2);
                Controls.Add(Proveedores);
                Controls.Add(label1);
                Name = "Agregar_Proveedores";
                Text = "Agregar_Proveedores";
                Load += Agregar_Proveedores_Load;
                ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
                ResumeLayout(false);
                PerformLayout();
            }

            #endregion

        private Label label1;
        private TextBox Proveedores;
        private TextBox RFC;
        private Label label2;
        private TextBox Direccion;
        private Label label3;
        private TextBox Contacto;
        private Label label4;
        private TextBox Telefono;
        private Label label5;
        private Label label6;
        private Label label7;
        private PictureBox pictureBox1;
        private Button Guardar;
        private Button buttCancel;
    }
}