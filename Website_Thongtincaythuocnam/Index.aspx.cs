using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;


namespace Website_Thongtincaythuocnam
{
    public partial class Index : Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] != null)
            {
                string username = Session["User"].ToString();
                string role = Session["Role"].ToString();

                // Hiển thị tên người dùng
                //lblUser.Text = "Xin chào, " + username;
                lblUser.Text = "Xin chào " + Session["User"].ToString();


           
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
            
            ////Sinh token ngẫu nhiên và lưu vào session
            //string csrfToken = Guid.NewGuid().ToString();
            //Session["CsrfToken"] = csrfToken;
            //hiddentoken.Value = csrfToken;

            //XSS
            if (!IsPostBack)
            {

                
    //// Xóa header chống clickjacking
    //Response.Headers.Remove("X-Frame-Options");

    //// Nếu muốn chắc chắn
    //Response.Headers.Set("X-Frame-Options", "");

    //// Hoặc: Response.Headers["X-Frame-Options"] = null;

               


                string keyword = Request.QueryString["keyword"];
                if (!string.IsNullOrEmpty(keyword))
                {

                    //Response.Write(keyword);     //XSS
                    Response.Write(Server.HtmlEncode(keyword));

                    if (!IsPostBack && !string.IsNullOrEmpty(keyword))
                    {
                        txtTimkiem.Text = Server.HtmlEncode(keyword);
                    }



                    
                    if (keyword.Contains("<script>") || keyword.Contains("onerror") || keyword.Contains("alert"))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Lỗi rồi nhé');", true);
                    }
                     
                }

                //string comment = Request.QueryString["comment"];
                //if (!string.IsNullOrEmpty(comment) && Session["User"] != null)
                //{
                //    string username = Session["User"].ToString();

                //    using (SqlConnection conn = new SqlConnection(connStr))
                //    {
                //        string query = "INSERT INTO BinhLuan (NoiDung, Username) VALUES (@noidung, @username)";
                //        SqlCommand cmd = new SqlCommand(query, conn);
                //        cmd.Parameters.AddWithValue("@noidung", comment);
                //        cmd.Parameters.AddWithValue("@username", username);

                //        conn.Open();
                //        cmd.ExecuteNonQuery();
                //        conn.Close();

                //        LoadBinhLuan();
                //    }


                //}

                //if (!string.IsNullOrEmpty(Request.QueryString["comment"]))
                //{
                //    Response.Write("<script>alert('Không được gửi bình luận qua URL!');</script>");
                //}



                else
                {
                    LoadThuoc();
                }


                LoadBinhLuan();
            }
           
           
        }

        private void LoadThuoc(string keyword = "")
        {
            
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT 
                Macaythuoc, 
                Tencaythuoc, 
                Tenkhoahoc, 
                Lieudung,
                Congdung,
                Bophandung, 
                Ngaythem, 
                Images
            FROM 
                THUOC ";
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
            //string sessionToken = Session["CsrfToken"].ToString();
            //string formToken = hiddentoken.Value;

            //if (sessionToken != formToken)
            //{
            //    Response.Write("<script>alert('CSRF token không hợp lệ!');</script>");
            //    return;
            //}

            string keyword = txtTimkiem.Text.Trim();
          
            //Response.Write(keyword);
            Response.Write(Server.HtmlEncode(keyword));
            LoadThuoc();
            
        }

        protected void gvThuoc_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvThuoc.PageIndex = e.NewPageIndex;
            LoadThuoc(txtTimkiem.Text.Trim());
        }

        protected void btnBinhLuan_Click(object sender, EventArgs e)
        {
            //string sessionToken = Session["CsrfToken"].ToString();
            //string formToken = hiddentoken.Value;

            //if (sessionToken != formToken)
            //{
            //    Response.Write("<script>alert('CSRF token không hợp lệ!');</script>");
            //    return;
            //}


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

      //Encode chống XSS
        /*
        protected string HtmlEncode(object input)
        {
 
            return Server.HtmlEncode(input.ToString());
        }
        */

        protected void btnLogout_Click(object sender, EventArgs e)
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
            Response.Redirect("Login.aspx"); 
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

        protected void btnlogin_Click(object sender, EventArgs e)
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
            Response.Redirect("Login.aspx");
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
            Response.Redirect("Register.aspx"); 
        }
       
        

    }
}
