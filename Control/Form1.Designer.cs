namespace Control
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            nproveedores = new Label();
            proveedores = new Button();
            label4 = new Label();
            button2 = new Button();
            label5 = new Label();
            button3 = new Button();
            label6 = new Label();
            button4 = new Button();
            label7 = new Label();
            button5 = new Button();
            label8 = new Label();
            Usuarios = new Button();
            button7 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.MenuHighlight;
            pictureBox1.Image = Properties.Resources.Mariposa;
            pictureBox1.Location = new Point(580, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(165, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(161, 12);
            label1.Name = "label1";
            label1.Size = new Size(413, 150);
            label1.TabIndex = 1;
            label1.Text = "      Super\r\nLa Mariposa\r\n";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Location = new Point(32, 307);
            button1.Name = "button1";
            button1.Size = new Size(186, 45);
            button1.TabIndex = 2;
            button1.Text = "Pagos Proveedores";
            button1.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 282);
            label2.Name = "label2";
            label2.Size = new Size(188, 22);
            label2.TabIndex = 3;
            label2.Text = "Pagos Proveedores";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(306, 226);
            label3.Name = "label3";
            label3.Size = new Size(295, 37);
            label3.TabIndex = 4;
            label3.Text = "Control de Gastos";
            // 
            // nproveedores
            // 
            nproveedores.AutoSize = true;
            nproveedores.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nproveedores.Location = new Point(696, 282);
            nproveedores.Name = "nproveedores";
            nproveedores.Size = new Size(126, 22);
            nproveedores.TabIndex = 6;
            nproveedores.Text = "Proveedores";
            nproveedores.Click += label4_Click;
            // 
            // proveedores
            // 
            proveedores.BackColor = SystemColors.AppWorkspace;
            proveedores.Location = new Point(677, 307);
            proveedores.Name = "proveedores";
            proveedores.Size = new Size(161, 45);
            proveedores.TabIndex = 5;
            proveedores.Text = "Proveedores";
            proveedores.UseVisualStyleBackColor = false;
            proveedores.Click += proveedores_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(287, 282);
            label4.Name = "label4";
            label4.Size = new Size(121, 22);
            label4.TabIndex = 8;
            label4.Text = "Gastos Fijos";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.AppWorkspace;
            button2.Location = new Point(251, 307);
            button2.Name = "button2";
            button2.Size = new Size(186, 45);
            button2.TabIndex = 7;
            button2.Text = "Gastos Fijos";
            button2.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(489, 282);
            label5.Name = "label5";
            label5.Size = new Size(132, 22);
            label5.TabIndex = 10;
            label5.Text = "Corte de caja";
            // 
            // button3
            // 
            button3.BackColor = SystemColors.AppWorkspace;
            button3.Location = new Point(463, 307);
            button3.Name = "button3";
            button3.Size = new Size(186, 45);
            button3.TabIndex = 9;
            button3.Text = "Corte de Caja";
            button3.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(151, 393);
            label6.Name = "label6";
            label6.Size = new Size(161, 22);
            label6.TabIndex = 12;
            label6.Text = "Reporte General";
            // 
            // button4
            // 
            button4.BackColor = SystemColors.AppWorkspace;
            button4.Location = new Point(137, 418);
            button4.Name = "button4";
            button4.Size = new Size(186, 45);
            button4.TabIndex = 11;
            button4.Text = "Reporte General";
            button4.UseVisualStyleBackColor = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(394, 393);
            label7.Name = "label7";
            label7.Size = new Size(112, 22);
            label7.TabIndex = 14;
            label7.Text = "Empleados";
            label7.Click += label7_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.AppWorkspace;
            button5.Location = new Point(358, 418);
            button5.Name = "button5";
            button5.Size = new Size(186, 45);
            button5.TabIndex = 13;
            button5.Text = "Empleados";
            button5.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(621, 393);
            label8.Name = "label8";
            label8.Size = new Size(90, 22);
            label8.TabIndex = 16;
            label8.Text = "Usuarios";
            // 
            // Usuarios
            // 
            Usuarios.BackColor = SystemColors.AppWorkspace;
            Usuarios.Location = new Point(569, 418);
            Usuarios.Name = "Usuarios";
            Usuarios.Size = new Size(186, 45);
            Usuarios.TabIndex = 15;
            Usuarios.Text = "Usuarios";
            Usuarios.UseVisualStyleBackColor = false;
            Usuarios.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.AppWorkspace;
            button7.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(376, 501);
            button7.Name = "button7";
            button7.Size = new Size(150, 29);
            button7.TabIndex = 17;
            button7.Text = "Cerrar Sesion";
            button7.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(889, 542);
            Controls.Add(button7);
            Controls.Add(label8);
            Controls.Add(Usuarios);
            Controls.Add(label7);
            Controls.Add(button5);
            Controls.Add(label6);
            Controls.Add(button4);
            Controls.Add(label5);
            Controls.Add(button3);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(nproveedores);
            Controls.Add(proveedores);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "La Mariposa";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label nproveedores;
        private Button proveedores;
        private Label label4;
        private Button button2;
        private Label label5;
        private Button button3;
        private Label label6;
        private Button button4;
        private Label label7;
        private Button button5;
        private Label label8;
        private Button Usuarios;
        private Button button7;
    }
}
