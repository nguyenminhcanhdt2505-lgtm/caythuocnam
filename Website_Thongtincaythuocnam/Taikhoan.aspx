<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Taikhoan.aspx.cs" Inherits="Website_Thongtincaythuocnam.Taikhoan" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Thông tin tài khoản</title>
    <link href="css/Index.css" rel="stylesheet" />
</head>
<body>

    <form id="form2" runat="server">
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

             
                <div class="event">
                    <asp:LinkButton ID="btnTrangchu" runat="server" OnClick="btnTrangchu_Click">Trang chủ</asp:LinkButton>
                    <asp:LinkButton ID="btnBaiviet" runat="server" OnClick="btnBaiviet_Click">Bài viết</asp:LinkButton>
                    <asp:LinkButton ID="btnTaikhoan" runat="server" OnClick="btnTaikhoan_Click">Tài khoản</asp:LinkButton>

                   
                </div>


         <div class="container">
            <h1>Thông tin tài khoản</h1>
             
            <asp:Label ID="lblThongTin" runat="server"               
                       Text="Chưa cập nhật thông tin, vui lòng cập nhật thông tin cá nhân">
            </asp:Label>
            <asp:Label ID="lblthongtin2" runat="server" Text="*" 
           Style="color:red; font-weight:bold;">
            </asp:Label>
                 
             
            <asp:Label ID="lblThongTin3" runat="server"               
                       Text="Bạn chưa đăng nhập">
            </asp:Label>
            <asp:Label ID="lblthongtin4" runat="server" Text="*" 
           Style="color:red; font-weight:bold;">
            </asp:Label>
                 


        </div>
       

    </form>
</body>
</html>

