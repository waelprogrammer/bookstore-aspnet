using System;
using System.Web;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // BookDetail.aspx — Single Book Page
    // -------------------------------------------------------------------------
    // URL: BookDetail.aspx?id=5  (the number is the BookId)
    // Shows: cover image, description, price, stock, star rating, reviews.
    // Buttons: Add to cart, Submit review (login required).
    // =========================================================================
    public partial class BookDetail : Page
    {
        // Reads the ?id= value from the URL. Returns 0 if missing or not a number.
        private int BookId
        {
            get { int i; return int.TryParse(Request.QueryString["id"], out i) ? i : 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only load data on the first visit; button clicks are handled by their own methods
            if (!IsPostBack) Load();
        }

        // Fetches the book and reviews from the DB and fills all the page controls.
        private void Load()
        {
            // If no valid id in the URL, show "not found" and stop
            if (BookId <= 0) { pnlNotFound.Visible = true; pnlBook.Visible = false; return; }

            var book = DataAccess.GetBookById(BookId);
            if (book == null) { pnlNotFound.Visible = true; pnlBook.Visible = false; return; }

            // HtmlEncode prevents XSS: if a book title contained "<script>" it would be shown as text, not executed
            litTitle.Text     = HttpUtility.HtmlEncode(book.Title);
            litAuthor.Text    = HttpUtility.HtmlEncode(book.Author);
            litCategory.Text  = HttpUtility.HtmlEncode(string.IsNullOrEmpty(book.CategoryName) ? "Books" : book.CategoryName);
            litPublisher.Text = HttpUtility.HtmlEncode(string.IsNullOrEmpty(book.Publisher) ? "" : book.Publisher);
            litStock.Text     = book.StockQuantity > 0 ? "In stock: " + book.StockQuantity : "Out of stock";
            litPrice.Text     = string.Format("${0:0.00}", book.Price);
            litDesc.Text      = HttpUtility.HtmlEncode(book.Description ?? "");
            imgCover.ImageUrl      = book.ImageUrl;
            imgCover.AlternateText = book.Title;

            // Load customer reviews
            var reviews = DataAccess.GetReviewsByBook(BookId);
            rptReviews.DataSource = reviews;
            rptReviews.DataBind();
            pnlNoReviews.Visible = reviews.Count == 0;

            // Build the star rating string: "★★★★☆ 4.0 (12 reviews)"
            // 0x2605 = ★ (filled star)   0x2606 = ☆ (empty star)
            decimal avg; int cnt;
            DataAccess.GetBookRating(BookId, out avg, out cnt);
            int rounded = (int)Math.Round(avg);
            if (rounded < 0) rounded = 0;
            if (rounded > 5) rounded = 5;
            litStars.Text = cnt == 0
                ? "No ratings yet"
                : new string((char)0x2605, rounded) + new string((char)0x2606, 5 - rounded)
                  + string.Format(" {0:0.0} ({1})", avg, cnt);

            // Show the review form only to logged-in users
            pnlReviewForm.Visible = CurrentUser.IsLoggedIn;
        }

        // "Add to cart" button handler
        protected void btnAddCart_Click(object sender, EventArgs e)
        {
            // If not logged in, redirect to login and pass a returnUrl so the user comes back here
            if (!CurrentUser.IsLoggedIn)
            {
                Response.Redirect("~/Pages/Account.aspx?returnUrl=" + HttpUtility.UrlEncode("/Pages/BookDetail.aspx?id=" + BookId));
                return;
            }

            int qty;
            int.TryParse(ddlQty.SelectedValue, out qty);
            if (qty <= 0) qty = 1;  // safety default

            DataAccess.AddToCart(CurrentUser.Id, BookId, qty);
            pnlOk.Visible = true;
            litOk.Text = "Added to cart.";
        }

        // Helper called inside the reviews Repeater template via <%# RenderStars(Eval("Rating")) %>
        // Converts an integer rating (1-5) into filled/empty star characters
        protected string RenderStars(object ratingObj)
        {
            int r = Convert.ToInt32(ratingObj);
            if (r < 0) r = 0;
            if (r > 5) r = 5;
            return new string((char)0x2605, r) + new string((char)0x2606, 5 - r);
        }

        // "Submit review" button handler
        protected void btnReview_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsLoggedIn) return;  // extra guard — the form is hidden anyway

            int rating;
            int.TryParse(ddlRating.SelectedValue, out rating);

            DataAccess.InsertReview(CurrentUser.Id, BookId, rating, txtComment.Text);
            txtComment.Text = "";   // clear the comment box

            Load();  // refresh the page to show the new review
        }
    }
}
