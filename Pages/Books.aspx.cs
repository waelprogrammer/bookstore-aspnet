using System;
using System.Collections.Generic;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // Books page - the catalog. It shows:
    //   - a list of genres on the left  (was the CategoryFilter user control)
    //   - a search/sort bar on top      (was the SearchBar user control)
    //   - the matching books in a grid
    //
    // Both helper controls are now plain markup on this page, so all the
    // logic lives here in one place.
    // =========================================================================
    public partial class Books : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Fill the genre list on the left
                LoadCategories();

                // If the user arrived from a link like "Books.aspx?q=harry"
                // or "?sort=bestseller", pre-fill the search bar from the URL.
                txtKeyword.Text = Request.QueryString["q"] ?? "";
                string sort = Request.QueryString["sort"];
                if (!string.IsNullOrEmpty(sort) && ddlSort.Items.FindByValue(sort) != null)
                    ddlSort.SelectedValue = sort;

                // Show the books
                LoadBooks();
            }
        }

        // The "Apply" button on the search bar just reloads the book list.
        protected void btnApply_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        // -------- Fill the genre list on the left --------
        private void LoadCategories()
        {
            try
            {
                rptCats.DataSource = DataAccess.GetCategoriesWithCounts();
                rptCats.DataBind();
            }
            catch
            {
                // If the DB is unreachable we just show no genres rather than crash.
            }
        }

        // -------- Fill the book grid based on the current filters --------
        private void LoadBooks()
        {
            // Category id comes from the URL (?cat=3), if present
            int? categoryId = null;
            int parsed;
            if (int.TryParse(Request.QueryString["cat"], out parsed))
                categoryId = parsed;

            // Read the search bar values
            string keyword = txtKeyword.Text;
            string sort = ddlSort.SelectedValue;
            decimal? minPrice = ParsePrice(txtMin.Text);
            decimal? maxPrice = ParsePrice(txtMax.Text);

            // "Bestseller" is a special list; everything else is a normal search.
            List<Book> books;
            if (sort == "bestseller")
                books = DataAccess.GetBestsellers(48);
            else
                books = DataAccess.SearchBooks(keyword, categoryId, minPrice, maxPrice, sort);

            rpt.DataSource = books;
            rpt.DataBind();

            // Show the "no results" message when the list is empty
            pnlEmpty.Visible = (books.Count == 0);
        }

        // Turn a text box value into a price, or null if it isn't a number.
        private decimal? ParsePrice(string text)
        {
            decimal value;
            if (decimal.TryParse(text, out value)) return value;
            return null;
        }
    }
}
