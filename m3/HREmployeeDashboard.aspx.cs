using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace m3
{
    public partial class HREmployeeDashboard : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if HR Employee is logged in or if HR Staff is accessing
            if (Session["HREmployeeID"] == null && Session["HRStaffAccess"] == null)
            {
                Response.Redirect("HREmployeeLogin.aspx");
                return;
            }

            // If HR Staff is accessing, set default session values
            if (Session["HRStaffAccess"] != null && Session["HREmployeeID"] == null)
            {
                Session["HREmployeeID"] = 0; // Placeholder for HR staff access
                Session["HREmployeeName"] = "HR Staff";
                btnBackToHR.Visible = true;
            }

            if (!IsPostBack)
            {
                LoadDashboardData();
                LoadLeaveRequests();
                
                // Set default dates
                txtHoursDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtDaysStartDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtDaysEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtUnpaidStartDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtUnpaidEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtPayrollYear.Text = DateTime.Now.Year.ToString();
                ddlPayrollMonth.SelectedValue = DateTime.Now.Month.ToString();
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                // Display employee name
                if (Session["HREmployeeName"] != null)
                {
                    lblEmployeeName.Text = Session["HREmployeeName"].ToString();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get total pending leave requests
                    string queryPendingLeaves = @"SELECT COUNT(*) 
                                                 FROM Leave L
                                                 WHERE L.final_approval_status = 'Pending'";
                    SqlCommand cmdPendingLeaves = new SqlCommand(queryPendingLeaves, conn);
                    int pendingLeaves = (int)cmdPendingLeaves.ExecuteScalar();
                    lblPendingLeaves.Text = pendingLeaves.ToString();

                    // Get pending annual/accidental leaves
                    string queryAnnual = @"SELECT COUNT(DISTINCT L.request_ID)
                                          FROM Leave L
                                          LEFT JOIN Annual_Leave AL ON L.request_ID = AL.request_ID
                                          LEFT JOIN Accidental_Leave ACL ON L.request_ID = ACL.request_ID
                                          WHERE L.final_approval_status = 'Pending'
                                          AND (AL.request_ID IS NOT NULL OR ACL.request_ID IS NOT NULL)";
                    SqlCommand cmdAnnual = new SqlCommand(queryAnnual, conn);
                    int pendingAnnual = (int)cmdAnnual.ExecuteScalar();
                    lblPendingAnnual.Text = pendingAnnual.ToString();

                    // Get pending unpaid leaves
                    string queryUnpaid = @"SELECT COUNT(*) 
                                          FROM Leave L
                                          INNER JOIN Unpaid_Leave UL ON L.request_ID = UL.request_ID
                                          WHERE L.final_approval_status = 'Pending'";
                    SqlCommand cmdUnpaid = new SqlCommand(queryUnpaid, conn);
                    int pendingUnpaid = (int)cmdUnpaid.ExecuteScalar();
                    lblPendingUnpaid.Text = pendingUnpaid.ToString();

                    // Get pending compensation leaves
                    string queryCompensation = @"SELECT COUNT(*) 
                                                FROM Leave L
                                                INNER JOIN Compensation_Leave CL ON L.request_ID = CL.request_ID
                                                WHERE L.final_approval_status = 'Pending'";
                    SqlCommand cmdCompensation = new SqlCommand(queryCompensation, conn);
                    int pendingCompensation = (int)cmdCompensation.ExecuteScalar();
                    lblPendingCompensation.Text = pendingCompensation.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading dashboard: {ex.Message}", "error");
            }
        }

        private void LoadLeaveRequests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Build UNION query to get all leave types
                    string query = @"SELECT 
                                        L.request_ID,
                                        COALESCE(AL.emp_ID, ACL.emp_ID, UL.Emp_ID, CL.emp_ID) as emp_ID,
                                        E.first_name + ' ' + E.last_name as employee_name,
                                        CASE 
                                            WHEN AL.request_ID IS NOT NULL THEN 'annual'
                                            WHEN ACL.request_ID IS NOT NULL THEN 'accidental'
                                            WHEN UL.request_ID IS NOT NULL THEN 'unpaid'
                                            WHEN CL.request_ID IS NOT NULL THEN 'compensation'
                                        END as leave_type,
                                        L.date_of_request as request_date,
                                        L.start_date,
                                        L.end_date,
                                        L.final_approval_status as status,
                                        DATEDIFF(DAY, L.start_date, L.end_date) + 1 as duration_days,
                                        E.annual_balance,
                                        E.accidental_balance
                                    FROM Leave L
                                    LEFT JOIN Annual_Leave AL ON L.request_ID = AL.request_ID
                                    LEFT JOIN Accidental_Leave ACL ON L.request_ID = ACL.request_ID
                                    LEFT JOIN Unpaid_Leave UL ON L.request_ID = UL.request_ID
                                    LEFT JOIN Compensation_Leave CL ON L.request_ID = CL.request_ID
                                    INNER JOIN Employee E ON COALESCE(AL.emp_ID, ACL.emp_ID, UL.Emp_ID, CL.emp_ID) = E.employee_id
                                    WHERE 1=1";

                    // Apply filters
                    if (ddlFilterStatus.SelectedValue != "all")
                    {
                        string statusValue = ddlFilterStatus.SelectedValue == "pending" ? "Pending" : 
                                           ddlFilterStatus.SelectedValue == "approved" ? "Approved" : "Rejected";
                        query += " AND L.final_approval_status = @status";
                    }
                    else
                    {
                        query += " AND L.final_approval_status = 'Pending'";
                    }

                    if (ddlFilterLeaveType.SelectedValue != "all")
                    {
                        if (ddlFilterLeaveType.SelectedValue == "annual")
                        {
                            query += " AND AL.request_ID IS NOT NULL";
                        }
                        else if (ddlFilterLeaveType.SelectedValue == "accidental")
                        {
                            query += " AND ACL.request_ID IS NOT NULL";
                        }
                        else if (ddlFilterLeaveType.SelectedValue == "unpaid")
                        {
                            query += " AND UL.request_ID IS NOT NULL";
                        }
                        else if (ddlFilterLeaveType.SelectedValue == "compensation")
                        {
                            query += " AND CL.request_ID IS NOT NULL";
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(txtFilterEmployeeID.Text))
                    {
                        query += " AND COALESCE(AL.emp_ID, ACL.emp_ID, UL.Emp_ID, CL.emp_ID) = @emp_ID";
                    }

                    query += " ORDER BY L.date_of_request DESC, L.request_ID DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Add parameters
                    if (ddlFilterStatus.SelectedValue != "all")
                    {
                        string statusValue = ddlFilterStatus.SelectedValue == "pending" ? "Pending" : 
                                           ddlFilterStatus.SelectedValue == "approved" ? "Approved" : "Rejected";
                        cmd.Parameters.AddWithValue("@status", statusValue);
                    }

                    if (!string.IsNullOrWhiteSpace(txtFilterEmployeeID.Text))
                    {
                        cmd.Parameters.AddWithValue("@emp_ID", txtFilterEmployeeID.Text);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvLeaveRequests.DataSource = dt;
                    gvLeaveRequests.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading leave requests: {ex.Message}", "error");
            }
        }

        protected void gvLeaveRequests_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;
                string leaveType = drv["leave_type"].ToString().ToLower();
                string status = drv["status"].ToString().ToLower();
                int durationDays = Convert.ToInt32(drv["duration_days"]);
                
                // Find the balance info label
                Label lblBalanceInfo = (Label)e.Row.FindControl("lblBalanceInfo");
                
                if (lblBalanceInfo != null)
                {
                    if (leaveType == "annual")
                    {
                        int annualBalance = Convert.ToInt32(drv["annual_balance"]);
                        lblBalanceInfo.Text = $"Balance: {annualBalance} days";
                        
                        if (annualBalance >= durationDays)
                        {
                            lblBalanceInfo.CssClass = "balance-info balance-sufficient";
                        }
                        else
                        {
                            lblBalanceInfo.CssClass = "balance-info balance-insufficient";
                            lblBalanceInfo.Text += " (Insufficient!)";
                        }
                    }
                    else if (leaveType == "accidental")
                    {
                        int accidentalBalance = Convert.ToInt32(drv["accidental_balance"]);
                        lblBalanceInfo.Text = $"Balance: {accidentalBalance} days";
                        
                        if (accidentalBalance >= durationDays)
                        {
                            lblBalanceInfo.CssClass = "balance-info balance-sufficient";
                        }
                        else
                        {
                            lblBalanceInfo.CssClass = "balance-info balance-insufficient";
                            lblBalanceInfo.Text += " (Insufficient!)";
                        }
                    }
                    else if (leaveType == "unpaid")
                    {
                        lblBalanceInfo.Text = "No balance check";
                        lblBalanceInfo.CssClass = "balance-info";
                    }
                    else if (leaveType == "compensation")
                    {
                        lblBalanceInfo.Text = "Verify overtime";
                        lblBalanceInfo.CssClass = "balance-info";
                    }
                }

                // Disable buttons if status is not pending
                if (status != "pending")
                {
                    Button btnApprove = (Button)e.Row.FindControl("btnApprove");
                    Button btnReject = (Button)e.Row.FindControl("btnReject");
                    
                    if (btnApprove != null) btnApprove.Enabled = false;
                    if (btnReject != null) btnReject.Enabled = false;
                }
            }
        }

        protected void gvLeaveRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int requestID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ApproveLeave")
            {
                ApproveLeaveRequest(requestID);
            }
            else if (e.CommandName == "RejectLeave")
            {
                RejectLeaveRequest(requestID);
            }
        }

        private void ApproveLeaveRequest(int requestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get leave request details and determine leave type
                    string queryDetails = @"SELECT 
                                            L.start_date,
                                            L.end_date,
                                            COALESCE(AL.emp_ID, ACL.emp_ID, UL.Emp_ID, CL.emp_ID) as emp_ID,
                                            CASE 
                                                WHEN AL.request_ID IS NOT NULL THEN 'annual'
                                                WHEN ACL.request_ID IS NOT NULL THEN 'accidental'
                                                WHEN UL.request_ID IS NOT NULL THEN 'unpaid'
                                                WHEN CL.request_ID IS NOT NULL THEN 'compensation'
                                            END as leave_type
                                           FROM Leave L
                                           LEFT JOIN Annual_Leave AL ON L.request_ID = AL.request_ID
                                           LEFT JOIN Accidental_Leave ACL ON L.request_ID = ACL.request_ID
                                           LEFT JOIN Unpaid_Leave UL ON L.request_ID = UL.request_ID
                                           LEFT JOIN Compensation_Leave CL ON L.request_ID = CL.request_ID
                                           WHERE L.request_ID = @request_ID 
                                           AND L.final_approval_status = 'Pending'";
                    SqlCommand cmdDetails = new SqlCommand(queryDetails, conn);
                    cmdDetails.Parameters.AddWithValue("@request_ID", requestID);

                    SqlDataReader reader = cmdDetails.ExecuteReader();
                    
                    if (!reader.Read())
                    {
                        reader.Close();
                        ShowMessage("Leave request not found or already processed.", "error");
                        return;
                    }

                    int empID = Convert.ToInt32(reader["emp_ID"]);
                    string leaveType = reader["leave_type"].ToString();
                    DateTime startDate = Convert.ToDateTime(reader["start_date"]);
                    DateTime endDate = Convert.ToDateTime(reader["end_date"]);
                    reader.Close();

                    int durationDays = (endDate - startDate).Days + 1;

                    // Check balance for annual/accidental leaves
                    if (leaveType.ToLower() == "annual" || leaveType.ToLower() == "accidental")
                    {
                        string balanceField = leaveType.ToLower() == "annual" ? "annual_balance" : "accidental_balance";
                        string queryBalance = $"SELECT {balanceField} FROM Employee WHERE employee_id = @emp_ID";
                        SqlCommand cmdBalance = new SqlCommand(queryBalance, conn);
                        cmdBalance.Parameters.AddWithValue("@emp_ID", empID);
                        
                        int balance = Convert.ToInt32(cmdBalance.ExecuteScalar());
                        
                        if (balance < durationDays)
                        {
                            ShowMessage($"Cannot approve: Employee has insufficient {leaveType} balance ({balance} days available, {durationDays} days requested).", "error");
                            LoadLeaveRequests();
                            LoadDashboardData();
                            return;
                        }

                        // Deduct from balance
                        string queryUpdateBalance = $"UPDATE Employee SET {balanceField} = {balanceField} - @duration WHERE employee_id = @emp_ID";
                        SqlCommand cmdUpdateBalance = new SqlCommand(queryUpdateBalance, conn);
                        cmdUpdateBalance.Parameters.AddWithValue("@duration", durationDays);
                        cmdUpdateBalance.Parameters.AddWithValue("@emp_ID", empID);
                        cmdUpdateBalance.ExecuteNonQuery();
                    }

                    // Update leave request status
                    int hrEmployeeID = Convert.ToInt32(Session["HREmployeeID"]);
                    string queryUpdate = @"UPDATE Leave 
                                          SET final_approval_status = 'Approved'
                                          WHERE request_ID = @request_ID";
                    SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@request_ID", requestID);
                    cmdUpdate.ExecuteNonQuery();

                    ShowMessage($"Leave request #{requestID} has been APPROVED successfully!", "success");
                    LoadLeaveRequests();
                    LoadDashboardData();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error approving leave request: {ex.Message}", "error");
            }
        }

        private void RejectLeaveRequest(int requestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if request exists and is pending
                    string queryCheck = "SELECT COUNT(*) FROM Leave WHERE request_ID = @request_ID AND final_approval_status = 'Pending'";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@request_ID", requestID);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count == 0)
                    {
                        ShowMessage("Leave request not found or already processed.", "error");
                        return;
                    }

                    // Update leave request status to rejected
                    string queryUpdate = @"UPDATE Leave 
                                          SET final_approval_status = 'Rejected'
                                          WHERE request_ID = @request_ID";
                    SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@request_ID", requestID);
                    cmdUpdate.ExecuteNonQuery();

                    ShowMessage($"Leave request #{requestID} has been REJECTED.", "success");
                    LoadLeaveRequests();
                    LoadDashboardData();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error rejecting leave request: {ex.Message}", "error");
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadLeaveRequests();
        }

        // Deductions Management Methods
        protected void txtHoursEmployeeID_TextChanged(object sender, EventArgs e)
        {
            LoadEmployeeInfoForHours();
        }

        protected void txtDaysEmployeeID_TextChanged(object sender, EventArgs e)
        {
            LoadEmployeeInfoForDays();
        }

        private void LoadEmployeeInfoForHours()
        {
            if (string.IsNullOrWhiteSpace(txtHoursEmployeeID.Text))
            {
                pnlHoursEmployeeInfo.CssClass = "employee-info";
                return;
            }

            try
            {
                int empID;
                if (!int.TryParse(txtHoursEmployeeID.Text, out empID))
                {
                    pnlHoursEmployeeInfo.CssClass = "employee-info";
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT first_name + ' ' + last_name as name, dept_name 
                                    FROM Employee 
                                    WHERE employee_id = @emp_ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@emp_ID", empID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblHoursEmployeeName.Text = reader["name"].ToString();
                        lblHoursEmployeeDept.Text = reader["dept_name"].ToString();
                        pnlHoursEmployeeInfo.CssClass = "employee-info show";
                    }
                    else
                    {
                        pnlHoursEmployeeInfo.CssClass = "employee-info";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading employee info: {ex.Message}", "error");
            }
        }

        private void LoadEmployeeInfoForDays()
        {
            if (string.IsNullOrWhiteSpace(txtDaysEmployeeID.Text))
            {
                pnlDaysEmployeeInfo.CssClass = "employee-info";
                return;
            }

            try
            {
                int empID;
                if (!int.TryParse(txtDaysEmployeeID.Text, out empID))
                {
                    pnlDaysEmployeeInfo.CssClass = "employee-info";
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT first_name + ' ' + last_name as name, dept_name, annual_balance 
                                    FROM Employee 
                                    WHERE employee_id = @emp_ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@emp_ID", empID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblDaysEmployeeName.Text = reader["name"].ToString();
                        lblDaysEmployeeDept.Text = reader["dept_name"].ToString();
                        lblDaysAnnualBalance.Text = reader["annual_balance"].ToString();
                        pnlDaysEmployeeInfo.CssClass = "employee-info show";
                    }
                    else
                    {
                        pnlDaysEmployeeInfo.CssClass = "employee-info";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading employee info: {ex.Message}", "error");
            }
        }

        protected void btnAddHoursDeduction_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtHoursEmployeeID.Text))
            {
                ShowMessage("Please enter Employee ID.", "error");
                return;
            }

            int empID;
            if (!int.TryParse(txtHoursEmployeeID.Text, out empID))
            {
                ShowMessage("Employee ID must be a numeric value.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMissingHours.Text))
            {
                ShowMessage("Please enter missing hours.", "error");
                return;
            }

            decimal missingHours;
            if (!decimal.TryParse(txtMissingHours.Text, out missingHours) || missingHours <= 0)
            {
                ShowMessage("Missing hours must be a positive number.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoursDate.Text))
            {
                ShowMessage("Please select a date.", "error");
                return;
            }

            DateTime deductionDate;
            if (!DateTime.TryParse(txtHoursDate.Text, out deductionDate))
            {
                ShowMessage("Invalid date format.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoursReason.Text))
            {
                ShowMessage("Please enter a reason for the deduction.", "error");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if employee exists
                    string queryCheck = "SELECT COUNT(*) FROM Employee WHERE employee_id = @emp_ID";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@emp_ID", empID);
                    int employeeExists = (int)cmdCheck.ExecuteScalar();

                    if (employeeExists == 0)
                    {
                        ShowMessage("Employee not found in the system.", "error");
                        return;
                    }

                    // Insert deduction record
                    int hrEmployeeID = Convert.ToInt32(Session["HREmployeeID"]);
                    string queryInsert = @"INSERT INTO Deductions (emp_ID, deduction_type, amount, deduction_date, reason, added_by, added_date)
                                          VALUES (@emp_ID, 'hours', @amount, @deduction_date, @reason, @added_by, @added_date)";
                    
                    SqlCommand cmdInsert = new SqlCommand(queryInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@emp_ID", empID);
                    cmdInsert.Parameters.AddWithValue("@amount", missingHours.ToString() + " hours");
                    cmdInsert.Parameters.AddWithValue("@deduction_date", deductionDate);
                    cmdInsert.Parameters.AddWithValue("@reason", txtHoursReason.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@added_by", hrEmployeeID);
                    cmdInsert.Parameters.AddWithValue("@added_date", DateTime.Now);

                    cmdInsert.ExecuteNonQuery();

                    ShowMessage($"Hours deduction added successfully! {missingHours} hours deducted for Employee #{empID}.", "success");
                    ClearHoursForm();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding hours deduction: {ex.Message}", "error");
            }
        }

        protected void btnAddDaysDeduction_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtDaysEmployeeID.Text))
            {
                ShowMessage("Please enter Employee ID.", "error");
                return;
            }

            int empID;
            if (!int.TryParse(txtDaysEmployeeID.Text, out empID))
            {
                ShowMessage("Employee ID must be a numeric value.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMissingDays.Text))
            {
                ShowMessage("Please enter missing days.", "error");
                return;
            }

            int missingDays;
            if (!int.TryParse(txtMissingDays.Text, out missingDays) || missingDays <= 0)
            {
                ShowMessage("Missing days must be a positive number.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDaysStartDate.Text) || string.IsNullOrWhiteSpace(txtDaysEndDate.Text))
            {
                ShowMessage("Please select both start and end dates.", "error");
                return;
            }

            DateTime startDate, endDate;
            if (!DateTime.TryParse(txtDaysStartDate.Text, out startDate) || !DateTime.TryParse(txtDaysEndDate.Text, out endDate))
            {
                ShowMessage("Invalid date format.", "error");
                return;
            }

            if (endDate < startDate)
            {
                ShowMessage("End date cannot be before start date.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDaysReason.Text))
            {
                ShowMessage("Please enter a reason for the deduction.", "error");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if employee exists and get annual balance
                    string queryCheck = "SELECT annual_balance FROM Employee WHERE employee_id = @emp_ID";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@emp_ID", empID);
                    
                    object result = cmdCheck.ExecuteScalar();
                    if (result == null)
                    {
                        ShowMessage("Employee not found in the system.", "error");
                        return;
                    }

                    int annualBalance = Convert.ToInt32(result);

                    // Check if deducting from annual leave
                    if (ddlDeductionType.SelectedValue == "annual")
                    {
                        if (annualBalance < missingDays)
                        {
                            ShowMessage($"Cannot deduct from annual leave. Employee has insufficient balance ({annualBalance} days available, {missingDays} days requested).", "error");
                            return;
                        }

                        // Deduct from annual balance
                        string queryUpdateBalance = "UPDATE Employee SET annual_balance = annual_balance - @days WHERE employee_id = @emp_ID";
                        SqlCommand cmdUpdateBalance = new SqlCommand(queryUpdateBalance, conn);
                        cmdUpdateBalance.Parameters.AddWithValue("@days", missingDays);
                        cmdUpdateBalance.Parameters.AddWithValue("@emp_ID", empID);
                        cmdUpdateBalance.ExecuteNonQuery();
                    }

                    // Insert deduction record
                    int hrEmployeeID = Convert.ToInt32(Session["HREmployeeID"]);
                    string deductionTypeText = ddlDeductionType.SelectedValue == "annual" ? "days (from annual)" : "days (unpaid)";
                    
                    string queryInsert = @"INSERT INTO Deductions (emp_ID, deduction_type, amount, deduction_date, reason, added_by, added_date)
                                          VALUES (@emp_ID, 'days', @amount, @deduction_date, @reason, @added_by, @added_date)";
                    
                    SqlCommand cmdInsert = new SqlCommand(queryInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@emp_ID", empID);
                    cmdInsert.Parameters.AddWithValue("@amount", missingDays.ToString() + " " + deductionTypeText);
                    cmdInsert.Parameters.AddWithValue("@deduction_date", startDate);
                    cmdInsert.Parameters.AddWithValue("@reason", txtDaysReason.Text.Trim() + $" (Period: {startDate.ToString("MMM dd")} - {endDate.ToString("MMM dd, yyyy")})");
                    cmdInsert.Parameters.AddWithValue("@added_by", hrEmployeeID);
                    cmdInsert.Parameters.AddWithValue("@added_date", DateTime.Now);

                    cmdInsert.ExecuteNonQuery();

                    string successMsg = ddlDeductionType.SelectedValue == "annual" 
                        ? $"Days deduction added successfully! {missingDays} days deducted from annual leave balance for Employee #{empID}."
                        : $"Days deduction added successfully! {missingDays} days marked as unpaid for Employee #{empID}.";
                    
                    ShowMessage(successMsg, "success");
                    ClearDaysForm();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding days deduction: {ex.Message}", "error");
            }
        }

        protected void btnClearHours_Click(object sender, EventArgs e)
        {
            ClearHoursForm();
        }

        protected void btnClearDays_Click(object sender, EventArgs e)
        {
            ClearDaysForm();
        }

        private void ClearHoursForm()
        {
            txtHoursEmployeeID.Text = "";
            txtMissingHours.Text = "";
            txtHoursDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtHoursReason.Text = "";
            pnlHoursEmployeeInfo.CssClass = "employee-info";
        }

        private void ClearDaysForm()
        {
            txtDaysEmployeeID.Text = "";
            txtMissingDays.Text = "";
            txtDaysStartDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtDaysEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtDaysReason.Text = "";
            ddlDeductionType.SelectedIndex = 0;
            pnlDaysEmployeeInfo.CssClass = "employee-info";
        }

        // Unpaid Leave Deduction Methods
        protected void txtUnpaidEmployeeID_TextChanged(object sender, EventArgs e)
        {
            LoadEmployeeInfoForUnpaid();
        }

        private void LoadEmployeeInfoForUnpaid()
        {
            if (string.IsNullOrWhiteSpace(txtUnpaidEmployeeID.Text))
            {
                pnlUnpaidEmployeeInfo.CssClass = "employee-info";
                return;
            }

            try
            {
                int empID;
                if (!int.TryParse(txtUnpaidEmployeeID.Text, out empID))
                {
                    pnlUnpaidEmployeeInfo.CssClass = "employee-info";
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT first_name + ' ' + last_name as name, dept_name 
                                    FROM Employee 
                                    WHERE employee_id = @emp_ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@emp_ID", empID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblUnpaidEmployeeName.Text = reader["name"].ToString();
                        lblUnpaidEmployeeDept.Text = reader["dept_name"].ToString();
                        pnlUnpaidEmployeeInfo.CssClass = "employee-info show";
                    }
                    else
                    {
                        pnlUnpaidEmployeeInfo.CssClass = "employee-info";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading employee info: {ex.Message}", "error");
            }
        }

        protected void btnAddUnpaidDeduction_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtUnpaidEmployeeID.Text))
            {
                ShowMessage("Please enter Employee ID.", "error");
                return;
            }

            int empID;
            if (!int.TryParse(txtUnpaidEmployeeID.Text, out empID))
            {
                ShowMessage("Employee ID must be a numeric value.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUnpaidDays.Text))
            {
                ShowMessage("Please enter unpaid leave days.", "error");
                return;
            }

            int unpaidDays;
            if (!int.TryParse(txtUnpaidDays.Text, out unpaidDays) || unpaidDays <= 0)
            {
                ShowMessage("Unpaid leave days must be a positive number.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUnpaidDeductionAmount.Text))
            {
                ShowMessage("Please enter deduction amount.", "error");
                return;
            }

            decimal deductionAmount;
            if (!decimal.TryParse(txtUnpaidDeductionAmount.Text, out deductionAmount) || deductionAmount <= 0)
            {
                ShowMessage("Deduction amount must be a positive number.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUnpaidStartDate.Text) || string.IsNullOrWhiteSpace(txtUnpaidEndDate.Text))
            {
                ShowMessage("Please select both start and end dates.", "error");
                return;
            }

            DateTime startDate, endDate;
            if (!DateTime.TryParse(txtUnpaidStartDate.Text, out startDate) || !DateTime.TryParse(txtUnpaidEndDate.Text, out endDate))
            {
                ShowMessage("Invalid date format.", "error");
                return;
            }

            if (endDate < startDate)
            {
                ShowMessage("End date cannot be before start date.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUnpaidReason.Text))
            {
                ShowMessage("Please enter a reason for the deduction.", "error");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if employee exists
                    string queryCheck = "SELECT COUNT(*) FROM Employee WHERE employee_id = @emp_ID";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@emp_ID", empID);
                    int employeeExists = (int)cmdCheck.ExecuteScalar();

                    if (employeeExists == 0)
                    {
                        ShowMessage("Employee not found in the system.", "error");
                        return;
                    }

                    // Insert deduction record
                    int hrEmployeeID = Convert.ToInt32(Session["HREmployeeID"]);
                    string queryInsert = @"INSERT INTO Deductions (emp_ID, deduction_type, amount, deduction_date, reason, added_by, added_date)
                                          VALUES (@emp_ID, 'unpaid_leave', @amount, @deduction_date, @reason, @added_by, @added_date)";
                    
                    SqlCommand cmdInsert = new SqlCommand(queryInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@emp_ID", empID);
                    cmdInsert.Parameters.AddWithValue("@amount", deductionAmount.ToString("F2") + " (Unpaid Leave: " + unpaidDays + " days)");
                    cmdInsert.Parameters.AddWithValue("@deduction_date", startDate);
                    cmdInsert.Parameters.AddWithValue("@reason", txtUnpaidReason.Text.Trim() + $" (Period: {startDate.ToString("MMM dd")} - {endDate.ToString("MMM dd, yyyy")}, Days: {unpaidDays})");
                    cmdInsert.Parameters.AddWithValue("@added_by", hrEmployeeID);
                    cmdInsert.Parameters.AddWithValue("@added_date", DateTime.Now);

                    cmdInsert.ExecuteNonQuery();

                    ShowMessage($"Unpaid leave deduction added successfully! Amount: {deductionAmount:C} for {unpaidDays} days (Employee #{empID}).", "success");
                    ClearUnpaidForm();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding unpaid leave deduction: {ex.Message}", "error");
            }
        }

        protected void btnClearUnpaid_Click(object sender, EventArgs e)
        {
            ClearUnpaidForm();
        }

        private void ClearUnpaidForm()
        {
            txtUnpaidEmployeeID.Text = "";
            txtUnpaidDays.Text = "";
            txtUnpaidDeductionAmount.Text = "";
            txtUnpaidStartDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtUnpaidEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtUnpaidReason.Text = "";
            pnlUnpaidEmployeeInfo.CssClass = "employee-info";
        }

        // Monthly Payroll Generation Methods
        protected void btnGeneratePayroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPayrollYear.Text))
                {
                    ShowMessage("Please enter a year.", "error");
                    return;
                }

                int year;
                if (!int.TryParse(txtPayrollYear.Text, out year) || year < 2000 || year > 2100)
                {
                    ShowMessage("Please enter a valid year (2000-2100).", "error");
                    return;
                }

                int month = Convert.ToInt32(ddlPayrollMonth.SelectedValue);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if payroll already exists for this month/year
                    string queryCheck = @"SELECT COUNT(*) FROM Payroll 
                                        WHERE MONTH(payroll_date) = @month 
                                        AND YEAR(payroll_date) = @year";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@month", month);
                    cmdCheck.Parameters.AddWithValue("@year", year);
                    int existingCount = (int)cmdCheck.ExecuteScalar();

                    if (existingCount > 0)
                    {
                        ShowMessage($"Payroll for {new DateTime(year, month, 1).ToString("MMMM yyyy")} already exists. Showing existing records.", "info");
                    }
                    else
                    {
                        // Generate payroll for all employees
                        // Get all employees
                        string queryEmployees = "SELECT employee_id, base_salary FROM Employee WHERE employment_status = 'active'";
                        SqlCommand cmdEmployees = new SqlCommand(queryEmployees, conn);
                        SqlDataReader reader = cmdEmployees.ExecuteReader();

                        List<int> employeeIDs = new List<int>();
                        Dictionary<int, decimal> baseSalaries = new Dictionary<int, decimal>();

                        while (reader.Read())
                        {
                            int empID = Convert.ToInt32(reader["employee_id"]);
                            decimal baseSalary = Convert.ToDecimal(reader["base_salary"]);
                            employeeIDs.Add(empID);
                            baseSalaries[empID] = baseSalary;
                        }
                        reader.Close();

                        // Calculate payroll for each employee
                        foreach (int empID in employeeIDs)
                        {
                            // Get total deductions for the month
                            string queryDeductions = @"SELECT ISNULL(SUM(CAST(SUBSTRING(amount, 1, CHARINDEX(' ', amount + ' ') - 1) AS DECIMAL(10,2))), 0) as total
                                                        FROM Deductions
                                                        WHERE emp_ID = @emp_ID
                                                        AND MONTH(deduction_date) = @month
                                                        AND YEAR(deduction_date) = @year";
                            SqlCommand cmdDeductions = new SqlCommand(queryDeductions, conn);
                            cmdDeductions.Parameters.AddWithValue("@emp_ID", empID);
                            cmdDeductions.Parameters.AddWithValue("@month", month);
                            cmdDeductions.Parameters.AddWithValue("@year", year);

                            object deductionResult = cmdDeductions.ExecuteScalar();
                            decimal totalDeductions = deductionResult != DBNull.Value ? Convert.ToDecimal(deductionResult) : 0;

                            // Calculate net pay
                            decimal baseSalary = baseSalaries[empID];
                            decimal netPay = baseSalary - totalDeductions;

                            // Insert payroll record
                            DateTime payrollDate = new DateTime(year, month, 1);
                            string queryInsert = @"INSERT INTO Payroll (emp_ID, base_salary, deductions, net_pay, payroll_date)
                                                  VALUES (@emp_ID, @base_salary, @deductions, @net_pay, @payroll_date)";
                            SqlCommand cmdInsert = new SqlCommand(queryInsert, conn);
                            cmdInsert.Parameters.AddWithValue("@emp_ID", empID);
                            cmdInsert.Parameters.AddWithValue("@base_salary", baseSalary);
                            cmdInsert.Parameters.AddWithValue("@deductions", totalDeductions);
                            cmdInsert.Parameters.AddWithValue("@net_pay", netPay);
                            cmdInsert.Parameters.AddWithValue("@payroll_date", payrollDate);
                            cmdInsert.ExecuteNonQuery();
                        }

                        ShowMessage($"Payroll generated successfully for {new DateTime(year, month, 1).ToString("MMMM yyyy")}!", "success");
                    }

                    // Load and display payroll results
                    LoadPayrollResults(month, year);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error generating payroll: {ex.Message}", "error");
            }
        }

        private void LoadPayrollResults(int month, int year)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                        P.emp_ID as employee_id,
                                        E.first_name + ' ' + E.last_name as employee_name,
                                        P.base_salary,
                                        P.deductions as total_deductions,
                                        P.net_pay,
                                        MONTH(P.payroll_date) as payroll_month,
                                        YEAR(P.payroll_date) as payroll_year
                                    FROM Payroll P
                                    INNER JOIN Employee E ON P.emp_ID = E.employee_id
                                    WHERE MONTH(P.payroll_date) = @month
                                    AND YEAR(P.payroll_date) = @year
                                    ORDER BY P.emp_ID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvPayrollResults.DataSource = dt;
                    gvPayrollResults.DataBind();
                    pnlPayrollResults.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading payroll results: {ex.Message}", "error");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("HREmployeeLogin.aspx");
        }

        protected void btnBackToHR_Click(object sender, EventArgs e)
        {
            // Clear HR staff access flags and redirect back to HR Dashboard
            Session.Remove("HRStaffAccess");
            Session.Remove("HRStaffAccessType");
            Session["HRStaffLoggedIn"] = true;
            Response.Redirect("Dashboard.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            
            if (type == "success")
            {
                pnlMessage.CssClass = "message message-success";
            }
            else if (type == "error")
            {
                pnlMessage.CssClass = "message message-error";
            }
            else
            {
                pnlMessage.CssClass = "message message-info";
            }
        }
    }
}
