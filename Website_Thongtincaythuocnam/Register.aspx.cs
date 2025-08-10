using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace hhRegister
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            string confirmPassword = txtconfirmPassword.Text.Trim();

            if (password != confirmPassword)
            {
                Response.Write("<script>alert('Mật khẩu và xác nhận mật khẩu không khớp.');</script>");
            }
            else
            {
                // Lấy thông tin quyền của người dùng hiện tại từ Session
                string userRole = "user";  // Mặc định là 'user'

                if (Session["Role"] != null && Session["Role"].ToString() == "admin")
                {
                    // Nếu người dùng có quyền 'admin', cho phép tạo tài khoản admin
                    userRole = "admin";
                }

                string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string checkUserQuery = "SELECT COUNT(*) FROM TAIKHOAN WHERE Username = @Username";
                    SqlCommand cmdCheck = new SqlCommand(checkUserQuery, conn);
                    cmdCheck.Parameters.AddWithValue("@Username", username);
                    conn.Open();

                    int userCount = (int)cmdCheck.ExecuteScalar();
                    if (userCount > 0)
                    {
                        Response.Write("<script>alert('Tên đăng nhập đã tồn tại.');</script>");
                    }
                    else
                    {
                        // Mã hóa mật khẩu
                        string hashedPassword = password;

                        // Câu lệnh INSERT không có trường Status
                        string insertQuery = "INSERT INTO TAIKHOAN (Username, Password, Role) VALUES (@Username, @Password, @Role)";
                        SqlCommand cmdInsert = new SqlCommand(insertQuery, conn);
                        cmdInsert.Parameters.AddWithValue("@Username", username);
                        cmdInsert.Parameters.AddWithValue("@Password", hashedPassword);
                        cmdInsert.Parameters.AddWithValue("@Role", userRole);
                        cmdInsert.ExecuteNonQuery();
                        Response.Write("<script>alert('Đăng ký thành công!');</script>");
                    }
                }
            }
        }

    }
}