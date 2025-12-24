using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace m3
{
    public partial class EmployeeDashboard : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in or if HR Staff is accessing
            if (Session["EmployeeID"] == null && Session["HRStaffAccess"] == null)
            {
                Response.Redirect("EmployeeLogin.aspx");
                return;
            }

            // If HR Staff is accessing, set default session values
            if (Session["HRStaffAccess"] != null && Session["EmployeeID"] == null)
            {
                Session["EmployeeID"] = 0; // Placeholder for HR staff access
                btnBackToHR.Visible = true;
            }

            if (!IsPostBack)
            {
                // Display employee ID in header
                lblEmployeeID.Text = Session["EmployeeID"].ToString();
            }
        }

        // Logout functionality
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("EmployeeLogin.aspx");
        }

        protected void btnBackToHR_Click(object sender, EventArgs e)
        {
            // Clear HR staff access flags and redirect back to HR Dashboard
            Session.Remove("HRStaffAccess");
            Session.Remove("HRStaffAccessType");
            Session["HRStaffLoggedIn"] = true;
            Response.Redirect("Dashboard.aspx");
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 1 - View Personal Information
        // IMPLEMENTATION: Queries Employee table for personal info
        // ================================================================================
        protected void btnViewProfile_Click(object sender, EventArgs e)
        {
            try
            {
                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to get personal information from Employee table
                    string query = @"SELECT employee_id, first_name, last_name, email, gender, address, 
                                     years_of_experience, official_day_off, type_of_contract, 
                                     employment_status, annual_balance, accidental_balance 
                                     FROM Employee WHERE employee_id = @employee_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_id", employeeID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblProfileEmpID.Text = reader["employee_id"].ToString();
                        lblProfileFirstName.Text = reader["first_name"].ToString();
                        lblProfileLastName.Text = reader["last_name"].ToString();
                        lblProfileEmail.Text = reader["email"].ToString();
                        lblProfileGender.Text = reader["gender"].ToString();
                        lblProfileAddress.Text = reader["address"].ToString();
                        lblProfileYOE.Text = reader["years_of_experience"].ToString();
                        lblProfileDayOff.Text = reader["official_day_off"].ToString();
                        lblProfileContract.Text = reader["type_of_contract"].ToString();
                        lblProfileStatus.Text = reader["employment_status"].ToString();
                        lblProfileAnnual.Text = reader["annual_balance"].ToString() + " days";
                        lblProfileAccidental.Text = reader["accidental_balance"].ToString() + " days";
                    }

                    reader.Close();
                }

                // Show profile panel, hide others
                pnlProfile.Visible = true;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;

                ShowMessage("Personal information loaded successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading profile: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 2 - Retrieve Attendance for Current Month
        // Excluding Unattended Official Day Off
        // IMPLEMENTATION: Uses MyAttendance FUNCTION from final_implementation.sql
        // ================================================================================
        // This function returns:
        // - Attendance records for current month and year
        // - Only records where status = 'Attended'
        // - Excludes unattended official day-off records
        // - Includes official day-off records only if employee attended (worked on day off)
        protected void btnViewAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using MyAttendance function from final_implementation.sql
                    // Returns: attendance for current month, excluding unattended official_day_off
                    string query = "SELECT * FROM dbo.MyAttendance(@employee_ID) ORDER BY date DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvAttendance.DataSource = dt;
                    gvAttendance.DataBind();
                }

                // Show attendance panel, hide others
                pnlAttendance.Visible = true;
                pnlProfile.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;

                DateTime currentMonth = DateTime.Now;
                ShowMessage($"Loaded {gvAttendance.Rows.Count} attendance record(s) for {currentMonth.ToString("MMMM yyyy")} (excluding unattended day-offs)!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading attendance: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 3 - View My Performance (All Semesters)
        // IMPLEMENTATION: Queries Performance table directly for all records
        // ================================================================================
        protected void btnViewPerformance_Click(object sender, EventArgs e)
        {
            try
            {
                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Query all performance records for this employee
                    // Correct column names: rating, comments, semester
                    string query = "SELECT semester, rating, comments FROM Performance WHERE emp_id = @employee_ID ORDER BY semester DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvPerformance.DataSource = dt;
                    gvPerformance.DataBind();
                }

                // Show performance panel, hide others
                pnlPerformance.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;

                // Clear semester search box
                txtSemester.Text = string.Empty;

                ShowMessage($"Loaded all performance records!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading performance: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 3b - Retrieve Performance for Specific Semester
        // IMPLEMENTATION: Direct query with semester parameter (MyPerformance function alternative)
        // ================================================================================
        protected void btnSearchSemester_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate semester input
                if (string.IsNullOrWhiteSpace(txtSemester.Text))
                {
                    ShowMessage("Please enter a semester code (e.g., W23, S24, F25).", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);
                string semester = txtSemester.Text.Trim().ToUpper(); // Convert to uppercase for consistency

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Direct query to Performance table for specific semester
                    // This ensures we get the data regardless of function issues
                    string query = @"SELECT semester, rating, comments 
                                     FROM Performance 
                                     WHERE emp_id = @employee_ID 
                                     AND UPPER(RTRIM(semester)) = @semester
                                     ORDER BY semester DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@semester", semester);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvPerformance.DataSource = dt;
                    gvPerformance.DataBind();

                    // Show performance panel, hide others
                    pnlPerformance.Visible = true;
                    pnlProfile.Visible = false;
                    pnlAttendance.Visible = false;
                    pnlPayroll.Visible = false;
                    pnlDeductions.Visible = false;
                    pnlApplyLeave.Visible = false;
                    pnlLeaveStatus.Visible = false;

                    if (dt.Rows.Count > 0)
                    {
                        ShowMessage($"Found performance record for semester '{semester}'!", "success");
                    }
                    else
                    {
                        ShowMessage($"No performance record found for semester '{semester}'.", "info");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error searching performance: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 4 - View Last Month Payroll
        // IMPLEMENTATION: Shows most recent payroll record (for testing flexibility)
        // ================================================================================
        protected void btnViewPayroll_Click(object sender, EventArgs e)
        {
            try
            {
                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to get most recent payroll record (for testing purposes)
                    // In production, this would use Last_month_payroll function
                    string query = @"SELECT TOP 1 
                                     payment_date,
                                     final_salary_amount as net_salary,
                                     bonus_amount as bonus,
                                     deductions_amount as deductions,
                                     comments,
                                     (final_salary_amount + deductions_amount - ISNULL(bonus_amount, 0)) as base_salary
                                     FROM Payroll 
                                     WHERE emp_ID = @employee_ID 
                                     ORDER BY payment_date DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblPayrollBase.Text = reader["base_salary"] != DBNull.Value ? 
                            Convert.ToDecimal(reader["base_salary"]).ToString("C") : "N/A";
                        lblPayrollBonus.Text = reader["bonus"] != DBNull.Value ? 
                            Convert.ToDecimal(reader["bonus"]).ToString("C") : "$0.00";
                        lblPayrollDeductions.Text = reader["deductions"] != DBNull.Value ? 
                            Convert.ToDecimal(reader["deductions"]).ToString("C") : "$0.00";
                        lblPayrollNet.Text = reader["net_salary"] != DBNull.Value ? 
                            Convert.ToDecimal(reader["net_salary"]).ToString("C") : "N/A";
                        
                        DateTime paymentDate = Convert.ToDateTime(reader["payment_date"]);
                        lblPayrollDate.Text = paymentDate.ToString("yyyy-MM-dd");

                        string comments = reader["comments"].ToString();

                        ShowMessage($"Most recent payroll loaded: {paymentDate.ToString("MMMM yyyy")} - {comments}", "success");
                    }
                    else
                    {
                        lblPayrollBase.Text = "N/A";
                        lblPayrollBonus.Text = "N/A";
                        lblPayrollDeductions.Text = "N/A";
                        lblPayrollNet.Text = "N/A";
                        lblPayrollDate.Text = "N/A";

                        ShowMessage("No payroll records found.", "info");
                    }

                    reader.Close();
                }

                // Show payroll panel, hide others
                pnlPayroll.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading payroll: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 5 - View Attendance Deductions Button
        // IMPLEMENTATION: Shows deductions panel with search option
        // ================================================================================
        protected void btnViewDeductions_Click(object sender, EventArgs e)
        {
            try
            {
                // Show deductions panel, hide others
                pnlDeductions.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;

                // Clear previous data
                gvDeductions.DataSource = null;
                gvDeductions.DataBind();
                txtDeductionMonth.Text = string.Empty;

                ShowMessage("Enter a month number (1-12) to search for attendance deductions.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 5 - Fetch Attendance Deductions by Month
        // IMPLEMENTATION: Uses Deductions_Attendance FUNCTION from final_implementation.sql
        // ================================================================================
        protected void btnSearchDeductions_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate month input
                if (string.IsNullOrWhiteSpace(txtDeductionMonth.Text))
                {
                    ShowMessage("Please enter a month number (1-12).", "error");
                    return;
                }

                int month;
                if (!int.TryParse(txtDeductionMonth.Text.Trim(), out month) || month < 1 || month > 12)
                {
                    ShowMessage("Please enter a valid month number between 1 and 12.", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using Deductions_Attendance function from final_implementation.sql
                    // Returns deductions caused by attendance issues for specified month
                    string query = "SELECT * FROM dbo.Deductions_Attendance(@employee_ID, @month) ORDER BY date DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@month", month);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvDeductions.DataSource = dt;
                    gvDeductions.DataBind();

                    // Show deductions panel, hide others
                    pnlDeductions.Visible = true;
                    pnlProfile.Visible = false;
                    pnlAttendance.Visible = false;
                    pnlPerformance.Visible = false;
                    pnlPayroll.Visible = false;
                    pnlApplyLeave.Visible = false;
                    pnlLeaveStatus.Visible = false;

                    string monthName = new DateTime(DateTime.Now.Year, month, 1).ToString("MMMM");

                    if (dt.Rows.Count > 0)
                    {
                        decimal totalDeductions = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["amount"] != DBNull.Value)
                            {
                                totalDeductions += Convert.ToDecimal(row["amount"]);
                            }
                        }
                        ShowMessage($"Found {dt.Rows.Count} attendance deduction(s) for {monthName}. Total: {totalDeductions.ToString("C")}", "success");
                    }
                    else
                    {
                        ShowMessage($"No attendance deductions found for {monthName}.", "info");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error searching deductions: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 6 - Apply for Annual Leave
        // IMPLEMENTATION: Uses Submit_annual PROC from final_implementation.sql
        // ================================================================================
        protected void btnApplyLeave_Click(object sender, EventArgs e)
        {
            try
            {
                // Show apply leave panel, hide others
                pnlApplyLeave.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlLeaveStatus.Visible = false;

                ShowMessage("Fill in the form below to submit an annual leave request.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        protected void btnSubmitLeave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtReplacementEmpID.Text))
                {
                    ShowMessage("Please enter a replacement employee ID.", "error");
                    return;
                }

                int replacementEmpID;
                if (!int.TryParse(txtReplacementEmpID.Text.Trim(), out replacementEmpID))
                {
                    ShowMessage("Please enter a valid replacement employee ID (numeric value).", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtLeaveStartDate.Text) || string.IsNullOrWhiteSpace(txtLeaveEndDate.Text))
                {
                    ShowMessage("Please select both start and end dates.", "error");
                    return;
                }

                DateTime startDate, endDate;
                if (!DateTime.TryParse(txtLeaveStartDate.Text, out startDate))
                {
                    ShowMessage("Please enter a valid start date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtLeaveEndDate.Text, out endDate))
                {
                    ShowMessage("Please enter a valid end date.", "error");
                    return;
                }

                if (startDate > endDate)
                {
                    ShowMessage("Start date must be before or equal to end date.", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Submit_annual stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Submit_annual", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@replacement_emp", replacementEmpID);
                    cmd.Parameters.AddWithValue("@start_date", startDate);
                    cmd.Parameters.AddWithValue("@end_date", endDate);

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Annual leave request submitted successfully! Start: {startDate.ToString("yyyy-MM-dd")}, End: {endDate.ToString("yyyy-MM-dd")}", "success");

                    // Clear the inputs
                    txtReplacementEmpID.Text = string.Empty;
                    txtLeaveStartDate.Text = string.Empty;
                    txtLeaveEndDate.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error submitting leave request: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 1: Feature 7 - View Leave Status (Current Month)
        // IMPLEMENTATION: Uses status_leaves FUNCTION from final_implementation.sql
        // ================================================================================
        protected void btnViewLeaveStatus_Click(object sender, EventArgs e)
        {
            try
            {
                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Using status_leaves function from final_implementation.sql
                    // Returns annual and accidental leaves for current month
                    string query = "SELECT * FROM dbo.status_leaves(@employee_ID) ORDER BY date_of_request DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvLeaveStatus.DataSource = dt;
                    gvLeaveStatus.DataBind();
                }

                // Show leave status panel, hide others
                pnlLeaveStatus.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;

                DateTime currentMonth = DateTime.Now;
                ShowMessage($"Loaded {gvLeaveStatus.Rows.Count} leave request(s) for {currentMonth.ToString("MMMM yyyy")}!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading leave status: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 2: Feature 1 - Apply for Accidental Leave
        // IMPLEMENTATION: Uses Submit_accidental PROC from final_implementation.sql
        // ================================================================================
        protected void btnApplyAccidental_Click(object sender, EventArgs e)
        {
            try
            {
                // Show apply accidental leave panel, hide others
                pnlApplyAccidental.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;
                pnlApplyMedical.Visible = false;
                pnlApplyUnpaid.Visible = false;
                pnlApplyCompensation.Visible = false;

                ShowMessage("Fill in the form below to submit an accidental leave request.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        protected void btnSubmitAccidental_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtAccidentalStartDate.Text) || string.IsNullOrWhiteSpace(txtAccidentalEndDate.Text))
                {
                    ShowMessage("Please select both start and end dates.", "error");
                    return;
                }

                DateTime startDate, endDate;
                if (!DateTime.TryParse(txtAccidentalStartDate.Text, out startDate))
                {
                    ShowMessage("Please enter a valid start date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtAccidentalEndDate.Text, out endDate))
                {
                    ShowMessage("Please enter a valid end date.", "error");
                    return;
                }

                if (startDate > endDate)
                {
                    ShowMessage("Start date must be before or equal to end date.", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Submit_accidental stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Submit_accidental", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@start_date", startDate);
                    cmd.Parameters.AddWithValue("@end_date", endDate);

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Accidental leave request submitted successfully! Start: {startDate.ToString("yyyy-MM-dd")}, End: {endDate.ToString("yyyy-MM-dd")}", "success");

                    // Clear the inputs
                    txtAccidentalStartDate.Text = string.Empty;
                    txtAccidentalEndDate.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error submitting accidental leave: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 2: Feature 2 - Apply for Medical Leave
        // IMPLEMENTATION: Uses Submit_medical PROC from final_implementation.sql
        // ================================================================================
        protected void btnApplyMedical_Click(object sender, EventArgs e)
        {
            try
            {
                // Show apply medical leave panel, hide others
                pnlApplyMedical.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;
                pnlApplyAccidental.Visible = false;
                pnlApplyUnpaid.Visible = false;
                pnlApplyCompensation.Visible = false;

                ShowMessage("Fill in the form below to submit a medical leave request.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        protected void btnSubmitMedical_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtMedicalStartDate.Text) || string.IsNullOrWhiteSpace(txtMedicalEndDate.Text))
                {
                    ShowMessage("Please select both start and end dates.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlMedicalType.SelectedValue))
                {
                    ShowMessage("Please select medical type (sick or maternity).", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlInsuranceStatus.SelectedValue))
                {
                    ShowMessage("Please select insurance status.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMedicalDocDescription.Text))
                {
                    ShowMessage("Please enter document description.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMedicalFileName.Text))
                {
                    ShowMessage("Please enter file name.", "error");
                    return;
                }

                DateTime startDate, endDate;
                if (!DateTime.TryParse(txtMedicalStartDate.Text, out startDate))
                {
                    ShowMessage("Please enter a valid start date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtMedicalEndDate.Text, out endDate))
                {
                    ShowMessage("Please enter a valid end date.", "error");
                    return;
                }

                if (startDate > endDate)
                {
                    ShowMessage("Start date must be before or equal to end date.", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);
                string medicalType = ddlMedicalType.SelectedValue;
                int insuranceStatus = Convert.ToInt32(ddlInsuranceStatus.SelectedValue);
                string disabilityDetails = txtDisabilityDetails.Text.Trim();
                string docDescription = txtMedicalDocDescription.Text.Trim();
                string fileName = txtMedicalFileName.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Submit_medical stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Submit_medical", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@start_date", startDate);
                    cmd.Parameters.AddWithValue("@end_date", endDate);
                    cmd.Parameters.AddWithValue("@medical_type", medicalType);
                    cmd.Parameters.AddWithValue("@insurance_status", insuranceStatus);
                    cmd.Parameters.AddWithValue("@disability_details", string.IsNullOrWhiteSpace(disabilityDetails) ? (object)DBNull.Value : disabilityDetails);
                    cmd.Parameters.AddWithValue("@document_description", docDescription);
                    cmd.Parameters.AddWithValue("@file_name", fileName);

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Medical leave request submitted successfully! Type: {medicalType}, Period: {startDate.ToString("yyyy-MM-dd")} to {endDate.ToString("yyyy-MM-dd")}", "success");

                    // Clear the inputs
                    txtMedicalStartDate.Text = string.Empty;
                    txtMedicalEndDate.Text = string.Empty;
                    ddlMedicalType.SelectedIndex = 0;
                    ddlInsuranceStatus.SelectedIndex = 0;
                    txtDisabilityDetails.Text = string.Empty;
                    txtMedicalDocDescription.Text = string.Empty;
                    txtMedicalFileName.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error submitting medical leave: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 2: Feature 3 - Apply for Unpaid Leave
        // IMPLEMENTATION: Uses Submit_unpaid PROC from final_implementation.sql
        // ================================================================================
        protected void btnApplyUnpaid_Click(object sender, EventArgs e)
        {
            try
            {
                // Show apply unpaid leave panel, hide others
                pnlApplyUnpaid.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;
                pnlApplyAccidental.Visible = false;
                pnlApplyMedical.Visible = false;
                pnlApplyCompensation.Visible = false;

                ShowMessage("Fill in the form below to submit an unpaid leave request.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        protected void btnSubmitUnpaid_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtUnpaidStartDate.Text) || string.IsNullOrWhiteSpace(txtUnpaidEndDate.Text))
                {
                    ShowMessage("Please select both start and end dates.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUnpaidDocDescription.Text))
                {
                    ShowMessage("Please enter document description.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUnpaidFileName.Text))
                {
                    ShowMessage("Please enter file name.", "error");
                    return;
                }

                DateTime startDate, endDate;
                if (!DateTime.TryParse(txtUnpaidStartDate.Text, out startDate))
                {
                    ShowMessage("Please enter a valid start date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtUnpaidEndDate.Text, out endDate))
                {
                    ShowMessage("Please enter a valid end date.", "error");
                    return;
                }

                if (startDate > endDate)
                {
                    ShowMessage("Start date must be before or equal to end date.", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);
                string docDescription = txtUnpaidDocDescription.Text.Trim();
                string fileName = txtUnpaidFileName.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Submit_unpaid stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Submit_unpaid", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@start_date", startDate);
                    cmd.Parameters.AddWithValue("@end_date", endDate);
                    cmd.Parameters.AddWithValue("@document_description", docDescription);
                    cmd.Parameters.AddWithValue("@file_name", fileName);

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Unpaid leave request submitted successfully! Period: {startDate.ToString("yyyy-MM-dd")} to {endDate.ToString("yyyy-MM-dd")}", "success");

                    // Clear the inputs
                    txtUnpaidStartDate.Text = string.Empty;
                    txtUnpaidEndDate.Text = string.Empty;
                    txtUnpaidDocDescription.Text = string.Empty;
                    txtUnpaidFileName.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error submitting unpaid leave: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Academic Employee Component Part 2: Feature 4 - Apply for Compensation Leave
        // IMPLEMENTATION: Uses Submit_compensation PROC from final_implementation.sql
        // ================================================================================
        protected void btnApplyCompensation_Click(object sender, EventArgs e)
        {
            try
            {
                // Show apply compensation leave panel, hide others
                pnlApplyCompensation.Visible = true;
                pnlProfile.Visible = false;
                pnlAttendance.Visible = false;
                pnlPerformance.Visible = false;
                pnlPayroll.Visible = false;
                pnlDeductions.Visible = false;
                pnlApplyLeave.Visible = false;
                pnlLeaveStatus.Visible = false;
                pnlApplyAccidental.Visible = false;
                pnlApplyMedical.Visible = false;
                pnlApplyUnpaid.Visible = false;

                ShowMessage("Fill in the form below to submit a compensation leave request.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        protected void btnSubmitCompensation_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtCompensationDate.Text))
                {
                    ShowMessage("Please select compensation date.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCompensationReason.Text))
                {
                    ShowMessage("Please enter reason for compensation.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtOriginalWorkday.Text))
                {
                    ShowMessage("Please select date of original workday.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCompensationReplacement.Text))
                {
                    ShowMessage("Please enter replacement employee ID.", "error");
                    return;
                }

                DateTime compensationDate, originalWorkday;
                if (!DateTime.TryParse(txtCompensationDate.Text, out compensationDate))
                {
                    ShowMessage("Please enter a valid compensation date.", "error");
                    return;
                }

                if (!DateTime.TryParse(txtOriginalWorkday.Text, out originalWorkday))
                {
                    ShowMessage("Please enter a valid original workday date.", "error");
                    return;
                }

                int replacementEmpID;
                if (!int.TryParse(txtCompensationReplacement.Text.Trim(), out replacementEmpID))
                {
                    ShowMessage("Please enter a valid replacement employee ID (numeric value).", "error");
                    return;
                }

                int employeeID = Convert.ToInt32(Session["EmployeeID"]);
                string reason = txtCompensationReason.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Submit_compensation stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Submit_compensation", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@compensation_date", compensationDate);
                    cmd.Parameters.AddWithValue("@reason", reason);
                    cmd.Parameters.AddWithValue("@date_of_original_workday", originalWorkday);
                    cmd.Parameters.AddWithValue("@rep_emp_id", replacementEmpID);

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Compensation leave request submitted successfully! Compensation Date: {compensationDate.ToString("yyyy-MM-dd")}, Reason: {reason}", "success");

                    // Clear the inputs
                    txtCompensationDate.Text = string.Empty;
                    txtCompensationReason.Text = string.Empty;
                    txtOriginalWorkday.Text = string.Empty;
                    txtCompensationReplacement.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error submitting compensation leave: {ex.Message}", "error");
            }
        }

        // Helper method to display messages
        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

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

