<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="Website_Thongtincaythuocnam.Admin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Trang quản trị</title>
    <link href="css/Admin.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">TRANG QUẢN TRỊ</div>

        <div class="container">

            <asp:LinkButton ID="btnadmCaythuoc" runat="server" OnClick="btnadmCaythuoc_Click">Quản lý cây thuốc</asp:LinkButton>

            <asp:LinkButton ID="btnadmBaiviet" runat="server" OnClick="btnadmBaiviet_Click">Quản lý bài viết</asp:LinkButton>

            <asp:LinkButton ID="btnadmBinhluan" runat="server" OnClick="btnadmBinhluan_Click">Quản lý bình luận</asp:LinkButton>


        </div>
    </form>
</body>
</html>
