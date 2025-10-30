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
    public partial class Employee: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";
        public Employee()
        {
            InitializeComponent();
        }
        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT EmployeeID, DepartmentID, FirstName, LastName, FullName, Gender, Status, DoB, NID, Address, Email, Phone, JobTitle, Confirmation, HireDate, Salary, IsActive FROM Employees";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt; // Bind data to DataGridView
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load Department Names into ComboBox
        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DepartmentID, DepartmentName FROM Departments";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        comboBoxDepartment.DataSource = dt;
                        comboBoxDepartment.DisplayMember = "DepartmentName";
                        comboBoxDepartment.ValueMember = "DepartmentID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the user clicked a valid row
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox2.Text = row.Cells["FirstName"].Value.ToString();
                textBox3.Text = row.Cells["LastName"].Value.ToString();
                textBoxfullName.Text = row.Cells["FullName"].Value.ToString();
                textBox10.Text = row.Cells["NID"].Value.ToString();
                textAdress.Text = row.Cells["Address"].Value.ToString();
                textBoxEmail.Text = row.Cells["Email"].Value.ToString();
                textBoxTel.Text = row.Cells["Phone"].Value.ToString();
                textBoxJob.Text = row.Cells["JobTitle"].Value.ToString();
                textBoxSalary.Text = row.Cells["Salary"].Value.ToString();

                comboBox2.Text = row.Cells["Gender"].Value.ToString();
                comboBox4.Text = row.Cells["Status"].Value.ToString();
                comboBox3.Text = row.Cells["Confirmation"].Value.ToString();
                comboBoxActive.Text = row.Cells["IsActive"].Value.ToString();

                // Load Department based on DepartmentID
                comboBoxDepartment.SelectedValue = row.Cells["DepartmentID"].Value;

                // Parse Date fields safely
                if (DateTime.TryParse(row.Cells["DoB"].Value.ToString(), out DateTime dob))
                {
                    dateTimePicker1.Value = dob;
                }

                if (DateTime.TryParse(row.Cells["HireDate"].Value.ToString(), out DateTime hireDate))
                {
                    dateTimePickerHier.Value = hireDate;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Employees (DepartmentID, FirstName, LastName, FullName, Gender, Status, DoB, NID, Address, Email, Phone, JobTitle, Confirmation, HireDate, Salary, IsActive) " +
                                   "VALUES (@DeptID, @FirstName, @LastName, @FullName, @Gender, @Status, @DoB, @NID, @Address, @Email, @Phone, @JobTitle, @Confirmation, @HireDate, @Salary, @IsActive)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DeptID", comboBoxDepartment.SelectedValue);
                        cmd.Parameters.AddWithValue("@FirstName", textBox2.Text);
                        cmd.Parameters.AddWithValue("@LastName", textBox3.Text);
                        cmd.Parameters.AddWithValue("@FullName", textBox2.Text + " " + textBox3.Text);
                        cmd.Parameters.AddWithValue("@Gender", comboBox2.Text);
                        cmd.Parameters.AddWithValue("@Status", comboBox4.Text);
                        //cmd.Parameters.AddWithValue("@Age", .Value);
                        cmd.Parameters.AddWithValue("@DoB", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@NID", textBox10.Text);
                        cmd.Parameters.AddWithValue("@Address", textAdress.Text);
                        cmd.Parameters.AddWithValue("@Email", textBoxEmail.Text);
                        cmd.Parameters.AddWithValue("@Phone", textBoxTel.Text);
                        cmd.Parameters.AddWithValue("@JobTitle", textBoxJob.Text);
                        cmd.Parameters.AddWithValue("@Confirmation", comboBox3.Text);
                        cmd.Parameters.AddWithValue("@HireDate", dateTimePickerHier.Value);
                        cmd.Parameters.AddWithValue("@Salary", textBoxSalary.Text);
                        cmd.Parameters.AddWithValue("@IsActive", comboBoxActive.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Employee saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadEmployees();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int employeeID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["EmployeeID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Employees SET DepartmentID=@DeptID, FirstName=@FirstName, LastName=@LastName, FullName=@FullName, Gender=@Gender, Status=@Status, DoB=@DoB, NID=@NID, Address=@Address, Email=@Email, Phone=@Phone, JobTitle=@JobTitle, Confirmation=@Confirmation, HireDate=@HireDate, Salary=@Salary, IsActive=@IsActive WHERE EmployeeID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", employeeID);
                        cmd.Parameters.AddWithValue("@DeptID", comboBoxDepartment.SelectedValue);
                        cmd.Parameters.AddWithValue("@FirstName", textBox2.Text);
                        cmd.Parameters.AddWithValue("@LastName", textBox3.Text);
                        cmd.Parameters.AddWithValue("@FullName", textBox2.Text + " " + textBox3.Text);
                        cmd.Parameters.AddWithValue("@Gender", comboBox2.Text);
                        cmd.Parameters.AddWithValue("@Status", comboBox4.Text);
                        //cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(numericUpDownAge.Value));
                        cmd.Parameters.AddWithValue("@DoB", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@NID", textBox10.Text);
                        cmd.Parameters.AddWithValue("@Address", textAdress.Text);
                        cmd.Parameters.AddWithValue("@Email", textBoxEmail.Text);
                        cmd.Parameters.AddWithValue("@Phone", textBoxTel.Text);
                        cmd.Parameters.AddWithValue("@JobTitle", textBoxJob.Text);
                        cmd.Parameters.AddWithValue("@Confirmation", comboBox3.Text);
                        cmd.Parameters.AddWithValue("@HireDate", dateTimePickerHier.Value);
                        cmd.Parameters.AddWithValue("@Salary", Convert.ToDecimal(textBoxSalary.Text));
                        cmd.Parameters.AddWithValue("@IsActive", comboBoxActive.Text == "Active");

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadEmployees();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int employeeID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["EmployeeID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Employees WHERE EmployeeID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", employeeID);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployees();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            comboBoxDepartment.SelectedIndex = -1; // Department
            textBox2.Clear(); // First Name
            textBox3.Clear(); // Last Name
            textBox10.Clear(); // NID
            textAdress.Clear(); // Address
            textBoxEmail.Clear(); // Email
            textBoxTel.Clear(); // Phone
            textBoxJob.Clear(); // Job Title
            textBoxSalary.Clear(); // Salary

            comboBox2.SelectedIndex = -1; // Gender
            comboBox4.SelectedIndex = -1; // Status
            comboBox3.SelectedIndex = -1; // Confirmation
            comboBoxActive.SelectedIndex = -1; // Is Active

            dateTimePicker1.Value = DateTime.Now; // Date of Birth
            dateTimePickerHier.Value = DateTime.Now; // Hire Date
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void SearchEmployees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT EmployeeID, DepartmentID, FirstName, LastName, FullName, Gender, Status, DoB, NID, Address, Email, Phone, JobTitle, Confirmation, HireDate, Salary, IsActive " +
                                   "FROM Employees WHERE EmployeeID LIKE @Search OR FullName LIKE @Search";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + comboBoxSearch.Text.Trim() + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt; // Update the DataGridView with search results
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching employees: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchEmployees();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadDepartments();
        }
    }
}
