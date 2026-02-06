<%@ Page Title="Leave Approval" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LeaveApproval.aspx.cs" Inherits="HRMS.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="leave-heading">Leave Requests</h2>

    <style>
        .leave-heading {
            color: #2c3e50;
            margin-bottom: 20px;
            border-bottom: 2px solid #1abc9c;
            padding-bottom: 5px;
            font-size: 24px;
        }

        .gridview {
            width: 100%;
            border-collapse: collapse;
            margin-top: 1rem;
            background: white;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
            border-radius: 6px;
            overflow: hidden;
        }

        .gridview th, .gridview td {
            padding: 12px 15px;
            border: 1px solid #ddd;
            text-align: left;
        }

        .gridview th {
            background-color: #2c3e50;
            color: white;
            font-weight: 600;
        }

        .gridview tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        .gridview tr:hover {
            background-color: #f1f1f1;
            cursor: pointer;
        }

        .gridview input[type="submit"] {
            margin-right: 5px;
            padding: 6px 10px;
            border: none;
            border-radius: 4px;
            background-color: #1abc9c;
            color: white;
            cursor: pointer;
            transition: background 0.2s ease;
        }

        .gridview input[type="submit"]:hover {
            background-color: #16a085;
        }
    </style>

    <asp:GridView ID="gvLeaves" runat="server" AutoGenerateColumns="False" OnRowCommand="gvLeaves_RowCommand" CssClass="gridview">
        <Columns>
            <asp:BoundField DataField="LeaveID" HeaderText="Leave ID" Visible="false" />
            <asp:BoundField DataField="EmployeeName" HeaderText="Employee" />
            <asp:BoundField DataField="FromDate" HeaderText="From" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="ToDate" HeaderText="To" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="Reason" HeaderText="Reason" />
            <asp:BoundField DataField="AppliedDate" HeaderText="Applied On" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:Button ID="btnApprove" runat="server" Text="Approve"
                        CommandName="Approve" CommandArgument='<%# Eval("LeaveID") %>' />
                    <asp:Button ID="btnReject" runat="server" Text="Reject"
                        CommandName="Reject" CommandArgument='<%# Eval("LeaveID") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>
