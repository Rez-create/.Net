<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="EmployeePay.aspx.cs" Inherits="Class_Portfolio.EmployeePay" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <asp:Label ID="Label1" runat="server" Text="Select Job Title"></asp:Label>
    <br />
    <asp:DropDownList ID="ddlJobTitle" runat="server" Height="20px" Width="242px">
        <asp:ListItem Value="Engineer"></asp:ListItem>
        <asp:ListItem Value="Intern"></asp:ListItem>
        <asp:ListItem Value="Database Admin"></asp:ListItem>
    </asp:DropDownList>
    <br />
    <br />
    <asp:Button ID="btnEmployeePay" runat="server" Height="20px" OnClick="btnEmployeePay_Click" Text="Display Employee Pay" Width="242px" />
    <br />
    <br />
    <asp:Label ID="lblBasic" runat="server" Text="Label"></asp:Label>
    <br />
    <asp:Label ID="lblHousing" runat="server" Text="Label"></asp:Label>
    <br />
    <asp:Label ID="lblTransport" runat="server" Text="Label"></asp:Label>
    <br />
    <asp:Label ID="lblGross" runat="server" Text="Label"></asp:Label>
    <br />
    <br />
</asp:Content>
