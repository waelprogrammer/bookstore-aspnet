# BookDetail.aspx — Single Book Page

Shows one book (cover, title, author, meta, price, description, star rating),
its reviews, an **Add to cart** control, and a **Write a review** form (only
for logged‑in users).

**URL:** `BookDetail.aspx?id=5` — the number is the `BookId`.

**Files:** `BookDetail.aspx`, `BookDetail.aspx.cs`, `BookDetail.aspx.designer.cs`.

**Relations:** `DataAccess.GetBookById`, `GetReviewsByBook`, `GetBookRating`,
`AddToCart`, `InsertReview`. Login state via `CurrentUser`. Redirects guests to
`Account.aspx` with a `returnUrl` so they come back here after signing in.

---

## BookDetail.aspx (markup) — key lines

```
31 <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
33   <div class="empty"><h3>Book not found</h3> ... Back to catalog</div>
```
Hidden error panel. Shown when the `?id=` is missing/invalid or the book
doesn't exist. The two panels `pnlNotFound` and `pnlBook` are mutually
exclusive — exactly one is visible.

```
39 <asp:Panel ID="pnlBook" runat="server">
42   <asp:Image ID="imgCover" runat="server" />
45 <h1><asp:Literal ID="litTitle" runat="server" /></h1>
46 by <strong><asp:Literal ID="litAuthor" /></strong>
48 <span class="chip"><asp:Literal ID="litCategory" /></span>
49 <span class="chip"><asp:Literal ID="litPublisher" /></span>
50 <span class="chip"><asp:Literal ID="litStock" /></span>
52 <asp:Literal ID="litStars" />
53 <asp:Literal ID="litPrice" />
55 <asp:Literal ID="litDesc" />
```
`Literal` controls = empty placeholders the code‑behind fills with text. They
render no wrapper tag, so the surrounding HTML controls the styling.

```
57 <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="form-ok">
     <asp:Literal ID="litOk" /></asp:Panel>
```
Hidden green confirmation ("Added to cart."), revealed after a successful add.

```
60 <asp:DropDownList ID="ddlQty"> 1..5 </asp:DropDownList>
64 <asp:Button ID="btnAddCart" ... OnClick="btnAddCart_Click" />
```
Quantity picker (1–5) and the Add‑to‑cart button (posts back to
`btnAddCart_Click`).

**Reviews section**
```
75 <asp:Repeater ID="rptReviews">
79   <strong><%# Eval("CustomerName") %></strong>
80   <span class="stars"><%# RenderStars(Eval("Rating")) %></span>
82   <p><%# Eval("Comment") %></p>
```
One block per review. `RenderStars(...)` is a **code‑behind method called from
the template** — `<%# RenderStars(Eval("Rating")) %>` passes the row's `Rating`
into the C# helper, which returns a star string.

```
86 <asp:Panel ID="pnlNoReviews" Visible="false">No reviews yet — be the first.</asp:Panel>
88 <asp:Panel ID="pnlReviewForm" Visible="false"> ... rating + comment + Post ... </asp:Panel>
```
`pnlNoReviews` shows when there are zero reviews. `pnlReviewForm` is shown only
to logged‑in users (set in code‑behind). `ddlRating` values are `"5".."1"`;
`btnReview` posts to `btnReview_Click`.

---

## BookDetail.aspx.cs — line by line

```csharp
17 private int BookId
19   get { int i; return int.TryParse(Request.QueryString["id"], out i) ? i : 0; }
```
A **read‑only property** that parses the `?id=` from the URL each time it's
read. The body is a one‑line **ternary**: if `int.TryParse` succeeds, return the
parsed number `i`; otherwise return `0`. So `BookId` is `0` whenever the id is
missing or not a number — used as the "invalid" sentinel below.

```csharp
22 protected void Page_Load(...)
25   if (!IsPostBack) Load();
```
Load the book only on first view. Button clicks (`IsPostBack == true`) are
handled by their own methods, so we don't re‑query unnecessarily (and so the
review form keeps its typed text on validation issues).

```csharp
29 private void Load()
32   if (BookId <= 0) { pnlNotFound.Visible = true; pnlBook.Visible = false; return; }
```
First guard: no/invalid id (`BookId <= 0`) → show "not found", hide the book
panel, and `return` (stop). This is why a bare `BookDetail.aspx` with no `?id`
shows the friendly message instead of crashing.

```csharp
34 var book = DataAccess.GetBookById(BookId);
35 if (book == null) { pnlNotFound.Visible = true; pnlBook.Visible = false; return; }
```
Second guard: the id was a number but no such book exists → `GetBookById`
returns `null` → same "not found" path. After this line `book` is guaranteed
non‑null.

```csharp
38 litTitle.Text  = HttpUtility.HtmlEncode(book.Title);
39 litAuthor.Text = HttpUtility.HtmlEncode(book.Author);
```
`HttpUtility.HtmlEncode` converts characters like `<` `>` `&` into safe HTML
entities. **Security:** if a title were `"<script>alert(1)</script>"` it is
shown as literal text, not executed (prevents stored XSS).

```csharp
40 litCategory.Text  = HttpUtility.HtmlEncode(string.IsNullOrEmpty(book.CategoryName) ? "Books" : book.CategoryName);
41 litPublisher.Text = HttpUtility.HtmlEncode(string.IsNullOrEmpty(book.Publisher)   ? ""      : book.Publisher);
```
Two **null/empty‑guard ternaries**:
- Category: if the book has no category name, show the word `"Books"` instead
  of an empty chip.
- Publisher: if none, show `""` (an empty chip rather than the word "null").

```csharp
42 litStock.Text = book.StockQuantity > 0 ? "In stock: " + book.StockQuantity : "Out of stock";
```
Ternary on stock: positive stock → `"In stock: N"`, otherwise `"Out of stock"`.

```csharp
43 litPrice.Text = string.Format("${0:0.00}", book.Price);
44 litDesc.Text  = HttpUtility.HtmlEncode(book.Description ?? "");
```
Price formatted as money. For the description, `book.Description ?? ""` is
**null‑coalescing**: if `Description` is `null`, use `""` so `HtmlEncode`
doesn't get null and the page shows nothing rather than "null".

```csharp
45 imgCover.ImageUrl      = book.ImageUrl;
46 imgCover.AlternateText = book.Title;
```
Set the cover image source and its alt text.

```csharp
49 var reviews = DataAccess.GetReviewsByBook(BookId);
50 rptReviews.DataSource = reviews; rptReviews.DataBind();
52 pnlNoReviews.Visible = reviews.Count == 0;
```
Load and bind reviews. Show the "no reviews yet" panel exactly when the list is
empty (`reviews.Count == 0` bool → `Visible`).

```csharp
56 decimal avg; int cnt;
57 DataAccess.GetBookRating(BookId, out avg, out cnt);
58 int rounded = (int)Math.Round(avg);
59 if (rounded < 0) rounded = 0;
60 if (rounded > 5) rounded = 5;
```
Get the average rating and review count via `out` parameters. Round the average
to a whole number of stars, then **clamp** it into 0..5 with two `if`s (defensive:
even if data were weird, we never build a negative or >5 star string).

```csharp
61 litStars.Text = cnt == 0
62   ? "No ratings yet"
63   : new string((char)0x2605, rounded) + new string((char)0x2606, 5 - rounded)
64     + string.Format(" {0:0.0} ({1})", avg, cnt);
```
Ternary: if there are **no** ratings (`cnt == 0`) show `"No ratings yet"`.
Otherwise build the star string:
- `new string((char)0x2605, rounded)` = `rounded` filled stars `★`.
- `new string((char)0x2606, 5 - rounded)` = the remaining empty stars `☆`.
- then ` 4.0 (12)` — the numeric average and count.
Example output: `★★★★☆ 4.0 (12)`.

```csharp
67 pnlReviewForm.Visible = CurrentUser.IsLoggedIn;
```
The write‑a‑review form is visible **only** to logged‑in users (a bool assigned
straight to `Visible`). Guests still see the reviews list, just not the form.

```csharp
71 protected void btnAddCart_Click(...)
74   if (!CurrentUser.IsLoggedIn) {
76     Response.Redirect("~/Pages/Account.aspx?returnUrl="
        + HttpUtility.UrlEncode("/Pages/BookDetail.aspx?id=" + BookId));
77     return;
78   }
```
If a guest clicks Add‑to‑cart, send them to the login page. `returnUrl` is the
encoded path back to *this* book; `Account.aspx` uses it to bounce the user
back here after a successful login. `UrlEncode` makes the nested URL safe to
sit inside another URL (escapes `?`, `=`, `/`). `return` stops further work.

```csharp
80 int qty;
81 int.TryParse(ddlQty.SelectedValue, out qty);
82 if (qty <= 0) qty = 1;   // safety default
```
Parse the chosen quantity. If parsing failed (`qty` stays 0) or somehow ≤ 0,
default to 1 so we never add zero/negative quantity.

```csharp
84 DataAccess.AddToCart(CurrentUser.Id, BookId, qty);
85 pnlOk.Visible = true;
86 litOk.Text = "Added to cart.";
```
Persist the cart row for this user/book/quantity and show the green confirmation.

```csharp
91 protected string RenderStars(object ratingObj)
93   int r = Convert.ToInt32(ratingObj);
94   if (r < 0) r = 0;
95   if (r > 5) r = 5;
96   return new string((char)0x2605, r) + new string((char)0x2606, 5 - r);
```
The helper the reviews template calls. Takes the row's `Rating` (boxed as
`object`), converts to int, clamps to 0..5, and returns `r` filled stars + the
rest empty. Returning a `string` lets `<%# RenderStars(...) %>` print it.

```csharp
100 protected void btnReview_Click(...)
102   if (!CurrentUser.IsLoggedIn) return;   // extra guard — form is hidden anyway
104   int rating; int.TryParse(ddlRating.SelectedValue, out rating);
107   DataAccess.InsertReview(CurrentUser.Id, BookId, rating, txtComment.Text);
108   txtComment.Text = "";
110   Load();   // refresh so the new review appears
```
Posting a review: re‑check login (defense in depth — the form is already hidden
from guests, but never trust the UI alone). Parse the rating, insert the review
for this user+book, clear the comment box, then call `Load()` again so the page
re‑queries and the just‑added review shows immediately with an updated average.

---

## Mental model

1. URL `?id=N` → `BookId` property parses it (0 if bad).
2. `Load()` has two early exits: bad id, or book not found → "not found" panel.
3. Otherwise fill all `Literal`s (HTML‑encoded for safety), bind reviews,
   compute the star line, and show the review form only to members.
4. Add‑to‑cart: guests are redirected to login (with return URL); members get
   the row saved and a confirmation.
5. Post review: insert then `Load()` to refresh in place.
