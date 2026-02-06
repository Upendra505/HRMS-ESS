<%@ Page Title="Search Employees" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SearchEmployee.aspx.cs" Inherits="HRMS.WebForm3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Font Awesome (if not already in master page) -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />

    <!-- Search Fields with Icons -->
    <div class="search-bar-container">
        <div class="search-group">
            <i class="fas fa-search search-icon"></i>
            <input type="text" id="searchEmpID" placeholder="Search by EmpID" onkeyup="filterEmployees()" />
        </div>
        <div class="search-group">
            <i class="fa fa-id-card search-icon" aria-hidden="true"></i>
            <input type="text" id="searchName" placeholder="Search by Name" onkeyup="filterEmployees()" />
        </div>
    </div>

    <!-- Employee List -->
    <asp:Repeater ID="rptEmployees" runat="server">
        <ItemTemplate>
            <div class="employee-card emp-row">
                <div class="employee-info">
                    <div class="employee-name emp-name">
                        <i class="fas fa-user"></i> <%# Eval("FullName") %>
                    </div>
                    <div class="employee-dept emp-id">
                        EmployeeId: <%# Eval("EmpID") %>
                    </div>
                    <div class="employee-dept">
                        Department: <%# Eval("Department") %> / <%# Eval("Designation") %>
                    </div>
                </div>
                <div class="employee-icons">
                    <a href='<%# Eval("LoginID", "SwitchToUser.aspx?LoginID={0}") %>' title="Switch to HRMS">
                        <i class="fas fa-hand-pointer" style="font-size:25px;color:black"></i>
                    </a>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <!-- Styles -->
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background-color: #f5f5f5;
            color: #2c3e50;
        }

        .search-bar-container {
            margin: 40px 60px 20px 60px;
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
        }

        .search-group {
            position: relative;
            display: flex;
            align-items: center;
        }

        .search-group input[type="text"] {
            padding: 10px 10px 10px 35px;
            width: 250px;
            font-size: 14px;
            border: 1px solid #ccc;
            border-radius: 6px;
            background-color: #fff;
            transition: border 0.2s ease;
        }

        .search-group input[type="text"]:focus {
            border-color: #1abc9c;
            outline: none;
        }

        .search-icon {
            position: absolute;
            left: 10px;
            color: #999;
            font-size: 16px;
        }

        .employee-card {
            background: #ffffff;
            border-radius: 8px;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
            padding: 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin: 20px 60px 10px 60px;
            transition: box-shadow 0.3s ease;
        }

        .employee-card:hover {
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        .employee-info {
            display: flex;
            flex-direction: column;
        }

        .employee-name {
            font-size: 16px;
            font-weight: 600;
            color: #333333;
            margin-bottom: 4px;
        }

        .employee-dept {
            font-size: 14px;
            color: #777777;
        }

        .employee-icons a {
            color: #1abc9c;
            font-size: 24px;
            text-decoration: none;
            transition: transform 0.2s ease, color 0.2s ease;
        }

        .employee-icons a:hover {
            transform: scale(1.1);
            color: #16a085;
        }
    </style>

    <!-- JavaScript for Live Filtering -->
    <script>
        function filterEmployees() {
            var empIDFilter = document.getElementById("searchEmpID").value.toLowerCase();
            var nameFilter = document.getElementById("searchName").value.toLowerCase();
            var rows = document.querySelectorAll(".emp-row");

            rows.forEach(function (row) {
                var empID = row.querySelector(".emp-id").innerText.toLowerCase();
                var name = row.querySelector(".emp-name").innerText.toLowerCase();

                var matchesEmpID = empID.includes(empIDFilter);
                var matchesName = name.includes(nameFilter);

                row.style.display = (matchesEmpID && matchesName) ? "" : "none";
            });
        }
    </script>

</asp:Content>
