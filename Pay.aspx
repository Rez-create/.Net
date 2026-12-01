<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pay.aspx.cs" Inherits="Class_Portfolio.Pay" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Enter overtime hours"></asp:Label>
            <br />
            <asp:TextBox ID="txtOhours" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnComputePay" runat="server" OnClick="btnComputePay_Click" Text="Compute Pay" />
            <br />
            <br />
            <asp:Literal ID="litFixedAllowance" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litOvertimePay" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litGrossPay" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litPaye" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litSha" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litHousingLevy" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litNSSF" runat="server"></asp:Literal>
            <br />
            <asp:Literal ID="litNetPay" runat="server"></asp:Literal>
        </div>
    </form>
</body>
</html>
