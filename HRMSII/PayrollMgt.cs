using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace HRMSII
{
    public partial class PayrollMgt: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";

        private void LoadPayrollData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Payroll"; // Use correct table name

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public PayrollMgt()
        {
            InitializeComponent();
        }

        


        private void InsertPayrollData()
        {
            try
            {
                // Validate EmployeeID
                int employeeID;
                if (!int.TryParse(comboBoxEmpID.Text.Trim(), out employeeID))
                {
                    MessageBox.Show("Invalid Employee ID. Please select a valid Employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Ensure EmployeeID exists in the Employees table before inserting
                    string checkQuery = "SELECT COUNT(*) FROM Employees WHERE EmployeeID = @EmployeeID";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                    conn.Open();
                    int employeeExists = (int)checkCmd.ExecuteScalar();
                    if (employeeExists == 0)
                    {
                        MessageBox.Show("Employee ID does not exist in the Employees table. Please check the Employee ID.", "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Proceed with inserting payroll data
                    string query = "INSERT INTO Payroll (EmployeeID, Employee_Name, Basic_Salary, Bonus, Tax, Total_Salary, Payment_Date, Status) " +
                                   "VALUES (@EmployeeID, @Employee_Name, @Basic_Salary, @Bonus, @Tax, @Total_Salary, @Payment_Date, @Status)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                    cmd.Parameters.AddWithValue("@Employee_Name", textBoxName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Basic_Salary", Convert.ToDecimal(textBoxBs.Text));
                    cmd.Parameters.AddWithValue("@Bonus", Convert.ToDecimal(textBoxBonus.Text));
                    cmd.Parameters.AddWithValue("@Tax", Convert.ToDecimal(textBoxTax.Text));
                    cmd.Parameters.AddWithValue("@Total_Salary", Convert.ToDecimal(textBoxTotal.Text));
                    cmd.Parameters.AddWithValue("@Payment_Date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@Status", comboBoxSatus.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Payroll Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPayrollData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void UpdatePayrollData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Payroll SET Employee_Name=@Employee_Name, Basic_Salary=@Basic_Salary, Bonus=@Bonus, " +
                                   "Tax=@Tax, Total_Salary=@Total_Salary, Payment_Date=@Payment_Date, Status=@Status " +
                                   "WHERE Payroll_ID=@Payroll_ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Payroll_ID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Employee_Name", textBoxName.Text);
                        cmd.Parameters.AddWithValue("@Basic_Salary", Convert.ToDecimal(textBoxBs.Text));
                        cmd.Parameters.AddWithValue("@Bonus", Convert.ToDecimal(textBoxBonus.Text));
                        cmd.Parameters.AddWithValue("@Tax", Convert.ToDecimal(textBoxTax.Text));
                        cmd.Parameters.AddWithValue("@Total_Salary", Convert.ToDecimal(textBoxTotal.Text));
                        cmd.Parameters.AddWithValue("@Payment_Date", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxSatus.SelectedItem.ToString());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Payroll updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPayrollData();
                        }
                        else
                        {
                            MessageBox.Show("Update failed. Check Payroll ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InsertPayrollData();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void PayrollMgt_Load(object sender, EventArgs e)
        {
            LoadPayrollData();
            LoadEmployeeIDs();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            UpdatePayrollData();
        }

        private void DeletePayrollData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Payroll WHERE Payroll_ID=@Payroll_ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Payroll_ID", textBox1.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Payroll record deleted!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPayrollData();
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. Check Payroll ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            DeletePayrollData();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            textBox1.Clear();
            textBoxName.Clear();
            textBoxBs.Clear();
            textBoxBonus.Clear();
            textBoxTax.Clear();
            textBoxTotal.Clear();
            dateTimePicker1.Value = DateTime.Now;
            comboBoxSatus.SelectedIndex = -1;
            comboBoxEmpID.SelectedIndex = -1;
        }


        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private Dictionary<string, string> employeeNames = new Dictionary<string, string>();

        private void LoadEmployeeIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT EmployeeID, FullName FROM Employees";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            comboBoxEmpID.Items.Clear();
                            employeeNames.Clear();

                            while (reader.Read())
                            {
                                string empID = reader["EmployeeID"].ToString();
                                string fullName = reader["FullName"].ToString();

                                comboBoxEmpID.Items.Add(empID);
                                employeeNames[empID] = fullName; // Store EmployeeID -> FullName mapping
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void buttonSearchEmpId_Click(object sender, EventArgs e)
        {
            if (comboBoxEmpID.SelectedItem != null)
            {
                string selectedEmpID = comboBoxEmpID.SelectedItem.ToString();

                if (employeeNames.ContainsKey(selectedEmpID))
                {
                    textBoxName.Text = employeeNames[selectedEmpID]; // Auto-fill Full Name
                }
                else
                {
                    textBoxName.Text = "";
                }
            }
        }

        

        private void comboBoxEmpID_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonSearchEmpId_Click(sender, e);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["Payroll_ID"].Value.ToString();
                textBoxName.Text = row.Cells["EmployeeID"].Value.ToString(); // Fix mapping
                textBoxName.Text = row.Cells["Employee_Name"].Value.ToString();
                textBoxBs.Text = row.Cells["Basic_Salary"].Value.ToString();
                textBoxBonus.Text = row.Cells["Bonus"].Value.ToString();
                textBoxTax.Text = row.Cells["Tax"].Value.ToString();
                textBoxTotal.Text = row.Cells["Total_Salary"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Payment_Date"].Value);
                comboBoxSatus.SelectedItem = row.Cells["Status"].Value.ToString();
            }
        }

        private void buttonSearchEmpName_Click(object sender, EventArgs e)
        {
            
        }

        

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private decimal CalculateTax(decimal salary)
        {
            decimal tax = 0;

            if (salary <= 300)
            {
                tax = 0;
            }
            else if (salary <= 1500)
            {
                tax = (salary - 300) * 0.05m;
            }
            else if (salary <= 8500)
            {
                tax = (1200 * 0.05m) + ((salary - 1500) * 0.10m);
            }
            else if (salary <= 12500)
            {
                tax = (1200 * 0.05m) + (7000 * 0.10m) + ((salary - 8500) * 0.15m);
            }
            else
            {
                tax = (1200 * 0.05m) + (7000 * 0.10m) + (4000 * 0.15m) + ((salary - 12500) * 0.20m);
            }

            return tax;
        }


        private void CalculateTotalSalary()
        {
            try
            {
                decimal basicSalary = string.IsNullOrWhiteSpace(textBoxBs.Text) ? 0 : Convert.ToDecimal(textBoxBs.Text);
                decimal bonus = string.IsNullOrWhiteSpace(textBoxBonus.Text) ? 0 : Convert.ToDecimal(textBoxBonus.Text);

                decimal grossSalary = basicSalary + bonus;
                decimal tax = CalculateTax(grossSalary);

                decimal totalSalary = grossSalary - tax;

                // Update UI
                textBoxTax.Text = tax.ToString("N2");
                textBoxTotal.Text = totalSalary.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating salary: " + ex.Message, "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxBs_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalSalary();
        }

        private void textBoxBonus_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalSalary();
        }

        private void comboBoxSatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTax_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }
    }
}
