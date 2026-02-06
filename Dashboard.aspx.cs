using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS
{
    public partial class EmployeeDirectory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LoginID"] == null)
                Response.Redirect("Login.aspx");

            //if (!IsPostBack)
            //    LoadData();
        }

        private void LoadData()
        {
            string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
            using (var con = new SqlConnection(cs))
            using (var da = new SqlDataAdapter(@"
                SELECT 
                    ep.EmpID,
                    l.FullName,
                    ep.Department,
                    ep.Designation,
                    ep.DOJ,
                    ep.Status
                FROM EmployeeProfile ep
                JOIN [Login] l ON ep.LoginID = l.LoginID
            ", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }
    }
}
