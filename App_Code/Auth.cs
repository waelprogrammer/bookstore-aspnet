using System;
using System.Web;

namespace BookStore
{
  
    public static class PasswordHasher
    {
        
        private const int WorkFactor = 11;

 
        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password required");

         
            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }


        public static bool Verify(string typedPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(typedPassword))
                return false;

            try
            {

                return BCrypt.Net.BCrypt.Verify(typedPassword, storedHash);
            }
            catch
            {
                return false;
            }
        }
    }


    public static class SessionKeys
    {
        public const string UserId   = "BS_UserId";
        public const string FullName = "BS_FullName";
        public const string Email    = "BS_Email";
        public const string Role     = "BS_Role";
    }



    public static class CurrentUser
    {

        public static bool IsLoggedIn
        {
            get
            {
                HttpContext context = HttpContext.Current;
                if (context == null) return false;
                if (context.Session == null) return false;
                return context.Session[SessionKeys.UserId] != null;
            }
        }


        public static int Id
        {
            get
            {
                HttpContext context = HttpContext.Current;
                if (context == null || context.Session == null) return 0;
                object idInSession = context.Session[SessionKeys.UserId];
                if (idInSession == null) return 0;
                return (int)idInSession;
            }
        }

        public static string FullName
        {
            get
            {
                HttpContext context = HttpContext.Current;
                if (context == null || context.Session == null) return null;
                return context.Session[SessionKeys.FullName] as string;
            }
        }

        public static string Email
        {
            get
            {
                HttpContext context = HttpContext.Current;
                if (context == null || context.Session == null) return null;
                return context.Session[SessionKeys.Email] as string;
            }
        }

        public static string Role
        {
            get
            {
                HttpContext context = HttpContext.Current;
                if (context == null || context.Session == null) return null;
                return context.Session[SessionKeys.Role] as string;
            }
        }


        public static bool InRole(string role)
        {
            return string.Equals(Role, role, StringComparison.OrdinalIgnoreCase);
        }


        public static void SignIn(int userId, string fullName, string email, string role)
        {
            var session = HttpContext.Current.Session;
            session[SessionKeys.UserId]   = userId;
            session[SessionKeys.FullName] = fullName;
            session[SessionKeys.Email]    = email;
            session[SessionKeys.Role]     = role;
        }


        public static void SignOut()
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.Session == null) return;
            context.Session.Clear();
            context.Session.Abandon();
        }
    }
}
