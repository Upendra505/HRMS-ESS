<%@ Page Title="Apply Leave" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LeaveManagement.aspx.cs" Inherits="HRMS.LeaveApply" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Apply Leave</h2>
    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
    <table>
        <tr><td>From Date:</td><td><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" /></td></tr>
        <tr><td>To Date:</td><td><asp:TextBox ID="txtTo" runat="server" TextMode="Date" /></td></tr>
        <tr><td>Reason:</td><td><asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" /></td></tr>
        <tr><td colspan="2"><asp:Button ID="btnApply" runat="server" Text="Apply" OnClick="btnApply_Click" /></td></tr>
    </table>
</asp:Content>