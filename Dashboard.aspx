<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Class_Portfolio.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p>
        <asp:Label ID="lblWelcome" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        <asp:LinkButton ID="lbLogin" runat="server" OnClick="lbLogin_Click">View My Profile Information</asp:LinkButton>
    </p>
    <p>
        <asp:Label ID="lblRegno" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        <asp:Label ID="lblName" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        <asp:Label ID="lblEmail" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        <asp:Label ID="lblMobile" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        <asp:Label ID="lblGender" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        <asp:Label ID="lblPassword" runat="server" Text="Label"></asp:Label>
    </p>
    <p>
        &nbsp;</p>
</asp:Content>
