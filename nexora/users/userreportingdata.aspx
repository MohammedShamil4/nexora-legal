<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="userreportingdata.aspx.cs" Inherits="nexora.users.userreportingdata" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Report</title>
     <link rel="stylesheet" href="<%= ResolveUrl("~/assets/reports/css/style.css") %>" />
    
</head>
<body>
    <!-- NAVBAR -->
    <nav class="navbar">
        <div class="nav-logo">NEXORA</div>
        <ul class="nav-links">
            <li><a href="../userdashboard.aspx" class="active">HOME</a></li>
            <li><a href="logout.aspx" class="logout">Logout</a></li>
        </ul>
    </nav>
    <!-- GLASS BACKGROUND WRAPPER -->
    <div class="glass-bg">
    <form id="form1" runat="server">
        <asp:GridView
            ID="gv"
            runat="server"
            CssClass="glass-table"
            AutoGenerateColumns="true"
            BorderWidth="1"
            GridLines="Both"
            OnRowDataBound="gv_RowDataBound" />
    </form>
   </div>
</body>
</html>