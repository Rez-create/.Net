<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="UserAuthentication.aspx.cs" Inherits="Class_Portfolio.UserAuthentication" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="Registration Number"></asp:Label>
    <br />
    <asp:TextBox ID="txtRegnumber" runat="server" BorderColor="Black" Height="50px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label>
    <br />
    <asp:TextBox ID="txtPassword" runat="server" BorderColor="Black" Height="50px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Button ID="btnLogin" runat="server" BorderColor="Black" Height="50px" OnClick="btnLogin_Click" Text="Login" Width="100%" />
    <br />
    <br />
    <asp:Label ID="lblLogin" runat="server" Text="Label"></asp:Label>
    <br />
    <br />
</asp:Content>
