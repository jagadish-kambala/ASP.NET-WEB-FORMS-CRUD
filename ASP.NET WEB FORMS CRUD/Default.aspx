<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ASP.NET_WEB_FORMS_CRUD.Default" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>ASP.NET Web Forms CRUD</title>
</head>

<body>

<form id="form1" runat="server">

    <div>

        <h2>Employee CRUD Operations</h2>

        <asp:Label ID="lblId"
                   runat="server"
                   Text="Employee Id">
        </asp:Label>

        <asp:TextBox ID="txtId"
                     runat="server">
        </asp:TextBox>

        <br /><br />

        <asp:Label ID="lblName"
                   runat="server"
                   Text="Employee Name">
        </asp:Label>

        <asp:TextBox ID="txtName"
                     runat="server">
        </asp:TextBox>

        <br /><br />

        <asp:Label ID="lblSalary"
                   runat="server"
                   Text="Salary">
        </asp:Label>

        <asp:TextBox ID="txtSalary"
                     runat="server">
        </asp:TextBox>

        <br /><br />

        <asp:Label ID="lblDept"
                   runat="server"
                   Text="Department">
        </asp:Label>

        <asp:TextBox ID="txtDept"
                     runat="server">
        </asp:TextBox>

        <br /><br />

        <asp:Button ID="btnInsert"
                    runat="server"
                    Text="Insert"
                    OnClick="btnInsert_Click" />

        <asp:Button ID="btnUpdate"
                    runat="server"
                    Text="Update"
                    OnClick="btnUpdate_Click" />

        <asp:Button ID="btnDelete"
                    runat="server"
                    Text="Delete"
                    OnClick="btnDelete_Click" />

        <asp:Button ID="btnSelect"
                    runat="server"
                    Text="Select"
                    OnClick="btnSelect_Click" />

        <br /><br />

        <asp:GridView ID="GridView1"
                      runat="server"
                      AutoGenerateColumns="true">
        </asp:GridView>

    </div>

</form>

</body>
</html>