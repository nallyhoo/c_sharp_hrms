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
    public partial class TrainingMgt: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";


        public TrainingMgt()
        {
            InitializeComponent();
            LoadTrainingRecords();
            //dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void LoadTrainingRecords()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TrainingID, EmployeeID, EmployeeName, Position, CourseName, Trainer, StartDate, EndDate, Status FROM Training";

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

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxTrainID.Text))
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Training SET EmployeeID=@EmployeeID, EmployeeName=@EmployeeName, Position=@Position, " +
                                   "CourseName=@CourseName, Trainer=@Trainer, StartDate=@StartDate, EndDate=@EndDate, Status=@Status " +
                                   "WHERE TrainingID=@TrainingID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TrainingID", textBoxTrainID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeID", textBoxEmpID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBoxEmpName.Text);
                        cmd.Parameters.AddWithValue("@Position", textBoxPosition.Text);
                        cmd.Parameters.AddWithValue("@CourseName", textBoxCourseName.Text);
                        cmd.Parameters.AddWithValue("@Trainer", textBoxTrainner.Text);
                        cmd.Parameters.AddWithValue("@StartDate", dateTimePickerStart.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dateTimePickerEnd.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxStatus.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Training record updated successfully!");
                        LoadTrainingRecords();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBoxTrainID.Text = row.Cells["TrainingID"].Value?.ToString();
                textBoxEmpID.Text = row.Cells["EmployeeID"].Value?.ToString();
                textBoxEmpName.Text = row.Cells["EmployeeName"].Value?.ToString();
                textBoxPosition.Text = row.Cells["Position"].Value?.ToString();
                textBoxCourseName.Text = row.Cells["CourseName"].Value?.ToString();
                textBoxTrainner.Text = row.Cells["Trainer"].Value?.ToString();
                dateTimePickerStart.Value = Convert.ToDateTime(row.Cells["StartDate"].Value);
                dateTimePickerEnd.Value = Convert.ToDateTime(row.Cells["EndDate"].Value);
                comboBoxStatus.Text = row.Cells["Status"].Value?.ToString();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Training (EmployeeID, EmployeeName, Position, CourseName, Trainer, StartDate, EndDate, Status) " +
                                   "VALUES (@EmployeeID, @EmployeeName, @Position, @CourseName, @Trainer, @StartDate, @EndDate, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", textBoxEmpID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBoxEmpName.Text);
                        cmd.Parameters.AddWithValue("@Position", textBoxPosition.Text);
                        cmd.Parameters.AddWithValue("@CourseName", textBoxCourseName.Text);
                        cmd.Parameters.AddWithValue("@Trainer", textBoxTrainner.Text);
                        cmd.Parameters.AddWithValue("@StartDate", dateTimePickerStart.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dateTimePickerEnd.Value);
                        cmd.Parameters.AddWithValue("@Status", comboBoxStatus.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Training record saved successfully!");
                        LoadTrainingRecords();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxTrainID.Text))
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this training record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Training WHERE TrainingID=@TrainingID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@TrainingID", textBoxTrainID.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Training record deleted successfully!");
                            LoadTrainingRecords();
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
            textBoxTrainID.Clear();
            textBoxEmpID.Clear();
            textBoxEmpName.Clear();
            textBoxPosition.Clear();
            textBoxCourseName.Clear();
            textBoxTrainner.Clear();
            comboBoxStatus.SelectedIndex = -1;
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
        }


        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxTrainID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmpID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmpName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPosition_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxCourseName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTrainner_TextChanged(object sender, EventArgs e)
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

        private void TrainingMgt_Load(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBoxSearch.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TrainingID, EmployeeID, EmployeeName, Position, CourseName, Trainer, StartDate, EndDate, Status " +
                                   "FROM Training WHERE TrainingID LIKE @Search OR EmployeeID LIKE @Search OR EmployeeName LIKE @Search";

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
    }
    
}
