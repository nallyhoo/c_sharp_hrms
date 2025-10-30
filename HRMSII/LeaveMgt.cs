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
    public partial class LeaveMgt: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";

        private void LoadLeaveRequests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT LeaveID, EmployeeID, EmployeeName, Position, LeaveType, StartDate, EndDate, Status FROM LeaveRequests";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt; // Make sure your DataGridView is named `dataGridView1`
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        public LeaveMgt()
        {
            InitializeComponent();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO LeaveRequests (EmployeeID, EmployeeName,Position, LeaveType, StartDate, EndDate, Status) " +
                                   "VALUES (@EmployeeID, @EmployeeName,@Position, @LeaveType, @StartDate, @EndDate, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", textBoxempID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBoxempName.Text);
                        cmd.Parameters.AddWithValue("@Position", textBoxPosition.Text);
                        cmd.Parameters.AddWithValue("@LeaveType", comboBoxLtype.Text);
                        cmd.Parameters.AddWithValue("@StartDate", dateTimePickerStart.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dateTimePickerEnd.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxStatus.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Leave request saved successfully!");
                        LoadLeaveRequests();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLid.Text))
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE LeaveRequests SET EmployeeID=@EmployeeID, EmployeeName=@EmployeeName,Position=@Position, LeaveType=@LeaveType, " +
                                   "StartDate=@StartDate, EndDate=@EndDate, Status=@Status WHERE LeaveID=@LeaveID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LeaveID", textBoxLid.Text);
                        cmd.Parameters.AddWithValue("@EmployeeID", textBoxempID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBoxempName.Text);
                        cmd.Parameters.AddWithValue("@Position", textBoxPosition.Text);
                        cmd.Parameters.AddWithValue("@LeaveType", comboBoxLtype.Text);
                        cmd.Parameters.AddWithValue("@StartDate", dateTimePickerStart.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dateTimePickerEnd.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxStatus.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Leave request updated successfully!");
                        LoadLeaveRequests();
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
            if (string.IsNullOrEmpty(textBoxLid.Text))
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this leave request?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM LeaveRequests WHERE LeaveID=@LeaveID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@LeaveID", textBoxLid.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Leave request deleted successfully!");
                            LoadLeaveRequests();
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

        private void ClearFields()
        {
            textBoxLid.Clear();
            textBoxempID.Clear();
            textBoxempName.Clear();
            textBoxPosition.Clear();
            comboBoxStatus.SelectedIndex = -1;
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBoxFindLrequestID.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT LeaveID, EmployeeID, EmployeeName, LeaveType, StartDate, EndDate, Status " +
                                   "FROM LeaveRequests WHERE LeaveID LIKE @Search OR EmployeeID LIKE @Search OR EmployeeName LIKE @Search";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + searchValue + "%");
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching data: " + ex.Message);
            }
        }

        private void textBoxLid_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxempID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxempName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPosition_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerStart_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerEnd_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxFindLrequestID_TextChanged(object sender, EventArgs e)
        {

        }

        private void LeaveMgt_Load(object sender, EventArgs e)
        {
            LoadLeaveRequests();  // Load data
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the row index is valid
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBoxLid.Text = row.Cells["LeaveID"].Value?.ToString();
                textBoxempID.Text = row.Cells["EmployeeID"].Value?.ToString();
                textBoxempName.Text = row.Cells["EmployeeName"].Value?.ToString();
                textBoxPosition.Text = row.Cells["Position"].Value?.ToString();
                comboBoxLtype.Text = row.Cells["LeaveType"].Value?.ToString();
                dateTimePickerStart.Value = Convert.ToDateTime(row.Cells["StartDate"].Value);
                dateTimePickerEnd.Value = Convert.ToDateTime(row.Cells["EndDate"].Value);
                comboBoxStatus.Text = row.Cells["Status"].Value?.ToString();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
