# Books.aspx — Catalog / Search Page

The catalog. Left: a genre list. Top: a search + sort + price bar. Middle: a
grid of matching book cards. Public (no login). Replaces what used to be two
user controls (`CategoryFilter.ascx`, `SearchBar.ascx`) — now all inline so the
logic is in one place.

**Files:** `Books.aspx`, `Books.aspx.cs`, `Books.aspx.designer.cs`.

**Relations:** uses `DataAccess.GetCategoriesWithCounts`, `DataAccess.SearchBooks`,
`DataAccess.GetBestsellers`. Each card links to `BookDetail.aspx?id=…`. Genre
links and external links pass state through the **query string** (`?cat=`,
`?q=`, `?sort=`).

---

## Books.aspx (markup) — key lines

```
1   Page directive — class BookStore.Pages.Books, code-behind Books.aspx.cs.
4-27 head + Site.css + shared HeaderNav/NavMenu (same as every page).
31-34 Dark hero band ("Browse The Catalog"), theme colors via CSS variables.
36  <div class="books-page-grid">  — two-column layout (sidebar + main).
```

**Genre sidebar**
```
43 <li><a href='<%= ResolveUrl("~/Pages/Books.aspx") %>'>All books</a></li>
```
Static "All books" link (no `?cat`), returns the unfiltered list.

```
44 <asp:Repeater ID="rptCats" runat="server">
47   <a href='<%# ResolveUrl("~/Pages/Books.aspx?cat=" + Eval("CategoryId")) %>'>
48     <%# Eval("CategoryName") %>
```
One link per category. `<%# %>` is data‑binding (runs during `DataBind()`).
Each link reloads this same page but with `?cat=<id>` so the code‑behind can
filter. `Eval("CategoryId")` / `Eval("CategoryName")` read columns of the
current category row.

**Search/sort bar**
```
63 <asp:TextBox ID="txtKeyword" ... placeholder="Title, author, publisher" />
67 <asp:DropDownList ID="ddlSort">
68   title / price_asc / price_desc / bestseller (the Value= is what the C# reads)
76 <asp:TextBox ID="txtMin" />   80 <asp:TextBox ID="txtMax" />
83 <asp:Button ID="btnApply" ... OnClick="btnApply_Click" />
```
Server controls the code‑behind reads. `ddlSort` `Value`s are the codes the C#
switches on. **Note:** there is intentionally no "Newest" option. `btnApply`
posts back and runs `btnApply_Click`.

```
88 <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
89   <div class="empty"><h3>No books match your filters</h3>...</div>
```
Hidden "no results" message. The code‑behind sets `Visible=true` only when the
result list is empty.

```
92 <asp:Panel ID="BooksPanel" CssClass="books-grid">
93   <asp:Repeater ID="rpt" runat="server">
95     <a href='<%# ResolveUrl("~/Pages/BookDetail.aspx?id=" + Eval("BookId")) %>' class="product-card">
97       <asp:Literal ... Text='<%# !string.IsNullOrEmpty((string)Eval("ImageUrl"))
                                    ? "<img …>" : "" %>' />
100      <h3><%# Eval("Title") %></h3>
101      <p><%# Eval("Author") %></p>
102      <p class="description"><%# Eval("Description") %></p>
105      <span class="price"><%# string.Format("${0:0.00}", Eval("Price")) %></span>
106      <span class="chip"><%# Eval("CategoryName") %></span>
```
The result grid. The image expression is the same **null/empty guard ternary**
explained in `Default.md`: if `ImageUrl` is null/empty, render nothing instead
of a broken image. Each card is a link to that book's detail page.

---

## Books.aspx.cs — line by line

```csharp
18 protected void Page_Load(object sender, EventArgs e)
20   if (!IsPostBack) { ... }
```
On the **first** load only (`!IsPostBack`): build the genre list, pre‑fill the
search bar from the URL, and show books. On a postback (Apply clicked) this
block is skipped — `btnApply_Click` handles it — so we don't clobber what the
user typed.

```csharp
23 LoadCategories();
27 txtKeyword.Text = Request.QueryString["q"] ?? "";
```
`Request.QueryString["q"]` is the `?q=` value, or `null` if absent. The `??`
(**null‑coalescing**) means "if it's null, use `""` instead", so the textbox is
never assigned null. Equivalent if/else:
```csharp
string q = Request.QueryString["q"];
if (q == null) q = "";
txtKeyword.Text = q;
```

```csharp
28 string sort = Request.QueryString["sort"];
29 if (!string.IsNullOrEmpty(sort) && ddlSort.Items.FindByValue(sort) != null)
30     ddlSort.SelectedValue = sort;
```
If the URL has `?sort=` **and** that value actually exists as an option in the
dropdown, select it. Two‑part `&&` guard: `!string.IsNullOrEmpty(sort)` first
(skip if no sort given), then `FindByValue(sort) != null` (only accept a value
the dropdown really has — protects against a junk/removed value like the old
`new`). `&&` short‑circuits, so `FindByValue` is only called when `sort` is
non‑empty.

```csharp
33 LoadBooks();
```
Render the grid with whatever filters are now set.

```csharp
38 protected void btnApply_Click(object sender, EventArgs e) { LoadBooks(); }
```
The Apply button simply re‑runs the query with the current bar values.

```csharp
44 private void LoadCategories()
46   try { rptCats.DataSource = DataAccess.GetCategoriesWithCounts(); rptCats.DataBind(); }
51   catch { /* DB unreachable -> show no genres rather than crash */ }
```
Fills the sidebar. Wrapped in `try/catch` so a missing database degrades to "no
genres" instead of an error page.

```csharp
58 private void LoadBooks()
61   int? categoryId = null;
62   int parsed;
63   if (int.TryParse(Request.QueryString["cat"], out parsed))
64       categoryId = parsed;
```
`categoryId` is a **nullable int** (`int?`) — `null` means "no category
filter". `int.TryParse` tries to convert the `?cat=` text to a number; it
returns `true`/`false` and puts the number in `parsed` via `out`. Only if
parsing succeeds do we set `categoryId`. A missing or non‑numeric `?cat=`
leaves it `null` → all categories.

```csharp
67 string keyword  = txtKeyword.Text;
68 string sort     = ddlSort.SelectedValue;
69 decimal? minPrice = ParsePrice(txtMin.Text);
70 decimal? maxPrice = ParsePrice(txtMax.Text);
```
Read the bar. `minPrice`/`maxPrice` are nullable decimals (`null` = "no
limit") produced by the helper below.

```csharp
73 List<Book> books;
74 if (sort == "bestseller")
75     books = DataAccess.GetBestsellers(48);
76 else
77     books = DataAccess.SearchBooks(keyword, categoryId, minPrice, maxPrice, sort);
```
"Bestseller" is a special precomputed list (top 48 by sales), so it has its own
branch. Everything else goes through the general search, passing all filters;
`null` filters mean "don't restrict on this".

```csharp
79 rpt.DataSource = books;
80 rpt.DataBind();
83 pnlEmpty.Visible = (books.Count == 0);
```
Bind the grid. The empty‑state panel is shown exactly when zero books matched
(`books.Count == 0` is a bool assigned straight to `Visible`).

```csharp
87 private decimal? ParsePrice(string text)
89   decimal value;
90   if (decimal.TryParse(text, out value)) return value;
91   return null;
```
Converts a price textbox to `decimal?`. If the text is a valid number, return
it; otherwise return `null` (meaning "no min/max"). This is why leaving the
price boxes blank or typing letters simply removes that filter instead of
erroring.

---

## Mental model

URL/query string drives everything:
- `?cat=3` → filter by category 3
- `?q=harry` → keyword pre‑filled
- `?sort=price_asc` → sort pre‑selected (if valid)

First load reads the URL + builds the page; clicking **Apply** posts back and
re‑queries with the current bar values. Empty/invalid filters become `null` and
are simply ignored by `DataAccess.SearchBooks`.
