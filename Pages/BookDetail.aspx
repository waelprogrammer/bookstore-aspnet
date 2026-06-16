<%@ Page Title="Book — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="BookDetail.aspx.cs" Inherits="BookStore.Pages.BookDetail" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Book — Nova Books</title>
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

<asp:Panel ID="pnlNotFound" runat="server" Visible="false">
    <div style="max-width:800px; margin:80px auto; padding:0 24px">
        <div class="empty"><h3>Book not found</h3>
            <a class="btn btn-primary mt-4" href="<%= ResolveUrl("~/Pages/Books.aspx") %>">Back to catalog</a>
        </div>
    </div>
</asp:Panel>

<asp:Panel ID="pnlBook" runat="server">
    <div class="bd-grid">
        <div class="bd-cover">
            <asp:Image ID="imgCover" runat="server" />
        </div>
        <div>
            <h1><asp:Literal ID="litTitle" runat="server" /></h1>
            <div class="muted">by <strong><asp:Literal ID="litAuthor" runat="server" /></strong></div>
            <div class="bd-meta">
                <span class="chip"><asp:Literal ID="litCategory" runat="server" /></span>
                <span class="chip"><asp:Literal ID="litPublisher" runat="server" /></span>
                <span class="chip"><asp:Literal ID="litStock" runat="server" /></span>
            </div>
            <div class="stars" style="font-size:1.2rem; margin-bottom:8px"><asp:Literal ID="litStars" runat="server" /></div>
            <div class="bd-price-large"><asp:Literal ID="litPrice" runat="server" /></div>

            <p class="mt-4"><asp:Literal ID="litDesc" runat="server" /></p>

            <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="form-ok mt-4"><asp:Literal ID="litOk" runat="server" /></asp:Panel>

            <div class="mt-6" style="display:flex; gap:12px; flex-wrap:wrap; align-items:center">
                <asp:DropDownList ID="ddlQty" runat="server" CssClass="qty-input field" Style="width:90px">
                    <asp:ListItem>1</asp:ListItem><asp:ListItem>2</asp:ListItem><asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem><asp:ListItem>5</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnAddCart" runat="server" Text="Add to cart" CssClass="btn btn-primary" OnClick="btnAddCart_Click" />
            </div>
        </div>
    </div>

    <section class="section alt">
        <div class="section-head">
            <div><h2>Reviews</h2></div>
        </div>
        <div style="max-width:900px; margin:0 auto; padding:0 24px">
            <div class="panel">
                <asp:Repeater ID="rptReviews" runat="server">
                    <ItemTemplate>
                        <div class="review-item">
                            <div class="flex-between">
                                <strong><%# Eval("CustomerName") %></strong>
                                <span class="stars"><%# RenderStars(Eval("Rating")) %></span>
                            </div>
                            <p class="muted mt-2"><%# Eval("Comment") %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlNoReviews" runat="server" Visible="false"><p class="muted">No reviews yet — be the first.</p></asp:Panel>

                <asp:Panel ID="pnlReviewForm" runat="server" Visible="false">
                    <div class="divider"></div>
                    <h3>Write a review</h3>
                    <div class="form">
                        <div class="form-row">
                            <div class="field">
                                <label>Rating</label>
                                <asp:DropDownList ID="ddlRating" runat="server">
                                    <asp:ListItem Value="5">5 - Excellent</asp:ListItem>
                                    <asp:ListItem Value="4">4 - Good</asp:ListItem>
                                    <asp:ListItem Value="3">3 - Average</asp:ListItem>
                                    <asp:ListItem Value="2">2 - Poor</asp:ListItem>
                                    <asp:ListItem Value="1">1 - Terrible</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="field"><label>&nbsp;</label></div>
                        </div>
                        <div class="field">
                            <label>Comment</label>
                            <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" />
                        </div>
                        <div>
                            <asp:Button ID="btnReview" runat="server" Text="Post review" CssClass="btn btn-primary" OnClick="btnReview_Click" />
                        </div>
                    </div>
                </asp:Panel>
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
