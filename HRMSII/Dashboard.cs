using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HRMSII
{
    public partial class Dashboard: Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            User user = new User();
            user.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Employee Employee = new Employee();
            Employee.Show();
            //this.Hide(); // Hide the login form
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Employee Employee = new Employee();
            Employee.Show();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            deparrtment deparrtment = new deparrtment();
            deparrtment.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            AttendanceMgt attendance = new AttendanceMgt();
            attendance.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            AttendanceMgt attendance = new AttendanceMgt();
            attendance.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            PayrollMgt payrollMgt = new PayrollMgt();
            payrollMgt.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            PayrollMgt payrollMgt = new PayrollMgt();
            payrollMgt.Show();

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            LeaveMgt leaveMgt = new LeaveMgt();
            leaveMgt.Show();

        }

        private void label7_Click(object sender, EventArgs e)
        {
            LeaveMgt leaveMgt = new LeaveMgt();
            leaveMgt.Show();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Performance performance = new Performance();
            performance.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Performance performance = new Performance();
            performance.Show();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            TrainingMgt trainingMgt = new TrainingMgt();
            trainingMgt.Show();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            TrainingMgt trainingMgt = new TrainingMgt();
            trainingMgt.Show();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation",
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation",
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            User user = new User();
            user.Show();
        }
    }
}
