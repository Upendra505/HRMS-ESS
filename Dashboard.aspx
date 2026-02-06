<%@ Page Title="Employee Directory" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="HRMS.EmployeeDirectory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Employee Directory</h2>
    <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="true" />
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
  <Columns>
    <asp:BoundField DataField="EmpID" HeaderText="ID" />
    <asp:BoundField DataField="FullName" HeaderText="Name" />
    <asp:BoundField DataField="Department" HeaderText="Department" />
    <asp:BoundField DataField="Designation" HeaderText="Designation" />
    <asp:BoundField DataField="DOJ" HeaderText="Date of Joining" DataFormatString="{0:yyyy-MM-dd}" />
    <asp:BoundField DataField="Status" HeaderText="Status" />
  </Columns>
</asp:GridView>
</asp:Content>