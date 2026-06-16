<%@ Page Title="Notifications — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="BookStore.Pages.Notifications" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Notifications — Nova Books</title>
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
        <section class="section">
            <div class="section-head">
                <div><h2>Notifications</h2><div class="lead">Updates about the books you requested.</div></div>
                <asp:Button ID="btnClear" runat="server" CssClass="btn btn-outline btn-small" Text="Clear all"
                            OnClick="btnClear_Click" OnClientClick="return confirm('Clear all your notifications?');" />
            </div>
            <div class="container" style="max-width:760px">
                <div id="notifList" runat="server">
                    <div class="empty"><h3>No notifications yet</h3><p>We'll let you know when a book you requested is added.</p></div>
                </div>
            </div>
        </section>
    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
