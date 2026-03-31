<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Seat_Allocation.Dashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>
    <style>
        body {
            margin: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(to bottom, #eef2f3, #8e9eab);
            background-repeat: no-repeat;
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

        .container {
            display: flex;
            justify-content: center;
            padding: 40px 20px;
        }

        .dashboard-box {
            background: #ffffff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 6px 20px rgba(0,0,0,0.1);
            max-width: 600px;
            width: 100%;
        }

        .class-title {
            font-size: 22px;
            text-align: center;
            margin-bottom: 30px;
            color: #34495e;
        }

        .class-buttons {
            display: flex;
            flex-direction: column;
            gap: 12px;
        }

        .dashboard-button {
            padding: 14px;
            font-size: 16px;
            border: none;
            border-radius: 10px;
            background: #e8f5e9;
            color: #1b5e20;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.1);
            cursor: pointer;
            transition: background 0.3s, transform 0.2s, box-shadow 0.3s;
            width: 100%;
        }

        .dashboard-button:hover {
            background: #a5d6a7;
            transform: translateY(-2px);
            box-shadow: 0 6px 16px rgba(0, 0, 0, 0.15);
        }

        .gridview-style {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0 12px;
        }

        .gridview-style th {
            background-color: #f1f8e9;
            color: #2e7d32;
            text-align: center;
            padding: 14px;
            font-size: 16px;
            border-radius: 12px 12px 0 0;
            border: none;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
        }

        .gridview-style td {
            background-color: #ffffff;
            text-align: center;
            padding: 14px;
            font-size: 15px;
            color: #2c3e50;
            border-radius: 12px;
            border: none;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
            transition: transform 0.2s ease, box-shadow 0.3s ease;
        }

        .grid-link {
            background-color: #c8e6c9;
            padding: 10px 18px;
            text-decoration: none;
            color: #1b5e20;
            font-weight: bold;
            border-radius: 12px;
            transition: background-color 0.3s ease, transform 0.2s ease;
            display: inline-block;
            border: none;
            width: 500px;
        }

        .grid-link:hover {
            background-color: #81c784;
            transform: scale(1.05);
            cursor: pointer;
        }

        .btn-success { background-color: #4CAF50 !important; color: white; }
        .btn-warning { background-color: #FFEB3B !important; color: black; }
        .btn-danger { background-color: #F44336 !important; color: white; }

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
            </div>
        </div>

        <div class="container">
            <div class="dashboard-box">
                <div class="dashboard-title">Select Class</div>
                <asp:GridView ID="gvDashboard" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="Class_no" CssClass="gridview-style"
                    OnRowCommand="gvDashboard_RowCommand"
                    OnRowDataBound="gvDashboard_RowDataBound">  <%-- ✅ ADDED EVENT --%>
                    <Columns>
                        <asp:TemplateField HeaderText="Class No">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkClassNo" runat="server"
                                    Text='<%# Eval("Class_no") %>'
                                    CommandName="SelectClass"
                                    CommandArgument='<%# Eval("Class_no") %>'
                                    CssClass="grid-link" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
