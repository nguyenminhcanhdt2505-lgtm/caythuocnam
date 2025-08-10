using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DOMXSS
{
    public partial class Test_DOM_XSS : System.Web.UI.Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng đã đăng nhập chưa
            if (Session["User"] != null)
            {
                string username = Session["User"].ToString();
                string role = Session["Role"].ToString();

                
                lblUser.Text = "Xin chào, " + username;

               
                btnregister.Visible = false;
                btnlogin.Visible = false;

                btnLogout.Visible = true;
                HyperLink3.Visible = true;


            }
            else
            {
               
                btnlogin.Visible = true;
                btnregister.Visible = false;

                lblUser.Visible = false;
                btnLogout.Visible = false;
                HyperLink3.Visible = false;
            }

           
            if (!IsPostBack)
            {
                LoadThuoc();
                LoadBinhLuan();
            }
        }

        private void LoadThuoc(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT 
                T.Macaythuoc, 
                T.Tencaythuoc, 
                T.Tenkhoahoc, 
                P.TenLoaiCayThuoc AS Loaicaythuoc, 
                C.Tencongdung AS CongDung, 
                T.Bophandung, 
                T.Ngaythem, 
                T.Images
            FROM 
                THUOC T
            INNER JOIN 
                PHANLOAI P ON T.Loaicaythuoc = P.Maloai
            INNER JOIN 
                CONGDUNG C ON T.Congdung = C.Macongdung";
                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " WHERE Tencaythuoc LIKE @keyword";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(keyword))
                {
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvThuoc.DataSource = dt;
                gvThuoc.DataBind();
            }
        }

        protected void btnTimkiem_Click(object sender, EventArgs e)
        {
            LoadThuoc(txtTimkiem.Text.Trim());
        }

        protected void gvThuoc_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvThuoc.PageIndex = e.NewPageIndex;
            LoadThuoc(txtTimkiem.Text.Trim());
        }

        protected void btnBinhLuan_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu người dùng chưa đăng nhập
            if (Session["User"] == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Bạn cần đăng nhập để bình luận.');", true);
                return;
            }

            string username = Session["User"].ToString();
            string noidung = txtcomment.Text.Trim();

            if (!string.IsNullOrEmpty(noidung))
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "INSERT INTO BinhLuan (NoiDung, Username) VALUES (@noidung, @username)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@noidung", noidung);
                    cmd.Parameters.AddWithValue("@username", username);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    txtcomment.Text = "";
                    LoadBinhLuan();
                }
            }
        }


        private void LoadBinhLuan()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT NoiDung, Username FROM BinhLuan ORDER BY Id DESC"; // thêm ORDER BY nếu cần
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptComments.DataSource = dt;
                rptComments.DataBind();
            }
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
           
            Response.Redirect("Login.aspx");
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btnregister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }

        protected void btnTrangchu_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx");
        }

        protected void btnBaiviet_Click(object sender, EventArgs e)
        {
            Response.Redirect("Baiviet.aspx");
        }

        protected void btnTaikhoan_Click(object sender, EventArgs e)
        {
            Response.Redirect("Taikhoan.aspx");
        }

    }
}
