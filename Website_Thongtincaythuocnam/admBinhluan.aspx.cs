using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
namespace Website_Thongtincaythuocnam
{
    public partial class admBinhluan : System.Web.UI.Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KiemTraDangNhap();
                LoadBinhLuan();
                

            }
           

        }

        private void KiemTraDangNhap()
        {
            if (Session["User"] != null)
            {
                string username = Session["User"].ToString();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT Matk FROM TAIKHOAN WHERE Username = @username";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        Session["Matk"] = result.ToString();
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        private void LoadBinhLuan()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM BinhLuan ORDER BY Thoigian DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvBinhLuan.DataSource = dt;
                gvBinhLuan.DataBind();
            }
        }

        protected void gvBinhLuan_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvBinhLuan.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM BinhLuan WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadBinhLuan(); // Refresh lại dữ liệu sau khi xoá
        }

       

        protected void btnadmCaythuoc_Click(object sender, EventArgs e)
        {
            Response.Redirect("admCaythuoc.aspx");
        }

        protected void btnadmBaiviet_Click(object sender, EventArgs e)
        {
            Response.Redirect("admBaiviet.aspx");
        }

        protected void btnadmBinhluan_Click(object sender, EventArgs e)
        {
            Response.Redirect("admBinhluan.aspx");
        }

        protected void Admin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Admin.aspx");
        }
    }
}