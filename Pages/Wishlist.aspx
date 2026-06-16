<%@ Page Title="Wishlist — Request a Book" Language="C#" AutoEventWireup="true" CodeBehind="Wishlist.aspx.cs" Inherits="BookStore.Pages.Wishlist" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Wishlist — Request a Book</title>
    <link href="<%= ResolveUrl("~/Styles/Site.css") %>" rel="stylesheet" type="text/css" />
    <style>
        /* structural only — visual styling comes from Site.css */
        .tab-pane { display: none; }
        .tab-pane.active { display: block; }
    </style>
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

    <div class="dash-page">
        <div class="dash-header">
            <h1>My Wishlist</h1>
            <div class="muted">Request books we don't have yet. We'll notify you when they're added.</div>
        </div>

        <div class="dash-tabs">
            <a href="javascript:void(0)" class="active" onclick="switchTab('request', this)">Request a Book</a>
            <a href="javascript:void(0)" onclick="switchTab('myRequests', this)">My Requests</a>
        </div>

        <div class="container">

            <!-- TAB 1: Request a Book -->
            <div id="request" class="tab-pane active">
                <div class="panel" style="max-width:640px">
                    <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="form-ok">
                        <asp:Literal ID="litMsg" runat="server" />
                    </asp:Panel>

                    <div class="form mt-4">
                        <div class="field">
                            <label>Book title *</label>
                            <asp:TextBox ID="tbxTitle" runat="server" placeholder="The title you're looking for" />
                        </div>
                        <div class="field">
                            <label>Author *</label>
                            <asp:TextBox ID="tbxAuthor" runat="server" placeholder="Author name" />
                        </div>
                        <div class="form-row">
                            <div class="field">
                                <label>ISBN (optional)</label>
                                <asp:TextBox ID="tbxISBN" runat="server" placeholder="978-0-123456-78-9" />
                            </div>
                            <div class="field">
                                <label>Publisher (optional)</label>
                                <asp:TextBox ID="tbxPublisher" runat="server" placeholder="Publisher name" />
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="field">
                                <label>Category (optional)</label>
                                <asp:DropDownList ID="ddlCategory" runat="server">
                                    <asp:ListItem Value="">— Select category —</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="field">
                                <label>Publish year (optional)</label>
                                <asp:TextBox ID="tbxYear" runat="server" TextMode="Number" placeholder="2023" />
                            </div>
                        </div>
                        <div class="field">
                            <label>Additional information (optional)</label>
                            <asp:TextBox ID="tbxDescription" runat="server" TextMode="MultiLine" placeholder="Edition, series, or anything that helps us find it" />
                        </div>
                        <div>
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit request" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- TAB 2: My Requests -->
            <div id="myRequests" class="tab-pane">
                <div id="requestsContainer" runat="server">
                    <div class="empty"><h3>No requests yet</h3><p>Request your first book in the "Request a Book" tab.</p></div>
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

<script>
function switchTab(tabName, link) {
    document.querySelectorAll('.tab-pane').forEach(function (el) { el.classList.remove('active'); });
    document.querySelectorAll('.dash-tabs a').forEach(function (el) { el.classList.remove('active'); });
    document.getElementById(tabName).classList.add('active');
    if (link) link.classList.add('active');
    if (tabName === 'myRequests') {
        __doPostBack('', 'loadRequests');
    }
}
</script>

</body>
</html>
