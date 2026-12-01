<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="second.aspx.cs" Inherits="Class_Portfolio.second" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblError" runat="server" Text="Label"></asp:Label>
            <br />
            <br />
            <asp:Label ID="Label1" runat="server" Text="Basic Pay"></asp:Label>
            <br />
            <asp:TextBox ID="basicPay" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label2" runat="server" Text="Commutter Allowance"></asp:Label>
            <br />
            <asp:TextBox ID="comAllowance" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label3" runat="server" Text="House Allowance"></asp:Label>
            <br />
            <asp:TextBox ID="houseAllowance" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnCompute" runat="server" OnClick="btnCompute_Click" Text="Compute" />
            <br />
            <br />
            <asp:Label ID="lblnetPay" runat="server" Text="Label"></asp:Label>
            <br />
            <asp:Label ID="lblgrossPay" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
