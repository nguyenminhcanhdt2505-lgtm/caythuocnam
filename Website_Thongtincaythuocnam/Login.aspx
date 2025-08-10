<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="hhLogin.Login" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Đăng nhập vào hệ thống quản lý thuốc nam</title>
    <link href="css/Login.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login">
            <h2>Đăng nhập</h2>
            <div class="Account">
                <label for="username">Tên đăng nhập:</label>
                <asp:TextBox ID="txtuser" runat="server"></asp:TextBox>

            </div>
            <div class="Account">
                <label for="password">Mật khẩu:</label>
                <asp:TextBox ID="txtpass" runat="server" TextMode="Password"></asp:TextBox>

            </div>
            <div class="Account">
               <%-- <asp:hiddenfield id="hiddentoken" runat="server" />--%>
                <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" OnClick="btnLogin_Click" CssClass="button" />
            </div>
            <div class="forgot-password">
                <a href="Register.aspx">bạn chưa có tài khoản? Đăng ký ngay</a>
            </div>
        </div>
    </form>
</body>
</html>
