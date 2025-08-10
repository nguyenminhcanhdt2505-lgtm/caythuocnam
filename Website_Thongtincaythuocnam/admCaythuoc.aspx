<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="admCaythuoc.aspx.cs" Inherits="Website_Thongtincaythuocnam.admCaythuoc" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Quản lý cây thuốc</title>
    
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
                    <div id="addPlant">
                        <div id="return">
                            <asp:LinkButton ID="Admin" runat="server" OnClick="Admin_Click" CssClass="btn-return">Trở về</asp:LinkButton>

                           
                        </div>
                        <h2>Quản lý cây thuốc</h2>
                        <div class="form-container">
                            
                            <asp:TextBox ID="txtMaThuoc" runat="server" Placeholder="Mã thuốc" Visible="false"></asp:TextBox><br />
                            <asp:TextBox ID="txtTencaythuoc" runat="server" Placeholder="Tên cây thuốc"></asp:TextBox><br />
                            <asp:TextBox ID="txtTenkhoahoc" runat="server" Placeholder="Tên khoa học"></asp:TextBox><br />
                            <asp:DropDownList ID="ddlLieudung" runat="server"></asp:DropDownList><br />
                            <asp:DropDownList ID="ddlCongdung" runat="server"></asp:DropDownList><br />
                            <asp:TextBox ID="txtBophandung" runat="server" Placeholder="Bộ phận dùng"></asp:TextBox><br />
                            <asp:Image ID="imgPreview" runat="server" Width="500px" /><br />
                            <asp:FileUpload ID="fileImage" runat="server" /><br />
                            <asp:Button ID="btnThemThuoc" runat="server" Text="Thêm cây thuốc" OnClick="btnThemThuoc_Click" />
                            <asp:Button ID="btnCapnhat" runat="server" Text="Cập nhật cây thuốc" OnClick="btnCapnhat_Click" />
                            
                        </div>


                        <asp:GridView ID="gvThuoc" runat="server" AutoGenerateColumns="False" OnRowCommand="gvThuoc_RowCommand" DataKeyNames="Macaythuoc">
                            <Columns>
                                <asp:BoundField DataField="Tencaythuoc" HeaderText="Tên cây thuốc" />
                                <asp:BoundField DataField="Tenkhoahoc" HeaderText="Tên khoa học" />
                                
                                <asp:BoundField DataField="CongDung" HeaderText="Công dụng" />
                                <asp:BoundField DataField="LieuDung" HeaderText="Liều dùng" />
                                <asp:BoundField DataField="Bophandung" HeaderText="Bộ phận dùng" />

                                <asp:TemplateField HeaderText="Hình ảnh">
                                    <ItemTemplate>
                                        <asp:Image ID="Images" runat="server" ImageUrl='<%# "~/Images/" + Eval("Images") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="EditThuoc" Text="Sửa" ButtonType="Button" />
                                <asp:ButtonField CommandName="DeleteThuoc" Text="Xoá" ButtonType="Button" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>


            </div>
        </div>



    </form>
</body>
</html>

