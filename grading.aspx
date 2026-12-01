<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="grading.aspx.cs" Inherits="Class_Portfolio.grading" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="CAT marks (out of 10)"></asp:Label>
            <br />
            <asp:TextBox ID="txtCat" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label2" runat="server" Text="Attendance (out of 5)"></asp:Label>
            <br />
            <asp:TextBox ID="txtAttendance" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label3" runat="server" Text="Project (out of 25)"></asp:Label>
            <br />
            <asp:TextBox ID="txtProject" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label4" runat="server" Text="Exam (out of 60)"></asp:Label>
            <br />
            <asp:TextBox ID="txtExam" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnComputeGrade" runat="server" OnClick="btnComputeGrade_Click" Text="Compute Grade" />
            <br />
            <br />
            <asp:Literal ID="litOutput" runat="server"></asp:Literal>
        </div>
    </form>
</body>
</html>
