namespace Control
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
            proveedores proveedoresForm = new proveedores();
            proveedoresForm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}
