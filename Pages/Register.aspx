<%@ Page Title="Create account — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BookStore.Pages.Register" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Create account — Nova Books</title>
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
    <div class="auth-card" style="max-width:540px">
        <h1>Create your account</h1>
        <p class="lead">Save books to your wishlist, track orders, and review titles you love.</p>

        <asp:Panel ID="pnlErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litErr" runat="server" /></asp:Panel>

        <div class="form">
            <div class="field"><label>Full name</label><asp:TextBox ID="txtName" runat="server" /></div>
            <div class="field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" /></div>
            <div class="form-row">
                <div class="field"><label>Password</label><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></div>
                <div class="field"><label>Confirm</label><asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" /></div>
            </div>
            <div class="form-row">
                <div class="field"><label>Phone (optional)</label><asp:TextBox ID="txtPhone" runat="server" /></div>
                <div class="field"><label>Address (optional)</label><asp:TextBox ID="txtAddress" runat="server" /></div>
            </div>
            <div class="field">
                <label>Security question</label>
                <asp:DropDownList ID="ddlSecQ" runat="server">
                    <asp:ListItem Value="">— Choose a question —</asp:ListItem>
                    <asp:ListItem>What city were you born in?</asp:ListItem>
                    <asp:ListItem>What was the name of your first pet?</asp:ListItem>
                    <asp:ListItem>What is your mother's maiden name?</asp:ListItem>
                    <asp:ListItem>What was the name of your primary school?</asp:ListItem>
                    <asp:ListItem>What was your childhood nickname?</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="field">
                <label>Your answer</label>
                <asp:TextBox ID="txtSecA" runat="server" />
                <span class="muted" style="font-size:.8rem">You'll need this to reset your password later.</span>
            </div>
            <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-primary btn-large" Text="Create account" OnClick="btnRegister_Click" />
            <div class="auth-foot">
                <span class="muted">Already have an account?</span>
                <a href="<%= ResolveUrl("~/Pages/Account.aspx") %>">Sign in</a>
            </div>
        </div>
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
