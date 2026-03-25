using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radiobotones
{
    public partial class calculonotas : Form
    {
        public calculonotas()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (txtnombre.Text == "" || txtna.Text == "" || txtne.Text == "")
            {
                MessageBox.Show("Debe completar todos los campos", "Calculo de notas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double acumulativo;
            if (!double.TryParse(txtna.Text, out acumulativo))
            {
                MessageBox.Show("Nota inválida", "Calculo de notas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double examen;
            if (!double.TryParse(txtne.Text, out examen))
            {
                MessageBox.Show("Nota inválida", "Calculo de notas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double notaFinal = acumulativo + examen;
            string jornada = "";
            string resultado = "";

            if (rbtmatu.Checked)
            {
                jornada = "Matutina";
            }
            else if (rbtves.Checked)
            {
                jornada = "Vespertina";
            }
            else
            {
                MessageBox.Show("Seleccione una jornada", "Calculo de notas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (notaFinal >= 60)
            {
                resultado = "Aprobado";
            }
            else
            {
                resultado = "Reprobado";
            }

            MessageBox.Show("Alumno: " + txtnombre.Text + "\n" +
                            "Jornada: " + jornada + "\n" +
                            "Nota Acumulativa: " + acumulativo.ToString("F2") + "\n" +
                            "Nota Examen: " + examen.ToString("F2") + "\n" + "Nota Final: " + notaFinal.ToString("F2") + "\n" + "Resultado: " + resultado, "Calculo de notas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtnombre.Text = "";
            txtna.Text = "";
            txtne.Text = "";
            rbtmatu.Checked = false;
            rbtves.Checked = false;
            txtnombre.Focus();
        }
    }
}
