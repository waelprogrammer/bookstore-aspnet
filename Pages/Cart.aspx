<%@ Page Title="Cart — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="BookStore.Pages.Cart" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Cart — Nova Books</title>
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

<div class="cart-page">
    <h1>Your Cart</h1>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <div class="empty"><h3>Your cart is empty</h3>
            <a class="btn btn-primary mt-4" href="<%= ResolveUrl("~/Pages/Books.aspx") %>">Browse books</a>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlCart" runat="server">
        <div class="panel mt-6">
            <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
                <ItemTemplate>
                    <div class="cart-row">
                        <img src='<%# ResolveUrl(!string.IsNullOrEmpty((string)Eval("ImageUrl")) ? (string)Eval("ImageUrl") : "~/Default.aspx") %>' alt="" />
                        <div>
                            <div style="font-weight:600"><%# Eval("Title") %></div>
                            <div class="muted"><%# Eval("Author") %></div>
                            <div class="muted"><%# string.Format("${0:0.00}", Eval("Price")) %></div>
                        </div>
                        <div>
                            <asp:TextBox runat="server" ID="txtQty" CssClass="qty-input field" Text='<%# Eval("Quantity") %>' />
                            <asp:Button runat="server" CssClass="btn btn-small btn-outline" Text="Update"
                                CommandName="Update" CommandArgument='<%# Eval("CartId") %>' />
                        </div>
                        <div style="font-weight:700"><%# string.Format("${0:0.00}", Eval("LineTotal")) %></div>
                        <div>
                            <asp:LinkButton runat="server" CssClass="btn btn-small btn-danger" Text="X"
                                CommandName="Remove" CommandArgument='<%# Eval("CartId") %>' />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <div class="flex-between mt-6" style="padding-top:14px; border-top:1px solid var(--border-soft)">
                <div class="muted">Subtotal</div>
                <div class="bd-price-large"><asp:Literal ID="litTotal" runat="server" /></div>
            </div>
            <div class="flex-between mt-4">
                <a class="btn btn-outline" href="<%= ResolveUrl("~/Pages/Books.aspx") %>">Continue shopping</a>
                <a class="btn btn-primary btn-large" href="<%= ResolveUrl("~/Pages/Checkout.aspx") %>">Proceed to checkout &#8594;</a>
            </div>
        </div>
    </asp:Panel>
</div>

    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
