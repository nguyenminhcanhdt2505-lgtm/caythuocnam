using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Website_Thongtincaythuocnam
{
    public partial class Taikhoan : System.Web.UI.Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KiemTraDangNhap();
                
                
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
                lblThongTin.Visible = true;
                lblthongtin2.Visible = true;
                lblThongTin3.Visible = false;
                lblthongtin4.Visible = false;
            }
            else
            {
                btnlogin.Visible = true;
                btnregister.Visible = false;
                lblUser.Visible = false;
                btnLogout.Visible = false;
                HyperLink3.Visible = false;
                lblThongTin.Visible = false;
                lblthongtin2.Visible = false;
                lblThongTin3.Visible = true;
                lblthongtin4.Visible = true;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            //Session.Clear();
            //Session.Abandon();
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
            Session.Clear(); // Xóa tất cả dữ liệu phiên làm việc
            Session.Abandon(); // Kết thúc phiên làm việc

            // Xóa cookie ASP.NET_SessionId trên client
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                HttpCookie cookie = new HttpCookie("ASP.NET_SessionId", "");
                cookie.Expires = DateTime.Now.AddDays(-1); // làm cookie hết hạn
                Response.Cookies.Add(cookie);
            }
            Response.Redirect("Login.aspx"); // Quay về trang đăng nhập
        }

        protected void btnregister_Click(object sender, EventArgs e)
        {
            Session.Clear(); // Xóa tất cả dữ liệu phiên làm việc
            Session.Abandon(); // Kết thúc phiên làm việc
            // Xóa cookie ASP.NET_SessionId trên client
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                HttpCookie cookie = new HttpCookie("ASP.NET_SessionId", "");
                cookie.Expires = DateTime.Now.AddDays(-1); // làm cookie hết hạn
                Response.Cookies.Add(cookie);
            }
            Response.Redirect("Register.aspx"); // Quay về trang đăng nhập
        }
    }
}