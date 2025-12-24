using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace m3
{
    public partial class Dashboard : System.Web.UI.Page
    {
        // Get connection string from Web.confi
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Initial page load
                // Component 1 - Feature 1: Login using admin ID and password (hard coded - no admin table)
                // Note: Login is handled by login.aspx with hardcoded credentials: admin/1234
            }
        }

        // ================================================================================
        // COMPONENT 1: HR Management Features
        // ================================================================================

        // Component 1 - Feature 2: View details for all employee profiles
        // IMPLEMENTATION: Displays ALL employee details from Employee table
        protected void btnViewEmployees_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Query to fetch ALL employee details
                    string query = @"SELECT 
                                        employee_id,
                                        first_name,
                                        last_name,
                                        email,
                                        password,
                                        address,
                                        gender,
                                        official_day_off,
                                        years_of_experience,
                                        national_ID,
                                        employment_status,
                                        type_of_contract,
                                        emergency_contact_name,
                                        emergency_contact_phone,
                                        annual_balance,
                                        accidental_balance,
                                        hire_date,
                                        last_working_date,
                                        dept_name
                                     FROM Employee 
                                     ORDER BY employee_id";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind data to GridView
                    gvEmployees.DataSource = dt;
                    gvEmployees.DataBind();

                    // Show employee panel, hide other panels
                    pnlEmployees.Visible = true;
                    pnlDeptStats.Visible = false;
                    pnlRejectedLeaves.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully loaded {dt.Rows.Count} employee profile(s)!", "success");
                }
            }
            catch (Exception ex)
            {
                // Show error message
                ShowMessage($"Error loading employees: {ex.Message}", "error");
                pnlEmployees.Visible = false;
            }
        }

        // Component 1 - Feature 3: Fetch the number of employees per department
        // IMPLEMENTATION: Uses NoEmployeeDept VIEW from final_implementation.sql
        protected void btnDeptStats_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using NoEmployeeDept view from final_implementation.sql
                    string query = @"SELECT Department as DepartmentID, 
                                            [Number of Employees] as EmployeeCount 
                                     FROM NoEmployeeDept";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind data to Repeater
                    rptDeptStats.DataSource = dt;
                    rptDeptStats.DataBind();

                    // Show department stats panel, hide other panels
                    pnlDeptStats.Visible = true;
                    pnlEmployees.Visible = false;
                    pnlRejectedLeaves.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully loaded statistics for {dt.Rows.Count} department(s)!", "success");
                }
            }
            catch (Exception ex)
            {
                // Show error message
                ShowMessage($"Error loading department statistics: {ex.Message}", "error");
                pnlDeptStats.Visible = false;
            }
        }

        // Component 1 - Feature 4: Fetch details of all rejected medical leaves
        // IMPLEMENTATION: Uses allRejectedMedicals VIEW from final_implementation.sql
        protected void btnRejectedLeaves_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using allRejectedMedicals view from final_implementation.sql
                    string query = @"SELECT * FROM allRejectedMedicals";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind data to GridView
                    gvRejectedLeaves.DataSource = dt;
                    gvRejectedLeaves.DataBind();

                    // Show rejected leaves panel, hide other panels
                    pnlRejectedLeaves.Visible = true;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully loaded {dt.Rows.Count} rejected medical leave(s)!", "success");
                }
            }
            catch (Exception ex)
            {
                // Show error message
                ShowMessage($"Error loading rejected medical leaves: {ex.Message}", "error");
                pnlRejectedLeaves.Visible = false;
            }
        }

        // Component 1 - Feature 5: Remove deductions of resigned employees based on their employment_status
        // IMPLEMENTATION: Uses Remove_Deductions PROC from final_implementation.sql
        protected void btnRemoveDeductions_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Remove_Deductions stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Remove_Deductions", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage("Successfully removed deductions for resigned employees!", "success");
                }
            }
            catch (Exception ex)
            {
                // Show error message
                ShowMessage($"Error removing deductions: {ex.Message}", "error");
            }
        }

        // Component 1 - Feature 6: Update the attendance record for the current day for a certain employee along with the status
        // IMPLEMENTATION: Uses Update_Attendance PROC from final_implementation.sql
        protected void btnUpdateAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
                {
                    ShowMessage("Please enter an Employee ID.", "error");
                    return;
                }

                int employeeId;
                if (!int.TryParse(txtEmployeeID.Text.Trim(), out employeeId))
                {
                    ShowMessage("Employee ID must be a valid number.", "error");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Update_Attendance stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Update_Attendance", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Employee_id", employeeId);

                    // Parse check-in time (NULL if empty)
                    if (!string.IsNullOrWhiteSpace(txtCheckIn.Text))
                    {
                        TimeSpan checkIn;
                        if (TimeSpan.TryParse(txtCheckIn.Text, out checkIn))
                        {
                            cmd.Parameters.AddWithValue("@check_in_time", checkIn);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@check_in_time", DBNull.Value);
                        }
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@check_in_time", DBNull.Value);
                    }

                    // Parse check-out time (NULL if empty)
                    if (!string.IsNullOrWhiteSpace(txtCheckOut.Text))
                    {
                        TimeSpan checkOut;
                        if (TimeSpan.TryParse(txtCheckOut.Text, out checkOut))
                        {
                            cmd.Parameters.AddWithValue("@check_out_time", checkOut);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@check_out_time", DBNull.Value);
                        }
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@check_out_time", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();

                    // Determine status for display message
                    string status = (string.IsNullOrWhiteSpace(txtCheckIn.Text) || string.IsNullOrWhiteSpace(txtCheckOut.Text))
                                    ? "Absent" : "Attended";

                    ShowMessage($"Successfully updated attendance for Employee ID {employeeId} with status '{status}'!", "success");

                    // Clear inputs
                    txtEmployeeID.Text = string.Empty;
                    txtCheckIn.Text = string.Empty;
                    txtCheckOut.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating attendance: {ex.Message}", "error");
            }
        }

        // Component 1 - Feature 7: Add a new official holiday
        // IMPLEMENTATION: Uses Add_Holiday PROC from final_implementation.sql
        protected void btnAddHoliday_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtHolidayName.Text))
                {
                    ShowMessage("Please enter a holiday name.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtHolidayFromDate.Text) || string.IsNullOrWhiteSpace(txtHolidayToDate.Text))
                {
                    ShowMessage("Please select both from and to dates.", "error");
                    return;
                }

                DateTime fromDate, toDate;
                if (!DateTime.TryParse(txtHolidayFromDate.Text, out fromDate))
                {
                    ShowMessage("Please enter a valid from date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtHolidayToDate.Text, out toDate))
                {
                    ShowMessage("Please enter a valid to date.", "error");
                    return;
                }

                if (fromDate > toDate)
                {
                    ShowMessage("From date must be before or equal to To date.", "error");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Add_Holiday stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Add_Holiday", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@holiday_name", txtHolidayName.Text.Trim());
                    cmd.Parameters.AddWithValue("@from_date", fromDate);
                    cmd.Parameters.AddWithValue("@to_date", toDate);

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Successfully added holiday '{txtHolidayName.Text}' from {fromDate.ToString("yyyy-MM-dd")} to {toDate.ToString("yyyy-MM-dd")}!", "success");

                    // Clear the inputs
                    txtHolidayName.Text = string.Empty;
                    txtHolidayFromDate.Text = string.Empty;
                    txtHolidayToDate.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding holiday: {ex.Message}", "error");
            }
        }

        // Component 1 - Feature 8: Initiate attendance records for the current day for all employees
        // IMPLEMENTATION: Uses Initiate_Attendance PROC from final_implementation.sql
        protected void btnInitiateAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Initiate_Attendance stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Initiate_Attendance", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage("Successfully initiated attendance records for all employees for today!", "success");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error initiating attendance: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // COMPONENT 2: Reporting and Analytics Features
        // ================================================================================

        // Component 2 - Feature 1: Fetch attendance records for all employees for yesterday
        // IMPLEMENTATION: Uses allEmployeeAttendance VIEW from final_implementation.sql
        protected void btnYesterdayAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using allEmployeeAttendance view from final_implementation.sql
                    string query = @"SELECT * FROM allEmployeeAttendance";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind data to GridView
                    gvYesterdayAttendance.DataSource = dt;
                    gvYesterdayAttendance.DataBind();

                    // Show yesterday's attendance panel, hide other panels
                    pnlYesterdayAttendance.Visible = true;
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    DateTime yesterday = DateTime.Now.AddDays(-1);
                    ShowMessage($"Successfully loaded {dt.Rows.Count} attendance record(s) for {yesterday.ToString("yyyy-MM-dd")}!", "success");
                }
            }
            catch (Exception ex)
            {
                // Show error message
                ShowMessage($"Error loading yesterday's attendance: {ex.Message}", "error");
                pnlYesterdayAttendance.Visible = false;
            }
        }

        // Component 2 - Feature 2: Fetch details for the performance of all employees in all Winter semesters
        // IMPLEMENTATION: Uses allPerformance VIEW from final_implementation.sql
        protected void btnWinterPerformance_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using allPerformance view from final_implementation.sql
                    // This view filters Performance records where SEMESTER LIKE 'W%'
                    string query = @"SELECT * FROM allPerformance ORDER BY emp_ID, semester";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind data to GridView
                    gvWinterPerformance.DataSource = dt;
                    gvWinterPerformance.DataBind();

                    // Show winter performance panel, hide other panels
                    pnlWinterPerformance.Visible = true;
                    pnlYesterdayAttendance.Visible = false;
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully loaded {dt.Rows.Count} winter semester performance record(s)!", "success");
                }
            }
            catch (Exception ex)
            {
                // Show error message
                ShowMessage($"Error loading winter semester performance: {ex.Message}", "error");
                pnlWinterPerformance.Visible = false;
            }
        }

        // Component 2 - Feature 3: Remove attendance records for all employees during official holidays
        // IMPLEMENTATION: Uses Remove_Holiday PROC from final_implementation.sql
        protected void btnRemoveHolidayAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Remove_Holiday stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Remove_Holiday", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage("Successfully removed all attendance records during official holidays!", "success");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error removing holiday attendance: {ex.Message}", "error");
            }
        }

        // Component 2 - Feature 4: Remove unattended day-off for a certain employee from the attendance records of the current month
        // IMPLEMENTATION: Uses Remove_DayOff PROC from final_implementation.sql
        protected void btnRemoveDayOff_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Employee ID input
                if (string.IsNullOrWhiteSpace(txtRemoveDayOffEmployeeID.Text))
                {
                    ShowMessage("Please enter an Employee ID.", "error");
                    return;
                }

                int employeeID;
                if (!int.TryParse(txtRemoveDayOffEmployeeID.Text.Trim(), out employeeID))
                {
                    ShowMessage("Please enter a valid Employee ID (numeric value).", "error");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Remove_DayOff stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Remove_DayOff", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully removed unattended day-off records for Employee ID {employeeID} in the current month!", "success");

                    // Clear the input
                    txtRemoveDayOffEmployeeID.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error removing day-off records: {ex.Message}", "error");
            }
        }

        // Component 2 - Feature 5: Remove approved leaves for a certain employee from the attendance records
        // IMPLEMENTATION: Uses Remove_Approved_Leaves PROC from final_implementation.sql
        protected void btnRemoveApprovedLeaves_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Employee ID input
                if (string.IsNullOrWhiteSpace(txtRemoveApprovedLeavesEmployeeID.Text))
                {
                    ShowMessage("Please enter an Employee ID.", "error");
                    return;
                }

                int employeeID;
                if (!int.TryParse(txtRemoveApprovedLeavesEmployeeID.Text.Trim(), out employeeID))
                {
                    ShowMessage("Please enter a valid Employee ID (numeric value).", "error");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Remove_Approved_Leaves stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Remove_Approved_Leaves", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_id", employeeID);

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully removed attendance records during approved leaves for Employee ID {employeeID}!", "success");

                    // Clear the input
                    txtRemoveApprovedLeavesEmployeeID.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error removing approved leave records: {ex.Message}", "error");
            }
        }

        // Component 2 - Feature 6: Replace another employee
        // IMPLEMENTATION: Uses Replace_employee PROC from final_implementation.sql
        protected void btnReplaceEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtEmp1ID.Text))
                {
                    ShowMessage("Please enter Employee ID (Being Replaced).", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmp2ID.Text))
                {
                    ShowMessage("Please enter Replacement Employee ID.", "error");
                    return;
                }

                int emp1ID, emp2ID;
                if (!int.TryParse(txtEmp1ID.Text.Trim(), out emp1ID))
                {
                    ShowMessage("Please enter a valid Employee ID (Being Replaced).", "error");
                    return;
                }

                if (!int.TryParse(txtEmp2ID.Text.Trim(), out emp2ID))
                {
                    ShowMessage("Please enter a valid Replacement Employee ID.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReplaceFromDate.Text) || string.IsNullOrWhiteSpace(txtReplaceToDate.Text))
                {
                    ShowMessage("Please select both from and to dates.", "error");
                    return;
                }

                DateTime fromDate, toDate;
                if (!DateTime.TryParse(txtReplaceFromDate.Text, out fromDate))
                {
                    ShowMessage("Please enter a valid from date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtReplaceToDate.Text, out toDate))
                {
                    ShowMessage("Please enter a valid to date.", "error");
                    return;
                }

                if (fromDate > toDate)
                {
                    ShowMessage("From date must be before or equal to To date.", "error");
                    return;
                }

                if (emp1ID == emp2ID)
                {
                    ShowMessage("Employee IDs cannot be the same.", "error");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Replace_employee stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Replace_employee", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Emp1_ID", emp1ID);
                    cmd.Parameters.AddWithValue("@Emp2_ID", emp2ID);
                    cmd.Parameters.AddWithValue("@from_date", fromDate);
                    cmd.Parameters.AddWithValue("@to_date", toDate);

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully replaced Employee ID {emp1ID} with Employee ID {emp2ID} from {fromDate.ToString("yyyy-MM-dd")} to {toDate.ToString("yyyy-MM-dd")}!", "success");

                    // Clear the inputs
                    txtEmp1ID.Text = string.Empty;
                    txtEmp2ID.Text = string.Empty;
                    txtReplaceFromDate.Text = string.Empty;
                    txtReplaceToDate.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error replacing employee: {ex.Message}", "error");
            }
        }

        // Component 2 - Feature 7: Update the employee's employment_status daily based on whether the employee is on leave or active
        // IMPLEMENTATION: Uses Update_Employment_Status PROC from final_implementation.sql
        protected void btnUpdateEmploymentStatus_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Employee ID input
                if (string.IsNullOrWhiteSpace(txtUpdateStatusEmployeeID.Text))
                {
                    ShowMessage("Please enter an Employee ID.", "error");
                    return;
                }

                int employeeID;
                if (!int.TryParse(txtUpdateStatusEmployeeID.Text.Trim(), out employeeID))
                {
                    ShowMessage("Please enter a valid Employee ID (numeric value).", "error");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Update_Employment_Status stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Update_Employment_Status", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Employee_ID", employeeID);

                    cmd.ExecuteNonQuery();

                    // Hide data panels
                    pnlRejectedLeaves.Visible = false;
                    pnlEmployees.Visible = false;
                    pnlDeptStats.Visible = false;
                    pnlYesterdayAttendance.Visible = false;
                    pnlWinterPerformance.Visible = false;

                    // Show success message
                    ShowMessage($"Successfully updated employment status for Employee ID {employeeID} based on current leave status!", "success");

                    // Clear the input
                    txtUpdateStatusEmployeeID.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating employment status: {ex.Message}", "error");
            }
        }

        // Helper method to display messages
        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            // Apply CSS class based on message type
            switch (type.ToLower())
            {
                case "success":
                    pnlMessage.CssClass = "message message-success";
                    break;
                case "error":
                    pnlMessage.CssClass = "message message-error";
                    break;
                case "info":
                    pnlMessage.CssClass = "message message-info";
                    break;
                default:
                    pnlMessage.CssClass = "message message-info";
                    break;
            }
        }
    }
}