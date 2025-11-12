<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserHome.aspx.cs" Inherits="Role_Based_Access.HomepageUser" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Dashboard</title>
    <style>
        body { font-family: Arial; margin: 20px; background-color: #f5f5f5; }
        .container { max-width: 800px; margin: 0 auto; background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        .header { background: #4CAF50; color: white; padding: 20px; border-radius: 8px; margin-bottom: 20px; text-align: center; }
        .info-card { background: #f8f9fa; padding: 20px; border-radius: 8px; margin-bottom: 20px; border-left: 4px solid #4CAF50; }
        .marks-card { background: white; padding: 20px; border-radius: 8px; border: 1px solid #e0e0e0; }
        .info-table { width: 100%; border-collapse: collapse; }
        .info-table td { padding: 12px; border-bottom: 1px solid #e0e0e0; }
        .info-table tr:last-child td { border-bottom: none; }
        .info-label { font-weight: bold; color: #555; width: 40%; }
        .marks-table { width: 100%; border-collapse: collapse; margin-top: 15px; }
        .marks-table th, .marks-table td { padding: 15px; text-align: center; border: 1px solid #ddd; }
        .marks-table th { background: #4CAF50; color: white; font-weight: bold; }
        .marks-table tr:nth-child(even) { background-color: #f8f9fa; }
        .no-data { text-align: center; color: #666; font-style: italic; padding: 40px; }
        .message { text-align: center; padding: 10px; margin: 10px 0; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Header -->
            <div class="header">
                <h1>Student Dashboard</h1>
                <p>View your marks and personal details</p>
            </div>

            <!-- Student Personal Information -->
            <div class="info-card">
                <h2>Personal Information</h2>
                <table class="info-table">
                    <tr>
                        <td class="info-label">Name:</td>
                        <td><asp:Label ID="lblName" runat="server" Text="-" Font-Bold="true" ForeColor="#333"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="info-label">Age:</td>
                        <td><asp:Label ID="lblAge" runat="server" Text="-" Font-Bold="true" ForeColor="#333"></asp:Label></td>
                    </tr>
                </table>
            </div>

            <!-- Marks Information -->
            <div class="marks-card">
                <h2>Subject Marks</h2>
                <asp:GridView ID="gvMarks" runat="server" AutoGenerateColumns="False" CssClass="marks-table"
                    EmptyDataText="No marks have been entered for you yet." ShowHeader="True">
                    <Columns>
                        <asp:BoundField DataField="subject1" HeaderText="Subject 1 Marks" ItemStyle-Font-Bold="true" />
                        <asp:BoundField DataField="subject2" HeaderText="Subject 2 Marks" ItemStyle-Font-Bold="true" />
                    </Columns>
                </asp:GridView>
            </div>

            <!-- Message Label -->
            <asp:Label ID="lblMessage" runat="server" Text="" CssClass="no-data"></asp:Label>
        </div>
    </form>
</body>
</html>