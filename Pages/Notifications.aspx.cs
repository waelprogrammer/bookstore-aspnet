using System;
using System.Collections.Generic;

namespace BookStore.Pages
{
    public partial class Notifications : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsLoggedIn)
            {
                Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Notifications.aspx");
                return;
            }

            if (!IsPostBack)
                LoadNotifications();
        }

        private void LoadNotifications()
        {
            int userId = CurrentUser.Id;
            List<Notification> notifications = DataAccess.GetUserNotifications(userId);

            if (notifications.Count == 0)
            {
                btnClear.Visible = false;
                notifList.InnerHtml = "<div class=\"empty\"><h3>No notifications yet</h3><p>We'll let you know when a book you requested is added.</p></div>";
                return;
            }

            btnClear.Visible = true;

            string html = "";
            foreach (var n in notifications)
            {
                string unreadTag = n.IsRead
                    ? ""
                    : "<span class=\"tag\" style=\"background:rgba(201,124,63,.14);color:var(--warning)\">New</span>";

                // Work out whether the book is still buyable. A book-request
                // notification whose book was deleted has BookId cleared to NULL.
                string unavailableMsg = GetUnavailableMessage(n);

                html += "<div class=\"panel\" style=\"margin-bottom:var(--sp-4)\">";
                html += "<div style=\"display:flex;justify-content:space-between;align-items:flex-start;gap:var(--sp-4)\">";
                html += $"<h3 style=\"margin:0\">{System.Web.HttpUtility.HtmlEncode(n.Title)}</h3>";
                html += unreadTag;
                html += "</div>";

                if (unavailableMsg != null)
                {
                    // Don't tell the user the book is ready when it no longer is.
                    html += $"<div class=\"muted\" style=\"margin-top:6px;padding:var(--sp-3);background:var(--bg-cream);border-radius:var(--r-md)\">{System.Web.HttpUtility.HtmlEncode(unavailableMsg)}</div>";
                    html += $"<div class=\"muted\" style=\"margin-top:6px;font-size:.85rem\">{n.CreatedAt:MMM dd, yyyy 'at' hh:mm tt}</div>";
                }
                else
                {
                    html += $"<div style=\"margin-top:6px\">{System.Web.HttpUtility.HtmlEncode(n.Message)}</div>";
                    html += $"<div class=\"muted\" style=\"margin-top:6px;font-size:.85rem\">{n.CreatedAt:MMM dd, yyyy 'at' hh:mm tt}</div>";

                    // Only book notifications carry a buy link. Order-status (and
                    // any other non-book) notifications have no BookId.
                    if (n.BookId.HasValue && n.BookId.Value > 0)
                    {
                        string bookUrl = ResolveUrl("~/Pages/BookDetail.aspx?id=" + n.BookId.Value);
                        html += $"<div style=\"margin-top:var(--sp-3)\"><a class=\"btn btn-primary btn-small\" href=\"{bookUrl}\">View &amp; buy the book</a></div>";
                    }
                }

                html += "</div>";
            }

            notifList.InnerHtml = html;

            // Seeing this page counts as reading them
            foreach (var n in notifications)
                if (!n.IsRead)
                    DataAccess.MarkNotificationAsRead(n.NotificationId);
        }

        // Returns null when the book is available to buy, otherwise the message
        // explaining why it isn't (removed or out of stock). Only book-request
        // notifications are checked; other notification types are left alone.
        private string GetUnavailableMessage(Notification n)
        {
            bool isBookRequest = n.BookRequestId > 0;

            if (!n.BookId.HasValue || n.BookId.Value <= 0)
                return isBookRequest
                    ? "The book you requested is no longer available — it has been removed from our store."
                    : null;

            Book bk = DataAccess.GetBookById(n.BookId.Value);
            if (bk == null)
                return "The book you requested is no longer available — it has been removed from our store.";
            if (bk.StockQuantity <= 0)
                return "The book you requested is currently out of stock. Please check back later.";

            return null;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            DataAccess.ClearUserNotifications(CurrentUser.Id);
            LoadNotifications();
        }
    }
}
