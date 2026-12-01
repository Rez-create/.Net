<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="RadioButtonList.aspx.cs" Inherits="Class_Portfolio.RadioButtonList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
        <asp:ListItem Value="Mpesa"></asp:ListItem>
        <asp:ListItem Value="Cash"></asp:ListItem>
        <asp:ListItem Value="Airtel Money"></asp:ListItem>
    </asp:RadioButtonList>
    <asp:Label ID="lblPayment" runat="server" Text="Label"></asp:Label>
</asp:Content>
