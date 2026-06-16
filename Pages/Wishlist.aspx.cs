using System;
using System.Collections.Generic;

namespace BookStore.Pages
{
    public partial class Wishlist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsLoggedIn)
            {
                Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Wishlist.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCategories();
                LoadRequests();
            }
            else
            {
                HandlePostBack();
            }
        }

        private void LoadCategories()
        {
            List<Category> categories = DataAccess.GetAllCategories();
            foreach (var cat in categories)
            {
                ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem(cat.CategoryName, cat.CategoryId.ToString()));
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                int userId = CurrentUser.Id;
                string title = tbxTitle.Text.Trim();
                string author = tbxAuthor.Text.Trim();
                string isbn = tbxISBN.Text.Trim();
                string publisher = tbxPublisher.Text.Trim();
                string category = ddlCategory.SelectedValue;
                string description = tbxDescription.Text.Trim();
                int? year = string.IsNullOrEmpty(tbxYear.Text) ? (int?)null : Convert.ToInt32(tbxYear.Text);

                int requestId = DataAccess.InsertBookRequest(userId, title, author, isbn, publisher, description, category, year);

                if (requestId > 0)
                {
                    ShowMessage("✓ Book request submitted! We'll try to find it for you and notify you when it's added.", "success");
                    ClearForm();
                    LoadRequests();
                }
                else
                {
                    ShowMessage("Error submitting request. Please try again.", "error");
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(tbxTitle.Text))
            {
                ShowMessage("Please enter the book title.", "error");
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbxAuthor.Text))
            {
                ShowMessage("Please enter the author name.", "error");
                return false;
            }

            if (!string.IsNullOrEmpty(tbxYear.Text) && !int.TryParse(tbxYear.Text, out int year))
            {
                ShowMessage("Please enter a valid year.", "error");
                return false;
            }

            return true;
        }

        private void ShowMessage(string message, string type)
        {
            litMsg.Text = System.Web.HttpUtility.HtmlEncode(message);
            pnlMsg.CssClass = type == "success" ? "form-ok" : "form-error";
            pnlMsg.Visible = true;
        }

        private void ClearForm()
        {
            tbxTitle.Text = "";
            tbxAuthor.Text = "";
            tbxISBN.Text = "";
            tbxPublisher.Text = "";
            tbxYear.Text = "";
            tbxDescription.Text = "";
            ddlCategory.SelectedIndex = 0;
        }

        private void LoadRequests()
        {
            int userId = CurrentUser.Id;
            List<BookRequest> requests = DataAccess.GetUserBookRequests(userId);
            List<Notification> notifs = DataAccess.GetUserNotifications(userId);

            if (requests.Count == 0)
            {
                requestsContainer.InnerHtml = "<div class=\"empty\"><h3>No requests yet</h3><p>Request your first book in the \"Request a Book\" tab.</p></div>";
                return;
            }

            string html = "";
            foreach (var req in requests)
            {
                // Status pill colours mapped to the site theme variables
                string tagStyle;
                switch (req.Status)
                {
                    case "Found":
                        tagStyle = "background:rgba(168,95,61,.14);color:var(--accent-brown)";
                        break;
                    case "Fulfilled":
                        tagStyle = "background:rgba(74,124,60,.14);color:var(--success)";
                        break;
                    default: // Pending
                        tagStyle = "background:rgba(201,124,63,.14);color:var(--warning)";
                        break;
                }

                html += "<div class=\"panel\" style=\"margin-bottom:var(--sp-4)\">";
                html += "<div style=\"display:flex;justify-content:space-between;align-items:flex-start;gap:var(--sp-4)\">";
                html += "<div>";
                html += $"<h3 style=\"margin:0\">{System.Web.HttpUtility.HtmlEncode(req.BookTitle)}</h3>";
                html += $"<div class=\"muted\" style=\"margin-top:4px\">by {System.Web.HttpUtility.HtmlEncode(req.Author)}</div>";
                html += $"<div class=\"muted\" style=\"margin-top:4px;font-size:.85rem\">Requested {req.CreatedAt:MMM dd, yyyy}</div>";
                html += "</div>";
                html += $"<span class=\"tag\" style=\"{tagStyle}\">{System.Web.HttpUtility.HtmlEncode(req.Status)}</span>";
                html += "</div>";

                if (!string.IsNullOrEmpty(req.AdminNotes))
                {
                    html += "<div class=\"muted\" style=\"margin-top:var(--sp-4);padding:var(--sp-3);background:var(--bg-cream);border-radius:var(--r-md)\">";
                    html += $"<strong>Admin note:</strong> {System.Web.HttpUtility.HtmlEncode(req.AdminNotes)}";
                    html += "</div>";
                }

                // When the request is fulfilled, show the same "Book ready" message
                // as the notification, with a direct buy button.
                if (req.Status == "Fulfilled")
                {
                    Notification match = null;
                    foreach (var n in notifs)
                        if (n.BookRequestId == req.RequestId) { match = n; break; }

                    if (match != null)
                    {
                        string unavailable = GetUnavailableMessage(match);
                        if (unavailable != null)
                        {
                            // The book was added then removed / sold out — don't
                            // keep telling the user it's ready to buy.
                            html += "<div class=\"muted\" style=\"margin-top:var(--sp-4);padding:var(--sp-3);background:var(--bg-cream);border-radius:var(--r-md)\">";
                            html += System.Web.HttpUtility.HtmlEncode(unavailable);
                            html += "</div>";
                        }
                        else
                        {
                            html += "<div class=\"form-ok\" style=\"margin-top:var(--sp-4)\">";
                            html += $"<div style=\"font-weight:700\">{System.Web.HttpUtility.HtmlEncode(match.Title)}</div>";
                            html += $"<div style=\"margin-top:6px\">{System.Web.HttpUtility.HtmlEncode(match.Message)}</div>";
                            string bookUrl = ResolveUrl("~/Pages/BookDetail.aspx?id=" + match.BookId.Value);
                            html += $"<div style=\"margin-top:var(--sp-3)\"><a class=\"btn btn-primary btn-small\" href=\"{bookUrl}\">View &amp; buy the book</a></div>";
                            html += "</div>";
                        }
                    }
                }

                html += "</div>";
            }

            requestsContainer.InnerHtml = html;
        }

        // Returns null when the book is available to buy, otherwise the message
        // explaining why it isn't (removed or out of stock).
        private string GetUnavailableMessage(Notification n)
        {
            if (!n.BookId.HasValue || n.BookId.Value <= 0)
                return "The book you requested is no longer available — it has been removed from our store.";

            Book bk = DataAccess.GetBookById(n.BookId.Value);
            if (bk == null)
                return "The book you requested is no longer available — it has been removed from our store.";
            if (bk.StockQuantity <= 0)
                return "The book you requested is currently out of stock. Please check back later.";

            return null;
        }

        private void HandlePostBack()
        {
            string eventArgument = Page.Request["__EVENTARGUMENT"];
            if (!string.IsNullOrEmpty(eventArgument))
            {
                if (eventArgument == "loadRequests")
                {
                    LoadRequests();
                }
            }
        }
    }
}
