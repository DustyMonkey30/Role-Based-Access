<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TeacherHome.aspx.cs" Inherits="Role_Based_Access.TeacherHome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Teacher Dashboard</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .grid { width: 100%; border-collapse: collapse; margin: 10px 0; }
        .grid th, .grid td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        .grid th { background-color: #4CAF50; color: white; }
        .panel { background-color: #f9f9f9; padding: 15px; margin: 10px 0; border: 1px solid #ddd; }
        .button { background-color: #4CAF50; color: white; padding: 8px 15px; border: none; cursor: pointer; margin: 5px; }
        .message { color: red; font-weight: bold; margin: 10px 0; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Teacher Dashboard</h1>
            
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="grid" OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:BoundField DataField="reg_id" HeaderText="Student ID" />
                    <asp:BoundField DataField="name" HeaderText="Name" />
                    <asp:BoundField DataField="phone" HeaderText="Age" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="Button2" runat="server" Text="Add Marks" CommandName="AddMarks" CommandArgument='<%# Eval("reg_id") %>' CssClass="button" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <asp:Panel ID="Panel1" runat="server" CssClass="panel" Visible="false">
                <h2>Add Student Marks</h2>
                Student ID: <asp:Label ID="Label2" runat="server" Text=""></asp:Label><br />
                Student Name: <asp:Label ID="Label3" runat="server" Text=""></asp:Label><br />
                Subject 1: <asp:TextBox ID="TextBox1" runat="server" TextMode="Number"></asp:TextBox><br />
                Subject 2: <asp:TextBox ID="TextBox2" runat="server" TextMode="Number"></asp:TextBox><br />
                Total: <asp:Label ID="Label4" runat="server" Text=""></asp:Label><br />
                <asp:Button ID="Button3" runat="server" Text="Save Marks" OnClick="Button3_Click" CssClass="button" />
                <asp:Button ID="Button4" runat="server" Text="Cancel" OnClick="Button4_Click" CssClass="button" />
            </asp:Panel>

            <asp:Label ID="Label1" runat="server" Text="" CssClass="message"></asp:Label>
        </div>
    </form>
</body>
</html>