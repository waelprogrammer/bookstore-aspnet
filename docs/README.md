# Nova Books — Page Documentation

One Markdown file per page, each explaining the markup and the code‑behind
**line by line** — every `if`, every `null` check, every `?`/`??`, and how the
pieces relate.

## Index

| Page | Doc | What it does |
|------|-----|--------------|
| `Default.aspx` | [Default.md](Default.md) | Home: hero, featured, bestsellers, newsletter |
| `Pages/About.aspx` | [About.md](About.md) | Static info page (simplest example) |
| `Pages/Books.aspx` | [Books.md](Books.md) | Catalog: genre filter, search/sort, grid |
| `Pages/BookDetail.aspx` | [BookDetail.md](BookDetail.md) | One book: details, reviews, add to cart |
| `Pages/Cart.aspx` | [Cart.md](Cart.md) | Shopping cart: update/remove, subtotal |
| `Pages/Checkout.aspx` | [Checkout.md](Checkout.md) | Place order (transactional), payment, log |
| `Pages/Account.aspx` | [Account.md](Account.md) | Login **or** profile/orders (two modes) |
| `Pages/Register.aspx` | [Register.md](Register.md) | Create account + security question |
| `Pages/ForgotPassword.aspx` | [ForgotPassword.md](ForgotPassword.md) | Two‑step reset via security question |
| `Pages/Logout.aspx` | [Logout.md](Logout.md) | Clear session, redirect home |
| `Pages/Contact.aspx` | [Contact.md](Contact.md) | Contact form → Activity logs |
| `Pages/Wishlist.aspx` | [Wishlist.md](Wishlist.md) | Request a book + my requests |
| `Pages/Notifications.aspx` | [Notifications.md](Notifications.md) | Notifications list, clear all |
| `Pages/Admin.aspx` | [Admin.md](Admin.md) | 7‑tab admin dashboard |

---

## Shared concepts (read this first)

These appear on almost every page; the per‑page docs assume you know them.

### Page lifecycle & `IsPostBack`
Every request runs `Page_Load`. `IsPostBack` is **false** on the first GET and
**true** when the page submits to itself (a button click). The common pattern:
```csharp
if (!IsPostBack) { /* load data once */ }
```
so data isn't reloaded (and user input isn't wiped) on every button click.
Button handlers (`btnX_Click`) run **after** `Page_Load` on a postback.

### The single `<form runat="server">`
A Web Forms page has exactly one server form. All `asp:` controls live in it.
Clicking a server `Button`/`LinkButton` posts the whole form back.

### Server controls vs. expressions
- `<%= expr %>` — **inline expression**, runs once while rendering (used for
  `ResolveUrl`, `DateTime.Now.Year`, the header/nav helpers).
- `<%# expr %>` — **data‑binding expression**, runs during `DataBind()`, once
  per row inside a `Repeater` (`Eval("Col")` reads the current row's column).
- `<asp:Literal>` — outputs raw text/HTML, no wrapper tag.
- `<asp:Panel>` — a server `<div>`; when `Visible=false` it isn't rendered at
  all. Pages use pairs of panels to switch "modes" (e.g. login vs profile).

### `Repeater` + `OnItemCommand`
A `Repeater` renders its `<ItemTemplate>` once per item in `DataSource` after
`DataBind()`. Buttons inside a row carry `CommandName` (what to do) and
`CommandArgument` (which id). One `OnItemCommand` handler reads both;
`e.Item.FindControl("id")` digs out that row's own input.

### `ResolveUrl("~/...")`
Turns an app‑root path into a correct URL regardless of the page's folder, so
links work the same from `/` and from `/Pages/`.

### Helpers used by every page
- `BookStore.HeaderNav.Render()` → the top‑right links, login‑state aware.
- `BookStore.NavMenu.Render()` → the main menu (`+ Admin` for admins).
- `DataAccess` → the **only** class that talks to SQL (parameterized).
- `CurrentUser` → session identity: `.IsLoggedIn`, `.Id`, `.FullName`,
  `.InRole(...)`, `.SignIn(...)`, `.SignOut()`.
- `PasswordHasher` → PBKDF2 `Hash` / `Verify` (passwords **and** security
  answers; raw secrets are never stored).

### `?` and `??` (these recur constantly)
- **Ternary** `condition ? A : B` — picks `A` if the condition is true, else
  `B`. Example: `status > 0 ? "In stock" : "Out of stock"`.
- **Null‑coalescing** `X ?? Y` — use `X`, but if `X` is `null` use `Y`.
  Example: `(txtEmail.Text ?? "").Trim()` guarantees a non‑null string before
  `.Trim()` so it can't throw.

Written as if/else, `string e = (txt.Text ?? "").Trim();` is:
```csharp
string raw = txt.Text;
if (raw == null) raw = "";
string e = raw.Trim();
```

### Login gate + `returnUrl`
Pages that need a user do:
```csharp
if (!CurrentUser.IsLoggedIn) {
    Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/ThisPage.aspx");
    return;
}
```
`Account.aspx` sends them back after sign‑in, but only if `returnUrl` is a
**relative** path (open‑redirect protection).

### Session vs. ViewState
- **Session** — per‑user server memory across pages/requests (e.g. login
  identity, Admin's current tab).
- **ViewState** — per‑page hidden state across that page's postbacks (e.g.
  Admin's "which order is open").

### Security patterns you'll see repeated
- `HttpUtility.HtmlEncode` / `Server.HtmlEncode` before showing DB text →
  stops stored‑XSS.
- Parameterized SQL inside `DataAccess` → stops SQL injection.
- Hash + verify (never store/compare raw passwords or answers).
- Re‑check permissions in the handler, not just by hiding the UI.

Start with [Default.md](Default.md) for the fullest walkthrough of the shared
boilerplate; later docs reference it instead of repeating it.
