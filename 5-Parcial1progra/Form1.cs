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

        private void button1_Click(object sender, EventArgs e)
        {
            Double convertir = 1, convertido = 1, resultado = 0, cantidad = 0;
            Double PieCuadrado = 0.092903;
            Double VaraCuadrada = 0.698737;
            Double YardaCuadrada = 0.836127;
            Double MetroCuadrado = 1;
            Double Tareas = 69.8737;
            Double Manzana = 6987.37;
            Double Hectareas = 10000;

            cantidad = double.Parse(txt1cantidad.Text);


            switch (cbo1De.SelectedIndex)

            {
                case 0: convertir = PieCuadrado; break;
                case 1: convertir = VaraCuadrada; break;
                case 2: convertir = YardaCuadrada; break;
                case 3: convertir = MetroCuadrado; break;
                case 4: convertir = Tareas; break;
                case 5: convertir = Manzana; break;
                case 6: convertir = Hectareas; break;
                default: convertir = 1; break;
            }

            switch (cbo2A.SelectedIndex)

            {
                case 0: convertido = PieCuadrado; break;
                case 1: convertido = VaraCuadrada; break;
                case 2: convertido = YardaCuadrada; break;
                case 3: convertido = MetroCuadrado; break;
                case 4: convertido = Tareas; break;
                case 5: convertido = Manzana; break;
                case 6: convertido = Hectareas; break;
                default: convertido = 1; break;
            }

            resultado = cantidad * (convertido / convertir);

            txt2Resultado.Text = resultado.ToString("F0");
        }
    }
}
