<%@ Page Language="C#" ValidateRequest="false" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="EditPassword.aspx.cs" Inherits="EditPass.EditPassword" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Thay đổi mật khẩu</title>
    <link href="css/Register.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="register">
            <h2>Thay đổi mật khẩu</h2>
            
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
                <asp:HiddenField ID="csrfToken" runat="server" />
                <asp:Button ID="btnEditPassword" runat="server" Text="Xác nhận" OnClick="btnEditPassword_Click" CssClass="button" PostBackUrl="~/EditPassword.aspx" />
            </div>

            <div class="login-link">
                <a href="Index.aspx">Trở về</a>
            </div>
            <div>

                <asp:Label ID="lblthongbao" runat="server"></asp:Label>

            </div>
        </div>

    </form>
</body>
</html>
