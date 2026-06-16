<%@ Page Title="Contact — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="BookStore.Pages.Contact" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Contact — Nova Books</title>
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
    <div class="section-head"><div><h2>Contact us</h2><div class="lead">Questions, partnership ideas, or a recommendation? Drop a message.</div></div></div>
    <div style="max-width:1100px; margin:0 auto; padding:0 24px">
        <div class="dash-content">
            <div class="panel">
                <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="form-ok">Thanks — we got it.</asp:Panel>
                <asp:Panel ID="pnlErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litErr" runat="server" /></asp:Panel>
                <div class="form mt-4">
                    <div class="form-row">
                        <div class="field"><label>Your name</label><asp:TextBox ID="txtName" runat="server" /></div>
                        <div class="field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" /></div>
                    </div>
                    <div class="field"><label>Message</label><asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" /></div>
                    <div><asp:Button ID="btnSend" runat="server" Text="Send message" CssClass="btn btn-primary" OnClick="btnSend_Click" /></div>
                </div>
            </div>
            <div class="panel">
                <h3>Visit us</h3>
                <p class="muted">Nova Books HQ<br />123 Reader Avenue<br />Beirut, Lebanon</p>
                <div class="divider"></div>
                <h3>Hours</h3>
                <p class="muted">Mon–Sat 09:00 – 21:00<br />Sun 11:00 – 18:00</p>
                <div class="divider"></div>
                <h3>Email</h3>
                <p class="muted">hello@novabooks.example</p>
            </div>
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
