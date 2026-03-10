<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="adminreport.aspx.cs" Inherits="nexora.reports.adminreport" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Report</title>
    <link rel="stylesheet" href="<%= ResolveUrl("~/assets/reports/css/style.css") %>" />

    <style>
        body {
            background: #0a0a0a;
            color: #fff;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .glass-bg {
            padding: 20px;
        }

        /* Modal styles */
        .modal-overlay {
            position: fixed;
            inset: 0;
            background: rgba(0,0,0,0.75);
            display: none; /* hidden by default */
            justify-content: center;
            align-items: flex-start;
            padding-top: 60px;
            z-index: 9999;
        }

        .modal-content {
            background: #111;
            padding: 20px;
            border-radius: 10px;
            width: 90%;
            max-width: 1100px;
            max-height: 80vh;
            overflow: auto;
            border: 1px solid rgba(255,255,255,0.15);
        }

        .modal-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 15px;
        }

        .modal-header h2 {
            margin: 0;
            color: #fff;
        }

        .modal-close {
            cursor: pointer;
            font-size: 22px;
            color: #fff;
            padding: 2px 8px;
            border-radius: 4px;
        }

        .modal-close:hover {
            background: rgba(255,255,255,0.15);
        }

        .glass-table {
            width: 100%;
            border-collapse: collapse;
        }

        .glass-table th,
        .glass-table td {
            padding: 6px 8px;
            border: 1px solid rgba(255,255,255,0.08);
            color: #fff;
        }

        .glass-table th {
            background: rgba(255,255,255,0.06);
            font-weight: 600;
        }

        .glass-table tr:nth-child(even) {
            background: rgba(255,255,255,0.03);
        }

        .btn-download {
            color: #60a5fa;
            text-decoration: underline;
            font-size: 12px;
        }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <!-- NAVBAR -->
    <nav class="navbar">
        <div class="nav-logo">NEXORA</div>
        <ul class="nav-links">
            <li><a href="../admindashboard.aspx" class="active">HOME</a></li>
            <!-- Opens pending-data modal -->
            <li><a href="#" onclick="openDataModal(); return false;">VIEW PENDING</a></li>
            <li><a href="../logout.aspx" class="logout">Logout</a></li>
        </ul>
    </nav>

    <!-- MAIN CONTENT -->
    <div class="glass-bg">
        <!-- Approved / live data -->
        <asp:Label ID="lblApprovedInfo" runat="server" CssClass="msg" />
        <asp:GridView ID="gv"
                      runat="server"
                      CssClass="glass-table"
                      AutoGenerateColumns="true"
                      BorderWidth="1"
                      GridLines="Both"
                      DataKeyNames="DOCUMENT_DTL"
                      OnRowDataBound="Grid_RowDataBound">
        </asp:GridView>
    </div>

    <!-- MODAL OVERLAY WITH PENDING GRID -->
    <div id="dataModal" class="modal-overlay">
        <div class="modal-content">
            <div class="modal-header">
                <h2>Pending Submissions</h2>
                <span class="modal-close" onclick="closeDataModal()">&times;</span>
            </div>

            <asp:Label ID="lblPendingInfo" runat="server" CssClass="msg" />

            <asp:GridView ID="gvPending"
                          runat="server"
                          CssClass="glass-table"
                          AutoGenerateColumns="true"
                          BorderWidth="1"
                          GridLines="Both"
                          DataKeyNames="DOCUMENT_DTL"
                          OnRowDataBound="Grid_RowDataBound"
                          OnRowCommand="gvPending_RowCommand">
                <Columns>
                    <%-- Approve button column --%>
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnApprove"
                                            runat="server"
                                            Text="Approve"
                                            CssClass="btn-approve"
                                            CommandName="ApproveDoc"
                                            CommandArgument='<%# Eval("DOCUMENT_DTL") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</form>

<script>
    // Show modal
    function openDataModal() {
        document.getElementById('dataModal').style.display = 'flex';
    }

    // Hide modal
    function closeDataModal() {
        document.getElementById('dataModal').style.display = 'none';
    }

    // Close when clicking outside content
    window.onclick = function (event) {
        var modal = document.getElementById('dataModal');
        if (event.target === modal) {
            closeDataModal();
        }
    };

    // If you want it to auto-open on page load, uncomment:
    // window.onload = function () {
    //     openDataModal();
    // };
</script>
</body>
</html>