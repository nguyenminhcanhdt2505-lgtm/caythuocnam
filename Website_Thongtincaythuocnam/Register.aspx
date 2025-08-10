<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="hhRegister.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đăng ký tài khoản</title>
    <link href="css/Register.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="register">
            <h2>Đăng ký tài khoản</h2>
            
            <div class="Account">
                <label for="username">Tên đăng nhập:</label>
                <asp:TextBox ID="txtusername" runat="server" CssClass="Account" />
            </div>
            
            <div class="Account">
                <label for="password">Mật khẩu:</label>
                <asp:TextBox ID="txtpassword" runat="server" TextMode="Password" CssClass="Account" />
            </div>
            
            <div class="Account">
                <label for="confirmPassword">Xác nhận mật khẩu:</label>
                <asp:TextBox ID="txtconfirmPassword" runat="server" TextMode="Password" CssClass="Account" />
            </div>
            
            <div class="Account">
                <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" OnClick="btnRegister_Click" CssClass="button" PostBackUrl="~/Register.aspx" />
            </div>

            <div class="login-link">
                <a href="Login.aspx">Đã có tài khoản? Đăng nhập ngay</a>
            </div>
        </div>

    </form>
</body>
</html>
