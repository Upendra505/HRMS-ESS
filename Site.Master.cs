//using System;
//using System.Configuration;
//using System.Data.SqlClient;
//using System.Text;

//namespace HRMS
//{
//    public partial class Site : System.Web.UI.MasterPage
//    {
//        protected void Page_Load(object sender, EventArgs e)
//        {

//            // Only show breadcrumb for content pages, not master page itself
//            if (!IsPostBack)
//            {
//                string path = Request.Url.AbsolutePath; // e.g., /Pay/PaySlip.aspx
//                string[] segments = path.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

//                // Build breadcrumb text
//                string breadcrumb = "Home";
//                foreach (string segment in segments)
//                {
//                    if (!segment.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
//                    {
//                        breadcrumb += " > " + segment;
//                    }
//                    else
//                    {
//                        breadcrumb += " > " + System.IO.Path.GetFileNameWithoutExtension(segment);
//                    }
//                }

//                lblBreadcrumb.Text = breadcrumb;
//            }






//            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath).ToLower();

//            if (currentPage != "login.aspx" && Session["LoginID"] == null)
//            {
//                Response.Redirect("Login.aspx");
//                return;
//            }

//            if (!IsPostBack && Session["LoginID"] != null)
//            {
//                lblUser.Text = Session["FullName"]?.ToString() ?? "User";
//                LoadTopMenu(); // Call the new top menu method
//            }
//        }

//        private void LoadTopMenu()
//        {
//            string connStr = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

//            StringBuilder sb = new StringBuilder();
//            sb.Append("<ul class='topnav'>");

//            // Get all Modules
//            using (SqlConnection con = new SqlConnection(connStr))
//            {
//                SqlCommand cmd = new SqlCommand("sp_GetModulesByRole", con);
//                cmd.CommandType = System.Data.CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@Role", Session["Role"]);
//                con.Open();

//                using (SqlDataReader dr = cmd.ExecuteReader())
//                {
//                    while (dr.Read())
//                    {
//                        int moduleId = Convert.ToInt32(dr["ModuleID"]);
//                        string moduleName = dr["ModuleName"].ToString();

//                        sb.Append($@"
//                            <li class='dropdown'>
//                                <a href='#'>{moduleName}</a>
//                                <ul class='dropdown-content'>
//                                    {GetSubModules(moduleId, connStr)}
//                                </ul>
//                            </li>");
//                    }
//                }
//            }

//            sb.Append("</ul>");
//            litMenu.Text = sb.ToString();
//        }

//        private string GetSubModules(int moduleId, string connStr)
//        {
//            StringBuilder sb = new StringBuilder();

//            using (SqlConnection con = new SqlConnection(connStr))
//            {
//                SqlCommand cmd = new SqlCommand("sp_GetSubModulesByRole", con);
//                cmd.CommandType = System.Data.CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@Role", Session["Role"]);
//                cmd.Parameters.AddWithValue("@ModuleID", moduleId);
//                con.Open();

//                using (SqlDataReader dr = cmd.ExecuteReader())
//                {
//                    while (dr.Read())
//                    {
//                        string pageName = dr["PageName"].ToString();
//                        string subName = dr["SubModuleName"].ToString();
//                        sb.Append($"<li><a href='{pageName}'>{subName}</a></li>");
//                    }
//                }
//            }

//            return sb.ToString();
//        }

//        protected void lnkLogout_Click(object sender, EventArgs e)
//        {
//            Session.Clear();
//            Session.Abandon();
//            Response.Redirect("Login.aspx");
//        }

//        protected void btnBackToAdmin_Click(object sender, EventArgs e)
//        {
//            // Restore original admin session
//            if (Session["OriginalLoginID"] != null)
//            {
//                Session["LoginID"] = Session["OriginalLoginID"];
//                Session["Role"] = Session["OriginalRole"];
//                Session["FullName"] = Session["OriginalFullName"];

//                // Clear backup session
//                Session.Remove("OriginalLoginID");
//                Session.Remove("OriginalRole");
//                Session.Remove("OriginalFullName");

//                Response.Redirect("Welcome.aspx"); // Or your admin home page
//            }
//        }

//    }
//}




using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;

namespace HRMS
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent unauthorized access
            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath).ToLower();
            if (currentPage != "login.aspx" && Session["LoginID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Display breadcrumb
            if (!IsPostBack)
            {
                string path = Request.Url.AbsolutePath;
                string[] segments = path.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

                string breadcrumb = "Home";
                foreach (string segment in segments)
                {
                    if (!segment.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
                    {
                        breadcrumb += " > " + segment;
                    }
                    else
                    {
                        breadcrumb += " > " + System.IO.Path.GetFileNameWithoutExtension(segment);
                    }
                }

                lblBreadcrumb.Text = breadcrumb;

                if (Session["LoginID"] != null)
                {
                    lblUser.Text = Session["FullName"] != null ? Session["FullName"].ToString() : "User";
                    LoadTopMenu();
                }
            }
        }

        private void LoadTopMenu()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            StringBuilder sb = new StringBuilder();
            sb.Append("<ul class='topnav'>");

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("sp_GetModulesByRole", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Role", Session["Role"]);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int moduleId = Convert.ToInt32(dr["ModuleID"]);
                        string moduleName = dr["ModuleName"].ToString();

                        sb.Append("<li class='dropdown'>");
                        sb.Append(string.Format("<a href='#'>{0}</a>", moduleName));
                        sb.Append("<ul class='dropdown-content'>");
                        sb.Append(GetSubModules(moduleId, connStr));
                        sb.Append("</ul>");
                        sb.Append("</li>");
                    }
                }
            }

            sb.Append("</ul>");
            litMenu.Text = sb.ToString();
        }

        private string GetSubModules(int moduleId, string connStr)
        {
            StringBuilder sb = new StringBuilder();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("sp_GetSubModulesByRole", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Role", Session["Role"]);
                cmd.Parameters.AddWithValue("@ModuleID", moduleId);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string pageName = dr["PageName"].ToString();
                        string subName = dr["SubModuleName"].ToString();
                        sb.Append(string.Format("<li><a href='{0}'>{1}</a></li>", pageName, subName));
                    }
                }
            }

            return sb.ToString();
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void btnBackToAdmin_Click(object sender, EventArgs e)
        {
            if (Session["OriginalLoginID"] != null)
            {
                Session["LoginID"] = Session["OriginalLoginID"];
                Session["Role"] = Session["OriginalRole"];
                Session["FullName"] = Session["OriginalFullName"];

                Session.Remove("OriginalLoginID");
                Session.Remove("OriginalRole");
                Session.Remove("OriginalFullName");

                Response.Redirect("Welcome.aspx");
            }
        }
    }
}

