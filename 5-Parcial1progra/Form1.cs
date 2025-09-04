using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5_Parcial1progra
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double[][] valores = new double[][]
       {
            new double[] {
                0.01, 500, 1.5, 0
            },
            new double []  {
                500.01, 1000, 1.5, 3
            },


            new double []{
               1000.01, 2000, 3, 3

            },

            new double []{
                2000.01, 3000 , 6, 3

            },

            new double []{

               3000.01, 6000, 9, 2
            },

            new double []{
               8000.01, 18000, 15,  2
            },

            new double []{
                18000.01, 30000, 39, 2

            },

            new double []{
                30000.01, 60000, 63, 1
            },


            new double []{
                60000.01, 100000 , 93, 0.8
            },

            new double []{
                100000.01, 200000, 125, 0.7
            },
           new double []{
               200000.01, 300000 , 195, 0.6
            },
           new double []{
               300000.01, 400000, 255, 0.45

            },
           new double []{
               400000.01, 500000 ,300, 0.4
            },
           new double []{
               500000.01, 1000000, 340, 0.30
            },
           new double []{
               1000000.01, 99999999, 490, 0.18
            }
       };

        private double conver(double cantidad)
        {

            for (int i = 0; i < valores.Length; i++)
            {

                if (cantidad >= valores[i][0] && cantidad <= valores[i][1])
                {
                    double resultado = (cantidad - valores[i][0]) / 1000 * valores[i][3] + valores[i][2];

                    return resultado;
                }
            }
            return 0;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double cantidad = double.Parse(txtCantidad.Text);
            string a = conver(cantidad).ToString();
            lblRespuesta.Text = "la cantidad a pagar es: " + a;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

