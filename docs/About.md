# About.aspx — About / Marketing Page

A **static** information page. No database, no forms, no buttons. It exists to
describe the project. Useful as the simplest possible example of how an
ASP.NET page is wired together.

**Files**
- `About.aspx` — markup only.
- `About.aspx.cs` — an essentially empty class.
- `About.aspx.designer.cs` — auto‑generated; nothing to declare (no server controls with IDs).

---

## About.aspx (markup) — line by line

```
1 <%@ Page Title="About — Nova Books" Language="C#" AutoEventWireup="true"
        CodeBehind="About.aspx.cs" Inherits="BookStore.Pages.About" %>
```
Page directive. Note the namespace here is `BookStore.Pages.About` (this file
is in the `Pages` folder), unlike `Default.aspx` which is `BookStore.Default`.
`Inherits` must exactly match the class in the code‑behind.

```
2–9  <!DOCTYPE html> … <head runat="server"> … Site.css link
```
Same boilerplate as every page: charset, responsive viewport, tab title, and
the stylesheet via `ResolveUrl("~/Styles/Site.css")` so the path is correct
from the `Pages/` subfolder.

```
11 <form id="form1" runat="server">
```
Required single server form. There are no server controls inside it here, but
the form is still mandatory for a Web Forms page and keeps the page consistent
with the others.

```
14–21  <header> … <%= BookStore.HeaderNav.Render() %> …
24–27  <nav>   … <%= BookStore.NavMenu.Render() %> …
```
The shared header and navigation, produced by the same two helper calls every
page uses. This is how all pages get an identical, login‑aware top bar without
a master page.

```
31 <section style="background:var(--bg-navy); color:#fff; ...">
32   <h1 style="color:#fff">About Nova Books</h1>
33   <p style="color:var(--bg-brown-soft); ...">A modern bookstore ...</p>
```
The dark hero band. `var(--bg-navy)` / `var(--bg-brown-soft)` are **CSS custom
properties** defined in `Site.css` (the site's theme palette). Using the
variables keeps colors consistent with the rest of the site.

```
36 <section class="section">
38   <div class="dash-content">
39     <div class="panel"> ... Our story ... </div>
44     <div class="panel"> ... Tech behind the scenes (bullet list) ... </div>
```
Two themed cards (`.panel`) inside the standard content wrapper. `.dash-content`
lays them out side by side. The bullet list is plain static HTML describing the
stack (Web Forms, C#, ADO.NET, LocalDB, no master page).

```
61 Copyright © <%= DateTime.Now.Year %> Nova Books ...
```
The only dynamic bit on the whole page: an inline C# expression printing the
current year so the footer never needs manual updating.

```
64 </div> 65 </form> 66 </body> 67 </html>
```
Close wrapper, server form, document.

---

## About.aspx.cs — line by line

```csharp
1 using System.Web.UI;
2 namespace BookStore.Pages { public partial class About : Page { } }
```
- `using System.Web.UI;` — needed only for the `Page` base class.
- The class `About` is in namespace `BookStore.Pages` and inherits `Page`, so
  it behaves as a web page. It's `partial` so the auto‑generated designer file
  can complete it (here it adds nothing because the markup has no `runat="server"`
  controls with IDs).
- **The body is empty** — there is no `Page_Load`, no event handlers, nothing.
  Because `AutoEventWireup="true"`, ASP.NET still looks for a `Page_Load`; it
  simply doesn't find one and that's fine. The page just renders its markup.

**Takeaway:** a page with no behaviour still needs (1) the page directive that
matches (2) a class that inherits `Page`. Everything dynamic on this page comes
from the shared `HeaderNav`/`NavMenu` helpers and the one `DateTime.Now.Year`
expression — nothing else runs.
