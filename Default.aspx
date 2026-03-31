<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Seat_Allocation._Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Velammal College of Engineering and Technology</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background: linear-gradient(to bottom, #eef2f3, #8e9eab);
            margin: 0;
            padding: 0;
        }

      .header {
    background-color: white;
    padding: 30px;
}

.header-content {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 20px; /* Space between logo and text */
    flex-wrap: wrap; /* Allows wrapping on smaller screens */
}

.header-content img {
    height: 100px;
    width: 100px;
}

.header-content h1 {
    font-size: 30px;
    color: black;
    margin: 0;
}


        .login-box {
            width: 350px;
            background: #fff;
            margin: 80px auto;
            padding: 40px;
            border-radius: 15px;
            box-shadow: 0 0 20px rgba(0, 0, 0, 0.1);
            text-align: center;
        }

        .login-box h2 {
            margin-bottom: 25px;
            color: #2c3e50;
        }

        input[type=text], input[type=password] {
            width: 90%;
            padding: 10px;
            margin: 10px 0;
            border: 1px solid #ccc;
            border-radius: 6px;
        }

        input[type=submit], .login-button {
            padding: 10px 30px;
            border: none;
            background-color: #3498db;
            color: white;
            border-radius: 6px;
            cursor: pointer;
            font-size: 14px;
            margin-top: 15px;
        }

        input[type=submit]:hover {
            background-color: #2980b9;
        }

        .message {
            margin-top: 15px;
            font-weight: bold;
        }
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
      <div class="header">
    <div class="header-content">
        <img src="https://tse4.mm.bing.net/th?id=OIP.eGY7vN_Qm4FAipn9UeuliAAAAA&amp;pid=Api&amp;P=0&amp;h=180" alt="VCET Logo"/>
        <h1>Velammal College of Engineering and Technology</h1>
    </div>
</div>

        <div class="login-box">
            <h2>Admin Login</h2>
            <asp:Label ID="lblUsername" runat="server" Text="Username:" AssociatedControlID="txtUsername" /><br />
            <asp:TextBox ID="txtUsername" runat="server" /><br />
            <asp:Label ID="lblPassword" runat="server" Text="Password:" AssociatedControlID="txtPassword" /><br />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /><br />
            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="login-button" OnClick="btnLogin_Click" /><br />
            <asp:Label ID="lblMessage" runat="server" CssClass="message" />
        </div>
    </form>
</body>
</html>
