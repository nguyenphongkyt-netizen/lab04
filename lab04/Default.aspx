<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="lab04.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>QUẢN LÝ NHÂN VIÊN</h2>
            <asp:HyperLink ID="qlNhanVien" runat="server" NavigateUrl="qlNhanVien.aspx">Quản lý nhân viên</asp:HyperLink>
            <br />
            <asp:HyperLink ID="qlPhongBan" runat="server" NavigateUrl="qlPhongBan.aspx">Quản lý phòng ban</asp:HyperLink>
        </div>
    </form>
</body>
</html>
