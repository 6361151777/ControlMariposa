using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Control
{
    public partial class Agregar_Proveedores : Form
    {

        private CapaaccesoAgregar_Proveedores _capaaccesoAgregar_Proveedores;
        public Agregar_Proveedores()
        {
            InitializeComponent();
            _capaaccesoAgregar_Proveedores = new CapaaccesoAgregar_Proveedores();
        }

        private void Agregar_Proveedores_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            /* Agregar_Proveedores proveedoresForm = new Agregar_Proveedores();
             proveedoresForm.Proveedores = Proveedores.Text;
             proveedoresForm.RFC = textireccion.Text;
             proveedoresForm.Direccion = textireccion.Text;
             proveedoresForm.Contacto = textContacto.Text;   
             proveedoresForm.Telefono = textTelefono.Text;*/
        }

        private void RFC_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
