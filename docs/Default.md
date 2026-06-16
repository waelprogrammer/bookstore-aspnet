# Default.aspx — Home Page

The site's landing page. Public (no login). It shows a hero banner, a
"Featured This Month" grid, a "Bestseller" grid, static review cards, and a
newsletter sign‑up box.

**Files involved**
- `Default.aspx` — the markup (HTML + ASP.NET server tags).
- `Default.aspx.cs` — the code‑behind (the C# that fills the page with data).
- `Default.aspx.designer.cs` — auto‑generated; declares the server controls so the code‑behind can see them.

**How it relates to the rest of the app**
- `BookStore.HeaderNav.Render()` draws the top‑right links (login state aware).
- `BookStore.NavMenu.Render()` draws the main navigation bar.
- `DataAccess` is the only class that talks to the database.
- Clicking any book card navigates to `BookDetail.aspx?id=<BookId>`.

---

## Default.aspx (markup) — line by line

```
1  <%@ Page Title="..." Language="C#" AutoEventWireup="true"
        CodeBehind="Default.aspx.cs" Inherits="BookStore.Default" %>
```
The **page directive**. `Language="C#"` = code is C#. `AutoEventWireup="true"`
means methods named like `Page_Load` are hooked to page events automatically
(no manual wiring). `CodeBehind` points to the C# file; `Inherits` says this
page *is* the `BookStore.Default` class — that link is how markup IDs and C#
code see each other.

```
2  <!DOCTYPE html>
3  <html>
4  <head runat="server">
```
Standard HTML start. `runat="server"` on `<head>` lets server code/controls
modify the head if needed (e.g., title).

```
5  <meta charset="utf-8" />
6  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
7  <title>Nova Books — Explore Stories, Discover Worlds</title>
```
UTF‑8 text encoding, responsive viewport for mobile, browser‑tab title.

```
8  <link href="<%= ResolveUrl("~/Styles/Site.css") %>" rel="stylesheet" ... />
```
Loads the site stylesheet. `<%= ... %>` is an **inline expression** — it runs
C# and writes the result into the HTML. `ResolveUrl("~/...")` turns the
app‑root‑relative path (`~/`) into a correct URL no matter what folder the page
is in. So this always finds `Styles/Site.css`.

```
11 <form id="form1" runat="server">
```
A Web Forms page needs exactly **one** server‑side `<form>`. Every server
control (TextBox, Button, Repeater…) must live inside it. Postbacks submit this
form back to the same page.

```
12 <div class="wrapper">
```
Layout container styled by `Site.css`.

```
15 <header class="header">
16   <div class="header-container">
17     <a ... class="logo"><span class="logo-icon">N</span> NOVA BOOKS</a>
```
The header bar and the clickable logo that links home (`ResolveUrl("~/Default.aspx")`).

```
18     <div class="header-actions">
19       <%= BookStore.HeaderNav.Render() %>
```
Calls the static helper `HeaderNav.Render()`. It returns a **string of HTML**
that the `<%= %>` writes out. Logged‑out visitors get *Login / Sign up*;
logged‑in users get *Wishlist / Cart / their name / 🔔 notifications / Sign out*.
Using a helper means every page shares one header without a master page.

```
25 <nav class="navbar">
26   <ul class="nav-menu">
27     <%= BookStore.NavMenu.Render() %>
```
Same idea for the main menu. `NavMenu.Render()` returns the `<li>` items: Home,
Books, About, Contact for everyone, **plus** an *Admin* link if the logged‑in
user is in the Admin role.

```
34 <section class="hero-section">
...
40   <a href="<%= ResolveUrl("~/Pages/Books.aspx") %>" class="btn btn-primary btn-large">View Books</a>
41   <a href="<%= ResolveUrl("~/Pages/About.aspx") %>" class="btn btn-secondary btn-large">About Us</a>
```
The hero text block and two call‑to‑action buttons (plain links, not server
buttons — no postback, just navigation).

```
45 <a class="hero-book" runat="server" id="lnkHero1" href="~/Pages/Books.aspx">
46   <asp:Image ID="imgHero1" runat="server" AlternateText="The Midnight Library" />
47 </a>
48 <a class="hero-book" runat="server" id="lnkHero2" href="~/Pages/Books.aspx">
49   <asp:Image ID="imgHero2" runat="server" AlternateText="..." />
```
Two **server controls** (`runat="server"`, with `id=`). Because they're server
controls, the code‑behind can set their `HRef` and `ImageUrl` at runtime to
point at real books. The hard‑coded `href`/`AlternateText` here are just
fallbacks shown if the code‑behind doesn't overwrite them.

```
66 <asp:Repeater ID="rptFeatured" runat="server">
67   <ItemTemplate>
```
A **Repeater** renders its `<ItemTemplate>` once per item in the list the
code‑behind assigns to `DataSource`. `rptFeatured` is the "Featured" grid.

```
68 <a href='<%# ResolveUrl("~/Pages/BookDetail.aspx?id=" + Eval("BookId")) %>' class="product-card">
```
`<%# ... %>` is a **data‑binding expression** (only evaluated during
`DataBind()`, once per row). `Eval("BookId")` reads the `BookId` property of the
current book. So each card links to that specific book's detail page.

```
70 <asp:Literal runat="server"
     Text='<%# !string.IsNullOrEmpty((string)Eval("ImageUrl"))
                ? string.Format("<img src=\"{0}\" alt=\"\" />", ResolveUrl((string)Eval("ImageUrl")))
                : "" %>' />
```
A `Literal` writes raw HTML with no wrapper tag. The expression is a **ternary**
(`condition ? A : B`):
- `Eval("ImageUrl")` is cast to `string`.
- `string.IsNullOrEmpty(...)` is `true` when the value is `null` or `""`.
- `!` flips it, so the condition means "there **is** an image".
- If there is an image → build an `<img>` tag with the resolved URL.
- If not (the `: ""` branch) → output nothing (no broken image icon).

This is the "every null" guard: a book with no `ImageUrl` simply shows an empty
image area instead of crashing or showing a broken picture.

```
73 <h3><%# Eval("Title") %></h3>
74 <p class="author"><%# Eval("Author") %></p>
75 <div class="stars">★★★★★</div>
77 <span class="price"><%# string.Format("${0:0.00}", Eval("Price")) %></span>
78 <span class="chip"><%# Eval("CategoryName") %></span>
```
Title and author from the data row. The stars are decorative (always 5, not a
real rating). `string.Format("${0:0.00}", ...)` formats the price as money with
exactly two decimals (e.g. `$9.50`). `CategoryName` is the genre chip.

```
97 <asp:Repeater ID="rptBestsellers" ...>
```
Identical card template, but bound to the bestsellers list (books ranked by
units sold).

```
119–161  Reviews section
```
Three **static** review cards (`Rania B.`, `Karim L.`, `Maya S.`). These are
hard‑coded HTML — not from the database. Note Maya's row uses ★★★★☆ (four
filled, one empty) on purpose.

```
171 <asp:Panel ID="pnlSubscribed" runat="server" Visible="false" CssClass="form-ok">
      Thanks — you're on the list!</asp:Panel>
```
A `Panel` is a server‑side `<div>`. It starts hidden (`Visible="false"`). When
hidden, ASP.NET doesn't even render it to the browser. The code‑behind flips
`Visible=true` after a successful subscribe so the thank‑you appears.

```
173 <asp:TextBox ID="txtEmail" runat="server" placeholder="Enter your email" />
174 <asp:Button ID="btnSubscribe" runat="server" Text="Subscribe"
      CssClass="btn btn-primary" OnClick="btnSubscribe_Click" />
```
The email input and the submit button. `OnClick="btnSubscribe_Click"` wires the
button to the C# method of that name. Clicking it **posts the form back** to the
server, which runs `Page_Load` then `btnSubscribe_Click`.

```
185 Copyright © <%= DateTime.Now.Year %> Nova Books ...
```
Inline expression printing the current year so the footer never goes stale.

```
189 </div> 190 </form> 191 </body> 192 </html>
```
Close the wrapper, the server form, and the document.

---

## Default.aspx.cs (code‑behind) — line by line

```csharp
1  using System;
2  using System.Web.UI;
```
`System` gives `DateTime`, `EventArgs`, etc. `System.Web.UI` gives the `Page`
base class.

```csharp
4  namespace BookStore
12 public partial class Default : Page
```
The class lives in namespace `BookStore` and **inherits `Page`** (so it *is* a
web page). `partial` means it's completed by the auto‑generated
`Default.aspx.designer.cs` (which declares `rptFeatured`, `imgHero1`, etc.).
This is exactly what `Inherits="BookStore.Default"` in the markup points to.

```csharp
14 protected void Page_Load(object sender, EventArgs e)
```
Runs **every time the page is requested** — both the first visit and every
postback (button click). Auto‑wired because of `AutoEventWireup="true"`.

```csharp
18 if (IsPostBack) return;
```
Key guard. `IsPostBack` is `false` on the first GET and `true` when the page
posts back to itself (e.g., Subscribe clicked). If it's a postback we **stop
here** (`return`) so we don't reload the featured/bestseller lists again — the
button's own handler will do its job, and Repeater contents survive via
ViewState. This makes button clicks fast and avoids flicker.

```csharp
20 try {
```
The whole data‑loading block is wrapped in `try` because if the database isn't
set up yet the page should still render (see the `catch` at line 51).

```csharp
23 var featured = DataAccess.GetFeaturedBooks(8);
24 rptFeatured.DataSource = featured;
25 rptFeatured.DataBind();
```
Ask the data layer for up to 8 featured books, hand the list to the Repeater as
its `DataSource`, then `DataBind()` — that's the step that actually runs the
`<ItemTemplate>` once per book and produces the cards.

```csharp
28 rptBestsellers.DataSource = DataAccess.GetBestsellers(8);
29 rptBestsellers.DataBind();
```
Same pattern for the bestsellers grid.

```csharp
32 var hero = featured;
33 if (hero == null || hero.Count < 2) hero = DataAccess.GetNewestBooks(8);
```
The two big hero covers reuse the featured list. The `if` is a **null/empty
guard**: if `featured` came back `null` (DB problem) **or** has fewer than 2
books, we fall back to the newest books so the hero never looks empty.
`||` is short‑circuit OR — if `hero == null` is true it doesn't evaluate
`hero.Count` (which would itself throw on null).

```csharp
36 if (hero != null && hero.Count >= 1) {
38   imgHero1.ImageUrl = hero[0].ImageUrl;
39   imgHero1.AlternateText = hero[0].Title;
40   lnkHero1.HRef = ResolveUrl("~/Pages/BookDetail.aspx?id=" + hero[0].BookId);
41 }
```
Only touch the first hero if we actually have at least one book
(`hero != null && hero.Count >= 1`). `&&` short‑circuits so `hero.Count` is only
read when `hero` is not null. We set the picture, its alt text, and make the
whole tile link to that book's detail page.

```csharp
44 if (hero != null && hero.Count >= 2) {
46   imgHero2.ImageUrl = hero[1].ImageUrl;
47   imgHero2.AlternateText = hero[1].Title;
48   lnkHero2.HRef = ResolveUrl("~/Pages/BookDetail.aspx?id=" + hero[1].BookId);
49 }
```
Same for the second hero, but it needs at least **2** books (index `[1]`).
If only one book exists, this block is skipped and `imgHero2` keeps its markup
default.

```csharp
51 catch { /* DB not set up yet — page still renders without data */ }
```
Swallows any error from the data calls. Intentional for a teaching project: a
fresh machine without the database still shows the page layout instead of a
yellow error screen. (In production you'd log this.)

```csharp
56 protected void btnSubscribe_Click(object sender, EventArgs e)
```
Runs only when the Subscribe button is clicked (after `Page_Load`, which
`return`ed early because `IsPostBack` was true).

```csharp
59 DataAccess.LogActivity(
60   CurrentUser.IsLoggedIn ? (int?)CurrentUser.Id : null,
61   "NewsletterSubscribe",
62   "Email: " + txtEmail.Text);
```
Records the sign‑up in the `ActivityLogs` table (no real email is sent). The
first argument is a **ternary**:
- `CurrentUser.IsLoggedIn` → if a user is signed in,
- true branch `(int?)CurrentUser.Id` → pass their id (cast to `int?` = nullable
  int, because the column allows NULL),
- false branch `null` → for a guest, store NULL.
`LogActivity` accepts `int?`, so both a real id and `null` are valid.

```csharp
64 pnlSubscribed.Visible = true;
65 txtEmail.Text = "";
```
Reveal the "Thanks — you're on the list!" panel and clear the textbox so the
form looks reset.

---

## Quick mental model

1. Visitor opens the page → `Page_Load` runs, `IsPostBack` is `false`.
2. Code asks `DataAccess` for featured + bestseller + hero books and binds them.
3. Markup's Repeaters turn each book into a clickable card.
4. Visitor types an email, clicks **Subscribe** → page posts back.
5. `Page_Load` runs again but `IsPostBack` is `true` → it returns immediately.
6. `btnSubscribe_Click` logs the email and shows the thank‑you panel.
