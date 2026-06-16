<%@ Page Title="Admin — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="BookStore.Pages.Admin" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Admin — Nova Books</title>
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

<asp:Panel ID="pnlDenied" runat="server" Visible="false">
    <div style="max-width:800px; margin:80px auto; padding:0 24px"><div class="empty"><h3>Access denied</h3><p>Admin only.</p></div></div>
</asp:Panel>

<asp:Panel ID="pnlAdmin" runat="server">
<div class="dash-page">
    <div class="dash-header"><h1>Admin Dashboard</h1><div class="muted">Welcome, <asp:Literal ID="litName" runat="server" /></div></div>

    <div class="dash-tabs">
        <asp:LinkButton ID="tabOverview" runat="server" Text="Overview" OnClick="Tab_Click" CommandArgument="overview" />
        <asp:LinkButton ID="tabBooks"    runat="server" Text="Books"    OnClick="Tab_Click" CommandArgument="books" />
        <asp:LinkButton ID="tabCats"     runat="server" Text="Categories" OnClick="Tab_Click" CommandArgument="cats" />
        <asp:LinkButton ID="tabOrders"   runat="server" Text="Orders"   OnClick="Tab_Click" CommandArgument="orders" />
        <asp:LinkButton ID="tabUsers"    runat="server" Text="Users"    OnClick="Tab_Click" CommandArgument="users" />
        <asp:LinkButton ID="tabLogs"     runat="server" Text="Activity logs" OnClick="Tab_Click" CommandArgument="logs" />
        <asp:LinkButton ID="tabRequests" runat="server" Text="Book requests" OnClick="Tab_Click" CommandArgument="requests" />
    </div>

    <!-- ======== OVERVIEW ======== -->
    <asp:Panel ID="panelOverview" runat="server">
        <div class="stat-grid">
            <div class="stat-card"><div class="stat-label">Revenue</div><div class="stat-value"><asp:Literal ID="litRevenue" runat="server" /></div><div class="stat-foot">All-time</div></div>
            <div class="stat-card"><div class="stat-label">Orders</div><div class="stat-value"><asp:Literal ID="litOrders" runat="server" /></div><div class="stat-foot"><asp:Literal ID="litPending" runat="server" /> pending</div></div>
            <div class="stat-card"><div class="stat-label">Books</div><div class="stat-value"><asp:Literal ID="litBooks" runat="server" /></div><div class="stat-foot"><asp:Literal ID="litLow" runat="server" /> low stock</div></div>
            <div class="stat-card"><div class="stat-label">Users</div><div class="stat-value"><asp:Literal ID="litUsers" runat="server" /></div><div class="stat-foot">Across all roles</div></div>
        </div>

        <div class="dash-content">
            <div class="panel">
                <h2>Revenue by month</h2>
                <div class="bar-chart">
                    <asp:Repeater ID="rptRevenue" runat="server">
                        <ItemTemplate>
                            <div class="bar" style='<%# string.Format("height:{0}%", BarPct(Convert.ToDecimal(Eval("Revenue")))) %>' data-value='<%# string.Format("${0:N0}", Eval("Revenue")) %>'></div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div class="bar-labels">
                    <asp:Repeater ID="rptRevLbl" runat="server">
                        <ItemTemplate><span><%# Eval("YearMonth") %></span></ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
            <div class="panel">
                <h2>Sales by category</h2>
                <asp:Repeater ID="rptCatSales" runat="server">
                    <ItemTemplate>
                        <div class="hbar">
                            <div class="lbl"><%# Eval("CategoryName") %></div>
                            <div class="track"><div class="fill" style='<%# string.Format("width:{0}%", BarPct(Convert.ToDecimal(Eval("Revenue")))) %>'></div></div>
                            <div class="val"><%# string.Format("${0:N0}", Eval("Revenue")) %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="panel mt-6" style="max-width:1240px; margin-left:auto; margin-right:auto">
            <h2>Top selling books</h2>
            <table class="data-table mt-4">
                <thead><tr><th>Title</th><th>Author</th><th>Sold</th><th>Revenue</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptTop" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Eval("Title") %></td><td><%# Eval("Author") %></td><td><%# Eval("UnitsSold") %></td><td><%# string.Format("${0:N2}", Eval("Revenue")) %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

    <!-- ======== BOOKS ======== -->
    <asp:Panel ID="panelBooks" runat="server" Visible="false">
        <div style="max-width:1240px; margin:0 auto; padding:0 24px">
            <asp:Panel ID="pnlBookForm" runat="server" Visible="false" CssClass="panel mb-4">
                <h2><asp:Literal ID="litBookFormTitle" runat="server" /></h2>
                <asp:HiddenField ID="hfBookId" runat="server" />
                <div class="form mt-4">
                    <div class="form-row">
                        <div class="field"><label>Title</label><asp:TextBox ID="bTitle" runat="server" /></div>
                        <div class="field"><label>Author</label><asp:TextBox ID="bAuthor" runat="server" /></div>
                    </div>
                    <div class="form-row">
                        <div class="field"><label>Publisher</label><asp:TextBox ID="bPub" runat="server" /></div>
                        <div class="field"><label>Reviewer</label><asp:TextBox ID="bRev" runat="server" /></div>
                    </div>
                    <div class="form-row">
                        <div class="field"><label>Price</label><asp:TextBox ID="bPrice" runat="server" /></div>
                        <div class="field"><label>Stock</label><asp:TextBox ID="bStock" runat="server" /></div>
                    </div>
                    <div class="form-row">
                        <div class="field"><label>Category</label><asp:DropDownList ID="bCat" runat="server" /></div>
                        <div class="field"><label>Publish date</label><asp:TextBox ID="bDate" runat="server" TextMode="Date" /></div>
                    </div>
                    <div class="form-row">
                        <div class="field"><label>Image URL</label><asp:TextBox ID="bImg" runat="server" /></div>
                        <div class="field"><label>Featured</label><asp:CheckBox ID="bFeat" runat="server" /></div>
                    </div>
                    <div class="field"><label>Description</label><asp:TextBox ID="bDesc" runat="server" TextMode="MultiLine" Rows="3" /></div>
                    <asp:Panel ID="pnlBookErr" runat="server" Visible="false" CssClass="form-error"><asp:Literal ID="litBookErr" runat="server" /></asp:Panel>
                    <div>
                        <asp:Button ID="btnBookSave" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnBookSave_Click" />
                        <asp:Button ID="btnBookCancel" runat="server" CssClass="btn btn-outline" Text="Cancel" OnClick="btnBookCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </asp:Panel>

            <div class="toolbar">
                <asp:Button ID="btnNewBook" runat="server" Text="+ New book" CssClass="btn btn-primary" OnClick="btnNewBook_Click" />
            </div>
            <table class="data-table">
                <thead><tr><th>ID</th><th>Title</th><th>Author</th><th>Category</th><th>Price</th><th>Stock</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptBooks" runat="server" OnItemCommand="rptBooks_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>#<%# Eval("BookId") %></td>
                                <td><%# Eval("Title") %></td>
                                <td><%# Eval("Author") %></td>
                                <td><%# Eval("CategoryName") %></td>
                                <td><%# string.Format("${0:0.00}", Eval("Price")) %></td>
                                <td><%# Eval("StockQuantity") %></td>
                                <td>
                                    <asp:LinkButton runat="server" CssClass="btn btn-small btn-outline" Text="Edit" CommandName="Edit" CommandArgument='<%# Eval("BookId") %>' />
                                    <asp:LinkButton runat="server" CssClass="btn btn-small btn-danger" Text="Delete" CommandName="Delete" CommandArgument='<%# Eval("BookId") %>' OnClientClick="return confirm('Delete this book?');" />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

    <!-- ======== CATEGORIES ======== -->
    <asp:Panel ID="panelCats" runat="server" Visible="false">
        <div style="max-width:800px; margin:0 auto; padding:0 24px">
            <div class="panel mb-4">
                <h3>Add new</h3>
                <div class="toolbar mt-4">
                    <div class="field" style="flex:1"><asp:TextBox ID="txtCatName" runat="server" placeholder="Category name" /></div>
                    <asp:Button ID="btnAddCat" runat="server" CssClass="btn btn-primary" Text="Add" OnClick="btnAddCat_Click" />
                </div>
            </div>
            <table class="data-table">
                <thead><tr><th>ID</th><th>Name</th><th>Books</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptCats" runat="server" OnItemCommand="rptCats_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>#<%# Eval("CategoryId") %></td>
                                <td><asp:TextBox runat="server" ID="txtCEdit" Text='<%# Eval("CategoryName") %>' /></td>
                                <td><%# Eval("BookCount") %></td>
                                <td>
                                    <asp:LinkButton runat="server" CssClass="btn btn-small btn-outline" Text="Rename" CommandName="Rename" CommandArgument='<%# Eval("CategoryId") %>' />
                                    <asp:LinkButton runat="server" CssClass="btn btn-small btn-danger" Text="Delete" CommandName="Delete" CommandArgument='<%# Eval("CategoryId") %>' OnClientClick="return confirm('Delete?');" />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

    <!-- ======== ORDERS ======== -->
    <asp:Panel ID="panelOrders" runat="server" Visible="false">
        <div style="max-width:1240px; margin:0 auto; padding:0 24px">
            <asp:Panel ID="pnlOrderDetail" runat="server" Visible="false" CssClass="panel mb-4">
                <h2>Order #<asp:Literal ID="litOdId" runat="server" /></h2>
                <div class="dash-content">
                    <div>
                        <div class="muted">Customer</div>
                        <div style="font-weight:700"><asp:Literal ID="litOdCustomer" runat="server" /></div>
                        <div class="muted"><asp:Literal ID="litOdEmail" runat="server" /></div>
                        <div class="muted"><asp:Literal ID="litOdPhone" runat="server" /></div>
                        <div class="muted"><asp:Literal ID="litOdAddress" runat="server" /></div>
                    </div>
                    <div>
                        <div class="muted">Status</div>
                        <asp:DropDownList ID="ddlOdStatus" runat="server">
                            <asp:ListItem>Pending</asp:ListItem>
                            <asp:ListItem>Delivered</asp:ListItem>
                            <asp:ListItem>Cancelled</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnOdStatus" runat="server" CssClass="btn btn-outline mt-2" Text="Update" OnClick="btnOdStatus_Click" />
                    </div>
                </div>
                <table class="data-table mt-4">
                    <thead><tr><th>Book</th><th>Qty</th><th>Price</th><th>Total</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptOdItems" runat="server">
                            <ItemTemplate>
                                <tr><td><%# Eval("Title") %></td><td><%# Eval("Quantity") %></td><td><%# string.Format("${0:0.00}", Eval("Price")) %></td><td><%# string.Format("${0:0.00}", Eval("LineTotal")) %></td></tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <div class="flex-between mt-4">
                    <asp:Button ID="btnOdBack" runat="server" Text="Back" CssClass="btn btn-outline" OnClick="btnOdBack_Click" />
                    <strong>Total: <asp:Literal ID="litOdTotal" runat="server" /></strong>
                </div>
            </asp:Panel>

            <table class="data-table">
                <thead><tr><th>ID</th><th>Customer</th><th>Date</th><th>Total</th><th>Status</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptOrdersList" runat="server" OnItemCommand="rptOrders_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>#<%# Eval("OrderId") %></td>
                                <td><%# Eval("CustomerName") %><br/><span class="muted"><%# Eval("CustomerEmail") %></span></td>
                                <td><%# Eval("CreatedAt", "{0:yyyy-MM-dd HH:mm}") %></td>
                                <td><%# string.Format("${0:0.00}", Eval("TotalAmount")) %></td>
                                <td><span class="tag <%# StatusCss((string)Eval("OrderStatus")) %>"><%# Eval("OrderStatus") %></span></td>
                                <td><asp:LinkButton runat="server" CssClass="btn btn-small btn-outline" Text="Open" CommandName="Open" CommandArgument='<%# Eval("OrderId") %>' /></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

    <!-- ======== USERS ======== -->
    <asp:Panel ID="panelUsers" runat="server" Visible="false">
        <div style="max-width:1240px; margin:0 auto; padding:0 24px">
            <table class="data-table">
                <thead><tr><th>ID</th><th>Name</th><th>Email</th><th>Phone</th><th>Role</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>#<%# Eval("UserId") %></td>
                                <td><%# Eval("FullName") %></td>
                                <td><%# Eval("Email") %></td>
                                <td><%# Eval("Phone") %></td>
                                <td><span class="tag info"><%# Eval("RoleName") %></span></td>
                                <td>
                                    <asp:LinkButton runat="server" CssClass="btn btn-small btn-danger" Text="Delete" CommandName="Delete" CommandArgument='<%# Eval("UserId") %>' OnClientClick="return confirm('Delete user?');" />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

    <!-- ======== LOGS ======== -->
    <asp:Panel ID="panelLogs" runat="server" Visible="false">
        <div style="max-width:1240px; margin:0 auto; padding:0 24px">
            <table class="data-table">
                <thead><tr><th>When</th><th>Who</th><th>Action</th><th>Details</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptLogs" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("CreatedAt", "{0:yyyy-MM-dd HH:mm}") %></td>
                                <td><%# Eval("Who") %></td>
                                <td><strong><%# Eval("Action") %></strong></td>
                                <td><%# Eval("Details") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

    <!-- ======== BOOK REQUESTS (user wishlist) ======== -->
    <asp:Panel ID="panelRequests" runat="server" Visible="false">
        <div style="max-width:1240px; margin:0 auto; padding:0 24px">
            <p class="muted">Books users want that we don't stock yet. When you add a matching book in the <strong>Books</strong> tab, the user is notified automatically.</p>
            <table class="data-table">
                <thead><tr><th>Requested</th><th>Book title</th><th>Author</th><th>Requested by</th><th>Details</th><th>Status</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptRequests" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("CreatedAt", "{0:yyyy-MM-dd}") %></td>
                                <td><strong><%# Eval("BookTitle") %></strong></td>
                                <td><%# Eval("Author") %></td>
                                <td><%# Eval("UserFullName") %><br /><span class="muted"><%# Eval("UserEmail") %></span></td>
                                <td>
                                    <%# string.IsNullOrEmpty((string)Eval("ISBN")) ? "" : "ISBN: " + Eval("ISBN") + "<br/>" %>
                                    <%# string.IsNullOrEmpty((string)Eval("Publisher")) ? "" : "Publisher: " + Eval("Publisher") + "<br/>" %>
                                    <%# string.IsNullOrEmpty((string)Eval("Category")) ? "" : "Category: " + Eval("Category") + "<br/>" %>
                                    <%# Eval("PublishYear") == null ? "" : "Year: " + Eval("PublishYear") %>
                                </td>
                                <td><span class="badge"><%# Eval("Status") %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:Panel ID="pnlNoRequests" runat="server" Visible="false">
                <div class="empty"><h3>No book requests yet</h3><p>Users haven't requested any books.</p></div>
            </asp:Panel>
        </div>
    </asp:Panel>

</div>
</asp:Panel>

    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
