using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radiobotones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (txtnombre.Text == "" || txtmonto.Text == "")
            {
                MessageBox.Show("Debe completar todos los campos", "Calculo de descuentos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double monto;
            if (!double.TryParse(txtmonto.Text, out monto))
            {
                MessageBox.Show("Monto inválido", "Calculo de descuentos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double descuento = 0;
            string tipoDescuento = "";

            if (rbtsin.Checked)
            {
                tipoDescuento = "Sin descuento";
                descuento = 0;
            }
            else if (rbt10.Checked)
            {
                tipoDescuento = "Descuento del 10%";
                descuento = monto * 0.10;
            }
            else if (rbt20.Checked)
            {
                tipoDescuento = "Descuento del 20%";
                descuento = monto * 0.20;
            }
            else
            {
                MessageBox.Show("Seleccione un tipo de descuento", "Calculo de descuentos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double total = monto - descuento;
            MessageBox.Show("Cliente: " + txtnombre.Text + "\n" +
                            "Monto: L." + monto.ToString("F2") + "\n" +
                            "Tipo de descuento: " + tipoDescuento + "\n" +
                            "Descuento aplicado: L." + descuento.ToString("F2") + "\n" +
                            "Total a pagar: L." + total.ToString("F2"),
                            "Calculo de descuentos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtnombre.Text = "";
            txtmonto.Text = "";
            rbtsin.Checked = false;
            rbt10.Checked = false;
            rbt20.Checked = false;
            txtnombre.Focus();
        }
    }
}
