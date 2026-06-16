using System;
using System.Web.UI;

namespace BookStore
{
    // =========================================================================
    // Default.aspx — Home Page
    // -------------------------------------------------------------------------
    // Shows featured books, bestsellers, and two hero book covers.
    // No login required; anyone can visit this page.
    // =========================================================================
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // IsPostBack is true when a button is clicked (e.g. Subscribe).
            // On button clicks we only handle the button event, not re-load the whole page.
            if (IsPostBack) return;

            try
            {
                // Fill the "Featured" section — books marked IsFeatured=true in the DB
                var featured = DataAccess.GetFeaturedBooks(8);
                rptFeatured.DataSource = featured;
                rptFeatured.DataBind();

                // Fill the "Bestsellers" section — ranked by total units sold
                rptBestsellers.DataSource = DataAccess.GetBestsellers(8);
                rptBestsellers.DataBind();

                // Hero artwork: use the first two featured books (or fall back to newest)
                var hero = featured;
                if (hero == null || hero.Count < 2) hero = DataAccess.GetNewestBooks(8);

                // Set the left hero image + link
                if (hero != null && hero.Count >= 1)
                {
                    imgHero1.ImageUrl = hero[0].ImageUrl;
                    imgHero1.AlternateText = hero[0].Title;
                    lnkHero1.HRef = ResolveUrl("~/Pages/BookDetail.aspx?id=" + hero[0].BookId);
                }

                // Set the right hero image + link
                if (hero != null && hero.Count >= 2)
                {
                    imgHero2.ImageUrl = hero[1].ImageUrl;
                    imgHero2.AlternateText = hero[1].Title;
                    lnkHero2.HRef = ResolveUrl("~/Pages/BookDetail.aspx?id=" + hero[1].BookId);
                }
            }
            catch { /* DB not set up yet — page still renders without data */ }
        }

        // Called when the user clicks "Subscribe" on the newsletter form.
        // We just log the email to the ActivityLogs table (no real email is sent).
        protected void btnSubscribe_Click(object sender, EventArgs e)
        {
            // Pass the user's id if they are logged in, null if they are a guest.
            DataAccess.LogActivity(
                CurrentUser.IsLoggedIn ? (int?)CurrentUser.Id : null,
                "NewsletterSubscribe",
                "Email: " + txtEmail.Text);

            pnlSubscribed.Visible = true;   // show "Thank you" message
            txtEmail.Text = "";             // clear the input
        }
    }
}
