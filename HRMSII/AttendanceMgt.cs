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
using System.IO;
using ClosedXML.Excel;
using System.Globalization;


namespace HRMSII
{
    public partial class AttendanceMgt: Form
    {
        private string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=hrmsDB;Integrated Security=True;";
        public AttendanceMgt()
        {
            InitializeComponent();
        }

        private void LoadAttendanceData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT a.AttendanceID, a.EmployeeID, e.FullName AS EmployeeName, a.Date, a.Day, a.CheckInTime, a.CheckOutTime
                        FROM AttendanceNew a
                        JOIN Employees e ON a.EmployeeID = e.EmployeeID";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewAttRecord.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance data: " + ex.Message);
            }
        }

        private void LoadEmployeeData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT EmployeeID, FullName, JobTitle FROM Employees";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            comboBoxEmpid.Items.Add(reader["EmployeeID"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employee data: " + ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL Query with filters
                    string query = @"
                    SELECT a.AttendanceID, a.EmployeeID, e.FullName AS EmployeeName, 
                           a.Date, a.Day, a.CheckInTime, a.CheckOutTime 
                    FROM AttendanceNew a
                    JOIN Employees e ON a.EmployeeID = e.EmployeeID
                    WHERE 
                        (@AttID IS NULL OR a.AttendanceID = @AttID) AND
                        (@EmpID IS NULL OR a.EmployeeID = @EmpID) AND
                        (@EmpName IS NULL OR e.FullName LIKE '%' + @EmpName + '%')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Convert empty values to NULL to ignore them in the query
                        cmd.Parameters.AddWithValue("@AttID", string.IsNullOrEmpty(textBoxAttID.Text) ? (object)DBNull.Value : textBoxAttID.Text);
                        cmd.Parameters.AddWithValue("@EmpID", string.IsNullOrEmpty(comboBoxEmpid.Text) ? (object)DBNull.Value : comboBoxEmpid.Text);
                        cmd.Parameters.AddWithValue("@EmpName", string.IsNullOrEmpty(textBoxEmpName.Text) ? (object)DBNull.Value : textBoxEmpName.Text);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridViewReport.DataSource = dt;  // Load data into DataGridView
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching attendance records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxAttID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmpid_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmpName_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO AttendanceNew (EmployeeID, Date, Day, CheckInTime, CheckOutTime) VALUES (@EmployeeID, @Date, @Day, @CheckInTime, @CheckOutTime)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", comboBoxEmpid.Text);
                        cmd.Parameters.AddWithValue("@Date", dateTimePickerAtt.Value);
                        cmd.Parameters.AddWithValue("@Day", textBoxDay.Text);
                        cmd.Parameters.AddWithValue("@CheckInTime", textBoxIn.Text);
                        cmd.Parameters.AddWithValue("@CheckOutTime", textBoxOut.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record added successfully!");
                LoadAttendanceData();
                LoadAttendanceDataForReport();
                ClearFields();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding record: " + ex.Message);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE AttendanceNew SET EmployeeID=@EmployeeID, Date=@Date, Day=@Day, CheckInTime=@CheckInTime, CheckOutTime=@CheckOutTime WHERE AttendanceID=@AttendanceID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AttendanceID", textBoxAttID.Text);
                        cmd.Parameters.AddWithValue("@EmployeeID", comboBoxEmpid.Text);
                        cmd.Parameters.AddWithValue("@Date", dateTimePickerAtt.Value);
                        cmd.Parameters.AddWithValue("@Day", textBoxDay.Text);
                        cmd.Parameters.AddWithValue("@CheckInTime", textBoxIn.Text);
                        cmd.Parameters.AddWithValue("@CheckOutTime", textBoxOut.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record updated successfully!");
                LoadAttendanceData();
                LoadAttendanceDataForReport();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM AttendanceNew WHERE AttendanceID=@AttendanceID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AttendanceID", textBoxAttID.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                LoadAttendanceData();
                LoadAttendanceDataForReport();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            textBoxAttID.Clear();
            comboBoxEmpid.SelectedIndex = -1;
            textBoxDay.Clear();
            textBoxIn.Clear();
            textBoxOut.Clear();
            dateTimePickerAtt.Value = DateTime.Now;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT AttendanceID, EmployeeID, Date, Day, CheckInTime, CheckOutTime FROM AttendanceNew";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    SaveFileDialog sfd = new SaveFileDialog
                    {
                        Filter = "Excel Files (*.xlsx)|*.xlsx",
                        FileName = "AttendanceRecords.xlsx"
                    };

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (XLWorkbook wb = new XLWorkbook())
                        {
                            wb.Worksheets.Add(dt, "AttendanceRecords");
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Data exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No data found to export!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
        }

        private void textBoxJobTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerAtt_ValueChanged(object sender, EventArgs e)
        {
            // Get the selected date
            DateTime selectedDate = dateTimePickerAtt.Value;

            // Get the full day name (e.g., "Monday", "Tuesday", etc.)
            string dayOfWeek = selectedDate.ToString("dddd", new CultureInfo("en-US"));

            // Set textBoxDay with the extracted day
            textBoxDay.Text = dayOfWeek;
        }

        private void textBoxDay_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxIn_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxOut_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewAttRecord_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewAttRecord.Rows[e.RowIndex];
                textBoxAttID.Text = row.Cells["AttendanceID"].Value.ToString();
                comboBoxEmpid.Text = row.Cells["EmployeeID"].Value.ToString();
                dateTimePickerAtt.Value = Convert.ToDateTime(row.Cells["Date"].Value);
                textBoxDay.Text = row.Cells["Day"].Value.ToString();
                textBoxIn.Text = row.Cells["CheckInTime"].Value.ToString();
                textBoxOut.Text = row.Cells["CheckOutTime"].Value.ToString();
            }
        }

        private void AttendanceMgt_Load(object sender, EventArgs e)
        {
            LoadAttendanceData();
            LoadEmployeeData();
            LoadAttendanceDataForReport();

        }

        private void comboBoxEmpid_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT FullName, JobTitle FROM Employees WHERE EmployeeID = @EmployeeID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                        if (comboBoxEmpid.SelectedItem != null)
                        {
                            cmd.Parameters.AddWithValue("@EmployeeID", comboBoxEmpid.SelectedItem.ToString());

                            SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            textBoxEmpName.Text = reader["FullName"].ToString();
                            textBoxJobTitle.Text = reader["JobTitle"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving employee details: " + ex.Message);
            }
        }


        //Phase Report

        private void LoadAttendanceDataForReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT a.EmployeeID, e.FullName AS EmployeeName, a.Date, a.Day, a.CheckInTime, a.CheckOutTime
                FROM AttendanceNew a
                JOIN Employees e ON a.EmployeeID = e.EmployeeID";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewReport.DataSource = dt;
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance report data: " + ex.Message);
            }
        }


        private void dateTimePickerFrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerTo_ValueChanged(object sender, EventArgs e)
        {

        }

        private void buttonExportCSV_Click(object sender, EventArgs e)
        {
            if (dataGridViewReport.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Open a save file dialog
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "AttendanceReport.csv",
                Title = "Save Attendance Report"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Extract Column Headers
                    for (int i = 0; i < dataGridViewReport.Columns.Count; i++)
                    {
                        sb.Append(dataGridViewReport.Columns[i].HeaderText + ",");
                    }
                    sb.AppendLine(); // New line after headers

                    // Extract Data Rows
                    foreach (DataGridViewRow row in dataGridViewReport.Rows)
                    {
                        if (!row.IsNewRow) // Ignore the empty new row at the end
                        {
                            for (int i = 0; i < dataGridViewReport.Columns.Count; i++)
                            {
                                sb.Append(row.Cells[i].Value?.ToString() + ",");
                            }
                            sb.AppendLine();
                        }
                    }

                    // Write to CSV file
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Export Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }



        }
             


        private void buttonSearchDateRangeFromAndTo_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to filter attendance data within the selected date range
                    string query = @"
                SELECT a.EmployeeID, e.FullName AS EmployeeName, a.Date, a.Day, a.CheckInTime, a.CheckOutTime
                FROM AttendanceNew a
                JOIN Employees e ON a.EmployeeID = e.EmployeeID
                WHERE a.Date BETWEEN @FromDate AND @ToDate";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Set parameters for the date range
                        cmd.Parameters.AddWithValue("@FromDate", dateTimePickerFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@ToDate", dateTimePickerTo.Value.Date);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridViewReport.DataSource = dt; // Load data into dataGridViewReport
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching data: " + ex.Message);
            }
        }

        private void buttonDate_Click(object sender, EventArgs e)
        {
            textBoxEmpNameReport.Clear();
            textBoxTotalNoAtt.Clear();
            textBoxExpectAtt.Clear();
            textBoxAttPercentage.Clear();
            textBoxTotalTimeIN.Clear();
            textBoxTotalTimeOut.Clear();

            dataGridViewReport.ClearSelection(); // Deselect any selected row
        }

        private void textBoxRecordEmpName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTotalNoAtt_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxExpectAtt_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxReportTimeOut_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadAttendanceSummary(string employeeID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Get Total No. of Attendances
                    string queryTotalAttendance = @"
                SELECT COUNT(*) FROM AttendanceNew WHERE EmployeeID = @EmployeeID";
                    SqlCommand cmdTotal = new SqlCommand(queryTotalAttendance, conn);
                    cmdTotal.Parameters.AddWithValue("@EmployeeID", employeeID);
                    int totalAttendance = Convert.ToInt32(cmdTotal.ExecuteScalar());
                    textBoxTotalNoAtt.Text = totalAttendance.ToString();

                    // 2. Get Expected Attendance (Assuming full month, update if needed)
                    string queryExpectedAttendance = @"
                SELECT COUNT(*) FROM AttendanceNew 
                WHERE EmployeeID = @EmployeeID AND Date BETWEEN DATEADD(MONTH, -1, GETDATE()) AND GETDATE()";
                    SqlCommand cmdExpected = new SqlCommand(queryExpectedAttendance, conn);
                    cmdExpected.Parameters.AddWithValue("@EmployeeID", employeeID);
                    int expectedAttendance = Convert.ToInt32(cmdExpected.ExecuteScalar());
                    textBoxExpectAtt.Text = expectedAttendance.ToString();

                    // 3. Calculate Attendance Percentage
                    double attendancePercentage = expectedAttendance > 0
                        ? (double)totalAttendance / expectedAttendance * 100
                        : 0;
                    textBoxAttPercentage.Text = attendancePercentage.ToString("0.00") + " %";

                    // 4. Get Total Time-In and Time-Out
                    string queryTotalTime = @"
                SELECT SUM(DATEDIFF(MINUTE, CheckInTime, CheckOutTime)) FROM AttendanceNew 
                WHERE EmployeeID = @EmployeeID AND CheckInTime IS NOT NULL AND CheckOutTime IS NOT NULL";
                    SqlCommand cmdTotalTime = new SqlCommand(queryTotalTime, conn);
                    cmdTotalTime.Parameters.AddWithValue("@EmployeeID", employeeID);
                    object totalMinutesObj = cmdTotalTime.ExecuteScalar();
                    int totalMinutes = totalMinutesObj != DBNull.Value ? Convert.ToInt32(totalMinutesObj) : 0;

                    // Convert minutes to HH:MM format
                    TimeSpan totalTimeSpan = TimeSpan.FromMinutes(totalMinutes);
                    textBoxTotalTimeIN.Text = $"{totalTimeSpan.Hours}h {totalTimeSpan.Minutes}m";
                    textBoxTotalTimeOut.Text = $"{totalTimeSpan.Hours}h {totalTimeSpan.Minutes}m";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating attendance summary: " + ex.Message);
            }
        }
        private void dataGridViewReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewReport.Rows[e.RowIndex];

                // Load Employee Name into textBoxEmpNameReport
                textBoxEmpNameReport.Text = row.Cells["EmployeeName"].Value.ToString();
                string employeeID = row.Cells["EmployeeID"].Value.ToString();

                // Fetch and Calculate Attendance Data
                LoadAttendanceSummary(employeeID);
            }
        }

        private void textBoxAttPercentage_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
