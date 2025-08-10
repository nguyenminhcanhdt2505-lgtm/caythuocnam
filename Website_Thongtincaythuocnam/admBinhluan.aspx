<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admBinhluan.aspx.cs" Inherits="Website_Thongtincaythuocnam.admBinhluan" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản lý bình luận</title>
    <link href="css/admBinhluan.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="formAdmin">
            <div class="header">
                TRANG QUẢN TRỊ
            </div>
            <div class="container">




                <div class="formadm">
                    <div id="addPlant">
                        <div id="return">
                            <asp:LinkButton ID="Admin" runat="server" OnClick="Admin_Click" CssClass="btn-return">Trở về</asp:LinkButton>


                        </div>

                        <div class="form-container">
                            <h2>Quản lý bình luận</h2>
                            <asp:GridView ID="gvBinhLuan" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" OnRowDeleting="gvBinhLuan_RowDeleting">
                                <Columns>
                                    <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                                    <asp:BoundField DataField="Username" HeaderText="Người dùng" />
                                    <asp:BoundField DataField="Noidung" HeaderText="Nội dung" />
                                    <asp:BoundField DataField="Thoigian" HeaderText="Thời gian" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                                    <asp:CommandField ShowDeleteButton="True" DeleteText="Xoá" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
