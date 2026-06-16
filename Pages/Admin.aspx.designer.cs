namespace BookStore.Pages
{
    public partial class Admin
    {
        protected global::System.Web.UI.WebControls.Panel pnlDenied;
        protected global::System.Web.UI.WebControls.Panel pnlAdmin;
        protected global::System.Web.UI.WebControls.Literal litName;

        protected global::System.Web.UI.WebControls.LinkButton tabOverview;
        protected global::System.Web.UI.WebControls.LinkButton tabBooks;
        protected global::System.Web.UI.WebControls.LinkButton tabCats;
        protected global::System.Web.UI.WebControls.LinkButton tabOrders;
        protected global::System.Web.UI.WebControls.LinkButton tabUsers;
        protected global::System.Web.UI.WebControls.LinkButton tabLogs;

        protected global::System.Web.UI.WebControls.LinkButton tabRequests;

        // Overview
        protected global::System.Web.UI.WebControls.Panel panelOverview;
        protected global::System.Web.UI.WebControls.Literal litRevenue;
        protected global::System.Web.UI.WebControls.Literal litOrders;
        protected global::System.Web.UI.WebControls.Literal litBooks;
        protected global::System.Web.UI.WebControls.Literal litUsers;
        protected global::System.Web.UI.WebControls.Literal litPending;
        protected global::System.Web.UI.WebControls.Literal litLow;
        protected global::System.Web.UI.WebControls.Repeater rptRevenue;
        protected global::System.Web.UI.WebControls.Repeater rptRevLbl;
        protected global::System.Web.UI.WebControls.Repeater rptCatSales;
        protected global::System.Web.UI.WebControls.Repeater rptTop;

        // Books
        protected global::System.Web.UI.WebControls.Panel panelBooks;
        protected global::System.Web.UI.WebControls.Panel pnlBookForm;
        protected global::System.Web.UI.WebControls.Literal litBookFormTitle;
        protected global::System.Web.UI.WebControls.HiddenField hfBookId;
        protected global::System.Web.UI.WebControls.TextBox bTitle;
        protected global::System.Web.UI.WebControls.TextBox bAuthor;
        protected global::System.Web.UI.WebControls.TextBox bPub;
        protected global::System.Web.UI.WebControls.TextBox bRev;
        protected global::System.Web.UI.WebControls.TextBox bPrice;
        protected global::System.Web.UI.WebControls.TextBox bStock;
        protected global::System.Web.UI.WebControls.DropDownList bCat;
        protected global::System.Web.UI.WebControls.TextBox bDate;
        protected global::System.Web.UI.WebControls.TextBox bImg;
        protected global::System.Web.UI.WebControls.CheckBox bFeat;
        protected global::System.Web.UI.WebControls.TextBox bDesc;
        protected global::System.Web.UI.WebControls.Panel pnlBookErr;
        protected global::System.Web.UI.WebControls.Literal litBookErr;
        protected global::System.Web.UI.WebControls.Button btnBookSave;
        protected global::System.Web.UI.WebControls.Button btnBookCancel;
        protected global::System.Web.UI.WebControls.Button btnNewBook;
        protected global::System.Web.UI.WebControls.Repeater rptBooks;

        // Categories
        protected global::System.Web.UI.WebControls.Panel panelCats;
        protected global::System.Web.UI.WebControls.TextBox txtCatName;
        protected global::System.Web.UI.WebControls.Button btnAddCat;
        protected global::System.Web.UI.WebControls.Repeater rptCats;

        // Orders
        protected global::System.Web.UI.WebControls.Panel panelOrders;
        protected global::System.Web.UI.WebControls.Panel pnlOrderDetail;
        protected global::System.Web.UI.WebControls.Literal litOdId;
        protected global::System.Web.UI.WebControls.Literal litOdCustomer;
        protected global::System.Web.UI.WebControls.Literal litOdEmail;
        protected global::System.Web.UI.WebControls.Literal litOdPhone;
        protected global::System.Web.UI.WebControls.Literal litOdAddress;
        protected global::System.Web.UI.WebControls.Literal litOdTotal;
        protected global::System.Web.UI.WebControls.DropDownList ddlOdStatus;
        protected global::System.Web.UI.WebControls.Button btnOdStatus;
        protected global::System.Web.UI.WebControls.Button btnOdBack;
        protected global::System.Web.UI.WebControls.Repeater rptOdItems;
        protected global::System.Web.UI.WebControls.Repeater rptOrdersList;

        // Users
        protected global::System.Web.UI.WebControls.Panel panelUsers;
        protected global::System.Web.UI.WebControls.Repeater rptUsers;

        // Logs
        protected global::System.Web.UI.WebControls.Panel panelLogs;
        protected global::System.Web.UI.WebControls.Repeater rptLogs;

        // Book requests
        protected global::System.Web.UI.WebControls.Panel panelRequests;
        protected global::System.Web.UI.WebControls.Repeater rptRequests;
        protected global::System.Web.UI.WebControls.Panel pnlNoRequests;
    }
}
