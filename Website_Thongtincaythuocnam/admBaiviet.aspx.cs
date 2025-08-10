using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace Website_Thongtincaythuocnam
{
    public partial class admBaiviet : System.Web.UI.Page
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KiemTraDangNhap();
                LoadDropdowns();
                LoadBaiviet();
               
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

                btnThemBaiviet.Visible = true;
                btnCapnhatBaiviet.Visible = false;
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        private void LoadDropdowns()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Macaythuoc, Tencaythuoc FROM THUOC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlCaythuoc.DataSource = dt;
                ddlCaythuoc.DataTextField = "Tencaythuoc";
                ddlCaythuoc.DataValueField = "Macaythuoc";
                ddlCaythuoc.DataBind();
            }
        }

        private void LoadBaiviet()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT B.Mabaiviet, B.Tenbaiviet, B.Noidung, B.Ngaydang, T.Username, B.Images 
                    FROM BAIVIET B 
                    INNER JOIN TAIKHOAN T ON B.Matk = T.Matk";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvBaiviet.DataSource = dt;
                gvBaiviet.DataBind();
            }
        }
         private void ClearForm()
        {
            txtMabaiviet.Text = "";
            txtTenbaiviet.Text = "";
            txtNoidung.Text = "";
            ddlCaythuoc.ClearSelection();
            imgPreview.ImageUrl = "";
            btnThemBaiviet.Visible = true;
            btnCapnhatBaiviet.Visible = false;
        }


         private void ThemBaiviet()
         {
             string tenbaiviet = txtTenbaiviet.Text.Trim();
             string noidung = txtNoidung.Text.Trim();
             int caythuoc = int.Parse(ddlCaythuoc.SelectedValue);

             string imageFile = "";
             // Xử lý hình ảnh tải lên
             if (fileBaivietImg.HasFile)
             {
                 string fileExtension = System.IO.Path.GetExtension(fileBaivietImg.FileName).ToLower();
                 if (fileExtension == ".jpg" || fileExtension == ".png" || fileExtension == ".jpeg")
                 {
                     imageFile = "~/Baiviet/" + fileBaivietImg.FileName;
                     fileBaivietImg.SaveAs(Server.MapPath(imageFile));
                     imageFile = fileBaivietImg.FileName;  // Chỉ lấy tên file
                 }
                 else
                 {
                     Response.Write("<script>alert('Vui lòng chọn ảnh định dạng JPG, PNG hoặc JPEG');</script>");
                     return;
                 }
             }

             int matk = int.Parse(Session["Matk"].ToString());

             using (SqlConnection conn = new SqlConnection(connStr))
             {
                 SqlCommand cmd = new SqlCommand(@"
            INSERT INTO BAIVIET (Tenbaiviet, Noidung, Ngaydang, Images, Matk, Macaythuoc)
            VALUES (@tenbaiviet, @noidung, GETDATE(), @image, @matk, @caythuoc)", conn);

                 cmd.Parameters.AddWithValue("@tenbaiviet", tenbaiviet);
                 cmd.Parameters.AddWithValue("@noidung", noidung);
                 cmd.Parameters.AddWithValue("@image", imageFile);
                 cmd.Parameters.AddWithValue("@matk", matk);
                 cmd.Parameters.AddWithValue("@caythuoc", caythuoc);

                 conn.Open();
                 cmd.ExecuteNonQuery();
             }
             Response.Write("<script>alert('Đã thêm bài viết!');</script>");
            // lblThongbaoBaiviet.Text = "Đã thêm bài viết!";
             ClearForm();
             LoadBaiviet();
         }

         private void CapnhatBaiviet()
         {
             string tenbaiviet = txtTenbaiviet.Text.Trim();
             string noidung = txtNoidung.Text.Trim();
             int caythuoc = int.Parse(ddlCaythuoc.SelectedValue);

             string imageFile = "";
             // Xử lý hình ảnh tải lên
             if (fileBaivietImg.HasFile)
             {
                 string fileExtension = System.IO.Path.GetExtension(fileBaivietImg.FileName).ToLower();
                 if (fileExtension == ".jpg" || fileExtension == ".png" || fileExtension == ".jpeg")
                 {
                     imageFile = "~/Baiviet/" + fileBaivietImg.FileName;
                     fileBaivietImg.SaveAs(Server.MapPath(imageFile));
                     imageFile = fileBaivietImg.FileName;  // Chỉ lấy tên file


                 }
                 else
                 {
                     Response.Write("<script>alert('Vui lòng chọn ảnh định dạng JPG, PNG hoặc JPEG');</script>");
                     return;
                 }
             }
             else
             {
                 // Không có ảnh mới → giữ ảnh cũ từ ImageUrl
                 if (!string.IsNullOrEmpty(imgPreview.ImageUrl))
                 {
                     imageFile = System.IO.Path.GetFileName(imgPreview.ImageUrl);
                 }
                 else
                 {
                     imageFile = ""; // hoặc null nếu bạn muốn xóa ảnh
                 }
             }


             using (SqlConnection conn = new SqlConnection(connStr))
             {
                 SqlCommand cmd = new SqlCommand(@"
            UPDATE BAIVIET SET
                Tenbaiviet = @tenbaiviet,
                Noidung = @noidung,
                Images = @image,
                Macaythuoc = @caythuoc
            WHERE Mabaiviet = @mabaiviet", conn);

                 cmd.Parameters.AddWithValue("@tenbaiviet", tenbaiviet);
                 cmd.Parameters.AddWithValue("@noidung", noidung);
                 cmd.Parameters.AddWithValue("@image", imageFile);
                 cmd.Parameters.AddWithValue("@caythuoc", caythuoc);
                 cmd.Parameters.AddWithValue("@mabaiviet", txtMabaiviet.Text);

                 conn.Open();
                 cmd.ExecuteNonQuery();
             }
            Response.Write("<script>alert('Đã cập nhật bài viết!');</script>");
             //lblThongbaoBaiviet.Text = "Đã cập nhật bài viết!";
             ClearForm();
             LoadBaiviet();
         }

        protected void btnThemBaiviet_Click(object sender, EventArgs e)
        {
            ThemBaiviet();

        }
        

        protected void gvBaiviet_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            lblThongbaoBaiviet.Text = "";
            int mabaiviet = Convert.ToInt32(e.CommandArgument);
            

            if (e.CommandName == "Sua")
            {
                btnThemBaiviet.Visible = false;
                btnCapnhatBaiviet.Visible = true;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM BAIVIET WHERE Mabaiviet=@id", conn);
                    cmd.Parameters.AddWithValue("@id", mabaiviet);
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtMabaiviet.Text = dr["Mabaiviet"].ToString();
                        txtTenbaiviet.Text = dr["Tenbaiviet"].ToString();
                        txtNoidung.Text = dr["Noidung"].ToString();
                        ddlCaythuoc.SelectedValue = dr["Macaythuoc"].ToString();
                        imgPreview.ImageUrl = "~/Baiviet/" + dr["Images"].ToString();

                        


                    }
                }
            }
            else if (e.CommandName == "Xoa")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM BAIVIET WHERE Mabaiviet=@id", conn);
                    cmd.Parameters.AddWithValue("@id", mabaiviet);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                Response.Write("<script>alert('Đã xoá bài viết');</script>");
                //lblThongbaoBaiviet.Text = "Đã xoá bài viết.";
                LoadBaiviet();
            }
        }

        protected void btnCapnhatBaiviet_Click(object sender, EventArgs e)
        {
            CapnhatBaiviet();
        }

       

        protected void gvBaiviet_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBaiviet.PageIndex = e.NewPageIndex;
            LoadBaiviet();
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
