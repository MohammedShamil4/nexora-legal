using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace nexora
{
    public partial class userdashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if logged in
            if (Session["IS_LOGGED_IN"] == null || !(bool)Session["IS_LOGGED_IN"])
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Display user info
                lblWelcome.Text = $"Welcome, {Session["EMP_NAME"]}";
                
            }
        }
    }
}