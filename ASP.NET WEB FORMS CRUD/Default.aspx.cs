using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ASP.NET_WEB_FORMS_CRUD
{
    public partial class Default : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        // LOAD GRID
        void LoadData()
        {
            SqlConnection con = new SqlConnection(cs);

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employee", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView1.DataSource = dt;

            GridView1.DataBind();
        }

        // INSERT
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "INSERT INTO Employee VALUES(@name,@salary,@dept)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", txtName.Text);

            cmd.Parameters.AddWithValue("@salary", txtSalary.Text);

            cmd.Parameters.AddWithValue("@dept", txtDept.Text);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();

            Response.Write("Inserted");

            LoadData();
        }

        // SELECT
        protected void btnSelect_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "SELECT * FROM Employee WHERE EmpId=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", txtId.Text);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtName.Text = dr["EmpName"].ToString();

                txtSalary.Text = dr["Salary"].ToString();

                txtDept.Text = dr["Department"].ToString();

                Response.Write("Record Found");
            }
            else
            {
                Response.Write("No Record Found");
            }

            con.Close();
        }

        // UPDATE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "UPDATE Employee SET EmpName=@name, Salary=@salary, Department=@dept WHERE EmpId=@id";

            SqlCommand cmd = new SqlCommand(query, con); 

            cmd.Parameters.AddWithValue("@id", txtId.Text);

            cmd.Parameters.AddWithValue("@name", txtName.Text);

            cmd.Parameters.AddWithValue("@salary", txtSalary.Text);

            cmd.Parameters.AddWithValue("@dept", txtDept.Text);

            con.Open();

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
            {
                Response.Write("Updated");
            }
            else
            {
                Response.Write("Update Failed");
            }

            LoadData();
        }

        // DELETE
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "DELETE FROM Employee WHERE EmpId=@id";

            SqlCommand cmd = new SqlCommand(query, con);
              
            cmd.Parameters.AddWithValue("@id", txtId.Text);

            con.Open();

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
            {
                Response.Write("Deleted");
            }
            else
            {
                Response.Write("Delete Failed");
            }

            LoadData();
        }
    }
}