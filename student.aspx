<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="student.aspx.cs" Inherits="Class_Portfolio.student" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="Registration Number"></asp:Label>
    <br />
    <asp:TextBox ID="txtRegno" runat="server" BorderColor="Black" Height="25px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label2" runat="server" Text="Student Name"></asp:Label>
    <br />
    <asp:TextBox ID="txtStdName" runat="server" BorderColor="Black" Height="25px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label3" runat="server" Text="Student Email"></asp:Label>
    <br />
    <asp:TextBox ID="txtStdEmail" runat="server" BorderColor="Black" Height="25px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label6" runat="server" Text="Select Gender"></asp:Label>
    <asp:RadioButtonList ID="rblGender" runat="server" AutoPostBack="True">
        <asp:ListItem Value="Male"></asp:ListItem>
        <asp:ListItem Value="Female"></asp:ListItem>
    </asp:RadioButtonList>
    <br />
    <asp:Label ID="Label4" runat="server" Text="Mobile Number"></asp:Label>
    <br />
    <asp:TextBox ID="txtMobilenum" runat="server" BorderColor="Black" Height="25px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label5" runat="server" Text="Password"></asp:Label>
    <br />
    <asp:TextBox ID="txtPassword" runat="server" BorderColor="Black" Height="25px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label7" runat="server" Text="Confirm Password"></asp:Label>
    <br />
    <asp:TextBox ID="txtConfirmPassword" runat="server" BorderColor="Black" Height="25px" Width="100%"></asp:TextBox>
    <br />
    <br />
    <asp:Button ID="btnSave" runat="server" BorderColor="Black" Height="25px" OnClick="btnSave_Click" Text="Save Record" Width="100%" />
    <br />
    <br />
    <asp:Label ID="lblSave" runat="server" Text="Label"></asp:Label>
    <br />
</asp:Content>
