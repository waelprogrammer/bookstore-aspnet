using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace BookStore
{
    // =========================================================================
    // DataAccess — the ONLY file that talks to SQL Server.
    // Every page calls methods here. No page writes SQL directly.
    //
    // Pattern used in every method:
    //   using (SqlConnection conn = GetConnection())
    //   {
    //       try
    //       {
    //           conn.Open();
    //           SqlCommand cmd = conn.CreateCommand();
    //           cmd.CommandType = CommandType.Text;
    //           cmd.CommandText = "SQL HERE";
    //           cmd.Parameters.AddWithValue("@param", value);
    //           // execute, read results
    //           cmd.Dispose();
    //           conn.Close();
    //       }
    //       catch (Exception ex)
    //       {
    //           // show the error to the browser as a JS alert
    //       }
    //   }
    //
    // All SQL uses @parameters — never string concatenation — to prevent SQL injection.
    // =========================================================================
    public static class DataAccess
    {
        // Connection string is stored in Web.config under <connectionStrings>
        private static string CS
        {
            get { return ConfigurationManager.ConnectionStrings["BookStoreDB"].ConnectionString; }
        }

        // Creates and returns a new (not yet opened) database connection
        private static SqlConnection GetConnection()
        {
            return new SqlConnection(CS);
        }

        // ============================================================================
        // ROLES
        // ============================================================================

        public static List<Role> GetAllRoles()
        {
            var list = new List<Role>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT RoleId, RoleName FROM Roles ORDER BY RoleName";


                    SqlDataReader r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        list.Add(new Role { RoleId = (int)r["RoleId"], RoleName = r["RoleName"].ToString() });
                    }

                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static int GetRoleIdByName(string roleName)
        {
            int roleId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT RoleId FROM Roles WHERE RoleName = @n";
                    cmd.Parameters.AddWithValue("@n", roleName);

                    object result = cmd.ExecuteScalar();

                    // DBNull.Value : check for the value if it is null
                    // result != null : check for the return of ExecuteScalar() : like if no role exist it return Null
                    if (result != null && result != DBNull.Value)
                    {
                        roleId = Convert.ToInt32(result);
                    }

                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return roleId;
        }

        // ============================================================================
        // USERS
        // ============================================================================

        // Private helper: converts one reader row into a User object
        private static User MapUser(SqlDataReader r)
        {
            return new User
            {
                UserId       = (int)r["UserId"],
                FullName     = r["FullName"].ToString(),
                Email        = r["Email"].ToString(),
                PasswordHash = r["PasswordHash"].ToString(),
                Phone        = r["Phone"]    == DBNull.Value ? "" : r["Phone"].ToString(),
                Address      = r["Address"]  == DBNull.Value ? "" : r["Address"].ToString(),
                RoleId       = (int)r["RoleId"],
                // RoleName check if the column is exist and check if have value if the two yes fill it if no put empty
                RoleName     = HasColumn(r, "RoleName") && r["RoleName"] != DBNull.Value ? r["RoleName"].ToString() : "",
                // Security question columns are only selected by the forgot-password
                // lookup, so guard with HasColumn for every other caller.
                SecurityQuestion   = HasColumn(r, "SecurityQuestion")   && r["SecurityQuestion"]   != DBNull.Value ? r["SecurityQuestion"].ToString()   : "",
                SecurityAnswerHash = HasColumn(r, "SecurityAnswerHash") && r["SecurityAnswerHash"] != DBNull.Value ? r["SecurityAnswerHash"].ToString() : ""
            };
        }

        // Checks if a column name exists in the current reader result
        // because i dont always give the rolename so i should handle it to not get error if i dont get the rolename
        private static bool HasColumn(SqlDataReader r, string name)
        {
            // FieldCount count : Number of columns
            for (int i = 0; i < r.FieldCount; i++)
            {
                // GetName(i) : return the name of the column at the index i no matter which row
                if (string.Equals(r.GetName(i), name))
                        return true;
            }
            return false;
        }

        // Create a new user. Returns the new UserId, or -1 if the email is already taken.
        public static int RegisterUser(string fullName, string email, string passwordHash,
                                       string phone, string address, int roleId,
                                       string securityQuestion, string securityAnswerHash)
        {
            int newUserId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    // Step 1 — check if this email is already used
                    SqlCommand check = conn.CreateCommand();
                    check.CommandType = CommandType.Text;
                    check.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = @e";
                    check.Parameters.AddWithValue("@e", email);
                    int existing = (int)check.ExecuteScalar();
                    check.Dispose();

                    if (existing > 0) return -1;    // email taken

                    // Step 2 — insert the new row; SCOPE_IDENTITY() returns the new UserId
                    SqlCommand insert = conn.CreateCommand();
                    insert.CommandType = CommandType.Text;
                    insert.CommandText = "INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, RoleId, SecurityQuestion, SecurityAnswerHash) " +
                                        "VALUES (@n, @e, @p, @ph, @a, @r, @sq, @sa); " +
                                        "SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    insert.Parameters.AddWithValue("@n",  fullName);
                    insert.Parameters.AddWithValue("@e",  email);
                    insert.Parameters.AddWithValue("@p",  passwordHash);
                    insert.Parameters.AddWithValue("@ph", (object)phone   ?? DBNull.Value);
                    insert.Parameters.AddWithValue("@a",  (object)address ?? DBNull.Value);
                    insert.Parameters.AddWithValue("@r",  roleId);
                    insert.Parameters.AddWithValue("@sq", (object)securityQuestion   ?? DBNull.Value);
                    insert.Parameters.AddWithValue("@sa", (object)securityAnswerHash ?? DBNull.Value);
                    object result = insert.ExecuteScalar();
                    if (result != null) newUserId = Convert.ToInt32(result);
                    insert.Dispose();

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return newUserId;
        }

        public static User GetUserByEmail(string email)
        {
            User user = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.Phone, u.[Address], u.RoleId, r.RoleName, " +
                                     "u.SecurityQuestion, u.SecurityAnswerHash " +
                                     "FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId WHERE u.Email = @e";
                    cmd.Parameters.AddWithValue("@e", email);
                    
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) 
                            user = MapUser(r);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return user;
        }

        public static User GetUserById(int userId)
        {
            User user = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.Phone, u.[Address], u.RoleId, r.RoleName " +
                                     "FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId WHERE u.UserId = @id";
                    cmd.Parameters.AddWithValue("@id", userId);

                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) 
                            user = MapUser(r);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return user;
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.Phone, u.[Address], u.RoleId, r.RoleName " +
                                     "FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId ORDER BY u.UserId DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapUser(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static void UpdateUser(int userId, string fullName, string phone, string address, int roleId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Users SET FullName=@n, Phone=@ph, [Address]=@a, RoleId=@r WHERE UserId=@id";
                    cmd.Parameters.AddWithValue("@n",  fullName);
                    cmd.Parameters.AddWithValue("@ph", (object)phone   ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@a",  (object)address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@r",  roleId);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void ChangePassword(int userId, string passwordHash)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Users SET PasswordHash=@p WHERE UserId=@id";
                    cmd.Parameters.AddWithValue("@p",  passwordHash);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static int ResetPasswordByEmail(string email, string passwordHash)
        {
            int affected = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Users SET PasswordHash=@p WHERE Email=@e";
                    cmd.Parameters.AddWithValue("@p", passwordHash);
                    cmd.Parameters.AddWithValue("@e", email);
                    affected = cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return affected;
        }

        public static void DeleteUser(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    // Delete from dependent tables first to avoid foreign-key constraint errors
                    SqlCommand c1 = conn.CreateCommand();
                    c1.CommandType = CommandType.Text;
                    c1.CommandText = "DELETE FROM Cart WHERE UserId=@id";
                    c1.Parameters.AddWithValue("@id", userId);
                    c1.ExecuteNonQuery();
                    c1.Dispose();

                    SqlCommand c2 = conn.CreateCommand();
                    c2.CommandType = CommandType.Text;
                    c2.CommandText = "DELETE FROM Reviews WHERE UserId=@id";
                    c2.Parameters.AddWithValue("@id", userId);
                    c2.ExecuteNonQuery();
                    c2.Dispose();

                    SqlCommand c3 = conn.CreateCommand();
                    c3.CommandType = CommandType.Text;
                    c3.CommandText = "DELETE FROM Users WHERE UserId=@id";
                    c3.Parameters.AddWithValue("@id", userId);
                    c3.ExecuteNonQuery();
                    c3.Dispose();

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // ============================================================================
        // CATEGORIES
        // ============================================================================

        public static List<Category> GetAllCategories()
        {
            var list = new List<Category>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Category { CategoryId = (int)r["CategoryId"], CategoryName = r["CategoryName"].ToString() });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Category> GetCategoriesWithCounts()
        {
            var list = new List<Category>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT c.CategoryId, c.CategoryName, ISNULL(COUNT(b.BookId),0) AS BookCount " +
                                     "FROM Categories c LEFT JOIN Books b ON b.CategoryId = c.CategoryId " +
                                     "GROUP BY c.CategoryId, c.CategoryName ORDER BY c.CategoryName";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Category
                            {
                                CategoryId   = (int)r["CategoryId"],
                                CategoryName = r["CategoryName"].ToString(),
                                BookCount    = Convert.ToInt32(r["BookCount"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static Category GetCategoryById(int id)
        {
            Category category = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT CategoryId, CategoryName FROM Categories WHERE CategoryId=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) category = new Category { CategoryId = (int)r["CategoryId"], CategoryName = r["CategoryName"].ToString() };
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return category;
        }

        public static int InsertCategory(string name)
        {
            int newId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Categories (CategoryName) VALUES (@n); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmd.Parameters.AddWithValue("@n", name);
                    object result = cmd.ExecuteScalar();
                    if (result != null) newId = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return newId;
        }

        public static void UpdateCategory(int id, string name)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Categories SET CategoryName=@n WHERE CategoryId=@id";
                    cmd.Parameters.AddWithValue("@n",  name);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void DeleteCategory(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Categories WHERE CategoryId=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // ============================================================================
        // BOOKS
        // ============================================================================

        // Private helper: converts one reader row into a Book object
        private static Book MapBook(SqlDataReader r)
        {
            return new Book
            {
                BookId        = (int)r["BookId"],
                Title         = r["Title"].ToString(),
                Author        = r["Author"].ToString(),
                Reviewer      = r["Reviewer"]    == DBNull.Value ? "" : r["Reviewer"].ToString(),
                Publisher     = r["Publisher"]   == DBNull.Value ? "" : r["Publisher"].ToString(),
                Description   = r["Description"] == DBNull.Value ? "" : r["Description"].ToString(),
                Price         = (decimal)r["Price"],
                StockQuantity = r["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(r["StockQuantity"]),
                CategoryId    = r["CategoryId"]  == DBNull.Value ? (int?)null : Convert.ToInt32(r["CategoryId"]),
                CategoryName  = HasColumn(r, "CategoryName") && r["CategoryName"] != DBNull.Value ? r["CategoryName"].ToString() : "",
                ImageUrl      = r["ImageUrl"]    == DBNull.Value ? "" : r["ImageUrl"].ToString(),
                PublishDate   = r["PublishDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["PublishDate"]),
                IsFeatured    = r["IsFeatured"]  != DBNull.Value && Convert.ToBoolean(r["IsFeatured"])
            };
        }

        // Shared SELECT clause used by all book-fetching methods
        private const string BookSelect =
            "SELECT b.BookId,b.Title,b.Author,b.Reviewer,b.Publisher,b.Description,b.Price,b.StockQuantity," +
            "b.CategoryId,b.ImageUrl,b.PublishDate,b.IsFeatured,c.CategoryName " +
            "FROM Books b LEFT JOIN Categories c ON c.CategoryId = b.CategoryId";

        public static List<Book> GetAllBooks()
        {
            var list = new List<Book>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = BookSelect + " ORDER BY b.BookId DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapBook(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static Book GetBookById(int id)
        {
            Book book = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = BookSelect + " WHERE b.BookId=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) book = MapBook(r);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return book;
        }

        public static List<Book> GetFeaturedBooks(int top)
        {
            var list = new List<Book>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP (" + top + ") b.BookId,b.Title,b.Author,b.Reviewer,b.Publisher,b.Description,b.Price,b.StockQuantity," +
                                     "b.CategoryId,b.ImageUrl,b.PublishDate,b.IsFeatured,c.CategoryName " +
                                     "FROM Books b LEFT JOIN Categories c ON c.CategoryId = b.CategoryId " +
                                     "WHERE b.IsFeatured = 1 ORDER BY b.BookId DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapBook(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Book> GetNewestBooks(int top)
        {
            var list = new List<Book>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP (" + top + ") b.BookId,b.Title,b.Author,b.Reviewer,b.Publisher,b.Description,b.Price,b.StockQuantity," +
                                     "b.CategoryId,b.ImageUrl,b.PublishDate,b.IsFeatured,c.CategoryName " +
                                     "FROM Books b LEFT JOIN Categories c ON c.CategoryId = b.CategoryId " +
                                     "ORDER BY b.BookId DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapBook(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Book> GetBestsellers(int top)
        {
            var list = new List<Book>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP (" + top + ") b.BookId,b.Title,b.Author,b.Reviewer,b.Publisher,b.Description,b.Price,b.StockQuantity," +
                                     "b.CategoryId,b.ImageUrl,b.PublishDate,b.IsFeatured,c.CategoryName " +
                                     "FROM Books b LEFT JOIN Categories c ON c.CategoryId = b.CategoryId " +
                                     "LEFT JOIN OrderItems oi ON oi.BookId = b.BookId " +
                                     "GROUP BY b.BookId,b.Title,b.Author,b.Reviewer,b.Publisher,b.Description,b.Price,b.StockQuantity," +
                                     "b.CategoryId,b.ImageUrl,b.PublishDate,b.IsFeatured,c.CategoryName " +
                                     "ORDER BY ISNULL(SUM(oi.Quantity),0) DESC, b.BookId DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapBook(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Book> SearchBooks(string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice, string sortBy)
        {
            var list  = new List<Book>();
            string order = "b.BookId DESC";
            if (sortBy == "price_asc")  order = "b.Price ASC";
            else if (sortBy == "price_desc") order = "b.Price DESC";
            else if (sortBy == "title") order = "b.Title ASC";

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = BookSelect +
                        " WHERE (@kw  IS NULL OR b.Title LIKE '%'+@kw+'%' OR b.Author LIKE '%'+@kw+'%' OR b.Publisher LIKE '%'+@kw+'%')" +
                        "   AND (@cat IS NULL OR b.CategoryId = @cat)" +
                        "   AND (@min IS NULL OR b.Price >= @min)" +
                        "   AND (@max IS NULL OR b.Price <= @max)" +
                        " ORDER BY " + order;
                    cmd.Parameters.AddWithValue("@kw",  string.IsNullOrWhiteSpace(keyword) ? (object)DBNull.Value : keyword.Trim());
                    cmd.Parameters.AddWithValue("@cat", (object)categoryId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@min", (object)minPrice   ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", (object)maxPrice   ?? DBNull.Value);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapBook(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Book> GetLowStock(int threshold)
        {
            var list = new List<Book>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = BookSelect + " WHERE b.StockQuantity <= @t ORDER BY b.StockQuantity ASC";
                    cmd.Parameters.AddWithValue("@t", threshold);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapBook(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static int InsertBook(Book b)
        {
            int newId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Books (Title,Author,Reviewer,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured) " +
                                     "VALUES (@t,@a,@rv,@pu,@d,@pr,@s,@c,@iu,@pd,@f); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmd.Parameters.AddWithValue("@t",  b.Title);
                    cmd.Parameters.AddWithValue("@a",  b.Author);
                    cmd.Parameters.AddWithValue("@rv", (object)b.Reviewer    ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@pu", (object)b.Publisher   ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@d",  (object)b.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@pr", b.Price);
                    cmd.Parameters.AddWithValue("@s",  b.StockQuantity);
                    cmd.Parameters.AddWithValue("@c",  (object)b.CategoryId  ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@iu", (object)b.ImageUrl    ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@pd", (object)b.PublishDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@f",  b.IsFeatured);
                    object result = cmd.ExecuteScalar();
                    if (result != null) newId = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return newId;
        }

        public static void UpdateBook(Book b)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Books SET Title=@t,Author=@a,Reviewer=@rv,Publisher=@pu,Description=@d,Price=@pr," +
                                     "StockQuantity=@s,CategoryId=@c,ImageUrl=@iu,PublishDate=@pd,IsFeatured=@f WHERE BookId=@id";
                    cmd.Parameters.AddWithValue("@t",  b.Title);
                    cmd.Parameters.AddWithValue("@a",  b.Author);
                    cmd.Parameters.AddWithValue("@rv", (object)b.Reviewer    ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@pu", (object)b.Publisher   ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@d",  (object)b.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@pr", b.Price);
                    cmd.Parameters.AddWithValue("@s",  b.StockQuantity);
                    cmd.Parameters.AddWithValue("@c",  (object)b.CategoryId  ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@iu", (object)b.ImageUrl    ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@pd", (object)b.PublishDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@f",  b.IsFeatured);
                    cmd.Parameters.AddWithValue("@id", b.BookId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void DeleteBook(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    // Clear every table that has a foreign key to Books, otherwise
                    // the DELETE FROM Books below fails with an FK violation.
                    // Some tables are optional (e.g. Wishlist may have been dropped),
                    // so each runs independently and ignores a missing table.
                    string[] dependentDeletes =
                    {
                        "DELETE FROM Cart WHERE BookId=@id",
                        "DELETE FROM Reviews WHERE BookId=@id",
                        "DELETE FROM OrderItems WHERE BookId=@id",
                        "DELETE FROM StockMovements WHERE BookId=@id",
                        "DELETE FROM Wishlist WHERE BookId=@id",
                        // Keep the user's notification history, just unlink the book.
                        "UPDATE Notifications SET BookId=NULL WHERE BookId=@id"
                    };

                    foreach (string sql in dependentDeletes)
                    {
                        try
                        {
                            SqlCommand dc = conn.CreateCommand();
                            dc.CommandType = CommandType.Text;
                            dc.CommandText = sql;
                            dc.Parameters.AddWithValue("@id", id);
                            dc.ExecuteNonQuery();
                            dc.Dispose();
                        }
                        catch
                        {
                            // Optional table not present — ignore and continue.
                        }
                    }

                    SqlCommand c3 = conn.CreateCommand();
                    c3.CommandType = CommandType.Text;
                    c3.CommandText = "DELETE FROM Books WHERE BookId=@id";
                    c3.Parameters.AddWithValue("@id", id);
                    c3.ExecuteNonQuery();
                    c3.Dispose();

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void AdjustStock(int bookId, int delta)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Books SET StockQuantity = StockQuantity + @d WHERE BookId=@id";
                    cmd.Parameters.AddWithValue("@d",  delta);
                    cmd.Parameters.AddWithValue("@id", bookId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // ============================================================================
        // CART
        // ============================================================================

        public static List<CartItem> GetCart(int userId)
        {
            var list = new List<CartItem>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT c.CartId,c.UserId,c.BookId,c.Quantity,b.Title,b.Author,b.Price,b.ImageUrl,b.StockQuantity " +
                                     "FROM Cart c INNER JOIN Books b ON b.BookId = c.BookId WHERE c.UserId = @u";
                    cmd.Parameters.AddWithValue("@u", userId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new CartItem
                            {
                                CartId        = (int)r["CartId"],
                                UserId        = (int)r["UserId"],
                                BookId        = (int)r["BookId"],
                                Quantity      = Convert.ToInt32(r["Quantity"]),
                                Title         = r["Title"].ToString(),
                                Author        = r["Author"].ToString(),
                                Price         = (decimal)r["Price"],
                                ImageUrl      = r["ImageUrl"] == DBNull.Value ? "" : r["ImageUrl"].ToString(),
                                StockQuantity = Convert.ToInt32(r["StockQuantity"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        // Add a book to the cart. If already there, increase the quantity instead of inserting a duplicate.
        public static void AddToCart(int userId, int bookId, int qty)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    // Step 1 — check if this book is already in the cart
                    SqlCommand check = conn.CreateCommand();
                    check.CommandType = CommandType.Text;
                    check.CommandText = "SELECT CartId FROM Cart WHERE UserId = @u AND BookId = @b";
                    check.Parameters.AddWithValue("@u", userId);
                    check.Parameters.AddWithValue("@b", bookId);
                    object existingId = check.ExecuteScalar();
                    check.Dispose();

                    if (existingId != null && existingId != DBNull.Value)
                    {
                        // Already in cart — increase quantity
                        SqlCommand update = conn.CreateCommand();
                        update.CommandType = CommandType.Text;
                        update.CommandText = "UPDATE Cart SET Quantity = Quantity + @q WHERE CartId = @id";
                        update.Parameters.AddWithValue("@q",  qty);
                        update.Parameters.AddWithValue("@id", (int)existingId);
                        update.ExecuteNonQuery();
                        update.Dispose();
                    }
                    else
                    {
                        // Not in cart — insert new row
                        SqlCommand insert = conn.CreateCommand();
                        insert.CommandType = CommandType.Text;
                        insert.CommandText = "INSERT INTO Cart (UserId, BookId, Quantity) VALUES (@u, @b, @q)";
                        insert.Parameters.AddWithValue("@u", userId);
                        insert.Parameters.AddWithValue("@b", bookId);
                        insert.Parameters.AddWithValue("@q", qty);
                        insert.ExecuteNonQuery();
                        insert.Dispose();
                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void UpdateCartQuantity(int cartId, int qty)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;

                    if (qty <= 0)
                    {
                        // qty 0 or less means "remove the item"
                        cmd.CommandText = "DELETE FROM Cart WHERE CartId=@id";
                        cmd.Parameters.AddWithValue("@id", cartId);
                    }
                    else
                    {
                        cmd.CommandText = "UPDATE Cart SET Quantity=@q WHERE CartId=@id";
                        cmd.Parameters.AddWithValue("@q",  qty);
                        cmd.Parameters.AddWithValue("@id", cartId);
                    }

                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void RemoveFromCart(int cartId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Cart WHERE CartId=@id";
                    cmd.Parameters.AddWithValue("@id", cartId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void ClearCart(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Cart WHERE UserId=@u";
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static int GetCartCount(int userId)
        {
            int count = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT ISNULL(SUM(Quantity),0) FROM Cart WHERE UserId=@u";
                    cmd.Parameters.AddWithValue("@u", userId);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        count = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return count;
        }

        // ============================================================================
        // ORDERS
        // ============================================================================

        // Private helper: converts one reader row into an Order object
        private static Order MapOrder(SqlDataReader r)
        {
            return new Order
            {
                OrderId         = (int)r["OrderId"],
                UserId          = (int)r["UserId"],
                TotalAmount     = r["TotalAmount"] == DBNull.Value ? 0 : (decimal)r["TotalAmount"],
                OrderStatus     = r["OrderStatus"] == DBNull.Value ? "" : r["OrderStatus"].ToString(),
                CreatedAt       = Convert.ToDateTime(r["CreatedAt"]),
                CustomerName    = HasColumn(r, "FullName")  && r["FullName"]  != DBNull.Value ? r["FullName"].ToString()  : "",
                CustomerEmail   = HasColumn(r, "Email")     && r["Email"]     != DBNull.Value ? r["Email"].ToString()     : "",
                CustomerAddress = HasColumn(r, "Address")   && r["Address"]   != DBNull.Value ? r["Address"].ToString()   : "",
                CustomerPhone   = HasColumn(r, "Phone")     && r["Phone"]     != DBNull.Value ? r["Phone"].ToString()     : ""
            };
        }

        // Creates an order from the user's cart inside a TRANSACTION.
        // Either all steps succeed (insert order, insert items, reduce stock, clear cart) or none are saved.
        public static int CreateOrderFromCart(int userId)
        {
            int orderId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        // Step 1 — read cart items inside the transaction
                        var items = new List<CartItem>();
                        SqlCommand read = conn.CreateCommand();
                        read.Transaction = tx;
                        read.CommandType = CommandType.Text;
                        read.CommandText = "SELECT c.CartId,c.BookId,c.Quantity,b.Title,b.Price,b.StockQuantity " +
                                          "FROM Cart c INNER JOIN Books b ON b.BookId=c.BookId WHERE c.UserId=@u";
                        read.Parameters.AddWithValue("@u", userId);
                        using (var r = read.ExecuteReader())
                            while (r.Read())
                                items.Add(new CartItem
                                {
                                    CartId        = (int)r["CartId"],
                                    BookId        = (int)r["BookId"],
                                    Quantity      = Convert.ToInt32(r["Quantity"]),
                                    Title         = r["Title"].ToString(),
                                    Price         = (decimal)r["Price"],
                                    StockQuantity = Convert.ToInt32(r["StockQuantity"])
                                });
                        read.Dispose();

                        if (items.Count == 0) { tx.Rollback(); return 0; }

                        // Step 2 — cap each quantity to available stock and sum the total
                        decimal total = 0;
                        foreach (var i in items)
                        {
                            if (i.Quantity > i.StockQuantity) i.Quantity = i.StockQuantity;
                            total += i.Price * i.Quantity;
                        }

                        // Step 3 — insert the Orders row
                        SqlCommand ins = conn.CreateCommand();
                        ins.Transaction = tx;
                        ins.CommandType = CommandType.Text;
                        ins.CommandText = "INSERT INTO Orders (UserId,TotalAmount,OrderStatus,CreatedAt) " +
                                         "VALUES (@u,@t,'Pending',GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        ins.Parameters.AddWithValue("@u", userId);
                        ins.Parameters.AddWithValue("@t", total);
                        orderId = Convert.ToInt32(ins.ExecuteScalar());
                        ins.Dispose();

                        // Step 4 — insert order items and reduce stock for each book
                        foreach (var i in items)
                        {
                            if (i.Quantity <= 0) continue;
                            SqlCommand li = conn.CreateCommand();
                            li.Transaction = tx;
                            li.CommandType = CommandType.Text;
                            li.CommandText = "INSERT INTO OrderItems (OrderId,BookId,Quantity,Price) VALUES (@o,@b,@q,@p); " +
                                           "UPDATE Books SET StockQuantity = StockQuantity - @q WHERE BookId=@b;";
                            li.Parameters.AddWithValue("@o", orderId);
                            li.Parameters.AddWithValue("@b", i.BookId);
                            li.Parameters.AddWithValue("@q", i.Quantity);
                            li.Parameters.AddWithValue("@p", i.Price);
                            li.ExecuteNonQuery();
                            li.Dispose();
                        }

                        // Step 5 — clear the cart
                        SqlCommand cl = conn.CreateCommand();
                        cl.Transaction = tx;
                        cl.CommandType = CommandType.Text;
                        cl.CommandText = "DELETE FROM Cart WHERE UserId=@u";
                        cl.Parameters.AddWithValue("@u", userId);
                        cl.ExecuteNonQuery();
                        cl.Dispose();

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return orderId;
        }

        // Creates a manual order from an explicit item list (used by the Sales page for phone/in-store orders)
        public static int CreateManualOrder(int userId, List<OrderItem> items)
        {
            int orderId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        decimal total = 0;
                        foreach (var i in items) total += i.Price * i.Quantity;

                        SqlCommand ins = conn.CreateCommand();
                        ins.Transaction = tx;
                        ins.CommandType = CommandType.Text;
                        ins.CommandText = "INSERT INTO Orders (UserId,TotalAmount,OrderStatus,CreatedAt) " +
                                         "VALUES (@u,@t,'Pending',GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        ins.Parameters.AddWithValue("@u", userId);
                        ins.Parameters.AddWithValue("@t", total);
                        orderId = Convert.ToInt32(ins.ExecuteScalar());
                        ins.Dispose();

                        foreach (var i in items)
                        {
                            SqlCommand li = conn.CreateCommand();
                            li.Transaction = tx;
                            li.CommandType = CommandType.Text;
                            li.CommandText = "INSERT INTO OrderItems (OrderId,BookId,Quantity,Price) VALUES (@o,@b,@q,@p); " +
                                           "UPDATE Books SET StockQuantity = StockQuantity - @q WHERE BookId=@b;";
                            li.Parameters.AddWithValue("@o", orderId);
                            li.Parameters.AddWithValue("@b", i.BookId);
                            li.Parameters.AddWithValue("@q", i.Quantity);
                            li.Parameters.AddWithValue("@p", i.Price);
                            li.ExecuteNonQuery();
                            li.Dispose();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return orderId;
        }

        public static List<Order> GetOrdersByUser(int userId)
        {
            var list = new List<Order>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT o.OrderId,o.UserId,o.TotalAmount,o.OrderStatus,o.CreatedAt,u.FullName,u.Email,u.[Address],u.Phone " +
                                     "FROM Orders o INNER JOIN Users u ON u.UserId=o.UserId WHERE o.UserId=@u ORDER BY o.CreatedAt DESC";
                    cmd.Parameters.AddWithValue("@u", userId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapOrder(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Order> GetAllOrders()
        {
            var list = new List<Order>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT o.OrderId,o.UserId,o.TotalAmount,o.OrderStatus,o.CreatedAt,u.FullName,u.Email,u.[Address],u.Phone " +
                                     "FROM Orders o INNER JOIN Users u ON u.UserId=o.UserId ORDER BY o.CreatedAt DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapOrder(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<Order> GetOrdersByDate(DateTime date)
        {
            var list = new List<Order>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT o.OrderId,o.UserId,o.TotalAmount,o.OrderStatus,o.CreatedAt,u.FullName,u.Email,u.[Address],u.Phone " +
                                     "FROM Orders o INNER JOIN Users u ON u.UserId=o.UserId " +
                                     "WHERE CAST(o.CreatedAt AS DATE) = @d ORDER BY o.CreatedAt DESC";
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapOrder(r));
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static Order GetOrderById(int orderId)
        {
            Order order = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT o.OrderId,o.UserId,o.TotalAmount,o.OrderStatus,o.CreatedAt,u.FullName,u.Email,u.[Address],u.Phone " +
                                     "FROM Orders o INNER JOIN Users u ON u.UserId=o.UserId WHERE o.OrderId=@id";
                    cmd.Parameters.AddWithValue("@id", orderId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) order = MapOrder(r);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return order;
        }

        public static List<OrderItem> GetOrderItems(int orderId)
        {
            var list = new List<OrderItem>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT oi.OrderItemId,oi.OrderId,oi.BookId,oi.Quantity,oi.Price,b.Title,b.Author,b.ImageUrl " +
                                     "FROM OrderItems oi INNER JOIN Books b ON b.BookId=oi.BookId WHERE oi.OrderId=@o";
                    cmd.Parameters.AddWithValue("@o", orderId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new OrderItem
                            {
                                OrderItemId = (int)r["OrderItemId"],
                                OrderId     = (int)r["OrderId"],
                                BookId      = (int)r["BookId"],
                                Quantity    = Convert.ToInt32(r["Quantity"]),
                                Price       = (decimal)r["Price"],
                                Title       = r["Title"].ToString(),
                                Author      = r["Author"].ToString(),
                                ImageUrl    = r["ImageUrl"] == DBNull.Value ? "" : r["ImageUrl"].ToString()
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static void UpdateOrderStatus(int orderId, string status)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Orders SET OrderStatus=@s WHERE OrderId=@id";
                    cmd.Parameters.AddWithValue("@s",  status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // ============================================================================
        // REVIEWS
        // ============================================================================

        public static List<Review> GetReviewsByBook(int bookId)
        {
            var list = new List<Review>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT r.ReviewId,r.UserId,r.BookId,r.Rating,r.Comment,u.FullName " +
                                     "FROM Reviews r INNER JOIN Users u ON u.UserId=r.UserId WHERE r.BookId=@b ORDER BY r.ReviewId DESC";
                    cmd.Parameters.AddWithValue("@b", bookId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Review
                            {
                                ReviewId     = (int)r["ReviewId"],
                                UserId       = (int)r["UserId"],
                                BookId       = (int)r["BookId"],
                                Rating       = Convert.ToInt32(r["Rating"]),
                                Comment      = r["Comment"] == DBNull.Value ? "" : r["Comment"].ToString(),
                                CustomerName = r["FullName"].ToString()
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        // Fills the avg and count output parameters with this book's rating data
        public static void GetBookRating(int bookId, out decimal avg, out int count)
        {
            avg = 0; count = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT ISNULL(AVG(CAST(Rating AS DECIMAL(4,2))),0) AS Avg, COUNT(*) AS Cnt FROM Reviews WHERE BookId=@b";
                    cmd.Parameters.AddWithValue("@b", bookId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) { avg = (decimal)r["Avg"]; count = (int)r["Cnt"]; }
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void InsertReview(int userId, int bookId, int rating, string comment)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Reviews (UserId,BookId,Rating,Comment) VALUES (@u,@b,@r,@c)";
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@b", bookId);
                    cmd.Parameters.AddWithValue("@r", rating);
                    cmd.Parameters.AddWithValue("@c", (object)comment ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void DeleteReview(int reviewId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Reviews WHERE ReviewId=@id";
                    cmd.Parameters.AddWithValue("@id", reviewId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // ============================================================================
        // PAYMENTS
        // ============================================================================

        public static int InsertPayment(int orderId, string method, string status, decimal amount)
        {
            int newId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Payments (OrderId,PaymentMethod,PaymentStatus,Amount,PaymentDate) " +
                                     "VALUES (@o,@m,@s,@a,GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmd.Parameters.AddWithValue("@o", orderId);
                    cmd.Parameters.AddWithValue("@m", method);
                    cmd.Parameters.AddWithValue("@s", status);
                    cmd.Parameters.AddWithValue("@a", amount);
                    object result = cmd.ExecuteScalar();
                    if (result != null) newId = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return newId;
        }

        public static List<Payment> GetPaymentsByOrder(int orderId)
        {
            var list = new List<Payment>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT PaymentId,OrderId,PaymentMethod,PaymentStatus,Amount,PaymentDate FROM Payments WHERE OrderId=@o";
                    cmd.Parameters.AddWithValue("@o", orderId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Payment
                            {
                                PaymentId     = (int)r["PaymentId"],
                                OrderId       = (int)r["OrderId"],
                                PaymentMethod = r["PaymentMethod"] == DBNull.Value ? "" : r["PaymentMethod"].ToString(),
                                PaymentStatus = r["PaymentStatus"] == DBNull.Value ? "" : r["PaymentStatus"].ToString(),
                                Amount        = r["Amount"]        == DBNull.Value ? 0  : (decimal)r["Amount"],
                                PaymentDate   = Convert.ToDateTime(r["PaymentDate"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        // ============================================================================
        // SUPPLIERS (optional table — silent catch)
        // ============================================================================

        public static List<Supplier> GetAllSuppliers()
        {
            var list = new List<Supplier>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT SupplierId,SupplierName,ContactName,Email,Phone,[Address],CreatedAt FROM Suppliers ORDER BY SupplierName";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Supplier
                            {
                                SupplierId   = (int)r["SupplierId"],
                                SupplierName = r["SupplierName"].ToString(),
                                ContactName  = r["ContactName"] == DBNull.Value ? "" : r["ContactName"].ToString(),
                                Email        = r["Email"]       == DBNull.Value ? "" : r["Email"].ToString(),
                                Phone        = r["Phone"]       == DBNull.Value ? "" : r["Phone"].ToString(),
                                Address      = r["Address"]     == DBNull.Value ? "" : r["Address"].ToString(),
                                CreatedAt    = Convert.ToDateTime(r["CreatedAt"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* Suppliers table is optional */ }
            }
            return list;
        }

        public static void InsertSupplier(Supplier s)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Suppliers (SupplierName,ContactName,Email,Phone,[Address]) VALUES (@n,@c,@e,@p,@a)";
                    cmd.Parameters.AddWithValue("@n", s.SupplierName);
                    cmd.Parameters.AddWithValue("@c", (object)s.ContactName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@e", (object)s.Email       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p", (object)s.Phone       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@a", (object)s.Address     ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* Suppliers table is optional */ }
            }
        }

        public static void DeleteSupplier(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Suppliers WHERE SupplierId=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* Suppliers table is optional */ }
            }
        }

        // ============================================================================
        // STOCK MOVEMENTS (optional table — silent catch)
        // ============================================================================

        public static void InsertStockMovement(int bookId, string type, int qty, int? supplierId, string note, int? userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO StockMovements (BookId,MovementType,Quantity,SupplierId,Note,CreatedAt,UserId) " +
                                     "VALUES (@b,@t,@q,@s,@n,GETDATE(),@u)";
                    cmd.Parameters.AddWithValue("@b", bookId);
                    cmd.Parameters.AddWithValue("@t", type);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@s", (object)supplierId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@n", (object)note       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@u", (object)userId     ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* StockMovements table is optional */ }
            }
        }

        public static List<StockMovement> GetRecentStockMovements(int top)
        {
            var list = new List<StockMovement>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP (" + top + ") m.MovementId,m.BookId,m.MovementType,m.Quantity,m.SupplierId,m.Note,m.CreatedAt,m.UserId," +
                                     "b.Title,s.SupplierName " +
                                     "FROM StockMovements m INNER JOIN Books b ON b.BookId=m.BookId " +
                                     "LEFT JOIN Suppliers s ON s.SupplierId=m.SupplierId ORDER BY m.CreatedAt DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new StockMovement
                            {
                                MovementId   = (int)r["MovementId"],
                                BookId       = (int)r["BookId"],
                                MovementType = r["MovementType"].ToString(),
                                Quantity     = Convert.ToInt32(r["Quantity"]),
                                SupplierId   = r["SupplierId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["SupplierId"]),
                                Note         = r["Note"]       == DBNull.Value ? "" : r["Note"].ToString(),
                                CreatedAt    = Convert.ToDateTime(r["CreatedAt"]),
                                UserId       = r["UserId"]     == DBNull.Value ? (int?)null : Convert.ToInt32(r["UserId"]),
                                BookTitle    = r["Title"].ToString(),
                                SupplierName = r["SupplierName"] == DBNull.Value ? "" : r["SupplierName"].ToString()
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* StockMovements table is optional */ }
            }
            return list;
        }

        // ============================================================================
        // ACTIVITY LOG (optional table — silent catch)
        // ============================================================================

        public static void LogActivity(int? userId, string action, string details)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO ActivityLogs (UserId,Action,Details,CreatedAt) VALUES (@u,@a,@d,GETDATE())";
                    cmd.Parameters.AddWithValue("@u", (object)userId  ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@a", action);
                    cmd.Parameters.AddWithValue("@d", (object)details ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* ActivityLogs table is optional */ }
            }
        }

        public static List<ActivityLog> GetRecentActivity(int top)
        {
            var list = new List<ActivityLog>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP (" + top + ") l.LogId,l.UserId,l.Action,l.Details,l.CreatedAt,u.FullName,u.Email " +
                                     "FROM ActivityLogs l LEFT JOIN Users u ON u.UserId=l.UserId ORDER BY l.CreatedAt DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new ActivityLog
                            {
                                LogId     = (int)r["LogId"],
                                UserId    = r["UserId"]  == DBNull.Value ? (int?)null : Convert.ToInt32(r["UserId"]),
                                FullName  = r["FullName"] == DBNull.Value ? "" : r["FullName"].ToString(),
                                Email     = r["Email"]    == DBNull.Value ? "" : r["Email"].ToString(),
                                Action    = r["Action"].ToString(),
                                Details   = r["Details"] == DBNull.Value ? "" : r["Details"].ToString(),
                                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch { /* ActivityLogs table is optional */ }
            }
            return list;
        }

        // ============================================================================
        // DASHBOARD / REPORTS
        // ============================================================================

        public static DashboardStats GetDashboardStats()
        {
            var s = new DashboardStats();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText =
                        "SELECT " +
                        "(SELECT COUNT(*) FROM Books)                                      AS TotalBooks,"    +
                        "(SELECT COUNT(*) FROM Users)                                      AS TotalUsers,"    +
                        "(SELECT COUNT(*) FROM Orders)                                     AS TotalOrders,"   +
                        "(SELECT ISNULL(SUM(TotalAmount),0) FROM Orders)                   AS TotalRevenue,"  +
                        "(SELECT COUNT(*) FROM Categories)                                 AS TotalCategories," +
                        "(SELECT COUNT(*) FROM Books WHERE StockQuantity <= 5)             AS LowStockCount," +
                        "(SELECT COUNT(*) FROM Orders WHERE OrderStatus='Pending')         AS PendingOrders," +
                        "(SELECT ISNULL(AVG(CAST(Rating AS DECIMAL(4,2))),0) FROM Reviews) AS AvgRating";
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                        {
                            s.TotalBooks      = Convert.ToInt32(r["TotalBooks"]);
                            s.TotalUsers      = Convert.ToInt32(r["TotalUsers"]);
                            s.TotalOrders     = Convert.ToInt32(r["TotalOrders"]);
                            s.TotalRevenue    = (decimal)r["TotalRevenue"];
                            s.TotalCategories = Convert.ToInt32(r["TotalCategories"]);
                            s.LowStockCount   = Convert.ToInt32(r["LowStockCount"]);
                            s.PendingOrders   = Convert.ToInt32(r["PendingOrders"]);
                            s.AvgRating       = (decimal)r["AvgRating"];
                        }
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return s;
        }

        public static List<TopBook> GetTopSellingBooks(int top)
        {
            var list = new List<TopBook>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP (" + top + ") b.BookId,b.Title,b.Author,b.ImageUrl,b.Price," +
                                     "ISNULL(SUM(oi.Quantity),0)             AS Sold," +
                                     "ISNULL(SUM(oi.Quantity * oi.Price),0)  AS Revenue " +
                                     "FROM Books b LEFT JOIN OrderItems oi ON oi.BookId=b.BookId " +
                                     "GROUP BY b.BookId,b.Title,b.Author,b.ImageUrl,b.Price " +
                                     "ORDER BY Sold DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new TopBook
                            {
                                BookId    = (int)r["BookId"],
                                Title     = r["Title"].ToString(),
                                Author    = r["Author"].ToString(),
                                ImageUrl  = r["ImageUrl"] == DBNull.Value ? "" : r["ImageUrl"].ToString(),
                                Price     = (decimal)r["Price"],
                                UnitsSold = Convert.ToInt32(r["Sold"]),
                                Revenue   = (decimal)r["Revenue"]
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<CategorySales> GetSalesByCategory()
        {
            var list = new List<CategorySales>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT c.CategoryName," +
                                     "ISNULL(SUM(oi.Quantity),0)            AS UnitsSold," +
                                     "ISNULL(SUM(oi.Quantity * oi.Price),0) AS Revenue " +
                                     "FROM Categories c LEFT JOIN Books b ON b.CategoryId=c.CategoryId " +
                                     "LEFT JOIN OrderItems oi ON oi.BookId=b.BookId " +
                                     "GROUP BY c.CategoryName ORDER BY Revenue DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new CategorySales
                            {
                                CategoryName = r["CategoryName"].ToString(),
                                UnitsSold    = Convert.ToInt32(r["UnitsSold"]),
                                Revenue      = (decimal)r["Revenue"]
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<MonthlyRevenue> GetRevenueByMonth()
        {
            var list = new List<MonthlyRevenue>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT TOP 12 FORMAT(CreatedAt,'yyyy-MM') AS YM, SUM(TotalAmount) AS Rev, COUNT(*) AS Cnt " +
                                     "FROM Orders GROUP BY FORMAT(CreatedAt,'yyyy-MM') ORDER BY YM DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new MonthlyRevenue
                            {
                                YearMonth  = r["YM"].ToString(),
                                Revenue    = (decimal)r["Rev"],
                                OrderCount = Convert.ToInt32(r["Cnt"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        // Fills three output parameters with a day's revenue summary (used by Sales + Warehouse)
        public static void GetDailySalesSummary(DateTime date, out decimal revenue, out int orderCount, out decimal avgOrder)
        {
            revenue = 0; orderCount = 0; avgOrder = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT ISNULL(SUM(TotalAmount),0) AS Rev, COUNT(*) AS Cnt, ISNULL(AVG(TotalAmount),0) AS Avg " +
                                     "FROM Orders WHERE CAST(CreatedAt AS DATE) = @d";
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                        {
                            revenue    = (decimal)r["Rev"];
                            orderCount = (int)r["Cnt"];
                            avgOrder   = (decimal)r["Avg"];
                        }
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // ============================================================================
        // BOOK REQUESTS (Wishlist - for books we don't have yet)
        // ============================================================================

        public static int InsertBookRequest(int userId, string bookTitle, string author, string isbn, string publisher, string description, string category, int? publishYear)
        {
            int requestId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO BookRequests (UserId, BookTitle, Author, ISBN, Publisher, Description, Category, PublishYear, Status, CreatedAt) " +
                                     "VALUES (@u, @t, @a, @i, @p, @d, @c, @y, 'Pending', GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@t", bookTitle);
                    cmd.Parameters.AddWithValue("@a", author);
                    cmd.Parameters.AddWithValue("@i", (object)isbn ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p", (object)publisher ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@d", (object)description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@c", (object)category ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@y", (object)publishYear ?? DBNull.Value);
                    object result = cmd.ExecuteScalar();
                    if (result != null) requestId = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return requestId;
        }

        public static List<BookRequest> GetUserBookRequests(int userId)
        {
            var list = new List<BookRequest>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT RequestId, UserId, BookTitle, Author, ISBN, Publisher, Description, Category, PublishYear, Status, CreatedAt, UpdatedAt, AdminNotes " +
                                     "FROM BookRequests WHERE UserId = @u ORDER BY CreatedAt DESC";
                    cmd.Parameters.AddWithValue("@u", userId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new BookRequest
                            {
                                RequestId = (int)r["RequestId"],
                                UserId = (int)r["UserId"],
                                BookTitle = r["BookTitle"].ToString(),
                                Author = r["Author"].ToString(),
                                ISBN = r["ISBN"] == DBNull.Value ? "" : r["ISBN"].ToString(),
                                Publisher = r["Publisher"] == DBNull.Value ? "" : r["Publisher"].ToString(),
                                Description = r["Description"] == DBNull.Value ? "" : r["Description"].ToString(),
                                Category = r["Category"] == DBNull.Value ? "" : r["Category"].ToString(),
                                PublishYear = r["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PublishYear"]),
                                Status = r["Status"].ToString(),
                                CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                                UpdatedAt = Convert.ToDateTime(r["UpdatedAt"]),
                                AdminNotes = r["AdminNotes"] == DBNull.Value ? "" : r["AdminNotes"].ToString()
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static List<BookRequest> GetAllBookRequests(string status = null)
        {
            var list = new List<BookRequest>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    string query = "SELECT br.RequestId, br.UserId, br.BookTitle, br.Author, br.ISBN, br.Publisher, br.Description, br.Category, br.PublishYear, br.Status, br.CreatedAt, br.UpdatedAt, br.AdminNotes, u.FullName, u.Email " +
                                  "FROM BookRequests br INNER JOIN Users u ON u.UserId = br.UserId ";

                    if (!string.IsNullOrEmpty(status))
                    {
                        query += "WHERE br.Status = @s ";
                        cmd.Parameters.AddWithValue("@s", status);
                    }
                    query += "ORDER BY br.CreatedAt DESC";

                    cmd.CommandText = query;
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new BookRequest
                            {
                                RequestId = (int)r["RequestId"],
                                UserId = (int)r["UserId"],
                                BookTitle = r["BookTitle"].ToString(),
                                Author = r["Author"].ToString(),
                                ISBN = r["ISBN"] == DBNull.Value ? "" : r["ISBN"].ToString(),
                                Publisher = r["Publisher"] == DBNull.Value ? "" : r["Publisher"].ToString(),
                                Description = r["Description"] == DBNull.Value ? "" : r["Description"].ToString(),
                                Category = r["Category"] == DBNull.Value ? "" : r["Category"].ToString(),
                                PublishYear = r["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PublishYear"]),
                                Status = r["Status"].ToString(),
                                CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                                UpdatedAt = Convert.ToDateTime(r["UpdatedAt"]),
                                AdminNotes = r["AdminNotes"] == DBNull.Value ? "" : r["AdminNotes"].ToString(),
                                UserFullName = r["FullName"].ToString(),
                                UserEmail = r["Email"].ToString()
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static BookRequest GetBookRequestById(int requestId)
        {
            BookRequest request = null;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT br.RequestId, br.UserId, br.BookTitle, br.Author, br.ISBN, br.Publisher, br.Description, br.Category, br.PublishYear, br.Status, br.CreatedAt, br.UpdatedAt, br.AdminNotes, u.FullName, u.Email " +
                                     "FROM BookRequests br INNER JOIN Users u ON u.UserId = br.UserId WHERE br.RequestId = @id";
                    cmd.Parameters.AddWithValue("@id", requestId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                            request = new BookRequest
                            {
                                RequestId = (int)r["RequestId"],
                                UserId = (int)r["UserId"],
                                BookTitle = r["BookTitle"].ToString(),
                                Author = r["Author"].ToString(),
                                ISBN = r["ISBN"] == DBNull.Value ? "" : r["ISBN"].ToString(),
                                Publisher = r["Publisher"] == DBNull.Value ? "" : r["Publisher"].ToString(),
                                Description = r["Description"] == DBNull.Value ? "" : r["Description"].ToString(),
                                Category = r["Category"] == DBNull.Value ? "" : r["Category"].ToString(),
                                PublishYear = r["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PublishYear"]),
                                Status = r["Status"].ToString(),
                                CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                                UpdatedAt = Convert.ToDateTime(r["UpdatedAt"]),
                                AdminNotes = r["AdminNotes"] == DBNull.Value ? "" : r["AdminNotes"].ToString(),
                                UserFullName = r["FullName"].ToString(),
                                UserEmail = r["Email"].ToString()
                            };
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return request;
        }

        public static void UpdateBookRequestStatus(int requestId, string status, string adminNotes)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE BookRequests SET Status = @s, AdminNotes = @n, UpdatedAt = GETDATE() WHERE RequestId = @id";
                    cmd.Parameters.AddWithValue("@s", status);
                    cmd.Parameters.AddWithValue("@n", (object)adminNotes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", requestId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void DeleteBookRequest(int requestId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM BookRequests WHERE RequestId = @id";
                    cmd.Parameters.AddWithValue("@id", requestId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static int GetPendingRequestCount()
        {
            int count = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT COUNT(*) FROM BookRequests WHERE Status = 'Pending'";
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        count = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return count;
        }

        // ============================================================================
        // NOTIFICATIONS
        // ============================================================================

        public static int InsertNotification(int userId, int? bookRequestId, int? bookId, string title, string message, string type = "BookFound")
        {
            int notificationId = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO Notifications (UserId, BookRequestId, BookId, Title, Message, Type, CreatedAt) " +
                                     "VALUES (@u, @br, @b, @t, @m, @ty, GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@br", (object)bookRequestId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@b", (object)bookId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@t", title);
                    cmd.Parameters.AddWithValue("@m", message);
                    cmd.Parameters.AddWithValue("@ty", type);
                    object result = cmd.ExecuteScalar();
                    if (result != null) notificationId = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return notificationId;
        }

        public static List<Notification> GetUserNotifications(int userId, bool unreadOnly = false)
        {
            var list = new List<Notification>();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    string query = "SELECT NotificationId, UserId, BookRequestId, BookId, Title, Message, Type, IsRead, CreatedAt " +
                                  "FROM Notifications WHERE UserId = @u ";
                    if (unreadOnly)
                        query += "AND IsRead = 0 ";
                    query += "ORDER BY CreatedAt DESC";

                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@u", userId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Notification
                            {
                                NotificationId = (int)r["NotificationId"],
                                UserId = (int)r["UserId"],
                                BookRequestId = r["BookRequestId"] == DBNull.Value ? 0 : Convert.ToInt32(r["BookRequestId"]),
                                BookId = r["BookId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["BookId"]),
                                Title = r["Title"].ToString(),
                                Message = r["Message"].ToString(),
                                Type = r["Type"].ToString(),
                                IsRead = Convert.ToBoolean(r["IsRead"]),
                                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
                            });
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return list;
        }

        public static int GetUnreadNotificationCount(int userId)
        {
            int count = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT COUNT(*) FROM Notifications WHERE UserId = @u AND IsRead = 0";
                    cmd.Parameters.AddWithValue("@u", userId);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        count = Convert.ToInt32(result);
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return count;
        }

        public static void MarkNotificationAsRead(int notificationId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE Notifications SET IsRead = 1 WHERE NotificationId = @id";
                    cmd.Parameters.AddWithValue("@id", notificationId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        public static void DeleteNotification(int notificationId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Notifications WHERE NotificationId = @id";
                    cmd.Parameters.AddWithValue("@id", notificationId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // Removes every notification belonging to a user (the "Clear" button).
        public static void ClearUserNotifications(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Notifications WHERE UserId = @uid";
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
        }

        // Called when a new book is added. Finds every pending request whose title
        // matches the new book, notifies that user, and marks the request Fulfilled.
        // Returns the number of users notified.
        public static int NotifyUsersForMatchingRequests(int bookId, string bookTitle)
        {
            int notified = 0;
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    // Step 1 — find pending requests that match this book's title
                    var matches = new List<BookRequest>();
                    SqlCommand find = conn.CreateCommand();
                    find.CommandType = CommandType.Text;
                    find.CommandText = "SELECT RequestId, UserId, BookTitle FROM BookRequests " +
                                       "WHERE Status = 'Pending' AND BookTitle LIKE '%' + @t + '%'";
                    find.Parameters.AddWithValue("@t", bookTitle);
                    using (var r = find.ExecuteReader())
                        while (r.Read())
                            matches.Add(new BookRequest
                            {
                                RequestId = (int)r["RequestId"],
                                UserId = (int)r["UserId"],
                                BookTitle = r["BookTitle"].ToString()
                            });
                    find.Dispose();

                    // Step 2 — for each match: create a notification + mark Fulfilled
                    foreach (var req in matches)
                    {
                        SqlCommand notif = conn.CreateCommand();
                        notif.CommandType = CommandType.Text;
                        notif.CommandText = "INSERT INTO Notifications (UserId, BookRequestId, BookId, Title, Message, Type, CreatedAt) " +
                                            "VALUES (@u, @br, @b, @t, @m, 'BookAdded', GETDATE())";
                        notif.Parameters.AddWithValue("@u", req.UserId);
                        notif.Parameters.AddWithValue("@br", req.RequestId);
                        notif.Parameters.AddWithValue("@b", bookId);
                        notif.Parameters.AddWithValue("@t", "Book ready: " + req.BookTitle);
                        notif.Parameters.AddWithValue("@m", "The book you requested, \"" + req.BookTitle + "\", is ready in our store. You can buy it now.");
                        notif.ExecuteNonQuery();
                        notif.Dispose();

                        SqlCommand upd = conn.CreateCommand();
                        upd.CommandType = CommandType.Text;
                        upd.CommandText = "UPDATE BookRequests SET Status = 'Fulfilled', UpdatedAt = GETDATE() WHERE RequestId = @id";
                        upd.Parameters.AddWithValue("@id", req.RequestId);
                        upd.ExecuteNonQuery();
                        upd.Dispose();

                        notified++;
                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    HttpContext.Current.Response.Write("<script>alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "')</script>");
                }
            }
            return notified;
        }
    }
}
