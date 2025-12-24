<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="m3.Dashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard - HR Management</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: #f5f7fa;
        }
        .header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px 30px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .header h1 {
            font-size: 24px;
        }
        .container {
            max-width: 1400px;
            margin: 20px auto;
            padding: 0 20px;
        }
        .action-buttons {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 30px;
            justify-content: center;
        }
        .btn {
            padding: 10px 18px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
            white-space: nowrap;
        }
        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        .section {
            background: white;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.08);
        }
        .section h2 {
            color: #333;
            font-size: 20px;
            margin-bottom: 15px;
            padding-bottom: 10px;
            border-bottom: 3px solid #667eea;
        }
        .grid-view {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
            font-size: 13px;
        }
        .grid-view th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 10px 12px;
            text-align: left;
            font-weight: 600;
            font-size: 13px;
        }
        .grid-view td {
            padding: 8px 12px;
            border-bottom: 1px solid #e0e0e0;
            font-size: 12px;
        }
        .grid-view tr:hover {
            background: #f8f9fa;
        }
        .grid-view tr:nth-child(even) {
            background: #fafbfc;
        }
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(160px, 1fr));
            gap: 15px;
            margin-top: 15px;
        }
        .stat-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px;
            border-radius: 10px;
            text-align: center;
            box-shadow: 0 4px 10px rgba(102, 126, 234, 0.3);
            transition: transform 0.3s;
        }
        .stat-card:hover {
            transform: translateY(-5px);
        }
        .stat-number {
            font-size: 36px;
            font-weight: bold;
            margin-bottom: 8px;
        }
        .stat-label {
            font-size: 14px;
            opacity: 0.95;
            font-weight: 500;
        }
        .message {
            padding: 12px;
            border-radius: 8px;
            margin-bottom: 15px;
            font-weight: 600;
            text-align: center;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">
            <h1>Dashboard - HR Management System</h1>
        </div>

        <div class="container">
            <!-- Message Panel -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Action Buttons -->
            <div class="action-buttons">
                <asp:Button ID="btnViewEmployees" runat="server" Text="View All Employees" CssClass="btn" OnClick="btnViewEmployees_Click" />
                <asp:Button ID="btnDeptStats" runat="server" Text="Department Statistics" CssClass="btn" OnClick="btnDeptStats_Click" />
                <asp:Button ID="btnRejectedLeaves" runat="server" Text="Rejected Medical Leaves" CssClass="btn" OnClick="btnRejectedLeaves_Click" />
                <asp:Button ID="btnYesterdayAttendance" runat="server" Text="Yesterday's Attendance" CssClass="btn" OnClick="btnYesterdayAttendance_Click" />
                <asp:Button ID="btnWinterPerformance" runat="server" Text="Winter Semester Performance" CssClass="btn" OnClick="btnWinterPerformance_Click" />
                <asp:Button ID="btnRemoveHolidayAttendance" runat="server" Text="Remove Holiday Attendance Records" CssClass="btn" OnClick="btnRemoveHolidayAttendance_Click" />
                <asp:Button ID="btnRemoveDeductions" runat="server" Text="Remove Resigned Employee Deductions" CssClass="btn" OnClick="btnRemoveDeductions_Click" />
                <asp:Button ID="btnInitiateAttendance" runat="server" Text="Initiate Today's Attendance" CssClass="btn" OnClick="btnInitiateAttendance_Click" />
            </div>

            <!-- Section: View All Employee Profiles -->
            <asp:Panel ID="pnlEmployees" runat="server" Visible="false" CssClass="section">
                <h2>All Employee Profiles - Complete Details</h2>
                <asp:GridView ID="gvEmployees" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No employees found in the database.">
                    <Columns>
                        <asp:BoundField DataField="employee_id" HeaderText="Employee ID" />
                        <asp:BoundField DataField="first_name" HeaderText="First Name" />
                        <asp:BoundField DataField="last_name" HeaderText="Last Name" />
                        <asp:BoundField DataField="email" HeaderText="Email" />
                        <asp:BoundField DataField="password" HeaderText="Password" />
                        <asp:BoundField DataField="address" HeaderText="Address" />
                        <asp:BoundField DataField="gender" HeaderText="Gender" />
                        <asp:BoundField DataField="official_day_off" HeaderText="Day Off" />
                        <asp:BoundField DataField="years_of_experience" HeaderText="Years of Exp" />
                        <asp:BoundField DataField="national_ID" HeaderText="National ID" />
                        <asp:BoundField DataField="employment_status" HeaderText="Employment Status" />
                        <asp:BoundField DataField="type_of_contract" HeaderText="Contract Type" />
                        <asp:BoundField DataField="emergency_contact_name" HeaderText="Emergency Contact" />
                        <asp:BoundField DataField="emergency_contact_phone" HeaderText="Emergency Phone" />
                        <asp:BoundField DataField="annual_balance" HeaderText="Annual Balance" />
                        <asp:BoundField DataField="accidental_balance" HeaderText="Accidental Balance" />
                        <asp:BoundField DataField="hire_date" HeaderText="Hire Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="last_working_date" HeaderText="Last Working Date" DataFormatString="{0:yyyy-MM-dd}" NullDisplayText="Currently Employed" />
                        <asp:BoundField DataField="dept_name" HeaderText="Department" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Section: Department Statistics -->
            <asp:Panel ID="pnlDeptStats" runat="server" Visible="false" CssClass="section">
                <h2>Employees Per Department</h2>
                <div class="stats-grid">
                    <asp:Repeater ID="rptDeptStats" runat="server">
                        <ItemTemplate>
                            <div class="stat-card">
                                <div class="stat-number"><%# Eval("EmployeeCount") %></div>
                                <div class="stat-label">Department: <%# Eval("DepartmentID") %></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>

            <!-- Section: Rejected Medical Leaves -->
            <asp:Panel ID="pnlRejectedLeaves" runat="server" Visible="false" CssClass="section">
                <h2>Rejected Medical Leaves</h2>
                <asp:GridView ID="gvRejectedLeaves" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No rejected medical leaves found.">
                    <Columns>
                        <asp:BoundField DataField="request_ID" HeaderText="Request ID" />
                        <asp:BoundField DataField="Emp_ID" HeaderText="Employee ID" />
                        <asp:BoundField DataField="insurance_status" HeaderText="Insurance Status" />
                        <asp:BoundField DataField="disability_details" HeaderText="Disability Details" />
                        <asp:BoundField DataField="type" HeaderText="Medical Type" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Section: Yesterday's Attendance -->
            <asp:Panel ID="pnlYesterdayAttendance" runat="server" Visible="false" CssClass="section">
                <h2>Yesterday's Attendance Records</h2>
                <asp:GridView ID="gvYesterdayAttendance" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No attendance records found for yesterday.">
                    <Columns>
                        <asp:BoundField DataField="attendance_ID" HeaderText="Attendance ID" />
                        <asp:BoundField DataField="emp_ID" HeaderText="Employee ID" />
                        <asp:BoundField DataField="date" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="check_in_time" HeaderText="Check In" DataFormatString="{0:HH:mm}" />
                        <asp:BoundField DataField="check_out_time" HeaderText="Check Out" DataFormatString="{0:HH:mm}" />
                        <asp:BoundField DataField="total_duration" HeaderText="Duration (min)" />
                        <asp:BoundField DataField="status" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Section: Winter Semester Performance -->
            <asp:Panel ID="pnlWinterPerformance" runat="server" Visible="false" CssClass="section">
                <h2>Winter Semester Performance - All Employees</h2>
                <asp:GridView ID="gvWinterPerformance" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No winter semester performance records found.">
                    <Columns>
                        <asp:BoundField DataField="performance_ID" HeaderText="Performance ID" />
                        <asp:BoundField DataField="emp_ID" HeaderText="Employee ID" />
                        <asp:BoundField DataField="rating" HeaderText="Rating" />
                        <asp:BoundField DataField="comments" HeaderText="Comments" />
                        <asp:BoundField DataField="semester" HeaderText="Semester" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Section: Update Attendance -->
            <asp:Panel ID="pnlUpdateAttendance" runat="server" Visible="true" CssClass="section">
                <h2>Update Employee Attendance</h2>
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Employee ID:</label>
                        <asp:TextBox ID="txtEmployeeID" runat="server" CssClass="form-control" placeholder="Enter Employee ID" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Check-In Time (HH:MM):</label>
                        <asp:TextBox ID="txtCheckIn" runat="server" TextMode="Time" CssClass="form-control" placeholder="e.g., 09:00" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">Leave empty for Absent</small>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Check-Out Time (HH:MM):</label>
                        <asp:TextBox ID="txtCheckOut" runat="server" TextMode="Time" CssClass="form-control" placeholder="e.g., 17:00" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">Leave empty for Absent</small>
                    </div>
                </div>
                <asp:Button ID="btnUpdateAttendance" runat="server" Text="Update Attendance" CssClass="btn" OnClick="btnUpdateAttendance_Click" />
            </asp:Panel>

            <!-- Section: Add Holiday --> 
            <asp:Panel ID="pnlAddHoliday" runat="server" Visible="true" CssClass="section">
                <h2>Add New Official Holiday</h2>
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Holiday Name:</label>
                        <asp:TextBox ID="txtHolidayName" runat="server" CssClass="form-control" placeholder="e.g., Christmas Day" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">From Date:</label>
                        <asp:TextBox ID="txtHolidayFromDate" runat="server" TextMode="Date" CssClass="form-control" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">To Date:</label>
                        <asp:TextBox ID="txtHolidayToDate" runat="server" TextMode="Date" CssClass="form-control" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnAddHoliday" runat="server" Text="Add Holiday" CssClass="btn" OnClick="btnAddHoliday_Click" />
            </asp:Panel>

            <!-- Section: Remove Unattended Day-Off -->
            <asp:Panel ID="pnlRemoveDayOff" runat="server" Visible="true" CssClass="section">
                <h2>Remove Unattended Day-Off (Current Month)</h2>
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Employee ID:</label>
                        <asp:TextBox ID="txtRemoveDayOffEmployeeID" runat="server" CssClass="form-control" placeholder="Enter Employee ID" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">Removes unattended day-off records for this employee in current month</small>
                    </div>
                </div>
                <asp:Button ID="btnRemoveDayOff" runat="server" Text="Remove Day-Off Records" CssClass="btn" OnClick="btnRemoveDayOff_Click" />
            </asp:Panel>

            <!-- Section: Remove Approved Leaves -->
            <asp:Panel ID="pnlRemoveApprovedLeaves" runat="server" Visible="true" CssClass="section">
                <h2>Remove Approved Leave Attendance Records</h2>
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Employee ID:</label>
                        <asp:TextBox ID="txtRemoveApprovedLeavesEmployeeID" runat="server" CssClass="form-control" placeholder="Enter Employee ID" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">Removes attendance records during approved leaves for this employee</small>
                    </div>
                </div>
                <asp:Button ID="btnRemoveApprovedLeaves" runat="server" Text="Remove Approved Leave Records" CssClass="btn" OnClick="btnRemoveApprovedLeaves_Click" />
            </asp:Panel>

            <!-- Section: Replace Employee -->
            <asp:Panel ID="pnlReplaceEmployee" runat="server" Visible="true" CssClass="section">
                <h2>Replace Another Employee</h2>
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Employee ID (Being Replaced):</label>
                        <asp:TextBox ID="txtEmp1ID" runat="server" CssClass="form-control" placeholder="Enter Employee 1 ID" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Replacement Employee ID:</label>
                        <asp:TextBox ID="txtEmp2ID" runat="server" CssClass="form-control" placeholder="Enter Employee 2 ID" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">From Date:</label>
                        <asp:TextBox ID="txtReplaceFromDate" runat="server" TextMode="Date" CssClass="form-control" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">To Date:</label>
                        <asp:TextBox ID="txtReplaceToDate" runat="server" TextMode="Date" CssClass="form-control" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnReplaceEmployee" runat="server" Text="Replace Employee" CssClass="btn" OnClick="btnReplaceEmployee_Click" />
            </asp:Panel>

            <!-- Section: Update Employment Status -->
            <asp:Panel ID="pnlUpdateEmploymentStatus" runat="server" Visible="true" CssClass="section">
                <h2>Update Employee Employment Status</h2>
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Employee ID:</label>
                        <asp:TextBox ID="txtUpdateStatusEmployeeID" runat="server" CssClass="form-control" placeholder="Enter Employee ID" style="width: 100%; padding: 8px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 13px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">Updates status to 'onleave' or 'active' based on current leave status</small>
                    </div>
                </div>
                <asp:Button ID="btnUpdateEmploymentStatus" runat="server" Text="Update Employment Status" CssClass="btn" OnClick="btnUpdateEmploymentStatus_Click" />
            </asp:Panel>
        </div>
    </form>
</body>
</html>