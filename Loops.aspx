<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="Loops.aspx.cs" Inherits="Class_Portfolio.Loops" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Button ID="btnForLoop" runat="server" Height="70px" OnClick="btnForLoop_Click" Text="For Loop" Width="33%" />
    <asp:Button ID="btnWhileLoop" runat="server" Height="70px" OnClick="btnWhileLoop_Click" Text="While Loop" Width="33%" />
    <asp:Button ID="btnDoWhileLoop" runat="server" Height="70px" OnClick="btnDoWhileLoop_Click" Text="Do While Loop" Width="33%" />
    <br />
    <br />
    <asp:ListBox ID="lstNumbers" runat="server" Rows="100" Width="100%"></asp:ListBox>
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
</asp:Content>
