using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.IO;


namespace Website_Thongtincaythuocnam
{
    public partial class Admin : System.Web.UI.Page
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

                
            }
            else
            {
                Response.Redirect("Login.aspx");

            }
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




    }
}