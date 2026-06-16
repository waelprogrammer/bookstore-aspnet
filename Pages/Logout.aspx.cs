using System;
using System.Web.UI;

namespace BookStore.Pages
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CurrentUser.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
