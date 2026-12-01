<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="FindJobs.aspx.cs" Inherits="Class_Portfolio.FindJobs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <asp:Label ID="Label1" runat="server" Text="Select Job Category"></asp:Label>
    <br />
    <asp:DropDownList ID="DDLCategory" runat="server" Height="45px" Width="50%">
        <asp:ListItem Value="Accounting"></asp:ListItem>
        <asp:ListItem Value="Engineering"></asp:ListItem>
        <asp:ListItem Value="IT"></asp:ListItem>
    </asp:DropDownList>
    <br />
    <br />
    <asp:Label ID="Label2" runat="server" Text="Select Location"></asp:Label>
    <br />
    <asp:DropDownList ID="DDLLocation" runat="server" Height="20px" Width="50%">
        <asp:ListItem Value="Nairobi"></asp:ListItem>
        <asp:ListItem Value="Kisumu"></asp:ListItem>
        <asp:ListItem Value="Mombasa"></asp:ListItem>
    </asp:DropDownList>
    <br />
    <br />
    <asp:Label ID="Label3" runat="server" Text="Select Job Type"></asp:Label>
    <br />
    <asp:DropDownList ID="DDLType" runat="server" Height="23px" Width="50%">
        <asp:ListItem Enabled="False" Value="Full Time"></asp:ListItem>
        <asp:ListItem Value="Contract"></asp:ListItem>
    </asp:DropDownList>
    <br />
    <br />
    <asp:Button ID="btnSearch" runat="server" Height="24px" OnClick="btnSearch_Click" Text="Search Jobs" Width="158px" />
    <br />
    <br />
    <br />
    <asp:Label ID="lblJobs" runat="server" Text="Label"></asp:Label>
    <br />
    <br />
</asp:Content>
