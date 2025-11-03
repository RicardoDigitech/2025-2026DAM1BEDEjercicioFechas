using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAM_1B_ED_Ejercicio_Fechas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void mcNacimiento_DateChanged(object sender, DateRangeEventArgs e)
        {
            DateTime hoy = DateTime.Now;
            DateTime nac = mcNacimiento.SelectionStart;

            DateTime fechaHoy = DateTime.Today;

            int dia = hoy.Day;
            int mes = hoy.Month;
            int anyo = hoy.Year;
            int hora = hoy.Hour;
            int minuto = hoy.Minute;
            int segundo = hoy.Second;
            int milisegundo = hoy.Millisecond;

            DayOfWeek diaSemana = hoy.DayOfWeek;
            int diaAnyo = hoy.DayOfYear;

            hoy = hoy.AddDays(0);

            MessageBox.Show("" + hoy);
            MessageBox.Show("" + hoy.Subtract(nac));
        }
    }
}
