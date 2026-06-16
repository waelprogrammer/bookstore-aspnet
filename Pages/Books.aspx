<%@ Page Title="Books — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Books.aspx.cs" Inherits="BookStore.Pages.Books" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Books — Nova Books</title>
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

<section style="background:var(--bg-navy); color:#fff; padding:60px 24px 50px; text-align:center">
    <h1 style="color:#fff">Browse The Catalog</h1>
    <p style="color:var(--bg-brown-soft); max-width:560px; margin:12px auto 0">Filter by genre, sort by what matters to you, and tap any cover to dive deeper.</p>
</section>

<div class="books-page-grid">

    <!-- ===== Genre filter (was CategoryFilter.ascx, now inline) ===== -->
    <aside class="sidebar">
        <aside class="category-filter">
            <h3>Genre</h3>
            <ul>
                <li><a href='<%= ResolveUrl("~/Pages/Books.aspx") %>'>All books</a></li>
                <asp:Repeater ID="rptCats" runat="server">
                    <ItemTemplate>
                        <li>
                            <a href='<%# ResolveUrl("~/Pages/Books.aspx?cat=" + Eval("CategoryId")) %>'>
                                <%# Eval("CategoryName") %>
                            </a>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </aside>
    </aside>

    <main>
        <!-- ===== Search + sort bar (was SearchBar.ascx, now inline) ===== -->
        <div class="search-bar">
            <div class="search-bar-row">
                <div class="field">
                    <label>Search</label>
                    <asp:TextBox ID="txtKeyword" runat="server" placeholder="Title, author, publisher" />
                </div>
                <div class="field">
                    <label>Sort by</label>
                    <asp:DropDownList ID="ddlSort" runat="server">
                        <asp:ListItem Value="title" Text="Title" />
                        <asp:ListItem Value="price_asc" Text="Price (low to high)" />
                        <asp:ListItem Value="price_desc" Text="Price (high to low)" />
                        <asp:ListItem Value="bestseller" Text="Bestseller" />
                    </asp:DropDownList>
                </div>
                <div class="field">
                    <label>Min $</label>
                    <asp:TextBox ID="txtMin" runat="server" />
                </div>
                <div class="field">
                    <label>Max $</label>
                    <asp:TextBox ID="txtMax" runat="server" />
                </div>
                <div>
                    <asp:Button ID="btnApply" runat="server" Text="Apply" CssClass="btn btn-primary" OnClick="btnApply_Click" />
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <div class="empty"><h3>No books match your filters</h3><p>Try widening the search or clearing fields.</p></div>
        </asp:Panel>

        <asp:Panel ID="BooksPanel" runat="server" CssClass="books-grid" style="padding:0">
            <asp:Repeater ID="rpt" runat="server">
                <ItemTemplate>
                    <a href='<%# ResolveUrl("~/Pages/BookDetail.aspx?id=" + Eval("BookId")) %>' class="product-card">
                        <div class="product-image">
                            <asp:Literal runat="server" Text='<%# !string.IsNullOrEmpty((string)Eval("ImageUrl")) ? string.Format("<img src=\"{0}\" alt=\"\" />", ResolveUrl((string)Eval("ImageUrl"))) : "" %>' />
                        </div>
                        <div class="product-info">
                            <h3><%# Eval("Title") %></h3>
                            <p class="author"><%# Eval("Author") %></p>
                            <p class="description"><%# Eval("Description") %></p>
                            <div class="stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
                            <div class="product-footer">
                                <span class="price"><%# string.Format("${0:0.00}", Eval("Price")) %></span>
                                <span class="chip"><%# Eval("CategoryName") %></span>
                            </div>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>
    </main>
</div>

    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
