using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace HRMS
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["LoginID"] != null && Session["SessionID"] != null)
            {
                Response.Redirect("Welcome.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string sessionId = Guid.NewGuid().ToString();
            DateTime createdOn = DateTime.Now;
            DateTime expiresOn = createdOn.AddMinutes(2); // 🔐 session valid for 2 minutes

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LoginAndRedirect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                //cmd.Parameters.AddWithValue("@SessionCreatedOn", createdOn);
                //cmd.Parameters.AddWithValue("@SessionExpiresOn", expiresOn);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        //Session["LoginID"] = rdr["LoginID"];
                        Session["Username"] = rdr["Username"];
                        Session["FullName"] = rdr["FullName"];
                        Session["Role"] = rdr["Role"];
                        //Session["SessionID"] = sessionId;

                        Response.Redirect("Welcome.aspx");
                    }
                    else
                    {
                        lblMsg.Text = "Invalid username or password.";
                    }
                }
            }
        }
    }
}
