using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace m3
{
    public partial class DeanDashboard : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in or if HR Staff is accessing
            if (Session["DeanID"] == null && Session["HRStaffAccess"] == null)
            {
                Response.Redirect("DeanLogin.aspx");
                return;
            }

            // If HR Staff is accessing, set default session values
            if (Session["HRStaffAccess"] != null && Session["DeanID"] == null)
            {
                Session["DeanID"] = 0; // Placeholder for HR staff access
                Session["DeanName"] = "HR Staff";
                btnBackToHR.Visible = true;
            }

            if (!IsPostBack)
            {
                // Display user information
                lblDeanID.Text = Session["DeanID"].ToString();
                lblDeanName.Text = Session["DeanName"] != null ? Session["DeanName"].ToString() : "Dean/Vice-dean/President";
                lblWelcomeName.Text = Session["DeanName"] != null ? Session["DeanName"].ToString() : "User";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("DeanLogin.aspx");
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
        // Dean/Vice-dean/President Component: Feature 1 - Approve/Reject Unpaid Leaves
        // IMPLEMENTATION: Uses Upperboard_approve_unpaids PROC from final_implementation.sql
        // ================================================================================
        protected void btnViewUnpaidLeaves_Click(object sender, EventArgs e)
        {
            try
            {
                // Show unpaid leaves panel, hide others
                pnlUnpaidLeaves.Visible = true;
                pnlAnnualLeaves.Visible = false;
                pnlEvaluation.Visible = false;

                int deanID = Convert.ToInt32(Session["DeanID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to get pending unpaid leaves assigned to this Dean/Vice-dean/President
                    string query = @"
                        SELECT 
                            L.request_ID,
                            E.first_name + ' ' + E.last_name as emp_name,
                            L.start_date,
                            L.end_date,
                            L.date_of_request,
                            L.final_approval_status as status
                        FROM Leave L
                        INNER JOIN Unpaid_Leave UL ON L.request_ID = UL.request_ID
                        INNER JOIN Employee E ON UL.Emp_ID = E.employee_id
                        INNER JOIN Employee_Approve_Leave EAL ON L.request_ID = EAL.leave_ID
                        WHERE EAL.Emp1_ID = @dean_ID
                        AND L.final_approval_status = 'Pending'
                        AND EAL.status = 'Pending'
                        ORDER BY L.date_of_request DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@dean_ID", deanID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvUnpaidLeaves.DataSource = dt;
                    gvUnpaidLeaves.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("No pending unpaid leave requests to review.", "info");
                    }
                    else
                    {
                        ShowMessage($"Found {dt.Rows.Count} pending unpaid leave request(s).", "info");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading unpaid leaves: {ex.Message}", "error");
            }
        }

        protected void gvUnpaidLeaves_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int requestID = Convert.ToInt32(e.CommandArgument);
                int deanID = Convert.ToInt32(Session["DeanID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Upperboard_approve_unpaids stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Upperboard_approve_unpaids", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@request_ID", requestID);
                    cmd.Parameters.AddWithValue("@upperboard_ID", deanID);

                    cmd.ExecuteNonQuery();

                    if (e.CommandName == "ApproveUnpaid")
                    {
                        ShowMessage($"Unpaid leave request #{requestID} has been processed (approved if all conditions met).", "success");
                    }
                    else if (e.CommandName == "RejectUnpaid")
                    {
                        // The procedure handles rejection logic automatically if conditions not met
                        ShowMessage($"Unpaid leave request #{requestID} has been processed.", "success");
                    }

                    // Refresh the grid
                    btnViewUnpaidLeaves_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error processing unpaid leave: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Dean/Vice-dean/President Component: Feature 2 - Approve/Reject Annual Leaves
        // IMPLEMENTATION: Uses Upperboard_approve_annual PROC from final_implementation.sql
        // ================================================================================
        protected void btnViewAnnualLeaves_Click(object sender, EventArgs e)
        {
            try
            {
                // Show annual leaves panel, hide others
                pnlUnpaidLeaves.Visible = false;
                pnlAnnualLeaves.Visible = true;
                pnlEvaluation.Visible = false;

                int deanID = Convert.ToInt32(Session["DeanID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to get pending annual leaves assigned to this Dean/Vice-dean/President
                    string query = @"
                        SELECT 
                            L.request_ID,
                            E.first_name + ' ' + E.last_name as emp_name,
                            AL.replacement_emp,
                            L.start_date,
                            L.end_date,
                            L.date_of_request,
                            L.final_approval_status as status
                        FROM Leave L
                        INNER JOIN Annual_Leave AL ON L.request_ID = AL.request_ID
                        INNER JOIN Employee E ON AL.emp_ID = E.employee_id
                        INNER JOIN Employee_Approve_Leave EAL ON L.request_ID = EAL.leave_ID
                        WHERE EAL.Emp1_ID = @dean_ID
                        AND L.final_approval_status = 'Pending'
                        AND EAL.status = 'Pending'
                        ORDER BY L.date_of_request DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@dean_ID", deanID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvAnnualLeaves.DataSource = dt;
                    gvAnnualLeaves.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("No pending annual leave requests to review.", "info");
                    }
                    else
                    {
                        ShowMessage($"Found {dt.Rows.Count} pending annual leave request(s).", "info");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading annual leaves: {ex.Message}", "error");
            }
        }

        protected void gvAnnualLeaves_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                // Command argument format: "requestID,replacementEmpID"
                string[] args = e.CommandArgument.ToString().Split(',');
                int requestID = Convert.ToInt32(args[0]);
                int replacementEmpID = Convert.ToInt32(args[1]);
                int deanID = Convert.ToInt32(Session["DeanID"]);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using Upperboard_approve_annual stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Upperboard_approve_annual", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@request_ID", requestID);
                    cmd.Parameters.AddWithValue("@Upperboard_ID", deanID);
                    cmd.Parameters.AddWithValue("@replacement_ID", replacementEmpID);

                    cmd.ExecuteNonQuery();

                    if (e.CommandName == "ApproveAnnual")
                    {
                        ShowMessage($"Annual leave request #{requestID} has been processed (approved if all conditions met).", "success");
                    }
                    else if (e.CommandName == "RejectAnnual")
                    {
                        // The procedure handles rejection logic automatically if conditions not met
                        ShowMessage($"Annual leave request #{requestID} has been processed.", "success");
                    }

                    // Refresh the grid
                    btnViewAnnualLeaves_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error processing annual leave: {ex.Message}", "error");
            }
        }

        // ================================================================================
        // Dean/Vice-dean/President Component: Feature 3 - Evaluate Employees
        // IMPLEMENTATION: Uses Dean_andHR_Evaluation PROC from final_implementation.sql
        // ================================================================================
        protected void btnEvaluateEmployees_Click(object sender, EventArgs e)
        {
            try
            {
                // Show evaluation panel, hide others
                pnlUnpaidLeaves.Visible = false;
                pnlAnnualLeaves.Visible = false;
                pnlEvaluation.Visible = true;

                ShowMessage("Enter employee details to submit performance evaluation.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "error");
            }
        }

        protected void btnSubmitEvaluation_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtEmpID.Text))
                {
                    ShowMessage("Please enter employee ID.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtRating.Text))
                {
                    ShowMessage("Please enter rating.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSemesterEval.Text))
                {
                    ShowMessage("Please enter semester (e.g., W24, S25, F25).", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtComments.Text))
                {
                    ShowMessage("Please enter comments.", "error");
                    return;
                }

                int employeeID;
                if (!int.TryParse(txtEmpID.Text.Trim(), out employeeID))
                {
                    ShowMessage("Employee ID must be a numeric value.", "error");
                    return;
                }

                int rating;
                if (!int.TryParse(txtRating.Text.Trim(), out rating))
                {
                    ShowMessage("Rating must be a numeric value.", "error");
                    return;
                }

                if (rating < 1 || rating > 10)
                {
                    ShowMessage("Rating must be between 1 and 10.", "error");
                    return;
                }

                string semester = txtSemesterEval.Text.Trim().ToUpper();
                if (semester.Length != 3)
                {
                    ShowMessage("Semester must be exactly 3 characters (e.g., W24, S25).", "error");
                    return;
                }

                string comments = txtComments.Text.Trim();
                int deanID = Convert.ToInt32(Session["DeanID"]);

                // Check if Dean is evaluating employee in same department
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Verify Dean and Employee are in same department
                    string queryCheck = @"
                        SELECT COUNT(*) 
                        FROM Employee E1, Employee E2
                        WHERE E1.employee_id = @dean_ID
                        AND E2.employee_id = @employee_ID
                        AND E1.dept_name = E2.dept_name";

                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@dean_ID", deanID);
                    cmdCheck.Parameters.AddWithValue("@employee_ID", employeeID);

                    int sameDept = (int)cmdCheck.ExecuteScalar();

                    if (sameDept == 0)
                    {
                        ShowMessage("You can only evaluate employees within your own department.", "error");
                        return;
                    }

                    // Using Dean_andHR_Evaluation stored procedure from final_implementation.sql
                    SqlCommand cmd = new SqlCommand("Dean_andHR_Evaluation", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@rating", rating);
                    cmd.Parameters.AddWithValue("@comment", comments);
                    cmd.Parameters.Add("@semester", SqlDbType.Char, 3).Value = semester;

                    cmd.ExecuteNonQuery();

                    ShowMessage($"Successfully evaluated Employee #{employeeID} for semester {semester} with rating {rating}.", "success");

                    // Clear the inputs
                    txtEmpID.Text = string.Empty;
                    txtRating.Text = string.Empty;
                    txtSemesterEval.Text = string.Empty;
                    txtComments.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error submitting evaluation: {ex.Message}", "error");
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

