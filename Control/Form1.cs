namespace Gastos
{
    public partial class Form1 : Form
    {
        //Fields    
        private Button? currentButton;
        private readonly Random random = new Random();
        private int tempIndex;
        private Form activeForm;

        //constructor  
        public Form1()
        {
            InitializeComponent();
            random = new Random();
            currentButton = new Button();
            activeForm = new Form(); // inicialización
        }

        
        //Methods
        private Color SelectThemeColor()
        {
            int index = random.Next(ThemeColor.ColorList.Count);
            while (tempIndex == index)
            {
                index = random.Next(ThemeColor.ColorList.Count);
            }
            tempIndex = index;
            string color = ThemeColor.ColorList[index];
            return ColorTranslator.FromHtml(color);
        }
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton == (Button)btnSender)
                {
                    DisableButton();
                    Color color = SelectThemeColor();
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = color;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new Font("Microsoft Sans Serif", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    panelTitleBar.BackColor = color;
                    panelLogo.BackColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    ThemeColor.PrimaryColor = color;
                    ThemeColor.SecondaryColor= ThemeColor.ChangeColorBrightness(color, -0.3);
                }
            }
        }
        private void DisableButton()
        {
            foreach (Button control in panelMenu.Controls)
            {
                if (control is Button previousBtn)
                {
                    previousBtn.BackColor = Color.FromArgb(192, 192, 255);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular);
                }
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void proveedores_Click(object sender, EventArgs e)
        {
            OpenproveedoresDialog();
        }

        private void OpenproveedoresDialog()
        {
           
        }

        private void usuarios_Click(object sender, EventArgs e)
        {
            OpenUsuariosDialog();
        }
        private void OpenUsuariosDialog()
        {
            /*Usuarios UsuariosForm = new Usuarios();
            UsuariosForm.ShowDialog();*/
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void OpenChildForm(Form childForm, object btnSander)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            ActivateButton(btnSander);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panel1.Controls.Add(childForm);
            this.panel1.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            panelTitleBar.Text = childForm.Text;
        }

        private void PagoProveedores_Click(object sender, EventArgs e)

        {
            OpenChildForm(new Control.Forms.Form1PagosProveedores(), sender);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Gastos.Forms.Form1GastosFijos(), sender);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Control.Forms.Form1CorteCaja(), sender);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Control.Forms.Form1Proveedores(), sender);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Control.Forms.Form1ReporteGeneral(), sender);
        }

        private void Usuarios_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new Control.Forms.Form1Empleados(), sender);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            OpenChildForm(new Control.Forms.Form1Usuarios(), sender);
        }
    }

}
