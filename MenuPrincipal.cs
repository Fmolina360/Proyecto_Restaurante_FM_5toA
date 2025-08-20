using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Proyecto_Restaurante_FM_5toA
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void DataGridiewRow(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la Cantidad"));
            dataGridView1.Rows.Add(cantidad, "Pasta Carbonara", 23, cantidad * 23);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la Cantidad"));
            dataGridView1.Rows.Add(cantidad, "Hamburguesa Italiana", 30, cantidad * 30);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la Cantidad"));
            dataGridView1.Rows.Add(cantidad, "Pizza Napolitana", 52, cantidad * 52);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la Cantidad"));
            dataGridView1.Rows.Add(cantidad, "Tortilla de Papa", 15, cantidad * 15);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la Cantidad"));
            dataGridView1.Rows.Add(cantidad, "Crème Brûlée", 25, cantidad * 10);
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {

        }


        private void btnTotal_Click(object sender, EventArgs e)
        {
            int suma = 0;
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                suma += (int)fila.Cells[3].Value;
            }
            txtTotal.text = suma.ToString();
        }
    }
}
