using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace m3
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Get username and password from textboxes
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Hardcoded valid credentials
            string validUsername = "admin";
            string validPassword = "1234";

            // Check if credentials are correct
            if (username == validUsername && password == validPassword)
            {
                // Set HR Staff session flag to allow access to all dashboards
                Session["HRStaffLoggedIn"] = true;
                Session["HRStaffUsername"] = username;
                
                // Redirect to Dashboard on success
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                // Redirect to Error page on failure
                Response.Redirect("Error.aspx");
            }
        }
    }
}
