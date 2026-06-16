<%@ Page Title="Account — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Account.aspx.cs" Inherits="BookStore.Pages.Account" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Account — Nova Books</title>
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

    <nav class="navbar">
        <ul class="nav-menu">
            <%= BookStore.NavMenu.Render() %>
        </ul>
    </nav>

    <main class="main-content">

<!-- ============== LOGIN MODE ============== -->
<asp:Panel ID="pnlLogin" runat="server" Visible="true">
<div class="auth-wrap">
    <div class="auth-card">
        <h1>Welcome back</h1>
        <p class="lead">Sign in to continue exploring Nova Books.</p>

        <asp:Panel ID="pnlLoginErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litLoginErr" runat="server" /></asp:Panel>

        <div class="form">
            <div class="field"><label>Email</label><asp:TextBox ID="txtLoginEmail" runat="server" TextMode="Email" placeholder="you@example.com" /></div>
            <div class="field"><label>Password</label><asp:TextBox ID="txtLoginPassword" runat="server" TextMode="Password" /></div>
            <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary btn-large" Text="Sign in" OnClick="btnLogin_Click" />
            <div class="auth-foot">
                <a href="<%= ResolveUrl("~/Pages/Register.aspx") %>">Create an account</a>
                <a href="<%= ResolveUrl("~/Pages/ForgotPassword.aspx") %>">Forgot password?</a>
            </div>
        </div>
    </div>
</div>
</asp:Panel>

<!-- ============== PROFILE MODE ============== -->
<asp:Panel ID="pnlProfile" runat="server" Visible="false">
<section class="section">
    <div class="section-head"><div><h2>My Account</h2><div class="lead">Manage your profile and orders.</div></div></div>
    <div style="max-width:1240px; margin:0 auto; padding:0 24px">
        <div class="dash-content">
            <div class="panel">
                <h2>Profile</h2>
                <asp:Panel ID="pnlSavedOk" runat="server" Visible="false" CssClass="form-ok">Profile updated.</asp:Panel>
                <asp:Panel ID="pnlSavedErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litSavedErr" runat="server" /></asp:Panel>
                <div class="form mt-4">
                    <div class="field"><label>Full name</label><asp:TextBox ID="txtName" runat="server" /></div>
                    <div class="form-row">
                        <div class="field"><label>Email (read only)</label><asp:TextBox ID="txtEmail" runat="server" ReadOnly="true" /></div>
                        <div class="field"><label>Phone</label><asp:TextBox ID="txtPhone" runat="server" /></div>
                    </div>
                    <div class="field"><label>Address</label><asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" /></div>
                    <div>
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" />
                    </div>
                </div>
                <div class="divider"></div>
                <h3>Change password</h3>
                <div class="form">
                    <div class="form-row">
                        <div class="field"><label>Current</label><asp:TextBox ID="txtCur" runat="server" TextMode="Password" /></div>
                        <div class="field"><label>New</label><asp:TextBox ID="txtNew" runat="server" TextMode="Password" /></div>
                    </div>
                    <div>
                        <asp:Button ID="btnPwd" runat="server" CssClass="btn btn-outline" Text="Update password" OnClick="btnPwd_Click" />
                    </div>
                </div>
            </div>

            <div class="panel">
                <h2>Recent orders</h2>
                <asp:Repeater ID="rptOrders" runat="server">
                    <ItemTemplate>
                        <div class="flex-between" style="padding:12px 0; border-bottom:1px solid var(--border-soft)">
                            <div>
                                <div style="font-weight:600">Order #<%# Eval("OrderId") %></div>
                                <div class="muted"><%# Eval("CreatedAt", "{0:yyyy-MM-dd HH:mm}") %></div>
                            </div>
                            <div>
                                <span class="tag <%# StatusCss((string)Eval("OrderStatus")) %>"><%# Eval("OrderStatus") %></span>
                                <strong style="margin-left:14px"><%# string.Format("${0:0.00}", Eval("TotalAmount")) %></strong>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlNoOrders" runat="server" Visible="false"><p class="muted mt-4">No orders yet.</p></asp:Panel>
            </div>
        </div>
    </div>
</section>
</asp:Panel>

    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
