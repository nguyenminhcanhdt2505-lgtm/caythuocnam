using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;


namespace hhLogin
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //    if (!IsPostBack)
            //    {

            //        //Sinh token ngẫu nhiên và lưu vào session
            //        string csrfToken = Guid.NewGuid().ToString();
            //        Session["CsrfToken"] = csrfToken;
            //        hiddentoken.Value = csrfToken;


            //    }
        }

        //private string HashPassword(string password)
        //{
        //    using (var sha256 = System.Security.Cryptography.SHA256.Create())
        //    {
        //        byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        //        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        //    }
        //}


        

        protected void btnLogin_Click(object sender, EventArgs e)
        {




            //string sessionToken = Session["CsrfToken"].ToString();
            //string formToken = hiddentoken.Value;

            //if (sessionToken != formToken)
            //{
            //    Response.Write("<script>alert('CSRF token không hợp lệ!');</script>");
            //    return;
            //}



            string username = txtuser.Text.Trim();
            string password = txtpass.Text.Trim();
            

            string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM TAIKHOAN WHERE Username = @Username AND Password = @Password ";
                //string query = "SELECT * FROM TAIKHOAN WHERE Username = '" + username + "' AND Password = '" + password + "'";
                SqlCommand cmd = new SqlCommand(query, conn);

                //Dùng SqlParameter thay vì nối chuỗi
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);  // hash

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    string role = reader["Role"].ToString();  // Kiểm tra quyền của tài khoản

                   

                    Session["User"] = username;
                    Session["Role"] = role;

                    if (role == "admin")
                    {

                        Response.Redirect("Admin.aspx"); // Chuyển đến trang admin nếu là Admin
                    }
                    else
                    {

                        Response.Redirect("Index.aspx"); // Chuyển đến trang chính nếu là user
                    }

                }

                else
                {
                    Response.Write("<script>alert('Thông tin đăng nhập không đúng hoặc tài khoản không hoạt động!');</script>");
                }
            }
        }
    }
}