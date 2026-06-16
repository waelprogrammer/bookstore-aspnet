using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore.Pages
{
    // =========================================================================
    // Cart.aspx — Shopping Cart
    // -------------------------------------------------------------------------
    // Requires login. Shows all items in the user's cart with quantity controls.
    // Supports: update quantity per row, remove a row, shows grand total.
    // =========================================================================
    public partial class Cart : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Cart requires login — redirect to Account page and pass returnUrl
            // so the user comes back here after signing in
            if (!CurrentUser.IsLoggedIn)
            {
                Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Cart.aspx");
                return;
            }

            // Only load cart data on the first visit; button clicks are handled by rpt_ItemCommand
            if (!IsPostBack) Load();
        }

        // Fetches the cart from the database and refreshes all controls.
        private void Load()
        {
            var items = DataAccess.GetCart(CurrentUser.Id);

            rpt.DataSource = items;
            rpt.DataBind();

            // Show "empty" message or the cart table depending on whether there are items
            pnlEmpty.Visible = items.Count == 0;
            pnlCart.Visible  = items.Count > 0;

            // Sum up the grand total using the CartItem.LineTotal computed property (Price × Quantity)
            decimal total = 0;
            foreach (var i in items) total += i.LineTotal;
            litTotal.Text = string.Format("${0:0.00}", total);
        }

        // Called when any button inside the Repeater is clicked.
        // e.CommandName tells us which button; e.CommandArgument holds the CartId.
        protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int cartId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Update")
            {
                // Find the TextBox (txtQty) inside the same Repeater row that was clicked
                var tb = (TextBox)e.Item.FindControl("txtQty");
                int qty;
                int.TryParse(tb.Text, out qty);
                // DataAccess handles qty <= 0 by deleting the row instead of setting it to 0
                DataAccess.UpdateCartQuantity(cartId, qty);
            }
            else if (e.CommandName == "Remove")
            {
                DataAccess.RemoveFromCart(cartId);
            }

            Load();  // refresh the cart display after any change
        }
    }
}
