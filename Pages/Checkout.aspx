<%@ Page Title="Checkout — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="BookStore.Pages.Checkout" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Checkout — Nova Books</title>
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
    <h1>Checkout</h1>

    <asp:Panel ID="pnlOk" runat="server" Visible="false">
        <div class="panel mt-6">
            <h2>Thank you</h2>
            <p>Order <strong>#<asp:Literal ID="litOrderId" runat="server" /></strong> placed successfully.</p>
            <a class="btn btn-primary mt-4" href="<%= ResolveUrl("~/Pages/Account.aspx") %>">View my orders</a>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlCheckout" runat="server">
    <div class="dash-content mt-6">
        <div class="panel">
            <h2>Delivery</h2>
            <div class="form mt-4">
                <div class="field"><label>Full name</label><asp:TextBox ID="txtName" runat="server" /></div>
                <div class="field"><label>Address</label><asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" /></div>
                <div class="form-row">
                    <div class="field"><label>Phone</label><asp:TextBox ID="txtPhone" runat="server" /></div>
                    <div class="field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" /></div>
                </div>
                <div class="field">
                    <label>Payment method</label>
                    <asp:DropDownList ID="ddlMethod" runat="server">
                        <asp:ListItem Value="Card">Credit card</asp:ListItem>
                        <asp:ListItem Value="COD">Cash on delivery</asp:ListItem>
                        <asp:ListItem Value="Wallet">Wallet</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Panel ID="pnlErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litErr" runat="server" /></asp:Panel>
                <asp:Button ID="btnPlace" runat="server" Text="Place order" CssClass="btn btn-primary btn-large" OnClick="btnPlace_Click" />
            </div>
        </div>

        <div class="panel">
            <h2>Order summary</h2>
            <asp:Repeater ID="rptItems" runat="server">
                <ItemTemplate>
                    <div class="flex-between" style="padding:8px 0; border-bottom:1px solid var(--border-soft)">
                        <div>
                            <div style="font-weight:600"><%# Eval("Title") %></div>
                            <div class="muted"><%# Eval("Quantity") %> &#215; <%# string.Format("${0:0.00}", Eval("Price")) %></div>
                        </div>
                        <div style="font-weight:700"><%# string.Format("${0:0.00}", Eval("LineTotal")) %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <div class="flex-between mt-4">
                <strong>Total</strong>
                <strong class="bd-price-large"><asp:Literal ID="litTotal" runat="server" /></strong>
            </div>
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
