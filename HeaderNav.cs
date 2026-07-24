using System.Web;

namespace BookStore
{

    public static class HeaderNav
    {
        public static string Render()
        {
            string root = VirtualPathUtility.ToAbsolute("~/");

            if (!CurrentUser.IsLoggedIn)
            {
              
                return
                    "<a class=\"account-link\" href=\"" + root + "Pages/Account.aspx\">Login</a>" +
                    "<a class=\"btn btn-primary btn-small\" href=\"" + root + "Pages/Register.aspx\">Sign up</a>";
            }

         
            string name = CurrentUser.FullName;
            if (string.IsNullOrWhiteSpace(name)) name = "Account";

           
            return
                "<a class=\"account-link\" href=\"" + root + "Pages/Wishlist.aspx\">Wishlist</a>" +
                "<a class=\"cart-link\" href=\"" + root + "Pages/Cart.aspx\">Cart</a>" +
                "<a class=\"account-link\" href=\"" + root + "Pages/Account.aspx\">" + HttpUtility.HtmlEncode(name) + "</a>" +
                NotificationWidget.Render() +
                "<a class=\"btn btn-primary btn-small\" href=\"" + root + "Pages/Logout.aspx\">Sign out</a>";
        }
    }
}
