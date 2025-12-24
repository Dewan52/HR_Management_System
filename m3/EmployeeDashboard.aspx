<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeeDashboard.aspx.cs" Inherits="m3.EmployeeDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Academic Employee Dashboard</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: #f0f2f5;
            min-height: 100vh;
        }
        .header {
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
            color: white;
            padding: 15px 30px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .header h1 {
            font-size: 24px;
        }
        .header-info {
            display: flex;
            align-items: center;
            gap: 20px;
        }
        .employee-info {
            font-size: 14px;
        }
        .btn-logout {
            padding: 8px 20px;
            background: rgba(255,255,255,0.2);
            color: white;
            border: 1px solid rgba(255,255,255,0.3);
            border-radius: 6px;
            cursor: pointer;
            font-size: 14px;
            transition: all 0.3s;
        }
        .btn-logout:hover {
            background: rgba(255,255,255,0.3);
        }
        .container {
            max-width: 1400px;
            margin: 20px auto;
            padding: 0 20px;
        }
        .welcome-card {
            background: white;
            border-radius: 10px;
            padding: 25px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.08);
        }
        .welcome-card h2 {
            color: #1e3c72;
            margin-bottom: 10px;
        }
        .welcome-card p {
            color: #666;
        }
        .action-buttons {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 20px;
            justify-content: center;
        }
        .btn {
            padding: 10px 18px;
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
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
            box-shadow: 0 5px 15px rgba(30, 60, 114, 0.4);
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
            border-bottom: 3px solid #1e3c72;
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
            background: #cce5ff;
            color: #004085;
            border: 1px solid #b8daff;
        }
        .grid-view {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
            font-size: 13px;
        }
        .grid-view th {
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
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
        .info-card {
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
            color: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 15px;
        }
        .info-card h3 {
            margin-bottom: 15px;
            font-size: 18px;
        }
        .info-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
        }
        .info-item {
            background: rgba(255,255,255,0.1);
            padding: 12px;
            border-radius: 8px;
        }
        .info-item label {
            font-size: 11px;
            opacity: 0.8;
            display: block;
            margin-bottom: 5px;
        }
        .info-item span {
            font-size: 14px;
            font-weight: 600;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">
            <h1>Academic Employee Dashboard</h1>
            <div class="header-info">
                <div class="employee-info">
                    Welcome, Employee ID: <asp:Label ID="lblEmployeeID" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <asp:Button ID="btnBackToHR" runat="server" Text="Back to HR Dashboard" CssClass="btn-logout" OnClick="btnBackToHR_Click" Visible="false" style="margin-right: 10px;" />
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn-logout" OnClick="btnLogout_Click" />
            </div>
        </div>

        <div class="container">
            <!-- Message Panel -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Welcome Card -->
            <div class="welcome-card">
                <h2>Welcome to Your Employee Portal</h2>
                <p>Access your personal information, attendance records, performance data, payroll, and leave management from this dashboard.</p>
            </div>

            <!-- Action Buttons -->
            <div class="action-buttons">
                <asp:Button ID="btnViewProfile" runat="server" Text="My Profile" CssClass="btn" OnClick="btnViewProfile_Click" />
                <asp:Button ID="btnViewAttendance" runat="server" Text="My Attendance (Current Month)" CssClass="btn" OnClick="btnViewAttendance_Click" />
                <asp:Button ID="btnViewPerformance" runat="server" Text="My Performance" CssClass="btn" OnClick="btnViewPerformance_Click" />
                <asp:Button ID="btnViewPayroll" runat="server" Text="My Recent Payroll" CssClass="btn" OnClick="btnViewPayroll_Click" />
                <asp:Button ID="btnViewDeductions" runat="server" Text="Attendance Deductions" CssClass="btn" OnClick="btnViewDeductions_Click" />
                <asp:Button ID="btnApplyLeave" runat="server" Text="Apply for Annual Leave" CssClass="btn" OnClick="btnApplyLeave_Click" />
                <asp:Button ID="btnApplyAccidental" runat="server" Text="Apply for Accidental Leave" CssClass="btn" OnClick="btnApplyAccidental_Click" />
                <asp:Button ID="btnApplyMedical" runat="server" Text="Apply for Medical Leave" CssClass="btn" OnClick="btnApplyMedical_Click" />
                <asp:Button ID="btnApplyUnpaid" runat="server" Text="Apply for Unpaid Leave" CssClass="btn" OnClick="btnApplyUnpaid_Click" />
                <asp:Button ID="btnApplyCompensation" runat="server" Text="Apply for Compensation Leave" CssClass="btn" OnClick="btnApplyCompensation_Click" />
                <asp:Button ID="btnViewLeaveStatus" runat="server" Text="My Leave Status" CssClass="btn" OnClick="btnViewLeaveStatus_Click" />
            </div>

            <!-- Personal Info Section -->
            <asp:Panel ID="pnlProfile" runat="server" Visible="false" CssClass="section">
                <h2>My Personal Information</h2>
                <asp:Panel ID="pnlProfileInfo" runat="server" CssClass="info-card">
                    <div class="info-grid">
                        <div class="info-item">
                            <label>Employee ID</label>
                            <asp:Label ID="lblProfileEmpID" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>First Name</label>
                            <asp:Label ID="lblProfileFirstName" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Last Name</label>
                            <asp:Label ID="lblProfileLastName" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Email</label>
                            <asp:Label ID="lblProfileEmail" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Gender</label>
                            <asp:Label ID="lblProfileGender" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Address</label>
                            <asp:Label ID="lblProfileAddress" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Years of Experience</label>
                            <asp:Label ID="lblProfileYOE" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Official Day Off</label>
                            <asp:Label ID="lblProfileDayOff" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Contract Type</label>
                            <asp:Label ID="lblProfileContract" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Employment Status</label>
                            <asp:Label ID="lblProfileStatus" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Annual Leave Balance</label>
                            <asp:Label ID="lblProfileAnnual" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Accidental Leave Balance</label>
                            <asp:Label ID="lblProfileAccidental" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </asp:Panel>

            <!-- Attendance Section -->
            <asp:Panel ID="pnlAttendance" runat="server" Visible="false" CssClass="section">
                <h2>My Attendance Records (Current Month)</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Showing attended days only. Unattended official day-offs are excluded.
                </p>
                <asp:GridView ID="gvAttendance" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No attendance records found.">
                    <Columns>
                        <asp:BoundField DataField="date" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="check_in_time" HeaderText="Check-In" />
                        <asp:BoundField DataField="check_out_time" HeaderText="Check-Out" />
                        <asp:BoundField DataField="status" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Performance Section -->
            <asp:Panel ID="pnlPerformance" runat="server" Visible="false" CssClass="section">
                <h2>My Performance Records</h2>
                
                <!-- Search by Semester -->
                <div style="margin-bottom: 20px; padding: 15px; background: #f8f9fa; border-radius: 8px;">
                    <h3 style="font-size: 16px; margin-bottom: 10px; color: #1e3c72;">Search Performance by Semester</h3>
                    <div style="display: flex; gap: 15px; align-items: center;">
                        <div style="flex: 1;">
                            <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Semester (e.g., W23, S24, F25):</label>
                            <asp:TextBox ID="txtSemester" runat="server" placeholder="Enter semester code" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                        </div>
                        <div style="padding-top: 20px;">
                            <asp:Button ID="btnSearchSemester" runat="server" Text="Search Semester" CssClass="btn" OnClick="btnSearchSemester_Click" />
                        </div>
                    </div>
                </div>

                <asp:GridView ID="gvPerformance" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No performance records found.">
                    <Columns>
                        <asp:BoundField DataField="semester" HeaderText="Semester" />
                        <asp:BoundField DataField="rating" HeaderText="Rating (1-5)" />
                        <asp:BoundField DataField="comments" HeaderText="Comments" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Payroll Section -->
            <asp:Panel ID="pnlPayroll" runat="server" Visible="false" CssClass="section">
                <h2>My Most Recent Payroll</h2>
                <asp:Panel ID="pnlPayrollInfo" runat="server" CssClass="info-card">
                    <div class="info-grid">
                        <div class="info-item">
                            <label>Base Salary</label>
                            <asp:Label ID="lblPayrollBase" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Bonus</label>
                            <asp:Label ID="lblPayrollBonus" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Deductions</label>
                            <asp:Label ID="lblPayrollDeductions" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Net Salary</label>
                            <asp:Label ID="lblPayrollNet" runat="server"></asp:Label>
                        </div>
                        <div class="info-item">
                            <label>Payment Date</label>
                            <asp:Label ID="lblPayrollDate" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </asp:Panel>

            <!-- Deductions Section -->
            <asp:Panel ID="pnlDeductions" runat="server" Visible="false" CssClass="section">
                <h2>Attendance Deductions</h2>
                
                <!-- Search by Month -->
                <div style="margin-bottom: 20px; padding: 15px; background: #f8f9fa; border-radius: 8px;">
                    <h3 style="font-size: 16px; margin-bottom: 10px; color: #1e3c72;">Search Deductions by Month</h3>
                    <div style="display: flex; gap: 15px; align-items: center;">
                        <div style="flex: 1;">
                            <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Month (1-12):</label>
                            <asp:TextBox ID="txtDeductionMonth" runat="server" placeholder="Enter month number (e.g., 1 for January)" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                        </div>
                        <div style="padding-top: 20px;">
                            <asp:Button ID="btnSearchDeductions" runat="server" Text="Search Deductions" CssClass="btn" OnClick="btnSearchDeductions_Click" />
                        </div>
                    </div>
                </div>

                <asp:GridView ID="gvDeductions" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No attendance deductions found.">
                    <Columns>
                        <asp:BoundField DataField="deduction_ID" HeaderText="Deduction ID" />
                        <asp:BoundField DataField="date" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="type" HeaderText="Type" />
                        <asp:BoundField DataField="amount" HeaderText="Amount" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="attendance_id" HeaderText="Attendance ID" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <!-- Apply Annual Leave Section -->
            <asp:Panel ID="pnlApplyLeave" runat="server" Visible="false" CssClass="section">
                <h2>Apply for Annual Leave</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Submit a new annual leave request. Please ensure you have sufficient annual leave balance.
                </p>
                
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Replacement Employee ID:</label>
                        <asp:TextBox ID="txtReplacementEmpID" runat="server" placeholder="Enter replacement employee ID" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">Employee who will cover your responsibilities</small>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Start Date:</label>
                        <asp:TextBox ID="txtLeaveStartDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">End Date:</label>
                        <asp:TextBox ID="txtLeaveEndDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSubmitLeave" runat="server" Text="Submit Leave Request" CssClass="btn" OnClick="btnSubmitLeave_Click" />
            </asp:Panel>

            <!-- Apply for Accidental Leave Section -->
            <asp:Panel ID="pnlApplyAccidental" runat="server" Visible="false" CssClass="section">
                <h2>Apply for Accidental Leave</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Submit an accidental leave request. Requires HR approval.
                </p>
                
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Start Date:</label>
                        <asp:TextBox ID="txtAccidentalStartDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">End Date:</label>
                        <asp:TextBox ID="txtAccidentalEndDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSubmitAccidental" runat="server" Text="Submit Accidental Leave" CssClass="btn" OnClick="btnSubmitAccidental_Click" />
            </asp:Panel>

            <!-- Apply for Medical Leave Section -->
            <asp:Panel ID="pnlApplyMedical" runat="server" Visible="false" CssClass="section">
                <h2>Apply for Medical Leave</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Submit a medical leave request with required documentation.
                </p>
                
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Start Date:</label>
                        <asp:TextBox ID="txtMedicalStartDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">End Date:</label>
                        <asp:TextBox ID="txtMedicalEndDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Medical Type:</label>
                        <asp:DropDownList ID="ddlMedicalType" runat="server" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;">
                            <asp:ListItem Text="Select Type" Value=""></asp:ListItem>
                            <asp:ListItem Text="Sick" Value="sick"></asp:ListItem>
                            <asp:ListItem Text="Maternity" Value="maternity"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Insurance Status:</label>
                        <asp:DropDownList ID="ddlInsuranceStatus" runat="server" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;">
                            <asp:ListItem Text="Select Status" Value=""></asp:ListItem>
                            <asp:ListItem Text="Has Insurance" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No Insurance" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Disability Details (if applicable):</label>
                        <asp:TextBox ID="txtDisabilityDetails" runat="server" placeholder="Enter details or leave empty" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Document Description:</label>
                        <asp:TextBox ID="txtMedicalDocDescription" runat="server" placeholder="e.g., Medical certificate" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">File Name:</label>
                        <asp:TextBox ID="txtMedicalFileName" runat="server" placeholder="e.g., medical_cert.pdf" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSubmitMedical" runat="server" Text="Submit Medical Leave" CssClass="btn" OnClick="btnSubmitMedical_Click" />
            </asp:Panel>

            <!-- Apply for Unpaid Leave Section -->
            <asp:Panel ID="pnlApplyUnpaid" runat="server" Visible="false" CssClass="section">
                <h2>Apply for Unpaid Leave</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Submit an unpaid leave request. Requires Dean/Vice Dean and President approval.
                </p>
                
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Start Date:</label>
                        <asp:TextBox ID="txtUnpaidStartDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">End Date:</label>
                        <asp:TextBox ID="txtUnpaidEndDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Document Description:</label>
                        <asp:TextBox ID="txtUnpaidDocDescription" runat="server" placeholder="e.g., Memo for unpaid leave" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">File Name:</label>
                        <asp:TextBox ID="txtUnpaidFileName" runat="server" placeholder="e.g., memo.pdf" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSubmitUnpaid" runat="server" Text="Submit Unpaid Leave" CssClass="btn" OnClick="btnSubmitUnpaid_Click" />
            </asp:Panel>

            <!-- Apply for Compensation Leave Section -->
            <asp:Panel ID="pnlApplyCompensation" runat="server" Visible="false" CssClass="section">
                <h2>Apply for Compensation Leave</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Request a day off to compensate for working on an official holiday or day-off.
                </p>
                
                <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 15px; margin-bottom: 15px;">
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Compensation Date (Day Off Requested):</label>
                        <asp:TextBox ID="txtCompensationDate" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Reason:</label>
                        <asp:TextBox ID="txtCompensationReason" runat="server" placeholder="e.g., Proctoring, Grading" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Date of Original Workday:</label>
                        <asp:TextBox ID="txtOriginalWorkday" runat="server" TextMode="Date" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                        <small style="color: #666; font-size: 11px;">The day you worked (holiday/day-off)</small>
                    </div>
                    <div>
                        <label style="display: block; margin-bottom: 5px; font-weight: 600; color: #333; font-size: 13px;">Replacement Employee ID:</label>
                        <asp:TextBox ID="txtCompensationReplacement" runat="server" placeholder="Enter replacement employee ID" style="width: 100%; padding: 10px; border: 2px solid #e0e0e0; border-radius: 6px; font-size: 14px;"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSubmitCompensation" runat="server" Text="Submit Compensation Leave" CssClass="btn" OnClick="btnSubmitCompensation_Click" />
            </asp:Panel>

            <!-- Leave Status Section -->
            <asp:Panel ID="pnlLeaveStatus" runat="server" Visible="false" CssClass="section">
                <h2>My Leave Status (Current Month)</h2>
                <p style="color: #666; font-size: 13px; margin-bottom: 15px;">
                    Annual and Accidental leaves submitted during the current month.
                </p>
                <asp:GridView ID="gvLeaveStatus" runat="server" CssClass="grid-view" AutoGenerateColumns="False" EmptyDataText="No leave requests found for current month.">
                    <Columns>
                        <asp:BoundField DataField="request_ID" HeaderText="Request ID" />
                        <asp:BoundField DataField="date_of_request" HeaderText="Request Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="final_approval_status" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
    </form>
</body>
</html>

