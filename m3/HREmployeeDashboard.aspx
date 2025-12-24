<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HREmployeeDashboard.aspx.cs" Inherits="m3.HREmployeeDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>HR Employee Dashboard</title>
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

        .dashboard-container {
            max-width: 1600px;
            margin: 0 auto;
        }

        .header {
            background: white;
            padding: 25px 40px;
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            margin-bottom: 30px;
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
            display: flex;
            gap: 15px;
            align-items: center;
        }

        .btn {
            padding: 12px 24px;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            text-decoration: none;
            display: inline-block;
        }

        .btn-secondary {
            background: #f0f0f0;
            color: #333;
        }

        .btn-secondary:hover {
            background: #e0e0e0;
        }

        .welcome-badge {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 8px 20px;
            border-radius: 20px;
            font-size: 14px;
            font-weight: 600;
        }

        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .stat-card {
            background: white;
            padding: 25px;
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            transition: transform 0.3s ease;
        }

        .stat-card:hover {
            transform: translateY(-5px);
        }

        .stat-card h3 {
            color: #666;
            font-size: 14px;
            font-weight: 500;
            margin-bottom: 10px;
            text-transform: uppercase;
            letter-spacing: 1px;
        }

        .stat-card .number {
            font-size: 36px;
            font-weight: 700;
            color: #667eea;
            margin-bottom: 5px;
        }

        .stat-card .description {
            color: #999;
            font-size: 13px;
        }

        .main-content {
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            overflow: hidden;
        }

        .tabs {
            display: flex;
            background: #f8f9fa;
            border-bottom: 2px solid #e0e0e0;
        }

        .tab {
            padding: 20px 30px;
            cursor: pointer;
            font-weight: 600;
            color: #666;
            border-bottom: 3px solid transparent;
            transition: all 0.3s ease;
            background: none;
            border: none;
            font-size: 15px;
            flex: 1;
            text-align: center;
            white-space: nowrap;
        }

        .tab:hover {
            background: #e9ecef;
            color: #667eea;
        }

        .tab.active {
            color: #667eea;
            border-bottom-color: #667eea;
            background: white;
        }

        .tab-content {
            display: none;
            padding: 40px;
        }

        .tab-content.active {
            display: block;
        }

        .message {
            padding: 15px 20px;
            border-radius: 8px;
            margin-bottom: 20px;
            text-align: center;
            font-weight: 500;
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

        /* Leave Approval Styles */
        .filter-section {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 30px;
        }

        .filter-row {
            display: flex;
            gap: 15px;
            align-items: end;
            flex-wrap: wrap;
        }

        .filter-group {
            flex: 1;
            min-width: 200px;
        }

        .filter-group label {
            display: block;
            margin-bottom: 8px;
            color: #333;
            font-weight: 600;
            font-size: 14px;
        }

        .filter-group select,
        .filter-group input {
            width: 100%;
            padding: 10px 14px;
            border: 2px solid #e0e0e0;
            border-radius: 8px;
            font-size: 14px;
            transition: all 0.3s ease;
        }

        .filter-group select:focus,
        .filter-group input:focus {
            outline: none;
            border-color: #667eea;
        }

        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 10px 30px;
        }

        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3);
        }

        .gridview-container {
            overflow-x: auto;
            margin-top: 20px;
        }

        .gridview {
            width: 100%;
            border-collapse: collapse;
            background: white;
        }

        .gridview th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px;
            text-align: left;
            font-weight: 600;
            font-size: 14px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }

        .gridview td {
            padding: 15px;
            border-bottom: 1px solid #e0e0e0;
            font-size: 14px;
            color: #333;
        }

        .gridview tr:hover {
            background: #f8f9fa;
        }

        .status-badge {
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }

        .status-pending {
            background: #fff3cd;
            color: #856404;
        }

        .status-approved {
            background: #d4edda;
            color: #155724;
        }

        .status-rejected {
            background: #f8d7da;
            color: #721c24;
        }

        .leave-type-badge {
            padding: 4px 10px;
            border-radius: 15px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
            text-transform: uppercase;
        }

        .type-annual {
            background: #cfe2ff;
            color: #084298;
        }

        .type-accidental {
            background: #f8d7da;
            color: #842029;
        }

        .type-unpaid {
            background: #e2e3e5;
            color: #383d41;
        }

        .type-compensation {
            background: #d1e7dd;
            color: #0f5132;
        }

        .btn-approve {
            background: #28a745;
            color: white;
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 13px;
            font-weight: 600;
            margin-right: 5px;
            transition: all 0.3s ease;
        }

        .btn-approve:hover {
            background: #218838;
            transform: translateY(-2px);
        }

        .btn-reject {
            background: #dc3545;
            color: white;
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 13px;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-reject:hover {
            background: #c82333;
            transform: translateY(-2px);
        }

        .balance-info {
            font-size: 12px;
            color: #666;
            font-style: italic;
        }

        .balance-sufficient {
            color: #28a745;
            font-weight: 600;
        }

        .balance-insufficient {
            color: #dc3545;
            font-weight: 600;
        }

        .no-records {
            text-align: center;
            padding: 40px;
            color: #666;
            font-size: 16px;
        }

        /* Deductions Styles */
        .deductions-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 30px;
        }

        @media (max-width: 1200px) {
            .deductions-grid {
                grid-template-columns: 1fr;
            }
        }

        .deduction-card {
            background: #f8f9fa;
            padding: 30px;
            border-radius: 10px;
            border: 2px solid #e0e0e0;
        }

        .deduction-card h3 {
            color: #333;
            font-size: 20px;
            margin-bottom: 10px;
            display: block;
            width: 100%;
        }

        .deduction-card .subtitle {
            color: #666;
            font-size: 14px;
            margin-bottom: 25px;
            padding-bottom: 15px;
            border-bottom: 2px solid #e0e0e0;
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            color: #333;
            font-weight: 600;
            font-size: 14px;
        }

        .form-group input,
        .form-group select,
        .form-group textarea {
            width: 100%;
            padding: 12px 16px;
            border: 2px solid #e0e0e0;
            border-radius: 8px;
            font-size: 14px;
            transition: all 0.3s ease;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .form-group input:focus,
        .form-group select:focus,
        .form-group textarea:focus {
            outline: none;
            border-color: #667eea;
            box-shadow: 0 0 0 4px rgba(102, 126, 234, 0.1);
        }

        .form-group textarea {
            resize: vertical;
            min-height: 80px;
        }

        .form-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 15px;
        }

        @media (max-width: 768px) {
            .form-row {
                grid-template-columns: 1fr;
            }
        }

        .info-box {
            background: #e7f3ff;
            padding: 12px;
            border-radius: 8px;
            margin-bottom: 15px;
            border-left: 4px solid #667eea;
            font-size: 13px;
            color: #666;
        }

        .employee-info {
            background: #e7f3ff;
            padding: 15px;
            border-radius: 8px;
            margin-top: 15px;
            display: none;
        }

        .employee-info.show {
            display: block;
        }

        .employee-info h4 {
            color: #667eea;
            font-size: 15px;
            margin-bottom: 8px;
        }

        .employee-info p {
            color: #333;
            font-size: 13px;
            margin-bottom: 5px;
        }

        .btn-submit {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            width: 100%;
            padding: 15px;
            font-size: 16px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-submit:hover {
            transform: translateY(-2px);
            box-shadow: 0 10px 25px rgba(102, 126, 234, 0.4);
        }

        .btn-clear {
            background: #f0f0f0;
            color: #333;
            width: 100%;
            padding: 12px;
            margin-top: 10px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-clear:hover {
            background: #e0e0e0;
        }
    </style>
    <script type="text/javascript">
        function showTab(tabName, element) {
            // Hide all tab contents
            var contents = document.getElementsByClassName('tab-content');
            for (var i = 0; i < contents.length; i++) {
                contents[i].classList.remove('active');
            }

            // Remove active class from all tabs
            var tabs = document.getElementsByClassName('tab');
            for (var i = 0; i < tabs.length; i++) {
                tabs[i].classList.remove('active');
            }

            // Show selected tab content
            document.getElementById(tabName).classList.add('active');
            
            // Add active class to clicked tab
            element.classList.add('active');
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-container">
            <!-- Header -->
            <div class="header">
                <div class="header-left">
                    <h1>HR Employee Dashboard</h1>
                    <p>Welcome back, <asp:Label ID="lblEmployeeName" runat="server"></asp:Label></p>
                </div>
                <div class="header-right">
                    <span class="welcome-badge">HR Portal</span>
                    <asp:Button ID="btnBackToHR" runat="server" Text="Back to HR Dashboard" CssClass="btn btn-secondary" OnClick="btnBackToHR_Click" Visible="false" style="background: #667eea; color: white;" />
                    <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-secondary" OnClick="btnLogout_Click" />
                </div>
            </div>

            <!-- Message Panel -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Statistics Cards -->
            <div class="stats-grid">
                <div class="stat-card">
                    <h3>Pending Leaves</h3>
                    <div class="number"><asp:Label ID="lblPendingLeaves" runat="server" Text="0"></asp:Label></div>
                    <div class="description">Awaiting your approval</div>
                </div>
                <div class="stat-card">
                    <h3>Annual Leaves</h3>
                    <div class="number"><asp:Label ID="lblPendingAnnual" runat="server" Text="0"></asp:Label></div>
                    <div class="description">Pending annual leave requests</div>
                </div>
                <div class="stat-card">
                    <h3>Unpaid Leaves</h3>
                    <div class="number"><asp:Label ID="lblPendingUnpaid" runat="server" Text="0"></asp:Label></div>
                    <div class="description">Pending unpaid leave requests</div>
                </div>
                <div class="stat-card">
                    <h3>Compensation</h3>
                    <div class="number"><asp:Label ID="lblPendingCompensation" runat="server" Text="0"></asp:Label></div>
                    <div class="description">Pending compensation requests</div>
                </div>
            </div>

            <!-- Main Content with Tabs -->
            <div class="main-content">
                <div class="tabs">
                    <button type="button" class="tab active" onclick="showTab('tabLeaveApproval', this)">Leave Approval</button>
                    <button type="button" class="tab" onclick="showTab('tabDeductions', this)">Deductions Management</button>
                    <button type="button" class="tab" onclick="showTab('tabUnpaidDeduction', this)">Unpaid Leave Deduction</button>
                    <button type="button" class="tab" onclick="showTab('tabPayroll', this)">Monthly Payroll</button>
                </div>

                <!-- Leave Approval Tab -->
                <div id="tabLeaveApproval" class="tab-content active">
                    <h2 style="color: #667eea; margin-bottom: 30px; font-size: 24px;">Leave Request Management</h2>

                    <!-- Filter Section -->
                    <div class="filter-section">
                        <div class="filter-row">
                            <div class="filter-group">
                                <asp:Label ID="lblFilterLeaveType" runat="server" Text="Leave Type:"></asp:Label>
                                <asp:DropDownList ID="ddlFilterLeaveType" runat="server">
                                    <asp:ListItem Value="all" Selected="True">All Types</asp:ListItem>
                                    <asp:ListItem Value="annual">Annual</asp:ListItem>
                                    <asp:ListItem Value="accidental">Accidental</asp:ListItem>
                                    <asp:ListItem Value="unpaid">Unpaid</asp:ListItem>
                                    <asp:ListItem Value="compensation">Compensation</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="filter-group">
                                <asp:Label ID="lblFilterStatus" runat="server" Text="Status:"></asp:Label>
                                <asp:DropDownList ID="ddlFilterStatus" runat="server">
                                    <asp:ListItem Value="pending" Selected="True">Pending</asp:ListItem>
                                    <asp:ListItem Value="all">All Status</asp:ListItem>
                                    <asp:ListItem Value="approved">Approved</asp:ListItem>
                                    <asp:ListItem Value="rejected">Rejected</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="filter-group">
                                <asp:Label ID="lblFilterEmployeeID" runat="server" Text="Employee ID:"></asp:Label>
                                <asp:TextBox ID="txtFilterEmployeeID" runat="server" placeholder="Enter Employee ID"></asp:TextBox>
                            </div>
                            <div class="filter-group">
                                <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- GridView Container -->
                    <div class="gridview-container">
                        <asp:GridView ID="gvLeaveRequests" runat="server" 
                            AutoGenerateColumns="False" 
                            CssClass="gridview"
                            OnRowCommand="gvLeaveRequests_RowCommand"
                            OnRowDataBound="gvLeaveRequests_RowDataBound"
                            DataKeyNames="request_ID">
                            <Columns>
                                <asp:BoundField DataField="request_ID" HeaderText="Request ID" />
                                <asp:BoundField DataField="emp_ID" HeaderText="Employee ID" />
                                <asp:BoundField DataField="employee_name" HeaderText="Employee Name" />
                                <asp:TemplateField HeaderText="Leave Type">
                                    <ItemTemplate>
                                        <span class='<%# "leave-type-badge type-" + Eval("leave_type").ToString().ToLower() %>'>
                                            <%# Eval("leave_type") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="request_date" HeaderText="Request Date" DataFormatString="{0:MMM dd, yyyy}" />
                                <asp:BoundField DataField="start_date" HeaderText="Start Date" DataFormatString="{0:MMM dd, yyyy}" />
                                <asp:BoundField DataField="end_date" HeaderText="End Date" DataFormatString="{0:MMM dd, yyyy}" />
                                <asp:BoundField DataField="duration_days" HeaderText="Duration (Days)" />
                                <asp:TemplateField HeaderText="Balance Info">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBalanceInfo" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <span class='<%# "status-badge status-" + Eval("status").ToString().ToLower() %>'>
                                            <%# Eval("status") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions">
                                    <ItemTemplate>
                                        <asp:Button ID="btnApprove" runat="server" 
                                            Text="Approve" 
                                            CommandName="ApproveLeave" 
                                            CommandArgument='<%# Eval("request_ID") %>'
                                            CssClass="btn-approve"
                                            OnClientClick="return confirm('Are you sure you want to APPROVE this leave request?');" />
                                        <asp:Button ID="btnReject" runat="server" 
                                            Text="Reject" 
                                            CommandName="RejectLeave" 
                                            CommandArgument='<%# Eval("request_ID") %>'
                                            CssClass="btn-reject"
                                            OnClientClick="return confirm('Are you sure you want to REJECT this leave request?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="no-records">
                                    <p>No leave requests found matching your criteria.</p>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Deductions Tab -->
                <div id="tabDeductions" class="tab-content">
                    <h2 style="color: #667eea; margin-bottom: 30px; font-size: 24px;">Deductions Management</h2>

                    <div class="deductions-grid">
                        <!-- Missing Hours Deduction Card -->
                        <div class="deduction-card">
                            <h3>Missing Hours Deduction</h3>
                            <p class="subtitle">Add deductions for employees with missing work hours</p>

                            <div class="info-box">
                                <strong>Note:</strong> Missing hours are typically deducted from salary or can accumulate as leave deductions.
                            </div>

                            <div class="form-group">
                                <asp:Label ID="lblHoursEmployeeID" runat="server" Text="Employee ID:" AssociatedControlID="txtHoursEmployeeID"></asp:Label>
                                <asp:TextBox ID="txtHoursEmployeeID" runat="server" placeholder="Enter employee ID" AutoPostBack="True" OnTextChanged="txtHoursEmployeeID_TextChanged"></asp:TextBox>
                            </div>

                            <asp:Panel ID="pnlHoursEmployeeInfo" runat="server" CssClass="employee-info">
                                <h4>Employee Information</h4>
                                <p><strong>Name:</strong> <asp:Label ID="lblHoursEmployeeName" runat="server"></asp:Label></p>
                                <p><strong>Department:</strong> <asp:Label ID="lblHoursEmployeeDept" runat="server"></asp:Label></p>
                            </asp:Panel>

                            <div class="form-row">
                                <div class="form-group">
                                    <asp:Label ID="lblMissingHours" runat="server" Text="Missing Hours:" AssociatedControlID="txtMissingHours"></asp:Label>
                                    <asp:TextBox ID="txtMissingHours" runat="server" TextMode="Number" placeholder="0.0" step="0.5"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblHoursDate" runat="server" Text="Date:" AssociatedControlID="txtHoursDate"></asp:Label>
                                    <asp:TextBox ID="txtHoursDate" runat="server" TextMode="Date"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group">
                                <asp:Label ID="lblHoursReason" runat="server" Text="Reason:" AssociatedControlID="txtHoursReason"></asp:Label>
                                <asp:TextBox ID="txtHoursReason" runat="server" TextMode="MultiLine" placeholder="Enter reason for missing hours..."></asp:TextBox>
                            </div>

                            <asp:Button ID="btnAddHoursDeduction" runat="server" Text="Add Hours Deduction" CssClass="btn-submit" OnClick="btnAddHoursDeduction_Click" />
                            <asp:Button ID="btnClearHours" runat="server" Text="Clear Form" CssClass="btn-clear" OnClick="btnClearHours_Click" />
                        </div>

                        <!-- Missing Days Deduction Card -->
                        <div class="deduction-card">
                            <h3>Missing Days Deduction</h3>
                            <p class="subtitle">Add deductions for employees with missing work days</p>

                            <div class="info-box">
                                <strong>Note:</strong> Missing days can be deducted from annual leave balance or marked as unpaid absence.
                            </div>

                            <div class="form-group">
                                <asp:Label ID="lblDaysEmployeeID" runat="server" Text="Employee ID:" AssociatedControlID="txtDaysEmployeeID"></asp:Label>
                                <asp:TextBox ID="txtDaysEmployeeID" runat="server" placeholder="Enter employee ID" AutoPostBack="True" OnTextChanged="txtDaysEmployeeID_TextChanged"></asp:TextBox>
                            </div>

                            <asp:Panel ID="pnlDaysEmployeeInfo" runat="server" CssClass="employee-info">
                                <h4>Employee Information</h4>
                                <p><strong>Name:</strong> <asp:Label ID="lblDaysEmployeeName" runat="server"></asp:Label></p>
                                <p><strong>Department:</strong> <asp:Label ID="lblDaysEmployeeDept" runat="server"></asp:Label></p>
                                <p><strong>Annual Balance:</strong> <asp:Label ID="lblDaysAnnualBalance" runat="server"></asp:Label> days</p>
                            </asp:Panel>

                            <div class="form-row">
                                <div class="form-group">
                                    <asp:Label ID="lblMissingDays" runat="server" Text="Missing Days:" AssociatedControlID="txtMissingDays"></asp:Label>
                                    <asp:TextBox ID="txtMissingDays" runat="server" TextMode="Number" placeholder="0"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblDeductionType" runat="server" Text="Deduction From:" AssociatedControlID="ddlDeductionType"></asp:Label>
                                    <asp:DropDownList ID="ddlDeductionType" runat="server">
                                        <asp:ListItem Value="annual" Selected="True">Annual Leave Balance</asp:ListItem>
                                        <asp:ListItem Value="unpaid">Mark as Unpaid</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="form-row">
                                <div class="form-group">
                                    <asp:Label ID="lblDaysStartDate" runat="server" Text="Start Date:" AssociatedControlID="txtDaysStartDate"></asp:Label>
                                    <asp:TextBox ID="txtDaysStartDate" runat="server" TextMode="Date"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblDaysEndDate" runat="server" Text="End Date:" AssociatedControlID="txtDaysEndDate"></asp:Label>
                                    <asp:TextBox ID="txtDaysEndDate" runat="server" TextMode="Date"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group">
                                <asp:Label ID="lblDaysReason" runat="server" Text="Reason:" AssociatedControlID="txtDaysReason"></asp:Label>
                                <asp:TextBox ID="txtDaysReason" runat="server" TextMode="MultiLine" placeholder="Enter reason for missing days..."></asp:TextBox>
                            </div>

                            <asp:Button ID="btnAddDaysDeduction" runat="server" Text="Add Days Deduction" CssClass="btn-submit" OnClick="btnAddDaysDeduction_Click" />
                            <asp:Button ID="btnClearDays" runat="server" Text="Clear Form" CssClass="btn-clear" OnClick="btnClearDays_Click" />
                        </div>
                    </div>
                </div>

                <!-- Unpaid Leave Deduction Tab -->
                <div id="tabUnpaidDeduction" class="tab-content">
                    <h2 style="color: #667eea; margin-bottom: 30px; font-size: 24px;">Unpaid Leave Deduction</h2>

                    <div class="deduction-card" style="max-width: 800px; margin: 0 auto;">
                        <h3>Add Deduction for Unpaid Leave</h3>
                        <p class="subtitle">Record deductions for employees who took unpaid leave</p>

                        <div class="info-box">
                            <strong>Note:</strong> This will add a deduction record for unpaid leave periods. The deduction will be reflected in the employee's payroll.
                        </div>

                        <div class="form-group">
                            <asp:Label ID="lblUnpaidEmployeeID" runat="server" Text="Employee ID:" AssociatedControlID="txtUnpaidEmployeeID"></asp:Label>
                            <asp:TextBox ID="txtUnpaidEmployeeID" runat="server" placeholder="Enter employee ID" AutoPostBack="True" OnTextChanged="txtUnpaidEmployeeID_TextChanged"></asp:TextBox>
                        </div>

                        <asp:Panel ID="pnlUnpaidEmployeeInfo" runat="server" CssClass="employee-info">
                            <h4>Employee Information</h4>
                            <p><strong>Name:</strong> <asp:Label ID="lblUnpaidEmployeeName" runat="server"></asp:Label></p>
                            <p><strong>Department:</strong> <asp:Label ID="lblUnpaidEmployeeDept" runat="server"></asp:Label></p>
                        </asp:Panel>

                        <div class="form-row">
                            <div class="form-group">
                                <asp:Label ID="lblUnpaidDays" runat="server" Text="Unpaid Leave Days:" AssociatedControlID="txtUnpaidDays"></asp:Label>
                                <asp:TextBox ID="txtUnpaidDays" runat="server" TextMode="Number" placeholder="0"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <asp:Label ID="lblUnpaidDeductionAmount" runat="server" Text="Deduction Amount:" AssociatedControlID="txtUnpaidDeductionAmount"></asp:Label>
                                <asp:TextBox ID="txtUnpaidDeductionAmount" runat="server" TextMode="Number" step="0.01" placeholder="0.00"></asp:TextBox>
                            </div>
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <asp:Label ID="lblUnpaidStartDate" runat="server" Text="Start Date:" AssociatedControlID="txtUnpaidStartDate"></asp:Label>
                                <asp:TextBox ID="txtUnpaidStartDate" runat="server" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <asp:Label ID="lblUnpaidEndDate" runat="server" Text="End Date:" AssociatedControlID="txtUnpaidEndDate"></asp:Label>
                                <asp:TextBox ID="txtUnpaidEndDate" runat="server" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>

                        <div class="form-group">
                            <asp:Label ID="lblUnpaidReason" runat="server" Text="Reason:" AssociatedControlID="txtUnpaidReason"></asp:Label>
                            <asp:TextBox ID="txtUnpaidReason" runat="server" TextMode="MultiLine" placeholder="Enter reason for unpaid leave deduction..."></asp:TextBox>
                        </div>

                        <asp:Button ID="btnAddUnpaidDeduction" runat="server" Text="Add Unpaid Leave Deduction" CssClass="btn-submit" OnClick="btnAddUnpaidDeduction_Click" />
                        <asp:Button ID="btnClearUnpaid" runat="server" Text="Clear Form" CssClass="btn-clear" OnClick="btnClearUnpaid_Click" />
                    </div>
                </div>

                <!-- Monthly Payroll Tab -->
                <div id="tabPayroll" class="tab-content">
                    <h2 style="color: #667eea; margin-bottom: 30px; font-size: 24px;">Monthly Payroll Generation</h2>

                    <div class="deduction-card" style="max-width: 900px; margin: 0 auto;">
                        <h3>Generate Monthly Payroll</h3>
                        <p class="subtitle">Generate payroll for all employees for a specific month</p>

                        <div class="info-box">
                            <strong>Note:</strong> This will calculate and generate payroll records for all employees including base salary, deductions, and net pay for the selected month.
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <asp:Label ID="lblPayrollMonth" runat="server" Text="Select Month:" AssociatedControlID="ddlPayrollMonth"></asp:Label>
                                <asp:DropDownList ID="ddlPayrollMonth" runat="server">
                                    <asp:ListItem Value="1">January</asp:ListItem>
                                    <asp:ListItem Value="2">February</asp:ListItem>
                                    <asp:ListItem Value="3">March</asp:ListItem>
                                    <asp:ListItem Value="4">April</asp:ListItem>
                                    <asp:ListItem Value="5">May</asp:ListItem>
                                    <asp:ListItem Value="6">June</asp:ListItem>
                                    <asp:ListItem Value="7">July</asp:ListItem>
                                    <asp:ListItem Value="8">August</asp:ListItem>
                                    <asp:ListItem Value="9">September</asp:ListItem>
                                    <asp:ListItem Value="10">October</asp:ListItem>
                                    <asp:ListItem Value="11">November</asp:ListItem>
                                    <asp:ListItem Value="12">December</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group">
                                <asp:Label ID="lblPayrollYear" runat="server" Text="Select Year:" AssociatedControlID="txtPayrollYear"></asp:Label>
                                <asp:TextBox ID="txtPayrollYear" runat="server" TextMode="Number" placeholder="2024"></asp:TextBox>
                            </div>
                        </div>

                        <div class="form-group">
                            <asp:Button ID="btnGeneratePayroll" runat="server" Text="Generate Monthly Payroll" CssClass="btn-submit" OnClick="btnGeneratePayroll_Click" />
                        </div>

                        <!-- Payroll Results -->
                        <div style="margin-top: 30px;">
                            <asp:Panel ID="pnlPayrollResults" runat="server" Visible="false">
                                <h3 style="color: #333; margin-bottom: 20px; font-size: 20px;">Payroll Generation Results</h3>
                                <div class="gridview-container">
                                    <asp:GridView ID="gvPayrollResults" runat="server" 
                                        AutoGenerateColumns="False" 
                                        CssClass="gridview">
                                        <Columns>
                                            <asp:BoundField DataField="employee_id" HeaderText="Employee ID" />
                                            <asp:BoundField DataField="employee_name" HeaderText="Employee Name" />
                                            <asp:BoundField DataField="base_salary" HeaderText="Base Salary" DataFormatString="{0:C}" />
                                            <asp:BoundField DataField="total_deductions" HeaderText="Total Deductions" DataFormatString="{0:C}" />
                                            <asp:BoundField DataField="net_pay" HeaderText="Net Pay" DataFormatString="{0:C}" />
                                            <asp:BoundField DataField="payroll_month" HeaderText="Month" />
                                            <asp:BoundField DataField="payroll_year" HeaderText="Year" />
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="no-records">
                                                <p>No payroll records generated.</p>
                                            </div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
