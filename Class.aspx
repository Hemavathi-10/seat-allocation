<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Class.aspx.cs" Inherits="Seat_Allocation.ClassPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Class Management</title>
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

        .form-section {
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            width: 100%;
            max-width: 500px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
            
        }
       
        label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
        }

        .form-section input[type="text"],
        .form-section input[type="checkbox"] {
            width: 100%;
            padding: 6px;
            border: 1px solid #ccc;
            border-radius: 4px;
            margin-bottom: 15px;
        }

        .btn {
            padding: 8px 16px;
            border: none;
            border-radius: 4px;
            background: #007acc;
            color: #fff;
            cursor: pointer;
            margin: 5px;
            text-align:center;
            width:80%;
            margin-left:50px;
            margin-right:50px;
           
        }

        .btn:hover {
            background: #005f99;
        }

        .message {
            color: green;
            font-weight: bold;
        }

        .error {
            color: red;
            font-weight: bold;
        }

        .grid-container {
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            width: 100%;
            max-width: 700px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
            overflow-x: auto;
        }

        .grid-container .aspNet-GridView {
            width: 100%;
            border-collapse: collapse;
        }

        .grid-container .aspNet-GridView th,
        .grid-container .aspNet-GridView td {
            border: 1px solid #ddd;
            padding: 8px;
            text-align: left;
        }

        .grid-container .aspNet-GridView th {
            background-color: #f2f2f2;
            color: #333;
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
            <h2>Class Management</h2>

            <div class="form-section">
                <label>Class No:</label>
                <asp:TextBox ID="txtClassNo" runat="server"></asp:TextBox>

                <label>Capacity:</label>
                <asp:TextBox ID="txtCapacity" runat="server"></asp:TextBox>

    <span style="display:inline-block;">
    <label for="chkActive">Active:</label>
    <asp:CheckBox ID="chkActive" runat="server" />
    </span>
              
                <asp:Button ID="btnAdd" runat="server" style="display:block;" Text="Add" OnClick="btnAdd_Click" CssClass="btn" />
                <asp:Button ID="btnUpdate" runat="server" style="display:block;" Text="Update" OnClick="btnUpdate_Click" CssClass="btn" />
                <asp:Button ID="btnDelete" runat="server" style="display:block;" Text="Delete" OnClick="btnDelete_Click" CssClass="btn" />
                <asp:Button ID="btnClear" runat="server" style="display:block;"  Text="Clear" OnClick="btnClear_Click" CssClass="btn" />
                
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>

            <div class="grid-container">
                <asp:GridView ID="gvClasses" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="gvClasses_SelectedIndexChanged" CssClass="aspNet-GridView">
                    <Columns>
                        <asp:BoundField DataField="Class_no" HeaderText="Class No" />
                        <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
                        <asp:BoundField DataField="Active_flag" HeaderText="Active" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Select" />
                    </Columns>
                </asp:GridView>
                

            </div>
        </div>
    </form>
   

</body>
</html>
