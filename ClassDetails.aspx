<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ClassDetails.aspx.cs" Inherits="Seat_Allocation.ClassDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Class Details</title>
    <style>
        body {
            font-family: Arial;
            background-color: #f4f4f4;
           margin:0;
           padding:0;
                  
        }

        .form-container {
            background-color: #fff;
            padding: 40px;
            border-radius: 12px;
            box-shadow: 0 6px 20px rgba(0,0,0,0.1);
            width: 500px;
            text-align: center;
        }

        h2 {
            color: #333;
            margin-bottom: 25px;
        }

        .label-container {
            margin-bottom: 20px;
            font-size: 18px;
            color: #0066cc;
        }

        .dropdown {
            width: 100%;
            padding: 10px;
            margin-bottom: 20px;
            font-size: 16px;
        }

        .submit-container {
            margin-top: 10px;
        }

        .submit-container input {
            background-color: #28a745;
            color: white;
            padding: 10px 24px;
            font-size: 16px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
        }

        .submit-container input:hover {
            background-color: #218838;
        }

        .selection-label {
            margin-top: 20px;
            color: #444;
            font-size: 16px;
        }

        .gridview-container {
            margin-top: 30px;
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
        .content-wrapper {
    min-height: calc(100vh - 80px); /* full height minus header */
    display: flex;
    justify-content: center;
    align-items: center;
    padding: 40px;
    box-sizing: border-box;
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
        <div class="content-wrapper">
        <div class="form-container">
            <h2>Class Details</h2>

            <div class="label-container">
                <asp:Label ID="lblClassNo" runat="server" />
            </div>

            <h3><label>Select Dept 1:</label></h3>
            <asp:DropDownList ID="ddlDept1" runat="server" CssClass="dropdown" />
            <h3><label>Select Dept 2:</label></h3>
            <asp:DropDownList ID="ddlDept2" runat="server" CssClass="dropdown" />

            <div class="submit-container">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            </div>

            <asp:Label ID="lblSelection" runat="server" CssClass="selection-label" />

            <!-- Result List to show shuffled students -->
            <div class="gridview-container">
                <h3>Shuffled Students List:</h3>
                <asp:GridView ID="gvShuffledStudents" runat="server" AutoGenerateColumns="false" CssClass="dropdown">
                    <Columns>
                        <asp:BoundField DataField="Stu_id" HeaderText="Student ID" />
                        <asp:BoundField DataField="Stu_name" HeaderText="Student Name" />
                    </Columns>
                </asp:GridView>
                <div class="gridview-container">
    <h3>Shuffled Students List:</h3>
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="dropdown">
        <Columns>
            <asp:BoundField DataField="Stu_id" HeaderText="Student ID" />
            <asp:BoundField DataField="Stu_name" HeaderText="Student Name" />
        </Columns>
    </asp:GridView>

    <!-- 📌 Add the Generate PDF button here -->
    <div class="submit-container" style="margin-top:20px;">
        <asp:Button ID="btnGeneratePDF" runat="server" Text="Generate PDF" OnClick="btnGeneratePDF_Click" />
    </div>
</div>

            </div>
        </div>
            </div>
    </form>
</body>
</html>
