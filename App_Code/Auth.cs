using System;
using System.Security.Cryptography;
using System.Web;

namespace BookStore
{
    // =========================================================================
    // PasswordHasher
    // -------------------------------------------------------------------------
    // We never store the user's real password in the database.
    // Instead we store a "hash" - a one-way scrambled version of the password.
    //
    // How it works:
    //   1) Generate 16 random bytes called a "salt".
    //   2) Mix the password + salt through PBKDF2-SHA256, 100,000 times.
    //      The result is a 32-byte key.
    //   3) Save in the DB as text: "100000.<base64 salt>.<base64 key>".
    //
    // To VERIFY a login:
    //   1) Read the stored text. Split it by '.' to get iterations, salt, key.
    //   2) Re-run PBKDF2 on the typed password with the SAME salt + iterations.
    //   3) Compare the two keys byte-by-byte. If equal -> password is correct.
    //
    // Why PBKDF2 and not plain SHA-256?
    //   PBKDF2 runs the hash 100,000 times. This is fast for one login (a few ms)
    //   but very slow if an attacker tries to guess millions of passwords.
    // =========================================================================
    public static class PasswordHasher
    {
        private const int SaltSize   = 16;       // 16 bytes of randomness
        private const int KeySize    = 32;       // produce a 32-byte hash
        private const int Iterations = 100000;   // 100k rounds = harder to brute-force

        // ---------- Hash a new password (used when a user registers) ----------
        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password required");

            // Step 1 - make random salt bytes
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Step 2 - run PBKDF2 (slow hash) to get the key bytes
            byte[] key;
            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                key = pbkdf2.GetBytes(KeySize);
            }

            // Step 3 - turn salt + key into base64 text and join with dots
            string saltText = Convert.ToBase64String(salt);
            string keyText  = Convert.ToBase64String(key);
            return Iterations + "." + saltText + "." + keyText;
        }

        // ---------- Check a typed password against the stored hash ----------
        public static bool Verify(string typedPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(typedPassword))
                return false;

            // Stored format = "iterations.salt.key"
            string[] parts = storedHash.Split('.');
            if (parts.Length != 3) return false;

            // Parse the three pieces back out
            int iterations;
            if (!int.TryParse(parts[0], out iterations)) return false;

            byte[] salt;
            byte[] storedKey;
            try
            {
                salt      = Convert.FromBase64String(parts[1]);
                storedKey = Convert.FromBase64String(parts[2]);
            }
            catch
            {
                return false; // malformed text in DB
            }

            // Re-hash the typed password with the SAME salt + iterations
            byte[] typedKey;
            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(typedPassword, salt, iterations, HashAlgorithmName.SHA256))
            {
                typedKey = pbkdf2.GetBytes(storedKey.Length);
            }

            // Compare every byte. Using XOR avoids leaking timing info to attackers.
            int diff = 0;
            for (int i = 0; i < storedKey.Length; i++)
            {
                diff |= typedKey[i] ^ storedKey[i];
            }
            return diff == 0;
        }

        // ---------------------------------------------------------------------
        // SIMPLER ALTERNATIVE (less secure - kept here only for learning).
        //
        // If you ever want a very basic hash for demos, you could replace the
        // PBKDF2 calls above with plain SHA-256. DO NOT use this in production:
        //
        // public static string SimpleHash(string password)
        // {
        //     using (SHA256 sha = SHA256.Create())
        //     {
        //         byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        //         return Convert.ToBase64String(bytes);
        //     }
        // }
        //
        // public static bool SimpleVerify(string typed, string stored)
        // {
        //     return SimpleHash(typed) == stored;
        // }
        // ---------------------------------------------------------------------
    }


    // =========================================================================
    // SessionKeys
    // -------------------------------------------------------------------------
    // These are just constant strings we use as keys into Session[...]
    // so we don't accidentally type "BS_UserId" wrong somewhere.
    // =========================================================================
    public static class SessionKeys
    {
        public const string UserId   = "BS_UserId";
        public const string FullName = "BS_FullName";
        public const string Email    = "BS_Email";
        public const string Role     = "BS_Role";
    }


    // =========================================================================
    // CurrentUser
    // -------------------------------------------------------------------------
    // A friendly wrapper around the Session object so the rest of the code
    // can just write CurrentUser.IsLoggedIn / CurrentUser.Id / CurrentUser.Role
    // without poking into HttpContext.Current.Session directly.
    // =========================================================================
    public static class CurrentUser
    {
        // True if the user has logged in (we saved their UserId in Session).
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

        // The logged-in user's primary key. Returns 0 if not logged in.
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

        // Helper: is the user in a specific role? e.g. CurrentUser.InRole("Admin")
        public static bool InRole(string role)
        {
            return string.Equals(Role, role, StringComparison.OrdinalIgnoreCase);
        }

        // Save the user's info into Session after a successful login.
        public static void SignIn(int userId, string fullName, string email, string role)
        {
            var session = HttpContext.Current.Session;
            session[SessionKeys.UserId]   = userId;
            session[SessionKeys.FullName] = fullName;
            session[SessionKeys.Email]    = email;
            session[SessionKeys.Role]     = role;
        }

        // Clear everything in Session and abandon it. Used on logout.
        public static void SignOut()
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.Session == null) return;
            context.Session.Clear();
            context.Session.Abandon();
        }
    }
}
