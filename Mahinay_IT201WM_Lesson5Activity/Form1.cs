using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Mahinay_IT201WM_Lesson5Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        double grossIncome, basicIncome, honorariumIncome, otherIncome;


        private void button5_Click(object sender, EventArgs e)
        {
            tbFname.Clear();
            tbMname.Clear();
            tbSname.Clear();
            tbPaydate.Clear();
            tbENumber.Clear();
            tbDepartment.Clear();
            tbCivilStatus.Clear();
            tbEstatus.Clear();
            tbDesignation.Clear();
            tbQDS.Clear();

            // Basic Income
            tbBI1.Clear();
            tbBI2.Clear();
            tbBI3.Clear();

            // Honorarium Income
            tbHI1.Clear();
            tbHI2.Clear();
            tbHI3.Clear();

            // Other Income
            tbOI1.Clear();
            tbOI2.Clear();
            tbOI3.Clear();

            // Summary Income
            tbSI1.Clear();
            tbSI2.Clear();

            // Required Deductions
            tbRDsss.Clear();
            tbRDphilhealth.Clear();
            tbRDpagibig.Clear();
            tbRDincometax.Clear();

            // Other Deductions
            tbOD1.Clear();
            tbOD2.Clear();
            tbOD3.Clear();
            tbOD4.Clear();
            tbOD5.Clear();
            tbOD6.Clear();

            // Deduction summary
            tbDS1.Clear();

            // Reset stored variables
            grossIncome = 0;
            basicIncome = 0;
            honorariumIncome = 0;
            otherIncome = 0;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFname.Text) ||
    string.IsNullOrWhiteSpace(tbMname.Text) ||
    string.IsNullOrWhiteSpace(tbSname.Text) ||
    string.IsNullOrWhiteSpace(tbPaydate.Text) ||
    string.IsNullOrWhiteSpace(tbENumber.Text))
            {
                MessageBox.Show("Please fill in all fields first.");
                return;
            }
            else
            {

            }

            if (grossIncome <= 0 ||
        string.IsNullOrWhiteSpace(tbRDsss.Text) ||
        string.IsNullOrWhiteSpace(tbRDphilhealth.Text) ||
        string.IsNullOrWhiteSpace(tbRDpagibig.Text) ||
        string.IsNullOrWhiteSpace(tbRDincometax.Text) ||
        string.IsNullOrWhiteSpace(tbSI2.Text) ||
        string.IsNullOrWhiteSpace(tbFname.Text) ||
        string.IsNullOrWhiteSpace(tbMname.Text) ||
        string.IsNullOrWhiteSpace(tbSname.Text) ||
        string.IsNullOrWhiteSpace(tbPaydate.Text) ||
        string.IsNullOrWhiteSpace(tbENumber.Text)) // net income
            {
                MessageBox.Show("Please compute Gross Income, Deductions, and Net Income first!");
                return;
            }

            // Parse all deduction fields
            double.TryParse(tbRDsss.Text, out double sss);
            double.TryParse(tbRDphilhealth.Text, out double phil);
            double.TryParse(tbRDpagibig.Text, out double pagibig);
            double.TryParse(tbRDincometax.Text, out double tax);

            // Other incomes
            double.TryParse(tbBI3.Text, out double basicIncome);
            double.TryParse(tbHI3.Text, out double honorIncome);
            double.TryParse(tbOI3.Text, out double otherIncome);

            // Employee info
            string empNo = tbENumber.Text;
            string name = tbFname.Text + " " + tbMname.Text + " " + tbSname.Text;
            string dept = tbDepartment.Text;
            string payDate = tbPaydate.Text;

            // Net Income
            double.TryParse(tbSI2.Text, out double netIncome);

            // Open Print Form
            Form2 fp = new Form2(empNo, name, dept, payDate,
                                         basicIncome, otherIncome, honorIncome,
                                         sss, phil, pagibig, tax, netIncome);
            fp.Show();


        }

        private void button1_Click(object sender, EventArgs e)
        {



            //For Basic Income
            int bi1, bi2;

            if (int.TryParse(tbBI1.Text, out bi1) && int.TryParse(tbBI2.Text, out bi2))
            {
                int bi3 = bi1 * bi2;
                tbBI3.Text = bi3.ToString();
                basicIncome = bi3;
            }
            else
            {
                MessageBox.Show("Please Only Input Numbers on Basic Income Fields.");
                return;
            }


            //For Honorarium Incomes
            int hi1, hi2;


            if (int.TryParse(tbHI1.Text, out hi1) && int.TryParse(tbHI2.Text, out hi2))
            {
                int hi3 = hi1 * hi2;
                tbHI3.Text = hi3.ToString();
                honorariumIncome = hi3;

            }
            else
            {
                MessageBox.Show("Please Only Input Numbers on Honorarium Income Fields.");
                return;
            }


            //For Other Income
            int oi1, oi2;

            if (int.TryParse(tbOI1.Text, out oi1) && int.TryParse(tbOI2.Text, out oi2))
            {
                int oi3 = oi1 * oi2;
                tbOI3.Text = oi3.ToString();
                otherIncome = oi3;

            }
            else
            {
                MessageBox.Show("Please Only Input Numbers on Honorarium Income Fields.");
                return;
            }

            //For Gross Income Computing

            if (string.IsNullOrWhiteSpace(tbBI3.Text) ||
                string.IsNullOrWhiteSpace(tbHI3.Text) ||
                string.IsNullOrWhiteSpace(tbOI3.Text))
            {
                MessageBox.Show("Please fill in all Required fields!(Basic Income,Honorarium Income,Other Income.)");
                return;
            }
            else
            {
                int a, b, c;

                int.TryParse(tbBI3.Text, out a);
                int.TryParse(tbHI3.Text, out b);
                int.TryParse(tbOI3.Text, out c);

                int gross = a + b + c;
                tbSI1.Text = gross.ToString();
                grossIncome = gross;
            }

            double sss = Math.Min(grossIncome, 35000) * 0.05;        // 5% of gross, capped at 35k
            double philHealth = Math.Min(grossIncome, 100000) * 0.025; // 2.5% of gross, capped at 100k
            double pagIbig = Math.Min(grossIncome, 10000) * 0.02;     // 2% of gross, capped at 10k

            //Compute taxable income (gross minus contributions)
            double taxableIncome = grossIncome - sss - philHealth - pagIbig;

            double incomeTax = 0;
            if (taxableIncome <= 20833)
                incomeTax = 0;
            else if (taxableIncome <= 33333)
                incomeTax = (taxableIncome - 20833) * 0.15;
            else if (taxableIncome <= 66667)
                incomeTax = 2250 + (taxableIncome - 33333) * 0.20;
            else if (taxableIncome <= 166667)
                incomeTax = 7916.67 + (taxableIncome - 66667) * 0.25;
            else if (taxableIncome <= 666667)
                incomeTax = 33541.67 + (taxableIncome - 166667) * 0.30;
            else
                incomeTax = 183541.67 + (taxableIncome - 666667) * 0.35;

            tbRDincometax.Text = incomeTax.ToString();
            tbRDsss.Text = sss.ToString();
            tbRDphilhealth.Text = philHealth.ToString();
            tbRDpagibig.Text = pagIbig.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (grossIncome > 0)
            {

                double a, b, c, d, ee, f, g, h, i, j, totalreductions, netincome;

                double.TryParse(tbRDsss.Text, out a);
                double.TryParse(tbRDphilhealth.Text, out b);
                double.TryParse(tbRDpagibig.Text, out c);
                double.TryParse(tbRDincometax.Text, out d);
                double.TryParse(tbOD1.Text, out ee);
                double.TryParse(tbOD2.Text, out f);
                double.TryParse(tbOD3.Text, out g);
                double.TryParse(tbOD4.Text, out h);
                double.TryParse(tbOD5.Text, out i);
                double.TryParse(tbOD6.Text, out j);

                totalreductions = a + b + c + d + ee + f + g + h + i + j;

                tbDS1.Text = totalreductions.ToString();

                netincome = grossIncome - totalreductions;
                tbSI2.Text = netincome.ToString();
            }
            else
            {
                MessageBox.Show("Please Compute Gross Income First to Compute Net Income.");
                return;
            }
        }
    }
}
