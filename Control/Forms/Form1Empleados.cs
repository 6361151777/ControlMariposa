using Gastos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Control.Forms
{
    public partial class Form1Empleados : Form
    {
        public Form1Empleados()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

            InitializeComponent();
        }

        private void FordCustomers_Load(object sender, EventArgs e)
        {
            LoadTheme();
        }
        private void LoadTheme()
        {
            foreach (Button btns in this.Controls)
            {
                if (btns.GetType() == typeof(Button))
                {
                    Button btn = (Button)btns;
                    btns.BackColor = ThemeColor.PrimaryColor;
                    btns.ForeColor = Color.White;
                    btns.FlatAppearance.BorderColor = ThemeColor.SecondaryColor;
                }
            }
            label7.ForeColor = ThemeColor.SecondaryColor;
            label5.ForeColor = ThemeColor.PrimaryColor;
        }

    }
}

