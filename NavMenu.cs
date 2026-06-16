using System.Web;

namespace BookStore
{
    // =========================================================================
    // NavMenu — renders the main navbar links.
    // -------------------------------------------------------------------------
    // Every page shows the same navbar by putting this inside its
    // <ul class="nav-menu"> :
    //     <%= BookStore.NavMenu.Render() %>
    //
    //   Everyone   -> Home, Books, About Us, Contact
    //   Admin      -> + Admin
    //
    // This keeps the Admin dashboard link visible no matter which page the
    // admin navigates to, instead of it only existing on the dashboard itself.
    //
    // Plain HTML (no server controls) so it works on every page without
    // per-page designer wiring.
    // =========================================================================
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
