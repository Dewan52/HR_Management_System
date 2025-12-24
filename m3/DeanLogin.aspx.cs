using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace m3
{
    public partial class DeanLogin : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Clear any existing session on page load
            if (!IsPostBack)
            {
                Session.Clear();
            }
        }

        // Dean/Vice-dean/President Login
        // Validates credentials and checks if user has Dean/Vice Dean/President role
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                ShowMessage("Please enter your Employee ID.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("Please enter your Password.", "error");
                return;
            }

            int employeeID;
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out employeeID))
            {
                ShowMessage("Employee ID must be a numeric value.", "error");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if credentials are valid
                    string queryAuth = @"SELECT COUNT(*) 
                                        FROM Employee 
                                        WHERE employee_id = @employee_ID 
                                        AND password = @password";

                    SqlCommand cmdAuth = new SqlCommand(queryAuth, conn);
                    cmdAuth.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmdAuth.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                    int count = (int)cmdAuth.ExecuteScalar();

                    if (count == 0)
                    {
                        ShowMessage("Invalid Employee ID or Password.", "error");
                        return;
                    }

                    // Check if user has Dean, Vice Dean, or President role
                    string queryRole = @"SELECT COUNT(*) 
                                        FROM Employee_Role 
                                        WHERE emp_ID = @employee_ID 
                                        AND (role_name = 'Dean' 
                                             OR role_name = 'Vice Dean' 
                                             OR role_name = 'President')";

                    SqlCommand cmdRole = new SqlCommand(queryRole, conn);
                    cmdRole.Parameters.AddWithValue("@employee_ID", employeeID);

                    int roleCount = (int)cmdRole.ExecuteScalar();

                    if (roleCount == 0)
                    {
                        ShowMessage("Access Denied. You must be a Dean, Vice Dean, or President.", "error");
                        return;
                    }

                    // Login successful - store employee ID in session
                    Session["DeanID"] = employeeID;
                    
                    // Get employee name for welcome message
                    string queryName = "SELECT first_name + ' ' + last_name as Name FROM Employee WHERE employee_id = @employee_ID";
                    SqlCommand cmdName = new SqlCommand(queryName, conn);
                    cmdName.Parameters.AddWithValue("@employee_ID", employeeID);
                    string name = cmdName.ExecuteScalar().ToString();
                    
                    Session["DeanName"] = name;

                    // Redirect to Dean Dashboard
                    Response.Redirect("DeanDashboard.aspx");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Login error: {ex.Message}", "error");
            }
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            if (type == "error")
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

