using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mahinay_IT201WM_Lesson5Activity
{
    public partial class Form2 : Form
    {
        public Form2(
    string empNo, string name, string dept, string payDate,
    double basicIncome, double otherIncome, double honorIncome,
    double sss, double philHealth, double pagIbig, double tax,
    double netIncome)
        {
            InitializeComponent();

            lblEcode.Text = empNo;
            lblEname.Text = name;
            lblDepartment.Text = dept;
            lblpaydate1.Text = payDate;
            lblpaydate2.Text = payDate;

            lblbp.Text = basicIncome.ToString("N2");
            lblot.Text = otherIncome.ToString("N2");
            lblot2.Text = otherIncome.ToString("N2");
            lblhonor.Text = honorIncome.ToString("N2");

            lblsss.Text = sss.ToString("N2");
            lblphilhealth.Text = philHealth.ToString("N2");
            lblpagibig.Text = pagIbig.ToString("N2");
            lblincome.Text = tax.ToString("N2");

            lblnetincome.Text = netIncome.ToString("N2");

            double grossincome, deductions;

            grossincome = basicIncome + otherIncome + honorIncome;
            lblearnings.Text = grossincome.ToString("N2");
            lblearnings2.Text = grossincome.ToString("N2");
            deductions = sss + philHealth + pagIbig + tax + 750.00;
            lbldeductions.Text = deductions.ToString("N2");
            lbldeductions2.Text = deductions.ToString("N2");
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
