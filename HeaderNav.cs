using System.Web;

namespace BookStore
{
    // =========================================================================
    // HeaderNav — renders the header action links based on login state.
    // -------------------------------------------------------------------------
    // Any page shows the right links by putting this inside its
    // <div class="header-actions"> :
    //     <%= BookStore.HeaderNav.Render() %>
    //
    //   Not logged in  -> Login, Sign up
    //   Logged in      -> Wishlist, Cart, Account, Notifications bell, Sign out
    //
    // Plain HTML (no server controls) so it works on every page without
    // per-page designer wiring.
    // =========================================================================
    public static class HeaderNav
    {
        public static string Render()
        {
            string root = VirtualPathUtility.ToAbsolute("~/");

            if (!CurrentUser.IsLoggedIn)
            {
                // Guest: only Login + Sign up
                return
                    "<a class=\"account-link\" href=\"" + root + "Pages/Account.aspx\">Login</a>" +
                    "<a class=\"btn btn-primary btn-small\" href=\"" + root + "Pages/Register.aspx\">Sign up</a>";
            }

            // Show the user's name instead of the word "Account"
            string name = CurrentUser.FullName;
            if (string.IsNullOrWhiteSpace(name)) name = "Account";

            // Logged in: full menu (notification bell included)
            return
                "<a class=\"account-link\" href=\"" + root + "Pages/Wishlist.aspx\">Wishlist</a>" +
                "<a class=\"cart-link\" href=\"" + root + "Pages/Cart.aspx\">Cart</a>" +
                "<a class=\"account-link\" href=\"" + root + "Pages/Account.aspx\">" + HttpUtility.HtmlEncode(name) + "</a>" +
                NotificationWidget.Render() +
                "<a class=\"btn btn-primary btn-small\" href=\"" + root + "Pages/Logout.aspx\">Sign out</a>";
        }
    }
}
