<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Detecting_Data_Leaks_Using_SQL_Injection.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SQLi Secure Vault - CodeAlpha</title>
    <link href="StyleSheet1.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="background-effects">
            <div class="glow-orb"></div>
            <div class="glow-orb-2"></div>
        </div>

        <div class="header">
            <h2>@CodeAlpha</h2>
            <h1>SQL Injection Defense Grid</h1>
        </div>

        <div class="dashboard-container">
            
            <div class="panel panel-encrypt">
                <h3 style="color:#4facfe;">1. Secure Data Vault</h3>
                <p class="panel-desc">AES-256 Encryption & Upload</p>
                
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="input-field" placeholder="E.g. muneeb_admin"></asp:TextBox>
                
                <label>Secure Data</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="input-field" TextMode="Password" placeholder="••••••••"></asp:TextBox>
                
                <asp:Button ID="btnSubmit" runat="server" Text="Encrypt & Upload" CssClass="btn btn-upload" OnClick="btnSubmit_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>
            </div>

            <div class="panel panel-vuln">
                <h3 style="color:#ff4c4c;">🔓 Legacy System</h3>
                <p class="panel-desc">Vulnerable to SQLi Attacks</p>
                
                <label>Test Attack Query</label>
                <asp:TextBox ID="txtVulnSearch" runat="server" CssClass="input-field" placeholder="Try: ' OR '1'='1"></asp:TextBox>
                
                <asp:Button ID="btnVulnSearch" runat="server" Text="Execute Vulnerable Query" CssClass="btn btn-vuln" OnClick="btnVulnSearch_Click" />
                
                <div class="output-box" id="divVulnOutput" runat="server">
                    System ready. Waiting for input...
                </div>
            </div>

            <div class="panel panel-secure">
                <h3 style="color:#66fcf1;">🛡️ CodeAlpha Defense</h3>
                <p class="panel-desc">Protected by Parameterized Logic</p>
                
                <label>Test Safe Search</label>
                <asp:TextBox ID="txtSecureSearch" runat="server" CssClass="input-field" placeholder="Search User or attempt attack..."></asp:TextBox>
                
                <asp:Button ID="btnSecureSearch" runat="server" Text="Execute Secure Search" CssClass="btn btn-secure" OnClick="btnSecureSearch_Click" />
                
                <div class="output-box" id="divSecureOutput" runat="server">
                    Monitoring threats. System active...
                </div>
            </div>

        </div>
    </form>
</body>
</html>