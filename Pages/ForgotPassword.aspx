<%@ Page Title="Reset password — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="BookStore.Pages.ForgotPassword" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Reset password — Nova Books</title>
    <link href="<%= ResolveUrl("~/Styles/Site.css") %>" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
<div class="wrapper">

    <header class="header">
        <div class="header-container">
            <a href="<%= ResolveUrl("~/Default.aspx") %>" class="logo"><span class="logo-icon">N</span> NOVA BOOKS</a>
            <div class="header-actions">
                <%= BookStore.HeaderNav.Render() %>
            </div>
        </div>
    </header>

    <main class="main-content">

<div class="auth-wrap">
    <div class="auth-card">
        <h1>Reset password</h1>

        <asp:Panel ID="pnlErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litErr" runat="server" /></asp:Panel>
        <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="form-ok">
            Password updated. <a href="<%= ResolveUrl("~/Pages/Account.aspx") %>">Sign in</a>.
        </asp:Panel>

        <%-- Step 1: identify the account --%>
        <asp:Panel ID="pnlStep1" runat="server">
            <p class="lead">Enter your email. We'll ask you the security question you chose when you registered.</p>
            <div class="form">
                <div class="field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" /></div>
                <asp:Button ID="btnContinue" runat="server" CssClass="btn btn-primary btn-large" Text="Continue" OnClick="btnContinue_Click" />
                <div class="auth-foot"><a href="<%= ResolveUrl("~/Pages/Account.aspx") %>">Back to sign in</a></div>
            </div>
        </asp:Panel>

        <%-- Step 2: answer the security question, then set a new password --%>
        <asp:Panel ID="pnlStep2" runat="server" Visible="false">
            <p class="lead">Answer your security question to set a new password.</p>
            <asp:HiddenField ID="hfEmail" runat="server" />
            <div class="form">
                <div class="field">
                    <label>Security question</label>
                    <div class="panel" style="padding:var(--sp-3)"><asp:Literal ID="litQuestion" runat="server" /></div>
                </div>
                <div class="field"><label>Your answer</label><asp:TextBox ID="txtAnswer" runat="server" /></div>
                <div class="form-row">
                    <div class="field"><label>New password</label><asp:TextBox ID="txtNew" runat="server" TextMode="Password" /></div>
                    <div class="field"><label>Confirm</label><asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" /></div>
                </div>
                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary btn-large" Text="Reset password" OnClick="btnReset_Click" />
                <div class="auth-foot"><a href="<%= ResolveUrl("~/Pages/ForgotPassword.aspx") %>">Start over</a></div>
            </div>
        </asp:Panel>
    </div>
</div>

    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
