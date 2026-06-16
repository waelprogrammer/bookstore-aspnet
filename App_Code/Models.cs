using System;

// =========================================================================
// Models.cs — All Data Classes
// -------------------------------------------------------------------------
// Each class here is a "blueprint" for one row in the database (or a
// combination of rows from a JOIN). Pages receive these objects from
// DataAccess and read their properties instead of raw database values.
//
// Two special static classes at the bottom (Roles, OrderStatuses) hold
// string constants so we never have to type "Admin" or "Pending" as a
// raw string — typos would silently cause bugs.
// =========================================================================
namespace BookStore
{
    // Maps to the Roles table (Admin, Customer)
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        // Used by the forgot-password flow to verify account ownership.
        public string SecurityQuestion { get; set; }
        public string SecurityAnswerHash { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int BookCount { get; set; }
    }

    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Reviewer { get; set; }
        public string Publisher { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; }
        public DateTime? PublishDate { get; set; }
        public bool IsFeatured { get; set; }
        public decimal AvgRating { get; set; }
        public int ReviewCount { get; set; }
    }

    public class CartItem
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int StockQuantity { get; set; }

        // Computed property — not stored in the DB; calculated on demand.
        // Pages use item.LineTotal instead of writing item.Price * item.Quantity everywhere.
        public decimal LineTotal { get { return Price * Quantity; } }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }     // Price at the time of the order (not the book's current price)
        public string Title { get; set; }
        public string Author { get; set; }
        public string ImageUrl { get; set; }

        // Same computed property as CartItem — row total without repeating the formula
        public decimal LineTotal { get { return Price * Quantity; } }
    }

    public class Review
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string CustomerName { get; set; }
    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
    }

    public class Supplier
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class StockMovement
    {
        public int MovementId { get; set; }
        public int BookId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public int? SupplierId { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UserId { get; set; }
        public string BookTitle { get; set; }
        public string SupplierName { get; set; }
    }

    public class ActivityLog
    {
        public int LogId { get; set; }
        public int? UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public DateTime CreatedAt { get; set; }

        // What the admin sees in the "Who" column:
        //  - a registered user  -> their account email
        //  - a contact-form guest -> the email they typed (stored in Details
        //    as "Name <email>: message")
        //  - otherwise -> "Guest"
        public string Who
        {
            get
            {
                if (!string.IsNullOrEmpty(Email)) return Email;

                if (Action == "ContactForm" && !string.IsNullOrEmpty(Details))
                {
                    int lt = Details.IndexOf('<');
                    int gt = Details.IndexOf('>');
                    if (lt >= 0 && gt > lt)
                        return Details.Substring(lt + 1, gt - lt - 1);
                }

                return string.IsNullOrEmpty(FullName) ? "Guest" : FullName;
            }
        }
    }

    public class DashboardStats
    {
        public int TotalBooks { get; set; }
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalCategories { get; set; }
        public int LowStockCount { get; set; }
        public int PendingOrders { get; set; }
        public decimal AvgRating { get; set; }
    }

    public class TopBook
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class CategorySales
    {
        public string CategoryName { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class MonthlyRevenue
    {
        public string YearMonth { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class BookRequest
    {
        public int RequestId { get; set; }
        public int UserId { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Publisher { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int? PublishYear { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string AdminNotes { get; set; }
        public string UserFullName { get; set; }
        public string UserEmail { get; set; }
    }

    public class Notification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public int BookRequestId { get; set; }
        public int? BookId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // String constants for role names.
    // Use Roles.Admin instead of the raw string "Admin" so a typo becomes a compile error, not a silent bug.
    public static class Roles
    {
        public const string Admin     = "Admin";
        public const string Customer  = "Customer";
    }

    // String constants for order status values stored in the OrderStatus column.
    // Use OrderStatuses.Paid instead of "Paid" for the same reason as Roles above.
    public static class OrderStatuses
    {
        public const string Pending   = "Pending";
        public const string Paid      = "Paid";
        public const string Shipped   = "Shipped";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
    }
}
