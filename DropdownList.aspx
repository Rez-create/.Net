<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="DropdownList.aspx.cs" Inherits="Class_Portfolio.DropdownList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:DropDownList ID="ddlNationality" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlNationality_SelectedIndexChanged">
        <asp:ListItem Selected="True" Value="Select your Nationality"></asp:ListItem>
        <asp:ListItem Value="Kenya"></asp:ListItem>
        <asp:ListItem Value="Uganda"></asp:ListItem>
        <asp:ListItem Value="Tanzania"></asp:ListItem>
        <asp:ListItem Value="South Sudan"></asp:ListItem>
        <asp:ListItem Value="Malawi"></asp:ListItem>
        <asp:ListItem Value="DR Congo"></asp:ListItem>
    </asp:DropDownList>
    &nbsp;<br />
    <br />
    <br />
    <asp:Label ID="lblNationality" runat="server" Text="Label"></asp:Label>
    <br />
</asp:Content>
