<%@ Page Language="C#" AutoEventWireup="true" CodeFile="S2BankAccManageUI.aspx.cs" Inherits="S2BankAccManageUI" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        senario 2 :Interface Bank ACC Management<br />
        <asp:Label ID="Label1" runat="server" Text="Amount"></asp:Label>&nbsp;&nbsp;
        <asp:TextBox ID="TextAmt" runat="server"></asp:TextBox>
    
        <br />
        <asp:Button ID="Button1" runat="server" OnClick="Display" Text="Disply" />
    
        <br />
        <asp:Label ID="Label2" runat="server" Text="Deposit"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="LblDeposit" runat="server"></asp:Label>
    
        <br />
        <asp:Label ID="Label3" runat="server" Text="Withdraw Amount"></asp:Label>&nbsp;&nbsp;
        <asp:Label ID="LblWithdraw" runat="server" ></asp:Label>
        
    
        <br />
        <asp:Label ID="Label5" runat="server" Text="Initial Bal"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="LblInitialBal" runat="server" ></asp:Label>
        
    
    </div>
    </form>
</body>
</html>
