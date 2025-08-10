<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="Website_Thongtincaythuocnam.Index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Thông tin cây thuốc Nam</title>
    <link href="css/Index.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <%-- <asp:hiddenfield id="hiddentoken" runat="server" />--%>
            <div class="header-top">
                <div class="logo">
                    <asp:Image ID="Image1" runat="server" Height="80px" ImageUrl="~/icon/icon.png" />
                </div>

                <div class="contact-info">
                    <p>Điện thoại: <strong>0396945640</strong></p>
                    <p>Địa chỉ: <strong>Thanh Bình, Đồng Tháp, Việt Nam</strong></p>
                    <p>Email: <strong>lhtrung87864@gmail.com</strong></p>
                </div>

                <div class="accountMenu">
                    <asp:Label ID="lblUser" runat="server" Text="Xin chào, " Font-Bold="true" Font-Size="Large"></asp:Label>
                    <asp:LinkButton ID="btnlogin" runat="server" OnClick="btnlogin_Click">Đăng nhập</asp:LinkButton>
                    <asp:LinkButton ID="btnregister" runat="server" OnClick="btnregister_Click">Đăng ký</asp:LinkButton>
                    <asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Đăng xuất</asp:LinkButton>
                    <br />
                    <br />
                    <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/EditPassword.aspx" Visible="false">Đổi mật khẩu</asp:HyperLink>
                </div>
            </div>
        <br />

        <h1>Thông tin cây thuốc Nam</h1>

             
                <div class="event">
                    <asp:LinkButton ID="btnTrangchu" runat="server" OnClick="btnTrangchu_Click">Trang chủ</asp:LinkButton>
                    <asp:LinkButton ID="btnBaiviet" runat="server" OnClick="btnBaiviet_Click">Bài viết</asp:LinkButton>
                    <asp:LinkButton ID="btnTaikhoan" runat="server" OnClick="btnTaikhoan_Click">Tài khoản</asp:LinkButton>

                    <div class="search-container">
                        <asp:TextBox ID="txtTimkiem" runat="server" CssClass="search-input" placeholder="Tìm kiếm theo tên cây..." />
                        <asp:Button ID="btnTimkiem" runat="server" Text="Tìm kiếm" OnClick="btnTimkiem_Click" CssClass="search-btn" />
                    </div>
                </div>




        <div class="container">

            <asp:GridView ID="gvThuoc" runat="server" CssClass="grid" AutoGenerateColumns="False" AllowPaging="True"
                PageSize="5" OnPageIndexChanging="gvThuoc_PageIndexChanging">
                <Columns>
                    <asp:BoundField DataField="Macaythuoc" HeaderText="Mã cây thuốc" />
                    <asp:BoundField DataField="Tencaythuoc" HeaderText="Tên cây" />
                    <asp:BoundField DataField="Tenkhoahoc" HeaderText="Tên khoa học" />
                    
                    <asp:BoundField DataField="Congdung" HeaderText="Công dụng" />
                    <asp:BoundField DataField="Lieudung" HeaderText="Liều dùng" />
                    <asp:BoundField DataField="Bophandung" HeaderText="Bộ phận dùng" />
                    <asp:BoundField DataField="Ngaythem" HeaderText="Ngày thêm" />
                    <asp:TemplateField HeaderText="Hình ảnh">
                        <ItemTemplate>
                            <asp:Image ID="Image2" runat="server" ImageUrl='<%# "~/Images/" + Eval("Images") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

            <div class="comment-section">
                <h2>Nhận xét</h2>
                <asp:TextBox ID="txtcomment" runat="server" TextMode="MultiLine" Rows="4" CssClass="comment-box" />
                <asp:Button ID="btnBinhLuan" runat="server" Text="Gửi nhận xét" OnClick="btnBinhLuan_Click" CssClass="comment-btn" />

                <asp:Repeater ID="rptComments" runat="server">
                    <ItemTemplate>
                        <div class="comment-item">
                            <p><strong><%# Eval("Username") %></strong></p> 
                          <%-- <p><%# Eval("noidung") %></p> --%>
                          <%--<%--  phòng xss--%>--%>
                            <p><%# Server.HtmlEncode(Eval("NoiDung").ToString()) %></p>

                              
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <div>
                   <asp:HyperLink ID="HyperLink5" runat="server"  NavigateUrl="~/Test_DOM_XSS.aspx" Target="_blank">DOM XSS</asp:HyperLink>
               </div>
            </div>

         
               
        </div>
         <h3>Kết quả DOM_XSS:</h3>
                    <div id="xssTest"></div>

                        <script>
                            const params = new URLSearchParams(location.search);
                            const keyword = params.get("keyword");
                            if (keyword) {
                             
                                //document.getElementById("xssTest").innerHTML = keyword;
                                document.getElementById("xssTest").textContent = keyword;
                            }
                        </script>
    </form>
</body>
</html>
