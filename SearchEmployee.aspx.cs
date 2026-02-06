using System;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEmployeeList();
            }
        }

        private void BindEmployeeList()
        {
            string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT l.LoginID, l.FullName, e.Department, e.Designation, e.EmpID
                FROM EmployeeProfile e
                JOIN Login l ON e.LoginID = l.LoginID", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                rptEmployees.DataSource = dr;
                rptEmployees.DataBind();
            }
        }
    }
}
