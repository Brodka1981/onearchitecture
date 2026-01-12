<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Monitor.aspx.cs" Inherits="WebApiMonitor.Monitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        * {
            font-family: Arial;
            font-size: 14px;
        }
        .error {
            color: #FF0000;
        }
        .success {
            color: #00AA00;
        }
        .info {
            font-size: 11px;
            font-family: monospace;
            white-space: pre;
        }
        .title1 {
            font-weight:bold;
            font-size: 18px;
        }
        .title2 {
            font-weight:bold;
            font-size: 15px;
        }
    </style>
</head>
<body>
    
    <form id="form1" runat="server">
        <span class="title1">MONITOR API / QUEUES</span>
        <br/>
        <asp:Label runat="server" ID="lblStartDate" CssClass="success"></asp:Label>
        <br/>
        <asp:Label runat="server" ID="lblEndDate" CssClass="success"></asp:Label>
        <br/>
        <asp:Label runat="server" ID="lblElapsed" CssClass="success"></asp:Label>
        <br/>
        <asp:Label runat="server" ID="lblStatus" CssClass="success"></asp:Label>
        <br/>
        <br/>

        <span class="title2">AUTHENTICATIONS:</span>
        <br/>
        <asp:Label runat="server" ID="lblResultAuth" CssClass="success"></asp:Label>
        <br />

        <span class="title2">WEBAPI PING CALLS:</span>
        <br/>
        <asp:Label runat="server" ID="lblResultCalls" CssClass="success"></asp:Label>
        <br />

        <span class="title2">ERROR DETAILS:</span>
        <br/>
        <asp:Label runat="server" ID="lblDescription" CssClass="info"></asp:Label>
    </form>
</body>
</html>
