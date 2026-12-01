<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="CheckBoxList.aspx.cs" Inherits="Class_Portfolio.CheckBoxList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="How did you know about us?"></asp:Label>
    <br />
    <asp:CheckBoxList ID="cblKnow" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cblKnow_SelectedIndexChanged">
        <asp:ListItem>TV</asp:ListItem>
        <asp:ListItem>News Paper</asp:ListItem>
        <asp:ListItem>Radio</asp:ListItem>
        <asp:ListItem>FaceBook</asp:ListItem>
        <asp:ListItem>LinkedIn</asp:ListItem>
    </asp:CheckBoxList>
    <br />
    <br />
    <asp:ListBox ID="lstKnow" runat="server" BackColor="Black" ForeColor="Gold" Rows="10" Width="100%"></asp:ListBox>
    <br />
    <br />
    <asp:Label ID="lblCount" runat="server" Text="Label"></asp:Label>
    <br />
</asp:Content>
