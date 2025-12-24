<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeanDashboard.aspx.cs" Inherits="m3.DeanDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dean/Vice-dean/President Dashboard - HR System</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }

        .header {
            background: white;
            padding: 20px 30px;
            border-radius: 15px;
            margin-bottom: 20px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.1);
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .header-left h1 {
            color: #667eea;
            font-size: 28px;
            margin-bottom: 5px;
        }

        .header-left p {
            color: #666;
            font-size: 14px;
        }

        .header-right {
            text-align: right;
        }

        .user-info {
            color: #333;
            font-size: 14px;
            margin-bottom: 10px;
        }

        .btn-logout {
            background: #f44336;
            color: white;
            padding: 10px 20px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            font-size: 14px;
            font-weight: 600;
        }

        .btn-logout:hover {
            background: #d32f2f;
        }

        .container {
            background: white;
            border-radius: 15px;
            padding: 30px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.1);
        }

        .welcome-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 30px;
            border-radius: 12px;
            margin-bottom: 30px;
            text-align: center;
        }

        .welcome-card h2 {
            font-size: 26px;
            margin-bottom: 10px;
        }

        .welcome-card p {
            font-size: 15px;
            opacity: 0.95;
        }

        .action-buttons {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 15px;
            margin-bottom: 30px;
        }

        .btn {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px 20px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            font-size: 15px;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(102, 126, 234, 0.3);
        }

        .section {
            margin-top: 30px;
            padding: 25px;
            background: #f8f9fa;
            border-radius: 12px;
            border-left: 5px solid #667eea;
        }

        .section h2 {
            color: #333;
            font-size: 22px;
            margin-bottom: 15px;
        }

        .grid-view {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
            background: white;
            border-radius: 8px;
            overflow: hidden;
        }

        .grid-view th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 12px;
            text-align: left;
            font-weight: 600;
            font-size: 13px;
        }

        .grid-view td {
            padding: 12px;
            border-bottom: 1px solid #e0e0e0;
            font-size: 13px;
        }

        .grid-view tr:hover {
            background: #f5f5f5;
        }

        .message {
            padding: 12px 16px;
            border-radius: 8px;
            margin-bottom: 20px;
            font-size: 14px;
        }

        .message-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }

        .message-error {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }

        .message-info {
            background: #d1ecf1;
            color: #0c5460;
            border: 1px solid #bee5eb;
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
            margin: 20px 0;
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 600;
            color: #333;
            font-size: 13px;
        }

        .input-field, .select-field {
            width: 100%;
            padding: 10px;
            border: 2px solid #e0e0e0;
            border-radius: 6px;
            font-size: 14px;
        }

        .input-field:focus, .select-field:focus {
            outline: none;
            border-color: #667eea;
        }

        .btn-approve {
            background: #4caf50;
            color: white;
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 13px;
            margin-right: 5px;
        }

        .btn-reject {
            background: #f44336;
            color: white;
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 13px;
        }

        .btn-approve:hover {
            background: #45a049;
        }

        .btn-reject:hover {
            background: #d32f2f;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <div class="header-left">
                <h1>Leadership Dashboard</h1>
                <p>Dean/Vice-dean/President Portal</p>
            </div>
            <div class="header-right">
                <div class="user-info">
                    Logged in as: <strong><asp:Label ID="lblDeanName" runat="server"></asp:Label></strong>
                    <br />
                    Employee ID: <asp:Label ID="lblDeanID" runat="server"></asp:Label>
                </div>
                <asp:Button ID="btnBackToHR" runat="server" Text="Back to HR Dashboard" CssClass="btn-logout" OnClick="btnBackToHR_Click" style="background: #667eea; margin-right: 10px;" Visible="false" />
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn-logout" OnClick="btnLogout_Click" />
            </div>
        </div>

        <div class="container">
            <!-- Welcome Card -->
            <div class="welcome-card">
                <h2>Welcome, <asp:Label ID="lblWelcomeName" runat="server"></asp:Label></h2>
                <p>Manage leave approvals and evaluate employees</p>
            </div>

            <!-- Message Panel -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Action Buttons -->
            <div class="action-buttons">
                <asp:Button ID="btnViewUnpaidLeaves" runat="server" Text="Approve/Reject Unpaid Leaves" CssClass="btn" OnClick="btnViewUnpaidLeaves_Click" />
                <asp:Button ID="btnViewAnnualLeaves" runat="server" Text="Approve/Reject Annual Leaves" CssClass="btn" OnClick="btnViewAnnualLeaves_Click" />
                <asp:Button ID="btnEvaluateEmployees" runat="server" Text="Evaluate Employees" CssClass="btn" OnClick="btnEvaluateEmployees_Click" />
            </div>

            <!-- Unpaid Leaves Approval Section -->
            <asp:Panel ID="pnlUnpaidLeaves" runat="server" Visible="false" CssClass="section">
                <h2>Pending Unpaid Leave Requests</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Review and approve/reject unpaid leave requests that require your approval.
                </p>
                <asp:GridView ID="gvUnpaidLeaves" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No pending unpaid leave requests." OnRowCommand="gvUnpaidLeaves_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="request_ID" HeaderText="Request ID" />
                        <asp:BoundField DataField="emp_name" HeaderText="Employee" />
                        <asp:BoundField DataField="start_date" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="end_date" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="date_of_request" HeaderText="Request Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="status" HeaderText="Current Status" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnApproveUnpaid" runat="server" Text="Approve" CssClass="btn-approve" CommandName="ApproveUnpaid" CommandArgument='<%# Eval("request_ID") %>' />
                                <asp:Button ID="btnRejectUnpaid" runat="server" Text="Reject" CssClass="btn-reject" CommandName="RejectUnpaid" CommandArgument='<%# Eval("request_ID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Annual Leaves Approval Section -->
            <asp:Panel ID="pnlAnnualLeaves" runat="server" Visible="false" CssClass="section">
                <h2>Pending Annual Leave Requests</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Review and approve/reject annual leave requests. You must verify the replacement employee ID.
                </p>
                <asp:GridView ID="gvAnnualLeaves" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No pending annual leave requests." OnRowCommand="gvAnnualLeaves_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="request_ID" HeaderText="Request ID" />
                        <asp:BoundField DataField="emp_name" HeaderText="Employee" />
                        <asp:BoundField DataField="replacement_emp" HeaderText="Replacement ID" />
                        <asp:BoundField DataField="start_date" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="end_date" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="date_of_request" HeaderText="Request Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="status" HeaderText="Current Status" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnApproveAnnual" runat="server" Text="Approve" CssClass="btn-approve" CommandName="ApproveAnnual" CommandArgument='<%# Eval("request_ID") + "," + Eval("replacement_emp") %>' />
                                <asp:Button ID="btnRejectAnnual" runat="server" Text="Reject" CssClass="btn-reject" CommandName="RejectAnnual" CommandArgument='<%# Eval("request_ID") + "," + Eval("replacement_emp") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Employee Evaluation Section -->
            <asp:Panel ID="pnlEvaluation" runat="server" Visible="false" CssClass="section">
                <h2>Evaluate Employee Performance</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Evaluate employees within your department by providing ratings and comments.
                </p>
                
                <div class="form-grid">
                    <div class="form-group">
                        <label>Employee ID:</label>
                        <asp:TextBox ID="txtEmpID" runat="server" CssClass="input-field" placeholder="Enter employee ID"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Rating (1-10):</label>
                        <asp:TextBox ID="txtRating" runat="server" CssClass="input-field" placeholder="Enter rating (1-10)"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Semester:</label>
                        <asp:TextBox ID="txtSemesterEval" runat="server" CssClass="input-field" placeholder="e.g., W24, S25" MaxLength="3"></asp:TextBox>
                    </div>
                    <div class="form-group" style="grid-column: span 2;">
                        <label>Comments:</label>
                        <asp:TextBox ID="txtComments" runat="server" CssClass="input-field" placeholder="Enter comments (max 50 chars)" MaxLength="50"></asp:TextBox>
                    </div>
                </div>
                
                <asp:Button ID="btnSubmitEvaluation" runat="server" Text="Submit Evaluation" CssClass="btn" OnClick="btnSubmitEvaluation_Click" />
            </asp:Panel>
        </div>
    </form>
</body>
</html>

