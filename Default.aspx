<%@ Page Title="Nova Books — Explore Stories, Discover Worlds" Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BookStore.Default" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Nova Books — Explore Stories, Discover Worlds</title>
    <link href="<%= ResolveUrl("~/Styles/Site.css") %>" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
<div class="wrapper">

    <!-- ===== Simple header (was Header.ascx) ===== -->
    <header class="header">
        <div class="header-container">
            <a href="<%= ResolveUrl("~/Default.aspx") %>" class="logo"><span class="logo-icon">N</span> NOVA BOOKS</a>
            <div class="header-actions">
                <%= BookStore.HeaderNav.Render() %>
            </div>
        </div>
    </header>

    <!-- ===== Simple navigation (was Navigation.ascx) ===== -->
    <nav class="navbar">
        <ul class="nav-menu">
            <%= BookStore.NavMenu.Render() %>
        </ul>
    </nav>

    <main class="main-content">

    <!-- ============================= HERO ============================= -->
    <section class="hero-section">
        <div class="hero-grid">
            <div class="hero-text">
                <h1>EXPLORE<br/>STORIES,<br/>DISCOVER<br/><span class="accent">WORLDS</span></h1>
                <p>Hand-picked books, fresh arrivals every week, and reader-loved bestsellers. Step inside Nova Books — where every shelf is a doorway.</p>
                <div class="hero-cta">
                    <a href="<%= ResolveUrl("~/Pages/Books.aspx") %>" class="btn btn-primary btn-large">View Books</a>
                    <a href="<%= ResolveUrl("~/Pages/About.aspx") %>" class="btn btn-secondary btn-large">About Us</a>
                </div>
            </div>
            <div class="hero-books">
                <a class="hero-book" runat="server" id="lnkHero1" href="~/Pages/Books.aspx">
                    <asp:Image ID="imgHero1" runat="server" AlternateText="The Midnight Library" />
                </a>
                <a class="hero-book" runat="server" id="lnkHero2" href="~/Pages/Books.aspx">
                    <asp:Image ID="imgHero2" runat="server" AlternateText="Where the Crawdads Sing" />
                </a>
            </div>
        </div>
    </section>

    <!-- ============================= FEATURED THIS MONTH ============================= -->
    <section class="section">
        <div class="section-head">
            <div>
                <h2>Featured This Month</h2>
                <div class="lead">Curated picks our team loves right now.</div>
            </div>
            <a href="<%= ResolveUrl("~/Pages/Books.aspx") %>" class="btn btn-outline">View all</a>
        </div>

        <div class="books-grid">
            <asp:Repeater ID="rptFeatured" runat="server">
                <ItemTemplate>
                    <a href='<%# ResolveUrl("~/Pages/BookDetail.aspx?id=" + Eval("BookId")) %>' class="product-card">
                        <div class="product-image">
                            <asp:Literal runat="server" Text='<%# !string.IsNullOrEmpty((string)Eval("ImageUrl")) ? string.Format("<img src=\"{0}\" alt=\"\" />", ResolveUrl((string)Eval("ImageUrl"))) : "" %>' />
                        </div>
                        <div class="product-info">
                            <h3><%# Eval("Title") %></h3>
                            <p class="author"><%# Eval("Author") %></p>
                            <div class="stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
                            <div class="product-footer">
                                <span class="price"><%# string.Format("${0:0.00}", Eval("Price")) %></span>
                                <span class="chip"><%# Eval("CategoryName") %></span>
                            </div>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- ============================= BESTSELLER CAROUSEL ============================= -->
    <section class="section alt">
        <div class="section-head">
            <div>
                <h2>Our Bestseller Carousel</h2>
                <div class="lead">The titles our readers can't put down.</div>
            </div>
        </div>

        <div class="books-grid">
            <asp:Repeater ID="rptBestsellers" runat="server">
                <ItemTemplate>
                    <a href='<%# ResolveUrl("~/Pages/BookDetail.aspx?id=" + Eval("BookId")) %>' class="product-card">
                        <div class="product-image">
                            <asp:Literal runat="server" Text='<%# !string.IsNullOrEmpty((string)Eval("ImageUrl")) ? string.Format("<img src=\"{0}\" alt=\"\" />", ResolveUrl((string)Eval("ImageUrl"))) : "" %>' />
                        </div>
                        <div class="product-info">
                            <h3><%# Eval("Title") %></h3>
                            <p class="author"><%# Eval("Author") %></p>
                            <div class="stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
                            <div class="product-footer">
                                <span class="price"><%# string.Format("${0:0.00}", Eval("Price")) %></span>
                                <span class="chip"><%# Eval("CategoryName") %></span>
                            </div>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- ============================= USER REVIEWS ============================= -->
    <section class="reviews-section">
        <div class="section-head">
            <div>
                <h2>User Reviews</h2>
                <div class="lead">What our readers are saying.</div>
            </div>
        </div>
        <div class="reviews-grid">
            <div class="review-card">
                <div class="author-line">
                    <div class="avatar">R</div>
                    <div>
                        <h4>Rania B.</h4>
                        <div class="muted" style="font-size:0.82rem">Verified buyer</div>
                    </div>
                </div>
                <div class="stars review-stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
                <p>"Nova Books is now my favourite place to discover new authors. The recommendations are spot-on and shipping was fast."</p>
            </div>
            <div class="review-card">
                <div class="author-line">
                    <div class="avatar">K</div>
                    <div>
                        <h4>Karim L.</h4>
                        <div class="muted" style="font-size:0.82rem">Verified buyer</div>
                    </div>
                </div>
                <div class="stars review-stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
                <p>"I love the curated lists. Found three books I'd never have picked up otherwise — all five-star reads."</p>
            </div>
            <div class="review-card">
                <div class="author-line">
                    <div class="avatar">M</div>
                    <div>
                        <h4>Maya S.</h4>
                        <div class="muted" style="font-size:0.82rem">Verified buyer</div>
                    </div>
                </div>
                <div class="stars review-stars">&#9733;&#9733;&#9733;&#9733;&#9734;</div>
                <p>"Beautiful site, easy checkout, packaging was lovely. Will absolutely come back."</p>
            </div>
        </div>
    </section>

    <!-- ============================= NEWSLETTER ============================= -->
    <section class="newsletter-section">
        <div class="newsletter-grid">
            <div>
                <h2>Stay Updated on<br/>New Releases &amp; Events</h2>
                <p>Sign up for curated book lists and event invites — about once a month, no spam.</p>
            </div>
            <div>
                <asp:Panel ID="pnlSubscribed" runat="server" Visible="false" CssClass="form-ok">Thanks — you're on the list!</asp:Panel>
                <div class="newsletter-form">
                    <asp:TextBox ID="txtEmail" runat="server" placeholder="Enter your email" />
                    <asp:Button ID="btnSubscribe" runat="server" Text="Subscribe" CssClass="btn btn-primary" OnClick="btnSubscribe_Click" />
                </div>
            </div>
        </div>
    </section>

    </main>

    <!-- ===== Simple footer (was Footer.ascx) ===== -->
    <footer class="footer">
        <div class="footer-bottom">
            Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.
        </div>
    </footer>

</div>
</form>
</body>
</html>
