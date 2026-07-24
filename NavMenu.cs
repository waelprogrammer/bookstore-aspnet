using System.Web;

namespace BookStore
{

    public static class NavMenu
    {
        public static string Render()
        {
            string root = VirtualPathUtility.ToAbsolute("~/");

            string html =
                "<li><a href=\"" + root + "Default.aspx\">Home</a></li>" +
                "<li><a href=\"" + root + "Pages/Books.aspx\">Books</a></li>" +
                "<li><a href=\"" + root + "Pages/About.aspx\">About Us</a></li>" +
                "<li><a href=\"" + root + "Pages/Contact.aspx\">Contact</a></li>";

            if (CurrentUser.IsLoggedIn)
            {
                if (CurrentUser.InRole(Roles.Admin))
                    html += "<li><a href=\"" + root + "Pages/Admin.aspx\">Admin</a></li>";
            }

            return html;
        }
    }
}
