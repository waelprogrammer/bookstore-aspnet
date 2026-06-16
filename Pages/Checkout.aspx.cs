using System;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // Checkout.aspx — Place an Order
    // -------------------------------------------------------------------------
    // Requires login. Pre-fills delivery info from the user's profile.
    // "Place order" converts the cart into a confirmed order + payment record.
    // After success: shows pnlOk with the order number; hides the form (pnlCheckout).
    // =========================================================================
    public partial class Checkout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Checkout requires login
            if (!CurrentUser.IsLoggedIn)
            {
                Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Checkout.aspx");
                return;
            }

            if (!IsPostBack) Load();
        }

        // Loads the order summary and pre-fills the delivery form.
        private void Load()
        {
            var items = DataAccess.GetCart(CurrentUser.Id);

            // Nothing to check out — send back to cart
            if (items.Count == 0) { Response.Redirect("~/Pages/Cart.aspx"); return; }

            // Show the order summary on the right side
            rptItems.DataSource = items;
            rptItems.DataBind();

            // Calculate total using CartItem.LineTotal (Price × Quantity)
            decimal total = 0;
            foreach (var i in items) total += i.LineTotal;
            litTotal.Text = string.Format("${0:0.00}", total);

            // Pre-fill the delivery form from the user's saved profile
            var u = DataAccess.GetUserById(CurrentUser.Id);
            if (u != null)
            {
                txtName.Text    = u.FullName;
                txtPhone.Text   = u.Phone;
                txtAddress.Text = u.Address;
                txtEmail.Text   = u.Email;
            }
        }

        // "Place order" button handler
        protected void btnPlace_Click(object sender, EventArgs e)
        {
            // Address is required — can't deliver without it
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                pnlErr.Visible = true;
                litErr.Text = "Please provide a delivery address.";
                return;
            }

            // CreateOrderFromCart runs inside a database TRANSACTION:
            // - Creates the Orders row
            // - Creates OrderItems rows (one per cart item)
            // - Reduces StockQuantity for each book
            // - Deletes the cart rows
            // If anything fails, the whole thing rolls back (no partial orders)
            int orderId = DataAccess.CreateOrderFromCart(CurrentUser.Id);

            if (orderId <= 0)
            {
                pnlErr.Visible = true;
                litErr.Text = "Could not place order — cart may be empty.";
                return;
            }

            // Record the payment
            decimal total = 0;
            foreach (var i in DataAccess.GetOrderItems(orderId)) total += i.LineTotal;
            DataAccess.InsertPayment(orderId, ddlMethod.SelectedValue, "Paid", total);

            // Mark the order as Paid
            DataAccess.UpdateOrderStatus(orderId, OrderStatuses.Paid);

            // Write to the activity log
            DataAccess.LogActivity(CurrentUser.Id, "Checkout", "Order #" + orderId + " total " + total.ToString("0.00"));

            // Swap panels: hide the form, show the thank-you message
            pnlCheckout.Visible = false;
            pnlOk.Visible = true;
            litOrderId.Text = orderId.ToString();
        }
    }
}
