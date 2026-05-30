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

namespace Tester
{
    public partial class MainForm : Form
    {
        Random r = new Random();

        public MainForm()
        {
            InitializeComponent();
        }
            //bool sdfsdf = false;

        private void button1_Click(object sender, EventArgs e)
        {
            graphy1.ClearValues();
            graphy2.ClearValues();
            timer1.Enabled = !timer1.Enabled;
            timer1.Interval = 250;
            //graphy1.EnableAntiAl= false;
            //double range = 100.0f;
            //float randomNumber = (float)(new Random().NextDouble() * range);
            //if (graphy1._values.Count == graphy1.MaxNumberOfValues && !sdfsdf)
            //{
            //    sdfsdf = true;
            //}
            //if (randomNumber > 80 & !sdfsdf)
            //{
            //    Width+=5;
            //}
            //if (sdfsdf)
            //{
            //    Width-=2;
            //}
            //for (int i = 0; i < 6; i++)
            //{
            //    if (randomNumber > 5)
            //    {
            //        randomNumber = (float)(new Random().NextDouble() * range);
            //        Thread.Sleep(10);
            //    }
            //    else
            //    {
            //        break;
            //    }
            //}
            //graphy1.AddValue(randomNumber);
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            float randomNumber = (float)(r.NextDouble() * 100.0);
            graphy1.AddValue(80);
            graphy2.AddValue(randomNumber);
        }
    }
}
