<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Student.aspx.cs" Inherits="Seat_Allocation.Student" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Management</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background: #f0f2f5;
            margin: 0;
            padding: 0;
        }

        .wrapper {
            display: flex;
            flex-direction: column;
            align-items: center;
            padding: 40px 20px;
        }

        h2 {
            color: #333;
            margin-bottom: 20px;
        }

        .form-container, .grid-container {
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            width: 100%;
            max-width: 500px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }

        .form-container table {
            width: 100%;
        }

        .form-container td {
            padding: 8px;
        }

        .form-container input, .form-container select {
            width: 100%;
            padding: 6px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }

        .btn {
            padding: 8px 16px;
            border: none;
            border-radius: 4px;
            background: #007acc;
            color: #fff;
            cursor: pointer;
            margin: 2px;
        }

        .btn:hover {
            background: #005f99;
        }

        .grid-container {
            overflow-x: auto;
        }

        .grid-container .aspNet-GridView {
            width: 100%;
        }
         .dropdown {
            width: 100%;
            padding: 10px;
            margin-bottom: 20px;
            font-size: 16px;
        }
            
        .dashboard-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 20px 40px;
            background: #ffffff;
            box-shadow: 0 6px 15px rgba(0, 0, 0, 0.1);
            border-bottom: 1px solid #e0e0e0;
        }

        .dashboard-title {
            font-size: 28px;
            font-weight: bold;
            color: #2c3e50;
        }

        .dashboard-menus a {
            margin-left: 15px;
            text-decoration: none;
            color: #333;
            font-weight: 500;
            padding: 6px 12px;
            border-radius: 4px;
            transition: background 0.3s;
        }

        .dashboard-menus a:hover {
            background-color: #e0f7fa;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
                <div class="dashboard-header">
    <h2 class="dashboard-title">Admin Dashboard</h2>
    <div class="dashboard-menus">
        <asp:HyperLink ID="lnkStudent" runat="server" NavigateUrl="~/Student.aspx" Text="Student" />
        <asp:HyperLink ID="lnkClass" runat="server" NavigateUrl="~/Class.aspx" Text="Class" />
        <asp:HyperLink ID="lnkDept" runat="server" NavigateUrl="~/Dept.aspx" Text="Dept" />
        <asp:HyperLink ID="lnkHome" runat="server" NavigateUrl="~/Dashboard.aspx" Text="Home" />
    </div>
</div>
        <div class="wrapper">
            <h2>Student Details</h2>

            <div class="form-container">
                <table>
                    <tr>
                        <td>Student ID:</td>
                        <td><asp:TextBox ID="txtStuID" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>Student Name:</td>
                        <td><asp:TextBox ID="txtStuName" runat="server"  /></td>
                    </tr>
                    <tr>
                        <td>Department:</td>
                        <td>
                            <asp:DropDownList ID="ddlDept" runat="server" CssClass="dropdown">
                               
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>Active:</td>
                        <td><asp:CheckBox ID="chkActive" runat="server" /></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: center;">
                            <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn" OnClick="btnAdd_Click" />
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn" OnClick="btnUpdate_Click" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn" OnClick="btnDelete_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" OnClick="btnClear_Click" />
                        </td>
                    </tr>
                </table>
            </div>
<asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>


            <div class="grid-container">
                <asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="False" DataKeyNames="Stu_id"
                    OnSelectedIndexChanged="gvStudents_SelectedIndexChanged" CssClass="aspNet-GridView">
                    <Columns>
                      
                        <asp:BoundField DataField="Stu_id" HeaderText="Student ID" />
                        <asp:BoundField DataField="Stu_name" HeaderText="Student Name" />
                        <asp:BoundField DataField="Dept_name" HeaderText="Department" />
                        <asp:BoundField DataField="ActiveFlag" HeaderText="Active" />
                        <asp:CommandField ShowSelectButton="True" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
