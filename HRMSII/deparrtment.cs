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

namespace HRMSII
{
    public partial class deparrtment: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";
        public deparrtment()
        {
            InitializeComponent();
            LoadDepartments();
        }

        SqlConnection conn = new SqlConnection();// conn is variable for connection string to SQL Server

        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DepartmentID, DepartmentName, DepartmentHead, Description FROM Departments";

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
                MessageBox.Show("Error loading departments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int departmentID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["DepartmentID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Departments SET DepartmentName = @Name, DepartmentHead = @Head, Description = @Desc WHERE DepartmentID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", departmentID);
                        cmd.Parameters.AddWithValue("@Name", textBoxName.Text);
                        cmd.Parameters.AddWithValue("@Head", textBoxHead.Text);
                        cmd.Parameters.AddWithValue("@Desc", textBoxDes.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Department updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDepartments();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating department: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int departmentID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["DepartmentID"].Value);

            DialogResult result = MessageBox.Show("Are you sure you want to delete this department?", "Confirm Delete",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Departments WHERE DepartmentID = @ID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", departmentID);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Department deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDepartments();
                            ClearFields();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting department: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxHead_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDes_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSearch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            

            if (string.IsNullOrWhiteSpace(textBoxName.Text) || string.IsNullOrWhiteSpace(textBoxHead.Text))
            {
                MessageBox.Show("Please enter Department Name and Head.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Departments (DepartmentName, DepartmentHead, Description) VALUES (@Name, @Head, @Desc)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", textBoxName.Text);
                        cmd.Parameters.AddWithValue("@Head", textBoxHead.Text);
                        cmd.Parameters.AddWithValue("@Desc", textBoxDes.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Department saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDepartments();
                        LoadDepartmentNames();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving department: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            textBoxId.Clear();
            textBoxName.Clear();
            textBoxHead.Clear();
            textBoxDes.Clear();
        }

        private void LoadDepartmentNames()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT DepartmentName FROM Departments";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            comboBoxSearch.Items.Clear(); // Clear existing items
                            while (reader.Read())
                            {
                                comboBoxSearch.Items.Add(reader["DepartmentName"].ToString());

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading department names: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = comboBoxSearch.Text.Trim();
            int departmentID;
            bool isNumeric = int.TryParse(searchTerm, out departmentID);

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadDepartments();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = isNumeric ?
                        "SELECT * FROM Departments WHERE DepartmentID = @Search" :
                        "SELECT * FROM Departments WHERE DepartmentName LIKE @Search";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", isNumeric ? (object)departmentID : "%" + searchTerm + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching department: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the row is valid
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBoxId.Text = row.Cells["DepartmentID"].Value?.ToString();
                textBoxName.Text = row.Cells["DepartmentName"].Value?.ToString();
                textBoxHead.Text = row.Cells["DepartmentHead"].Value?.ToString();
                textBoxDes.Text = row.Cells["Description"].Value?.ToString();
            }
        }


        private void deparrtment_Load_1(object sender, EventArgs e)
        {
            LoadDepartments();
            LoadDepartmentNames();

        }
    }
}
