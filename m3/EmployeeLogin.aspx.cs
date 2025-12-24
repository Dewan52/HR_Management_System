using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace m3
{
    public partial class EmployeeLogin : System.Web.UI.Page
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

        // Academic Employee Login
        // IMPLEMENTATION: Uses EmployeeLoginValidation FUNCTION from final_implementation.sql
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                ShowMessage("Please enter your Employee ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("Please enter your Password.");
                return;
            }

            int employeeID;
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out employeeID))
            {
                ShowMessage("Employee ID must be a numeric value.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Using EmployeeLoginValidation function from final_implementation.sql
                    // This function returns 1 if valid, 0 if invalid
                    // It only validates employees NOT in HR department
                    string query = "SELECT dbo.EmployeeLoginValidation(@employee_ID, @password) AS IsValid";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employee_ID", employeeID);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                    object result = cmd.ExecuteScalar();
                    bool isValid = result != null && Convert.ToBoolean(result);

                    if (isValid)
                    {
                        // Store employee ID in session for use in dashboard
                        Session["EmployeeID"] = employeeID;

                        // Redirect to Employee Dashboard
                        Response.Redirect("EmployeeDashboard.aspx");
                    }
                    else
                    {
                        ShowMessage("Invalid Employee ID or Password. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        // Helper method to show error messages
        private void ShowMessage(string message)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
        }
    }
}

