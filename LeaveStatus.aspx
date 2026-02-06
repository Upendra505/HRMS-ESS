<%@ Page 
    Title="Leave Status" 
    Language="C#" 
    MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" 
    CodeBehind="LeaveStatus.aspx.cs" 
    Inherits="HRMS.LeaveStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="leave-heading">Pending Leave Requests</h2>

    <!-- Scoped Inline CSS -->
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
    </style>

    <asp:GridView ID="gvLeaves" runat="server" AutoGenerateColumns="False" CssClass="gridview">
        <Columns>
            <asp:BoundField DataField="FromDate" HeaderText="From" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="ToDate" HeaderText="To" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="Reason" HeaderText="Reason" />
            <asp:BoundField DataField="AppliedDate" HeaderText="Applied On" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
        </Columns>
    </asp:GridView>

</asp:Content>
