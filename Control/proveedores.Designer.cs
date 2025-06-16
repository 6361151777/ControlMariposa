namespace Control
{
    partial class proveedores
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
            Buscador = new TextBox();
            Buscar = new Button();
            button1 = new Button();
            dataGridProvee = new DataGridView();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridProvee).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(61, 42);
            label1.Name = "label1";
            label1.Size = new Size(116, 24);
            label1.TabIndex = 0;
            label1.Text = "Proveedor";
            label1.Click += label1_Click;
            // 
            // Buscador
            // 
            Buscador.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Buscador.Location = new Point(174, 39);
            Buscador.Name = "Buscador";
            Buscador.Size = new Size(398, 29);
            Buscador.TabIndex = 1;
            // 
            // Buscar
            // 
            Buscar.BackColor = SystemColors.AppWorkspace;
            Buscar.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Buscar.Location = new Point(578, 37);
            Buscar.Name = "Buscar";
            Buscar.Size = new Size(110, 33);
            Buscar.TabIndex = 2;
            Buscar.Text = "Buscar";
            Buscar.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(703, 37);
            button1.Name = "button1";
            button1.Size = new Size(111, 33);
            button1.TabIndex = 3;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridProvee
            // 
            dataGridProvee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridProvee.Location = new Point(61, 78);
            dataGridProvee.Name = "dataGridProvee";
            dataGridProvee.Size = new Size(753, 385);
            dataGridProvee.TabIndex = 4;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.AppWorkspace;
            button2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(376, 487);
            button2.Name = "button2";
            button2.Size = new Size(110, 33);
            button2.TabIndex = 5;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // proveedores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(859, 532);
            Controls.Add(button2);
            Controls.Add(dataGridProvee);
            Controls.Add(button1);
            Controls.Add(Buscar);
            Controls.Add(Buscador);
            Controls.Add(label1);
            Name = "proveedores";
            Text = "Proveedores";
            ((System.ComponentModel.ISupportInitialize)dataGridProvee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Buscador;
        private Button Buscar;
        private Button button1;
        private DataGridView dataGridProvee;
        private Button button2;
    }
}