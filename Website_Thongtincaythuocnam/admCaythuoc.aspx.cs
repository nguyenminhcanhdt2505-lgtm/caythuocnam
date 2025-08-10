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
    public partial class admCaythuoc : System.Web.UI.Page
    {
        
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=KETTHUMON_ASPX;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                KiemTraDangNhap();   
                LoadCaythuoc();
                LoadDropdowns();
               
               
            }
            
           
        }

        

        private void KiemTraDangNhap()
        {
            if (Session["User"] != null)
            {
                string username = Session["User"].ToString();
                string role = Session["Role"].ToString();

                btnThemThuoc.Visible = true;
                btnCapnhat.Visible = false;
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
                conn.Open();

               
                SqlCommand cmd1 = new SqlCommand("SELECT Lieudung FROM THUOC", conn);
                using (SqlDataReader reader = cmd1.ExecuteReader())
                {
                    ddlLieudung.DataSource = reader;
                    ddlLieudung.DataTextField = "Lieudung";
                    ddlLieudung.DataBind();
                }
               

                conn.Close(); 
                conn.Open();

                
                SqlCommand cmd2 = new SqlCommand("SELECT  Congdung FROM THUOC", conn);
                ddlCongdung.DataSource = cmd2.ExecuteReader();
                ddlCongdung.DataTextField = "Congdung";
                //ddlCongdung.DataValueField = "Macongdung";
                ddlCongdung.DataBind();
            }
        }

        private void LoadCaythuoc()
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

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvThuoc.DataSource = dt;
                gvThuoc.DataBind(); // Bắt buộc
                
            }
        }

        protected void btnThemThuoc_Click(object sender, EventArgs e)
        {
            string ten = txtTencaythuoc.Text.Trim();
            string khoaHoc = txtTenkhoahoc.Text.Trim();

            string LieuDung = ddlLieudung.SelectedValue;
            

            string congDung = ddlCongdung.SelectedValue;

            string boPhan = txtBophandung.Text.Trim();
            
            // Kiểm tra bắt buộc
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(khoaHoc) || string.IsNullOrEmpty(boPhan) ||
                ddlLieudung.SelectedIndex == -1 || ddlCongdung.SelectedIndex == -1)
            {
                Response.Write("<script>alert('Vui lòng nhập đầy đủ thông tin cây thuốc.');</script>");
                
                return;
            }

            

            
            string imageFile = "";
            // Xử lý hình ảnh tải lên
            if (fileImage.HasFile)
            {
                string fileExtension = System.IO.Path.GetExtension(fileImage.FileName).ToLower();
                if (fileExtension == ".jpg" || fileExtension == ".png" || fileExtension == ".jpeg")
                {
                    imageFile = "~/Images/" + fileImage.FileName;
                    fileImage.SaveAs(Server.MapPath(imageFile));
                    imageFile = fileImage.FileName;  // Chỉ lấy tên file
                }
                else
                {
                    Response.Write("<script>alert('Vui lòng chọn ảnh định dạng JPG, PNG hoặc JPEG');</script>");
                    return;
                }
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd;

                if (string.IsNullOrEmpty(txtMaThuoc.Text)) // thêm mới
                {
                    cmd = new SqlCommand(@"
                INSERT INTO THUOC(Tencaythuoc, Tenkhoahoc, Lieudung, Congdung, Bophandung, Ngaythem, Images)
                VALUES (@ten, @khoahoc, @lieudung, @congdung, @bophandung, GETDATE(), @images)", conn);
                }
                else // cập nhật
                {
                    cmd = new SqlCommand(@"
                UPDATE THUOC SET 
                    Tencaythuoc=@ten, Tenkhoahoc=@khoahoc, Lieudung=@lieudung, 
                    Congdung=@congdung, Bophandung=@bophandung, Images=@images
                WHERE Macaythuoc=@ma", conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaThuoc.Text);
                }

                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@khoahoc", khoaHoc);
                cmd.Parameters.AddWithValue("@lieudung", LieuDung);
                cmd.Parameters.AddWithValue("@congdung", congDung);
                cmd.Parameters.AddWithValue("@bophandung", boPhan);
                cmd.Parameters.AddWithValue("@images", imageFile);

                cmd.ExecuteNonQuery();
            }
            Response.Write("<script>alert('Đã lưu cây thuốc!');</script>");
            
            ClearForm();
            LoadCaythuoc();

        }

        private void ClearForm()
        {
            txtMaThuoc.Text = "";
            txtTencaythuoc.Text = "";
            txtTenkhoahoc.Text = "";
            txtBophandung.Text = "";
            imgPreview.ImageUrl = "";
            ddlLieudung.ClearSelection();
            ddlCongdung.ClearSelection();
        }

        

        protected void gvThuoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
            int index = Convert.ToInt32(e.CommandArgument);
            string maThuoc = gvThuoc.DataKeys[index].Value.ToString();

            if (e.CommandName == "EditThuoc")
            {
                btnThemThuoc.Visible = false;
                btnCapnhat.Visible = true;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM THUOC WHERE Macaythuoc=@ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maThuoc);
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtMaThuoc.Text = dr["Macaythuoc"].ToString();
                        txtTencaythuoc.Text = dr["Tencaythuoc"].ToString();
                        txtTenkhoahoc.Text = dr["Tenkhoahoc"].ToString();
                        ddlLieudung.Text = dr["Lieudung"].ToString();
                        ddlCongdung.Text = dr["Congdung"].ToString();
                        txtBophandung.Text = dr["Bophandung"].ToString();
                        imgPreview.ImageUrl = "~/Images/" + dr["Images"].ToString();

                    }
                }
            }
            else if (e.CommandName == "DeleteThuoc")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM THUOC WHERE Macaythuoc=@ma", conn);
                    cmd.Parameters.AddWithValue("@ma", maThuoc);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCaythuoc();
                Response.Write("<script>alert('Đã xoá cây thuốc.');</script>");
               
            }
        }

        protected void btnCapnhat_Click(object sender, EventArgs e)
        {
            string ten = txtTencaythuoc.Text.Trim();
            string khoaHoc = txtTenkhoahoc.Text.Trim();
            //string loai = txtLoaicaythuoc.Text.Trim();
            //string congDung = txtCongdung.Text.Trim();

            string LieuDung = ddlLieudung.SelectedValue;
            string congDung = ddlCongdung.SelectedValue;
            //...

            string boPhan = txtBophandung.Text.Trim();
            
            // Kiểm tra bắt buộc
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(khoaHoc) || string.IsNullOrEmpty(boPhan) ||
                ddlLieudung.SelectedIndex == -1 || ddlCongdung.SelectedIndex == -1)
            {
                Response.Write("<script>alert('Vui lòng nhập đầy đủ thông tin cây thuốc.');</script>");
                
                return;
            }



            string imageFile = "";
            // Xử lý hình ảnh tải lên
            if (fileImage.HasFile)
            {
                string fileExtension = System.IO.Path.GetExtension(fileImage.FileName).ToLower();
                if (fileExtension == ".jpg" || fileExtension == ".png" || fileExtension == ".jpeg")
                {
                    imageFile = "~/Images/" + fileImage.FileName;
                    fileImage.SaveAs(Server.MapPath(imageFile));
                    imageFile = fileImage.FileName;  // Chỉ lấy tên file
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
                conn.Open();
                SqlCommand cmd;

                if (string.IsNullOrEmpty(txtMaThuoc.Text)) // thêm mới
                {
                    cmd = new SqlCommand(@"
                INSERT INTO THUOC(Tencaythuoc, Tenkhoahoc, Lieudung, Congdung, Bophandung, Ngaythem, Images)
                VALUES (@ten, @khoahoc, @lieudung, @congdung, @bophandung, GETDATE(), @images)", conn);
                }
                else // cập nhật
                {
                    cmd = new SqlCommand(@"
                UPDATE THUOC SET 
                    Tencaythuoc=@ten, Tenkhoahoc=@khoahoc, Lieudung=@lieudung, 
                    Congdung=@congdung, Bophandung=@bophandung, Images=@images
                WHERE Macaythuoc=@ma", conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaThuoc.Text);
                }

                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@khoahoc", khoaHoc);
                cmd.Parameters.AddWithValue("@lieudung", LieuDung);
                cmd.Parameters.AddWithValue("@congdung", congDung);
                cmd.Parameters.AddWithValue("@bophandung", boPhan);
                cmd.Parameters.AddWithValue("@images", imageFile);

                cmd.ExecuteNonQuery();
            }
            Response.Write("<script>alert('Đã cập nhật cây thuốc thành công!');</script>");
           
            ClearForm();
            LoadCaythuoc();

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