using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace HRMS
{
    public partial class SwitchToUser : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //// 🔐 Only allow Admins to switch users
            //if (Session["Role"] == null || !Session["Role"].ToString().Equals("Admin", StringComparison.OrdinalIgnoreCase))
            //{
            //    //Response.Redirect("AccessDenied.aspx");
            //    return;
            //}
            //// 🔐 Only allow Admins to switch users
            //if (Session["Role"] == null || !Session["Role"].ToString().Equals("Admin", StringComparison.OrdinalIgnoreCase))
            //{
            //    //Response.Redirect("AccessDenied.aspx");
            //    return;
            //}

            if (!IsPostBack)
            {
                string loginIdParam = Request.QueryString["LoginID"];

                if (!string.IsNullOrEmpty(loginIdParam) && int.TryParse(loginIdParam, out int loginId))
                {
                    string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(cs))
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM Login WHERE LoginID = @LoginID", con))
                    {
                        cmd.Parameters.AddWithValue("@LoginID", loginId);
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Optional: Store original admin session if not already stored
                                if (Session["OriginalLoginID"] == null)
                                {
                                    Session["OriginalLoginID"] = Session["LoginID"];
                                    Session["OriginalUsername"] = Session["Username"];
                                    Session["OriginalRole"] = Session["Role"];
                                    Session["OriginalFullName"] = Session["FullName"];
                                }

                                // ⚡ Switch session to selected user
                                Session["LoginID"] = dr["LoginID"];
                                Session["Username"] = dr["Username"];
                                Session["FullName"] = dr["FullName"];
                                Session["Role"] = dr["Role"];

                                // ✅ Redirect to user HRMS dashboard
                                Response.Redirect("Dashboard.aspx");
                            }
                            else
                            {
                                Response.Write("❌ Employee with provided LoginID not found.");
                            }
                        }
                    }
                }
                else
                {
                    Response.Write("❌ Invalid or missing LoginID.");
                }
            }
        }
    }
}
