using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;

namespace Website_Thongtincaythuocnam
{
    public partial class Baiviet : System.Web.UI.Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            //Sinh token ngẫu nhiên và lưu vào session
            string csrfToken = Guid.NewGuid().ToString();
            Session["CsrfToken"] = csrfToken;
            hiddentoken.Value = csrfToken;
            
            

   
        
    

            if (!IsPostBack)
            {
                KiemTraDangNhap();
                LoadBaiviet();
                LoadBinhLuan();
                Comment();

            }
        }

        private void KiemTraDangNhap()
        {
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
        }

        private void Comment()
        {
            string comment = Request.QueryString["comment"];

            //Phòng CSRF
            string token = Request.QueryString["token"];

            if (!string.IsNullOrEmpty(comment) && Session["User"] != null)

              
           
            {
                string sessionToken = Session["CsrfToken"].ToString();

                // Kiểm tra token từ URL có khớp với token đã sinh không
                if (token != sessionToken)
                {
                    Response.Write("<script>alert('Token không hợp lệ, không thể gửi bình luận!');</script>");
                    return;
                }

                string username = Session["User"].ToString();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "INSERT INTO BinhLuan (NoiDung, Username) VALUES (@noidung, @username)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@noidung", comment);
                    cmd.Parameters.AddWithValue("@username", username);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    LoadBinhLuan();
                }
            }
        }


        private void LoadBaiviet(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT 
                B.Mabaiviet, 
                B.Tenbaiviet, 
                B.Noidung, 
                B.Ngaydang, 
                T.Username AS Matk,
                B.Images
            FROM 
                BAIVIET B
            INNER JOIN 
                TAIKHOAN T ON B.Matk = T.Matk";

                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " WHERE B.Tenbaiviet LIKE @keyword";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(keyword))
                {
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBaiviet.DataSource = dt;
                gvBaiviet.DataBind();
            }
        }


        

        protected void gvThuoc_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBaiviet.PageIndex = e.NewPageIndex;
            LoadBaiviet(txtTimkiem.Text.Trim());
        }

        protected void btnBinhLuan_Click(object sender, EventArgs e)
        {

            string sessionToken = Session["CsrfToken"] as string;
            string formToken = Request.Form["hiddentoken"];

            if (string.IsNullOrEmpty(sessionToken) || formToken != sessionToken)
            {
                Response.Write("<script>alert('CSRF token không hợp lệ!');</script>");
                return;
            }

           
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
        protected void btnTimkiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimkiem.Text.Trim();

           // Response.Write(keyword);
            Response.Write(Server.HtmlEncode(keyword));


            LoadBaiviet(keyword);

        }

        private void LoadBinhLuan()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT NoiDung, Username FROM BinhLuan ORDER BY Id DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptComments.DataSource = dt;
                rptComments.DataBind();
            }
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

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            //Session.Clear();
            //Session.Abandon();
            Response.Redirect("Login.aspx");
        }
        protected void btnlogin_Click(object sender, EventArgs e)
        {
           // Session.Clear(); // Xóa tất cả dữ liệu phiên làm việc
           // Session.Abandon(); // Kết thúc phiên làm việc

           ////  Xóa cookie ASP.NET_SessionId trên client
           // if (Request.Cookies["ASP.NET_SessionId"] != null)
           // {
           //     HttpCookie cookie = new HttpCookie("ASP.NET_SessionId", "");
           //     cookie.Expires = DateTime.Now.AddDays(-1); // làm cookie hết hạn
           //     Response.Cookies.Add(cookie);
           // }
            Response.Redirect("Login.aspx"); // Quay về trang đăng nhập
        }

        protected void btnregister_Click(object sender, EventArgs e)
        {
            //Session.Clear(); // Xóa tất cả dữ liệu phiên làm việc
            //Session.Abandon(); // Kết thúc phiên làm việc
            //// Xóa cookie ASP.NET_SessionId trên client
            //if (Request.Cookies["ASP.NET_SessionId"] != null)
            //{
            //    HttpCookie cookie = new HttpCookie("ASP.NET_SessionId", "");
            //    cookie.Expires = DateTime.Now.AddDays(-1); // làm cookie hết hạn
            //    Response.Cookies.Add(cookie);
            //}
            Response.Redirect("Register.aspx"); // Quay về trang đăng nhập
        }
    }
}