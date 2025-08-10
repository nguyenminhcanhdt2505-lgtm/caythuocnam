using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;



namespace EditPass
{
    public partial class EditPassword : System.Web.UI.Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)

        {
            //phòng Clickjacking
            Response.AddHeader("X-Frame-Options", "DENY");
            Response.AddHeader("Content-Security-Policy", "frame-ancestors 'none';");
            if (Request.HttpMethod == "GET" && Request.QueryString.Count > 0)
            {
                Response.Write("<script>alert('Không được phép thay đổi dữ liệu qua URL (GET)!');</script>");
                Response.End();
            }


            KiemTraDangNhap();

            // phòng chống Clickjacking 
            //Response.AddHeader("X-Frame-Options", "DENY"); // Hoặc "SAMEORIGIN"  
            //Response.AddHeader("Content-Security-Policy", "frame-ancestors 'none';");
            if (!IsPostBack)
            {
                if (Session["CSRFToken"] != null)
                {
                    csrfToken.Value = Session["CSRFToken"].ToString();
                }


                if (!string.IsNullOrEmpty(Request.QueryString["txtpassword"]) ||
                    !string.IsNullOrEmpty(Request.QueryString["txtconfirmPassword"]))
                {
                    Response.Write("<script>alert('Không được thay đổi mật khẩu luận qua URL!');</script>");
                }



                if (Request.HttpMethod == "GET" && Request.QueryString["btnEditPassword"] != null)
                {
                    string username = Session["User"] != null ? Session["User"].ToString() : null;
                    if (string.IsNullOrEmpty(username))
                    {
                        Response.Redirect("Login.aspx");
                        return;
                    }

                    string newPassword = Request.QueryString["txtpassword"];
                    string confirmPassword = Request.QueryString["txtconfirmPassword"];

                    if (newPassword != confirmPassword)
                    {
                        Response.Write("<script>alert('Mật khẩu không khớp.');</script>");
                        return;
                    }

                    string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        string updateQuery = "UPDATE TAIKHOAN SET Password = @Password WHERE Username = @Username";
                        SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn);
                        cmdUpdate.Parameters.AddWithValue("@Password", newPassword);
                        cmdUpdate.Parameters.AddWithValue("@Username", username);

                        conn.Open();
                        cmdUpdate.ExecuteNonQuery();
                       
                    }
                }

                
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
       
        protected void btnEditPassword_Click(object sender, EventArgs e)
            {
                string sessionToken = Session["CSRFToken"].ToString();
                string formToken = csrfToken.Value;

                if (sessionToken == null || formToken == null || sessionToken != formToken)
                {
                    Response.Write("<script>alert('Yêu cầu không hợp lệ!');</script>");
                    return;
                }

                // CSRF token đúng → xử lý tiếp

                

                string username = Session["User"].ToString();
                if (string.IsNullOrEmpty(username))
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                string newPassword = txtpassword.Text.Trim();
                string confirmPassword = txtconfirmPassword.Text.Trim();

                if (newPassword != confirmPassword)
                {
                    Response.Write("<script>alert('Mật khẩu mới và xác nhận mật khẩu không khớp.');</script>");
                    return;
                }

                string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string updateQuery = "UPDATE TAIKHOAN SET Password = @Password WHERE Username = @Username";
                    SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn);
                    cmdUpdate.Parameters.AddWithValue("@Password", newPassword);
                    cmdUpdate.Parameters.AddWithValue("@Username", username);

                    conn.Open();
                    cmdUpdate.ExecuteNonQuery();
                    lblthongbao.Text = "Cập nhật mật khẩu thành công!";

                }
            }


    }
}