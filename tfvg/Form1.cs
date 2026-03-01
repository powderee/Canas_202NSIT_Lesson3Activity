using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tfvg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int Lec_count,Lab_count;
            Lec_count = 0;Lab_count = 0;
            if (textBox8.Text != null) { Lec_count += 1; };
            if (textBox17.Text != null) { Lec_count += 1; };
            if (textBox25.Text != null) { Lec_count += 1; };
            if (textBox33.Text != null) { Lec_count += 1; };
            if (textBox41.Text != null) { Lec_count += 1; };
            if (textBox49.Text != null) { Lec_count += 1; };
            if (textBox57.Text != null) { Lec_count += 1; };

            if (textBox9.Text != null) { Lab_count += 1; };
            if (textBox16.Text != null) { Lab_count += 1; };
            if (textBox24.Text != null) { Lab_count += 1; };
            if (textBox32.Text != null) { Lab_count += 1; };
            if (textBox40.Text != null) { Lab_count += 1; };
            if (textBox48.Text != null) { Lab_count += 1; } ;
            if (textBox56.Text != null) { Lab_count += 1; };

            double Total;
            Total = Lec_count * 1500 + Lab_count * 2500;
            TotalFee.Text = Total.ToString();

            double Comfee, Cisfee, Bookfee, Sfee;

            Comfee = Lab_count * 2500;
            Cisfee = 4500;
            Bookfee = 450;
            Sfee = 2000;

            ComLabFee.Text  = Comfee.ToString();
            CiscoFee.Text = Cisfee.ToString();
            BookletFee.Text = Bookfee.ToString();
            SAPFee.Text = Sfee.ToString();





            double OtherF;
            OtherF = Comfee + Cisfee + Bookfee + Sfee;

            TotalOtherFee.Text = OtherF.ToString();

            TotalTuitionFees.Text = OtherF.ToString() + Total.ToString();
            MoP.Text = "Installment";

            double InsChar, DownPay;

            InsChar = 50;
            DownPay = 8000;

            InstallmentCharge.Text = InsChar.ToString();
            DownPayment.Text = DownPay.ToString();

            //3
            double TTT, T;
            TTT = OtherF + Total;
            T = TTT / 3;
            UnangBayad.Text = T.ToString();
            PanagalawangBayad.Text = T.ToString();
            PangatlongBayag.Text = T.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 4; i <= 60; i++)
            {
                Control[] found = this.Controls.Find("textBox" + i, true);
                if (found.Length > 0 && found[0] is TextBox tb)
                {
                    tb.Clear();
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
