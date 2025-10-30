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
    public partial class Performance: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";
        public Performance()
        {
            InitializeComponent();
            LoadPerformanceRecords();
        }

        private void LoadPerformanceRecords()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ReviewID, EmployeeID, EmployeeName, Position, Score, Comments, Reviewer, ReviewDate, Status FROM Performance";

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
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        
        }

        // Load Employee IDs into comboBoxEmpID
        private void LoadEmployeeIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT EmployeeID FROM Employees";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                comboBoxEmpID.Items.Add(reader["EmployeeID"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Employee IDs: " + ex.Message);
            }
        }
        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Performance (EmployeeID, EmployeeName, Position, Reviewer, Score, Comments, ReviewDate, Status) " +
                                   "VALUES (@EmployeeID, @EmployeeName, @Position, @Reviewer, @Score, @Comments, @ReviewDate, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", comboBoxEmpID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBoxEmpName.Text);
                        cmd.Parameters.AddWithValue("@Position", textBoxPosition.Text);
                        cmd.Parameters.AddWithValue("@Reviewer", textBoxReviewer.Text);
                        cmd.Parameters.AddWithValue("@Score", comboBoxRating.Text);
                        cmd.Parameters.AddWithValue("@Comments", textBoxComment.Text);
                        cmd.Parameters.AddWithValue("@ReviewDate", dateTimePickerRdate.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxStatus.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Performance record saved successfully!");
                        LoadPerformanceRecords();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ReviewID, EmployeeID, EmployeeName, Position, Reviewer, Score, Comments, ReviewDate, Status FROM Performance " +
                                   "WHERE (@ReviewID = '' OR ReviewID LIKE @ReviewID) " +
                                   "AND (@EmployeeID = '' OR EmployeeID LIKE @EmployeeID) " +
                                   "AND (@EmployeeName = '' OR EmployeeName LIKE @EmployeeName) " +
                                   "AND (@Position = '' OR Position LIKE @Position) " +
                                   "AND (@Reviewer = '' OR Reviewer LIKE @Reviewer) ";
                                   //"AND (@Score = '' OR Score LIKE @Score) " +
                                   //"AND (@Comments = '' OR Comments LIKE @Comments) " +
                                   //"AND (@Status = '' OR Status LIKE @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ReviewID", "%" + textBoxRid.Text.Trim() + "%");
                        cmd.Parameters.AddWithValue("@EmployeeID", "%" + comboBoxEmpID.Text.Trim() + "%");
                        cmd.Parameters.AddWithValue("@EmployeeName", "%" + textBoxEmpName.Text.Trim() + "%");
                        cmd.Parameters.AddWithValue("@Position", "%" + textBoxPosition.Text.Trim() + "%");
                        cmd.Parameters.AddWithValue("@Reviewer", "%" + textBoxReviewer.Text.Trim() + "%");
                        //cmd.Parameters.AddWithValue("@Score", "%" + comboBoxRating.Text.Trim() + "%");
                        //cmd.Parameters.AddWithValue("@Comments", "%" + textBoxComment.Text.Trim() + "%");
                        //cmd.Parameters.AddWithValue("@Status", "%" + comboBoxStatus.Text.Trim() + "%");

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
                MessageBox.Show("Error searching data: " + ex.Message);
            }
        }
        

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxRid.Text))
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Performance SET EmployeeID=@EmployeeID, EmployeeName=@EmployeeName, Position=@Position, " +
                                   "Reviewer=@Reviewer, Score=@Score, Comments=@Comments, ReviewDate=@ReviewDate, Status=@Status " +
                                   "WHERE ReviewID=@ReviewID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ReviewID", textBoxRid.Text);
                        cmd.Parameters.AddWithValue("@EmployeeID", comboBoxEmpID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBoxEmpName.Text);
                        cmd.Parameters.AddWithValue("@Position", textBoxPosition.Text);
                        cmd.Parameters.AddWithValue("@Reviewer", textBoxReviewer.Text);
                        cmd.Parameters.AddWithValue("@Score", comboBoxRating.Text);
                        cmd.Parameters.AddWithValue("@Comments", textBoxComment.Text);
                        cmd.Parameters.AddWithValue("@ReviewDate", dateTimePickerRdate.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxStatus.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Performance record updated successfully!");
                        LoadPerformanceRecords();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxRid.Text))
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this performance record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Performance WHERE ReviewID=@ReviewID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ReviewID", textBoxRid.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Performance record deleted successfully!");
                            LoadPerformanceRecords();
                            ClearFields();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting data: " + ex.Message);
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textBoxRid.Clear();
            comboBoxEmpID.SelectedIndex = -1;
            textBoxEmpName.Clear();
            textBoxPosition.Clear();
            textBoxReviewer.Clear();
            comboBoxRating.SelectedIndex = -1;
            textBoxComment.Clear();
            comboBoxStatus.SelectedIndex = -1;
            dateTimePickerRdate.Value = DateTime.Now;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxRid_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxEmpID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT FullName, JobTitle FROM Employees WHERE EmployeeID = @EmployeeID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", comboBoxEmpID.Text);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBoxEmpName.Text = reader["FullName"].ToString();
                                textBoxPosition.Text = reader["JobTitle"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching employee details: " + ex.Message);
            }
        }

        private void textBoxEmpName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPosition_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxReviewer_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerRdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxRating_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxComment_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBoxRid.Text = row.Cells["ReviewID"].Value?.ToString();
                comboBoxEmpID.Text = row.Cells["EmployeeID"].Value?.ToString();
                textBoxEmpName.Text = row.Cells["EmployeeName"].Value?.ToString();
                textBoxPosition.Text = row.Cells["Position"].Value?.ToString();
                textBoxReviewer.Text = row.Cells["Reviewer"].Value?.ToString();
                comboBoxRating.Text = row.Cells["Score"].Value?.ToString();
                textBoxComment.Text = row.Cells["Comments"].Value?.ToString();
                dateTimePickerRdate.Value = Convert.ToDateTime(row.Cells["ReviewDate"].Value);
                comboBoxStatus.Text = row.Cells["Status"].Value?.ToString();
            }
        }

        private void Performance_Load(object sender, EventArgs e)
        {
            LoadEmployeeIDs();
        }
    }
}
