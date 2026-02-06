<%@ Page Title="Apply Leave" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ApplyLeave.aspx.cs" Inherits="HRMS.WebForm2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Apply Leave
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .leave-box {
            max-width: 500px;
            background: #ffffff;
            padding: 25px 30px;
            margin: 30px auto;
            border: 1px solid #dcdcdc;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
        }

        .leave-box h2 {
            text-align: center;
            margin-bottom: 25px;
            font-size: 22px;
            color: #2c3e50;
        }

        .form-group {
            margin-bottom: 15px;
        }

        .form-label {
            display: block;
            font-weight: 600;
            color: #2c3e50;
            margin-bottom: 5px;
        }

        .form-control {
            width: 100%;
            padding: 8px 10px;
            font-size: 14px;
            border: 1px solid #ccc;
            border-radius: 4px;
            font-family: "Segoe UI", sans-serif;
        }

        .form-control:focus {
            outline: none;
            border-color: #1abc9c;
            box-shadow: 0 0 3px #1abc9c;
        }

        .btn-submit {
            width: 100%;
            padding: 10px 0;
            font-size: 15px;
            background-color: #2c3e50;
            color: white;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-weight: 600;
        }

        .btn-submit:hover {
            background-color: #1abc9c;
            transition: 0.3s;
        }

        .success {
            color: green;
            font-size: 14px;
        }

        .error {
            color: red;
            font-size: 14px;
        }
    </style>

    <div class="leave-box">
        <h2>Apply for Leave</h2>

        <asp:Label ID="lblMsg" runat="server" CssClass="success" />
        <asp:Label ID="lblError" runat="server" CssClass="error" />
        <asp:Label ID="lblEmpID" runat="server" Visible="false" />

        <div class="form-group">
            <asp:Label ID="lblFullName" runat="server" Text="Employee:" CssClass="form-label" />
        </div>

        <div class="form-group">
            <asp:Label runat="server" Text="From Date" CssClass="form-label" />
            <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control" />
        </div>

        <div class="form-group">
            <asp:Label runat="server" Text="To Date" CssClass="form-label" />
            <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control" />
        </div>

        <div class="form-group">
            <asp:Label runat="server" Text="Reason for Leave" CssClass="form-label" />
            <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" />
        </div>

        <div class="form-group">
            <asp:Button ID="btnApply" runat="server" Text="Submit Leave Request" CssClass="btn-submit" OnClick="btnApply_Click" />
        </div>
    </div>

</asp:Content>
