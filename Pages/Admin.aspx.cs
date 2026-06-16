using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore.Pages
{
    // =========================================================================
    // Admin.aspx — Admin Dashboard
    // -------------------------------------------------------------------------
    // Access: Admin role only. All other users see pnlDenied.
    // Tabs: overview / books / cats (genres) / orders / users / logs / requests
    // The active tab is remembered in Session["admin_tab"] so it survives postbacks.
    // =========================================================================
    public partial class Admin : Page
    {
        // Used by the revenue chart helper to scale bar heights proportionally
        private decimal _maxRev = 1m;

        // The active tab name — read from / written to Session so it survives button clicks
        private string CurrentTab
        {
            get { return Session["admin_tab"] as string ?? "overview"; }
            set { Session["admin_tab"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only Admin role is allowed — show access denied panel to everyone else
            if (!CurrentUser.IsLoggedIn || !CurrentUser.InRole(Roles.Admin))
            {
                pnlAdmin.Visible = false;
                pnlDenied.Visible = true;
                return;
            }

            litName.Text = Server.HtmlEncode(CurrentUser.FullName);

            if (!IsPostBack)
            {
                // Pre-load the dropdowns used in the book form
                LoadCategoriesDropdown();
                Render();
            }
        }

        // Called when any tab button is clicked.
        // e.g. tabBooks has CommandArgument="books" → sets CurrentTab = "books"
        protected void Tab_Click(object sender, EventArgs e)
        {
            var lb = (LinkButton)sender;
            CurrentTab = lb.CommandArgument;
            Render();
        }

        // Shows the correct panel + loads its data. Called on first load and on every tab click.
        private void Render()
        {
            panelOverview.Visible = CurrentTab == "overview";
            panelBooks.Visible    = CurrentTab == "books";
            panelCats.Visible     = CurrentTab == "cats";
            panelOrders.Visible   = CurrentTab == "orders";
            panelUsers.Visible    = CurrentTab == "users";
            panelLogs.Visible     = CurrentTab == "logs";
            panelRequests.Visible = CurrentTab == "requests";

            tabOverview.CssClass = CurrentTab == "overview" ? "active" : "";
            tabBooks.CssClass    = CurrentTab == "books" ? "active" : "";
            tabCats.CssClass     = CurrentTab == "cats" ? "active" : "";
            tabOrders.CssClass   = CurrentTab == "orders" ? "active" : "";
            tabUsers.CssClass    = CurrentTab == "users" ? "active" : "";
            tabLogs.CssClass     = CurrentTab == "logs" ? "active" : "";
            tabRequests.CssClass = CurrentTab == "requests" ? "active" : "";

            switch (CurrentTab)
            {
                case "overview": LoadOverview(); break;
                case "books":    LoadBooks(); break;
                case "cats":     LoadCats(); break;
                case "orders":   LoadOrders(); break;
                case "users":    LoadUsers(); break;
                case "logs":     LoadLogs(); break;
                case "requests": LoadRequests(); break;
            }
        }

        // -------------------- OVERVIEW --------------------
        private void LoadOverview()
        {
            var s = DataAccess.GetDashboardStats();
            litRevenue.Text = string.Format("${0:N2}", s.TotalRevenue);
            litOrders.Text = s.TotalOrders.ToString();
            litBooks.Text = s.TotalBooks.ToString();
            litUsers.Text = s.TotalUsers.ToString();
            litPending.Text = s.PendingOrders.ToString();
            litLow.Text = s.LowStockCount.ToString();

            var rev = DataAccess.GetRevenueByMonth();
            rev.Reverse();
            foreach (var r in rev) if (r.Revenue > _maxRev) _maxRev = r.Revenue;
            rptRevenue.DataSource = rev; rptRevenue.DataBind();
            rptRevLbl.DataSource = rev; rptRevLbl.DataBind();

            var cat = DataAccess.GetSalesByCategory();
            foreach (var c in cat) if (c.Revenue > _maxRev) _maxRev = c.Revenue;
            rptCatSales.DataSource = cat; rptCatSales.DataBind();

            rptTop.DataSource = DataAccess.GetTopSellingBooks(8); rptTop.DataBind();
        }

        // Called from the revenue chart Repeater: converts a revenue value to a bar height percentage (4-100%).
        // The minimum of 4% prevents bars from being invisible for very small values.
        protected int BarPct(decimal value)
        {
            if (_maxRev <= 0) return 4;
            int pct = (int)Math.Round((value / _maxRev) * 100m);
            if (pct < 4) pct = 4;
            if (pct > 100) pct = 100;
            return pct;
        }

        // -------------------- BOOKS --------------------
        private void LoadCategoriesDropdown()
        {
            bCat.Items.Clear();
            bCat.Items.Add(new ListItem("— None —", ""));
            foreach (var c in DataAccess.GetAllCategories())
                bCat.Items.Add(new ListItem(c.CategoryName, c.CategoryId.ToString()));
        }

        private void LoadBooks()
        {
            rptBooks.DataSource = DataAccess.GetAllBooks();
            rptBooks.DataBind();
        }

        protected void btnNewBook_Click(object sender, EventArgs e)
        {
            ClearBookForm();
            litBookFormTitle.Text = "New book";
            pnlBookForm.Visible = true;
        }

        protected void btnBookCancel_Click(object sender, EventArgs e) { pnlBookForm.Visible = false; }

        // Save button for the book add/edit form.
        // hfBookId (hidden field) is "" for new books, or the book's id for edits.
        protected void btnBookSave_Click(object sender, EventArgs e)
        {
            decimal price; int stock; int catId; DateTime pd;

            // Required field validation
            if (string.IsNullOrWhiteSpace(bTitle.Text) || string.IsNullOrWhiteSpace(bAuthor.Text))
            { pnlBookErr.Visible = true; litBookErr.Text = "Title and Author are required."; return; }
            if (!decimal.TryParse(bPrice.Text, out price))
            { pnlBookErr.Visible = true; litBookErr.Text = "Price must be numeric."; return; }

            if (!int.TryParse(bStock.Text, out stock)) stock = 0;
            int? cat = int.TryParse(bCat.SelectedValue, out catId) ? (int?)catId : null;
            DateTime? pubDate = DateTime.TryParse(bDate.Text, out pd) ? (DateTime?)pd : null;

            // Build a Book object from the form fields
            var book = new Book
            {
                Title         = bTitle.Text.Trim(),
                Author        = bAuthor.Text.Trim(),
                Publisher     = bPub.Text.Trim(),
                Reviewer      = bRev.Text.Trim(),
                Description   = bDesc.Text,
                Price         = price,
                StockQuantity = stock,
                CategoryId    = cat,
                ImageUrl      = bImg.Text.Trim(),
                PublishDate   = pubDate,
                IsFeatured    = bFeat.Checked
            };

            int id;
            if (int.TryParse(hfBookId.Value, out id) && id > 0)
            {
                // hfBookId has a value → this is an edit, not a new book
                book.BookId = id;
                DataAccess.UpdateBook(book);
            }
            else
            {
                // hfBookId is empty → this is a new book
                int newBookId = DataAccess.InsertBook(book);

                // Notify any users who requested this book via their wishlist
                if (newBookId > 0)
                    DataAccess.NotifyUsersForMatchingRequests(newBookId, book.Title);
            }

            pnlBookForm.Visible = false;
            LoadBooks();
        }

        protected void rptBooks_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Delete") { DataAccess.DeleteBook(id); LoadBooks(); return; }
            if (e.CommandName == "Edit")
            {
                var b = DataAccess.GetBookById(id);
                if (b == null) return;
                hfBookId.Value = b.BookId.ToString();
                bTitle.Text = b.Title;
                bAuthor.Text = b.Author;
                bPub.Text = b.Publisher;
                bRev.Text = b.Reviewer;
                bPrice.Text = b.Price.ToString("0.00");
                bStock.Text = b.StockQuantity.ToString();
                if (b.CategoryId.HasValue && bCat.Items.FindByValue(b.CategoryId.Value.ToString()) != null)
                    bCat.SelectedValue = b.CategoryId.Value.ToString();
                else bCat.SelectedValue = "";
                bDate.Text = b.PublishDate.HasValue ? b.PublishDate.Value.ToString("yyyy-MM-dd") : "";
                bImg.Text = b.ImageUrl;
                bFeat.Checked = b.IsFeatured;
                bDesc.Text = b.Description;
                litBookFormTitle.Text = "Edit book #" + b.BookId;
                pnlBookForm.Visible = true;
            }
        }

        private void ClearBookForm()
        {
            hfBookId.Value = "";
            bTitle.Text = bAuthor.Text = bPub.Text = bRev.Text = "";
            bPrice.Text = bStock.Text = bImg.Text = bDate.Text = bDesc.Text = "";
            bFeat.Checked = false;
            if (bCat.Items.Count > 0) bCat.SelectedIndex = 0;
            pnlBookErr.Visible = false;
        }

        // -------------------- CATEGORIES --------------------
        private void LoadCats() { rptCats.DataSource = DataAccess.GetCategoriesWithCounts(); rptCats.DataBind(); }

        protected void btnAddCat_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCatName.Text))
            {
                DataAccess.InsertCategory(txtCatName.Text.Trim());
                txtCatName.Text = "";
                LoadCats();
            }
        }

        protected void rptCats_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Delete") DataAccess.DeleteCategory(id);
            else if (e.CommandName == "Rename")
            {
                var tb = (TextBox)e.Item.FindControl("txtCEdit");
                if (tb != null && !string.IsNullOrWhiteSpace(tb.Text))
                    DataAccess.UpdateCategory(id, tb.Text.Trim());
            }
            LoadCats();
        }

        // -------------------- ORDERS --------------------
        private void LoadOrders()
        {
            int oid = (int)(ViewState["openOrder"] ?? 0);
            if (oid > 0) OpenOrder(oid);
            else { pnlOrderDetail.Visible = false; rptOrdersList.DataSource = DataAccess.GetAllOrders(); rptOrdersList.DataBind(); }
        }

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Open")
            {
                ViewState["openOrder"] = Convert.ToInt32(e.CommandArgument);
                LoadOrders();
            }
        }

        private void OpenOrder(int id)
        {
            var o = DataAccess.GetOrderById(id);
            if (o == null) { ViewState["openOrder"] = 0; LoadOrders(); return; }
            pnlOrderDetail.Visible = true;
            litOdId.Text = o.OrderId.ToString();
            litOdCustomer.Text = o.CustomerName;
            litOdEmail.Text = o.CustomerEmail;
            litOdPhone.Text = o.CustomerPhone;
            litOdAddress.Text = o.CustomerAddress;
            litOdTotal.Text = string.Format("${0:0.00}", o.TotalAmount);
            if (ddlOdStatus.Items.FindByValue(o.OrderStatus) != null)
                ddlOdStatus.SelectedValue = o.OrderStatus;
            rptOdItems.DataSource = DataAccess.GetOrderItems(o.OrderId);
            rptOdItems.DataBind();
        }

        protected void btnOdBack_Click(object sender, EventArgs e) { ViewState["openOrder"] = 0; LoadOrders(); }
        protected void btnOdStatus_Click(object sender, EventArgs e)
        {
            int oid = (int)(ViewState["openOrder"] ?? 0);
            if (oid <= 0) return;

            var order = DataAccess.GetOrderById(oid);
            if (order == null) return;

            string newStatus = ddlOdStatus.SelectedValue;
            string oldStatus = order.OrderStatus;

            DataAccess.UpdateOrderStatus(oid, newStatus);
            DataAccess.LogActivity(CurrentUser.Id, "OrderStatus", "Order #" + oid + " → " + newStatus);

            // Tell the customer their order moved to a new state.
            if (!string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase))
            {
                string msg;
                switch (newStatus)
                {
                    case "Delivered":
                        msg = "Good news! Your order #" + oid + " has been delivered. We hope you enjoy your books.";
                        break;
                    case "Cancelled":
                        msg = "Your order #" + oid + " has been cancelled. If this wasn't expected, please contact us.";
                        break;
                    default: // Pending
                        msg = "Your order #" + oid + " is now marked as Pending.";
                        break;
                }

                DataAccess.InsertNotification(
                    order.UserId, null, null,
                    "Order #" + oid + " — " + newStatus,
                    msg, "Order");
            }

            OpenOrder(oid);
        }

        protected string StatusCss(string s)
        {
            switch (s) { case "Paid": case "Delivered": return "success";
                case "Cancelled": return "danger";
                case "Shipped": return "info";
                default: return "warning"; }
        }

        // -------------------- USERS --------------------
        private void LoadUsers()
        {
            rptUsers.DataSource = DataAccess.GetAllUsers();
            rptUsers.DataBind();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            // Admins can only remove a user — no profile editing.
            if (e.CommandName == "Delete") { DataAccess.DeleteUser(id); LoadUsers(); return; }
        }

        // -------------------- LOGS --------------------
        private void LoadLogs() { rptLogs.DataSource = DataAccess.GetRecentActivity(200); rptLogs.DataBind(); }

        // -------------------- BOOK REQUESTS --------------------
        private void LoadRequests()
        {
            // Fulfilled requests are done — drop them from the admin list.
            var all = DataAccess.GetAllBookRequests();
            var requests = new System.Collections.Generic.List<BookRequest>();
            foreach (var r in all)
                if (r.Status != "Fulfilled")
                    requests.Add(r);

            rptRequests.DataSource = requests;
            rptRequests.DataBind();
            pnlNoRequests.Visible = requests.Count == 0;
        }
    }
}
