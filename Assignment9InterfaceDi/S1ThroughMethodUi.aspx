<%@ Page Language="C#" AutoEventWireup="true" CodeFile="S1ThroughMethodUi.aspx.cs" Inherits="S1ThroughMethod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        Interface S1 :Through Method
        <br />
        Amount :
        <asp:TextBox ID="TextAmount" runat="server"></asp:TextBox>
    
    </div>
        <asp:Button ID="Payment" runat="server" OnClick="Payment_Click" Text="Payment" />
&nbsp;&nbsp;
        <asp:Label ID="LblResult" runat="server"></asp:Label>
    </form>
</body>
</html>
