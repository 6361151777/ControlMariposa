namespace Gastos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            PagoProveedores = new Button();
            proveedores = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            Usuarios = new Button();
            button7 = new Button();
            panelMenu = new Panel();
            panelLogo = new Panel();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panelTitleBar = new Panel();
            label2 = new Label();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // PagoProveedores
            // 
            PagoProveedores.BackColor = Color.FromArgb(192, 192, 255);
            PagoProveedores.Font = new Font("Segoe UI", 10F);
            PagoProveedores.Image = (Image)resources.GetObject("PagoProveedores.Image");
            PagoProveedores.ImageAlign = ContentAlignment.MiddleLeft;
            PagoProveedores.Location = new Point(12, 81);
            PagoProveedores.Margin = new Padding(12, 3, 3, 3);
            PagoProveedores.Name = "PagoProveedores";
            PagoProveedores.Size = new Size(186, 45);
            PagoProveedores.TabIndex = 2;
            PagoProveedores.Text = "     Pagos Proveedores";
            PagoProveedores.UseVisualStyleBackColor = false;
            PagoProveedores.Click += PagoProveedores_Click;
            // 
            // proveedores
            // 
            proveedores.BackColor = Color.FromArgb(192, 192, 255);
            proveedores.ImageAlign = ContentAlignment.MiddleLeft;
            proveedores.Location = new Point(12, 242);
            proveedores.Margin = new Padding(12, 3, 3, 3);
            proveedores.Name = "proveedores";
            proveedores.Size = new Size(186, 45);
            proveedores.TabIndex = 5;
            proveedores.Text = "Proveedores";
            proveedores.UseVisualStyleBackColor = false;
            proveedores.Click += proveedores_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(192, 192, 255);
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(12, 134);
            button2.Margin = new Padding(12, 3, 3, 3);
            button2.Name = "button2";
            button2.Size = new Size(186, 45);
            button2.TabIndex = 7;
            button2.Text = "Gastos Fijos";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 192, 255);
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(12, 188);
            button3.Margin = new Padding(12, 3, 3, 3);
            button3.Name = "button3";
            button3.Size = new Size(186, 45);
            button3.TabIndex = 9;
            button3.Text = "Corte de Caja";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(192, 192, 255);
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(12, 296);
            button4.Margin = new Padding(12, 3, 3, 3);
            button4.Name = "button4";
            button4.Size = new Size(186, 45);
            button4.TabIndex = 11;
            button4.Text = "   Reporte General";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(192, 192, 255);
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(12, 350);
            button5.Margin = new Padding(12, 3, 3, 3);
            button5.Name = "button5";
            button5.Size = new Size(186, 45);
            button5.TabIndex = 13;
            button5.Text = "Empleados";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // Usuarios
            // 
            Usuarios.BackColor = Color.FromArgb(192, 192, 255);
            Usuarios.ImageAlign = ContentAlignment.MiddleLeft;
            Usuarios.Location = new Point(12, 404);
            Usuarios.Margin = new Padding(12, 3, 3, 3);
            Usuarios.Name = "Usuarios";
            Usuarios.Size = new Size(186, 45);
            Usuarios.TabIndex = 15;
            Usuarios.Text = "Usuarios";
            Usuarios.UseVisualStyleBackColor = false;
            Usuarios.Click += Usuarios_Click_1;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(192, 192, 255);
            button7.Font = new Font("Segoe UI Symbol", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(12, 457);
            button7.Name = "button7";
            button7.Size = new Size(186, 40);
            button7.TabIndex = 15;
            button7.Text = "Cerrar Sesion";
            button7.TextImageRelation = TextImageRelation.ImageAboveText;
            button7.UseVisualStyleBackColor = false;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Navy;
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Controls.Add(PagoProveedores);
            panelMenu.Controls.Add(button7);
            panelMenu.Controls.Add(button2);
            panelMenu.Controls.Add(Usuarios);
            panelMenu.Controls.Add(button3);
            panelMenu.Controls.Add(proveedores);
            panelMenu.Controls.Add(button5);
            panelMenu.Controls.Add(button4);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 527);
            panelMenu.TabIndex = 18;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.MidnightBlue;
            panelLogo.Controls.Add(panel1);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(220, 75);
            panelLogo.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Location = new Point(269, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(619, 61);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Location = new Point(372, 134);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(69, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = Color.DarkTurquoise;
            panelTitleBar.Dock = DockStyle.Top;
            panelTitleBar.Location = new Point(220, 0);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new Size(793, 80);
            panelTitleBar.TabIndex = 19;
            panelTitleBar.Paint += panel2_Paint;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Cursor = Cursors.Cross;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(447, 147);
            label2.Name = "label2";
            label2.Size = new Size(260, 32);
            label2.TabIndex = 0;
            label2.Text = "Super La Mariposa";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1013, 527);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(panelTitleBar);
            Controls.Add(panelMenu);
            Name = "Form1";
            Text = "La Mariposa";
            Load += Form1_Load;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button PagoProveedores;
        private Button proveedores;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button Usuarios;
        private Button button7;
        private Panel panelMenu;
        private Panel panelLogo;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Panel panelTitleBar;
        private Label label2;
    }
}
