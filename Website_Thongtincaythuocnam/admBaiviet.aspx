<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admBaiviet.aspx.cs" Inherits="Website_Thongtincaythuocnam.admBaiviet" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản lý bài viết</title>
    <link href="css/adm.css" rel="stylesheet" />
   
</head>
<body>
    <form id="form1" runat="server">

        <div class="formAdmin">
            <div class="header">
                TRANG QUẢN TRỊ
            </div>
            <div class="container">


                <div class="formadm">
                    <div id="addPlant" >
                         
                 <div id="return">
                            <asp:LinkButton ID="Admin" runat="server" OnClick="Admin_Click" CssClass="btn-return">Trở về</asp:LinkButton>

                           
                        </div>
                        <h2>Quản lý bài viết</h2>
                        <div class="form-container">
                        

                        <asp:TextBox ID="txtMabaiviet" runat="server" Placeholder="Mã bài viết" Visible="false"></asp:TextBox><br />
                        <asp:TextBox ID="txtTenbaiviet" runat="server" Placeholder="Tiêu đề bài viết" Width="100%" /><br />
                        <br />
                        <asp:TextBox ID="txtNoidung" runat="server" TextMode="MultiLine" Rows="6" Width="100%" Placeholder="Nội dung bài viết" /><br />
                        <br />
                        <asp:DropDownList ID="ddlCaythuoc" runat="server" Width="100%"></asp:DropDownList>
                        <asp:Image ID="imgPreview" runat="server" Width="500px" />

                        <asp:FileUpload ID="fileBaivietImg" runat="server" /><br />
                        <br />

                        <asp:Button ID="btnThemBaiviet" runat="server" Text="Đăng bài viết" OnClick="btnThemBaiviet_Click" />
                        <asp:Button ID="btnCapnhatBaiviet" runat="server" Text="Cập nhật bài viết" OnClick="btnCapnhatBaiviet_Click" Visible="false" />

                         <br />
                        <asp:Label ID="lblThongbaoBaiviet" runat="server" ForeColor="Green" />

                      
                             </div>
                        <asp:GridView ID="gvBaiviet" runat="server" AutoGenerateColumns="False"
                            AllowPaging="True" PageSize="5"
                            OnPageIndexChanging="gvBaiviet_PageIndexChanging"
                            OnRowCommand="gvBaiviet_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="Mabaiviet" HeaderText="Mã bài viết" />
                                <asp:BoundField DataField="Tenbaiviet" HeaderText="Tên bài viết" />
                                <asp:BoundField DataField="Ngaydang" HeaderText="Ngày đăng" />
                                <asp:BoundField DataField="Noidung" HeaderText="Nội dung" />
                                <asp:BoundField DataField="Username" HeaderText="Người đăng" />
                                <asp:TemplateField HeaderText="Hình ảnh">
                                    <ItemTemplate>
                                        <asp:Image ID="Images" runat="server" ImageUrl='<%# "~/Baiviet/" + Eval("Images") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Hành động">
                                    <ItemTemplate>
                                        <asp:Button ID="btnSua" runat="server" Text="Sửa" CommandName="Sua" CommandArgument='<%# Eval("Mabaiviet") %>' />
                                        <asp:Button ID="btnXoa" runat="server" Text="Xoá" CommandName="Xoa" CommandArgument='<%# Eval("Mabaiviet") %>' OnClientClick="return confirm('Bạn có chắc muốn xoá?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
