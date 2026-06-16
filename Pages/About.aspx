<%@ Page Title="About — Nova Books" Language="C#" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="BookStore.Pages.About" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>About — Nova Books</title>
    <link href="<%= ResolveUrl("~/Styles/Site.css") %>" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
<div class="wrapper">

    <header class="header">
        <div class="header-container">
            <a href="<%= ResolveUrl("~/Default.aspx") %>" class="logo"><span class="logo-icon">N</span> NOVA BOOKS</a>
            <div class="header-actions">
                <%= BookStore.HeaderNav.Render() %>
            </div>
        </div>
    </header>

    <nav class="navbar">
        <ul class="nav-menu">
            <%= BookStore.NavMenu.Render() %>
        </ul>
    </nav>

    <main class="main-content">

<section style="background:var(--bg-navy); color:#fff; padding:80px 24px; text-align:center">
    <h1 style="color:#fff">About Nova Books</h1>
    <p style="color:var(--bg-brown-soft); max-width:620px; margin:14px auto 0">A modern bookstore built end to end on ASP.NET, C#, and ADO.NET. Layered architecture, no MVC.</p>
</section>

<section class="section">
    <div style="max-width:1100px; margin:0 auto; padding:0 24px">
        <div class="dash-content">
            <div class="panel">
                <h2>Our story</h2>
                <p>Nova Books was built to show that classic ASP.NET Web Forms can still deliver a beautiful, modern shopping experience. We believe in clean code, thoughtful design, and the timeless joy of finding the right book at the right moment.</p>
                <p class="mt-4">Browse curated lists. Save what calls to you. Check out fast. We'll handle the rest.</p>
            </div>
            <div class="panel">
                <h3>Tech behind the scenes</h3>
                <ul style="list-style:disc; padding-left:20px; color:var(--text-body)">
                    <li>ASP.NET Web Forms (.NET 4.7.2)</li>
                    <li>C# 7 with PBKDF2 password hashing</li>
                    <li>ADO.NET with parameterized SQL</li>
                    <li>MSSQL LocalDB</li>
                    <li>Standalone .aspx pages (no master page, no user controls)</li>
                </ul>
            </div>
        </div>
    </div>
</section>

    </main>

    <footer class="footer">
        <div class="footer-bottom">Copyright &copy; <%= DateTime.Now.Year %> Nova Books — All rights reserved.</div>
    </footer>

</div>
</form>
</body>
</html>
