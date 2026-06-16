namespace BookStore.Pages
{
    public partial class Books
    {
        // Search bar controls (these used to live in SearchBar.ascx)
        protected global::System.Web.UI.WebControls.TextBox txtKeyword;
        protected global::System.Web.UI.WebControls.DropDownList ddlSort;
        protected global::System.Web.UI.WebControls.TextBox txtMin;
        protected global::System.Web.UI.WebControls.TextBox txtMax;
        protected global::System.Web.UI.WebControls.Button btnApply;

        // Genre list (this used to live in CategoryFilter.ascx)
        protected global::System.Web.UI.WebControls.Repeater rptCats;

        // The book results
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.WebControls.Panel BooksPanel;
        protected global::System.Web.UI.WebControls.Repeater rpt;
    }
}
