
using System;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            PartTimeEmployee emp = new PartTimeEmployee();

            // Get values from textboxes
            emp.FirstName = txtFirstName.Text;
            emp.LastName = txtLastName.Text;
            emp.Department = txtDepartment.Text;
            emp.JobTitle = txtJobTitle.Text;

            emp.RatePerHour = Convert.ToDouble(txtRate.Text);
            emp.HoursWorked = Convert.ToDouble(txtHours.Text);

            // Compute salary
            double salary = emp.ComputeSalary();

            // Display output on labels
            label7.Text = emp.FirstName;
            label8.Text = emp.LastName;
            label9.Text = salary.ToString("N2");
        }

        private void button1_Click(object sender, EventArgs e)
        

        {
            PartTimeEmployee emp = new PartTimeEmployee();

            emp.FirstName = txtFirstName.Text;
            emp.LastName = txtLastName.Text;
            emp.Department = txtDepartment.Text;
            emp.JobTitle = txtJobTitle.Text;

            emp.RatePerHour = Convert.ToDouble(txtRate.Text);
            emp.HoursWorked = Convert.ToDouble(txtHours.Text);

            double salary = emp.ComputeSalary();

            // DISPLAY OUTPUT
            label7.Text = emp.FirstName;
            label8.Text = emp.LastName;
            label9.Text = salary.ToString("N2");
        }

        private void lblFirstName_Click(object sender, EventArgs e)
        {

        }
    }
}

