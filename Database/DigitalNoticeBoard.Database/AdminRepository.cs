
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace DigitalNoticeBoard.Database
{
    public class AdminAccount
    {
        public int AdminID { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }

    public class AdminRepository
    {
        private readonly DatabaseConnection db =
            new DatabaseConnection();

        private const int Iterations = 600000;

        private byte[] GenerateSalt()
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return salt;
        }

        private byte[] HashPassword(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations,
                HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(64);
            }
        }

        private bool VerifyPassword(
            string password, byte[] salt, byte[] storedHash)
        {
            byte[] newHash = HashPassword(password, salt);

            if (newHash.Length != storedHash.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < newHash.Length; i++)
                difference |= newHash[i] ^ storedHash[i];

            return difference == 0;
        }

        private void ValidateInput(
            string fullName, string username, string password)
        {
            if (!InputValidator.IsValidFullName(fullName))
                throw new ArgumentException("Enter a valid full name.");

            if (!InputValidator.IsValidUsername(username))
                throw new ArgumentException(
                    "Username must be 3-50 characters (letters, numbers, _ or .).");

            if (!InputValidator.IsValidPassword(password))
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");
        }

        // Insert admin with optional SQL transaction
        private void InsertAdmin(
            SqlConnection con,
            string fullName,
            string username,
            string password,
            string role,
            int? createdByAdminID,
            SqlTransaction transaction = null)
        {
            byte[] salt = GenerateSalt();
            byte[] hash = HashPassword(password, salt);

            string query = @"
                INSERT INTO dbo.Admins
                (FullName, Username, PasswordHash, PasswordSalt,
                 Role, IsActive, CreatedAt, CreatedByAdminID)
                VALUES
                (@Name, @Username, @Hash, @Salt,
                 @Role, 1, GETDATE(), @CreatedBy)";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add("@Name",
                    SqlDbType.NVarChar, 100).Value = fullName;

                cmd.Parameters.Add("@Username",
                    SqlDbType.NVarChar, 50).Value = username;

                cmd.Parameters.Add("@Hash",
                    SqlDbType.VarBinary, 64).Value = hash;

                cmd.Parameters.Add("@Salt",
                    SqlDbType.VarBinary, 16).Value = salt;

                cmd.Parameters.Add("@Role",
                    SqlDbType.NVarChar, 20).Value = role;

                cmd.Parameters.Add("@CreatedBy",
                    SqlDbType.Int).Value =
                    (object)createdByAdminID ?? DBNull.Value;

                cmd.ExecuteNonQuery();
            }
        }

        // Create the first SuperAdmin
        public void CreateFirstSuperAdmin(
            string fullName, string username, string password)
        {
            ValidateInput(fullName, username, password);

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string query =
                            "SELECT COUNT(*) FROM dbo.Admins";

                        using (SqlCommand cmd =
                            new SqlCommand(query, con, transaction))
                        {
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new Exception(
                                    "An admin account already exists.");
                        }

                        InsertAdmin(
                            con,
                            fullName,
                            username,
                            password,
                            "SuperAdmin",
                            null,
                            transaction);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Check SuperAdmin authorization
        private bool IsSuperAdmin(SqlConnection con, int adminID)
        {
            string query = @"
                SELECT COUNT(*)
                FROM dbo.Admins
                WHERE AdminID = @ID
                AND Role = 'SuperAdmin'
                AND IsActive = 1";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@ID",
                    SqlDbType.Int).Value = adminID;

                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        // Add another admin
        public void AddAdmin(
            int creatorAdminID,
            string fullName,
            string username,
            string password,
            string role)
        {
            ValidateInput(fullName, username, password);

            if (role != "Admin" && role != "SuperAdmin")
                throw new ArgumentException("Invalid admin role.");

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                if (!IsSuperAdmin(con, creatorAdminID))
                    throw new Exception(
                        "Only an active SuperAdmin can add admins.");

                InsertAdmin(
                    con,
                    fullName,
                    username,
                    password,
                    role,
                    creatorAdminID);
            }
        }

        // Admin login
        public AdminAccount Login(string username, string password)
        {
            if (!InputValidator.IsValidUsername(username) ||
                string.IsNullOrEmpty(password))
                return null;

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT AdminID, FullName, Username,
                           PasswordHash, PasswordSalt, Role, IsActive
                    FROM dbo.Admins
                    WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Username",
                        SqlDbType.NVarChar, 50).Value = username;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        if (!(bool)reader["IsActive"])
                            return null;

                        byte[] hash = (byte[])reader["PasswordHash"];
                        byte[] salt = (byte[])reader["PasswordSalt"];

                        if (!VerifyPassword(password, salt, hash))
                            return null;

                        AdminAccount account = new AdminAccount
                        {
                            AdminID = (int)reader["AdminID"],
                            FullName = reader["FullName"].ToString(),
                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),
                            IsActive = (bool)reader["IsActive"]
                        };

                        reader.Close();

                        string update = @"
                            UPDATE dbo.Admins
                            SET LastLoginAt = GETDATE()
                            WHERE AdminID = @ID";

                        using (SqlCommand updateCmd =
                            new SqlCommand(update, con))
                        {
                            updateCmd.Parameters.Add("@ID",
                                SqlDbType.Int).Value = account.AdminID;

                            updateCmd.ExecuteNonQuery();
                        }

                        return account;
                    }
                }
            }
        }

        // Get all admins
        public DataTable GetAllAdmins(int requestingAdminID)
        {
            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                if (!IsSuperAdmin(con, requestingAdminID))
                    throw new Exception(
                        "Only SuperAdmin can view admin accounts.");

                string query = @"
                    SELECT AdminID, FullName, Username,
                           Role, IsActive, CreatedAt,
                           CreatedByAdminID, LastLoginAt
                    FROM dbo.Admins";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }

        // Update admin
        public void UpdateAdmin(
            int requestingAdminID,
            int targetAdminID,
            string fullName,
            string username,
            string role)
        {
            if (!InputValidator.IsValidFullName(fullName))
                throw new ArgumentException("Enter a valid full name.");

            if (!InputValidator.IsValidUsername(username))
                throw new ArgumentException("Invalid username.");

            if (role != "Admin" && role != "SuperAdmin")
                throw new ArgumentException("Invalid role.");

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                if (!IsSuperAdmin(con, requestingAdminID))
                    throw new Exception("Access denied.");

                string query = @"
                    UPDATE dbo.Admins
                    SET FullName = @Name,
                        Username = @Username,
                        Role = @Role
                    WHERE AdminID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Name",
                        SqlDbType.NVarChar, 100).Value = fullName;

                    cmd.Parameters.Add("@Username",
                        SqlDbType.NVarChar, 50).Value = username;

                    cmd.Parameters.Add("@Role",
                        SqlDbType.NVarChar, 20).Value = role;

                    cmd.Parameters.Add("@ID",
                        SqlDbType.Int).Value = targetAdminID;

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new Exception("Admin not found.");
                }
            }
        }

        // Deactivate admin
        public void DeactivateAdmin(
            int requestingAdminID, int targetAdminID)
        {
            if (requestingAdminID == targetAdminID)
                throw new Exception(
                    "You cannot deactivate your own account.");

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                if (!IsSuperAdmin(con, requestingAdminID))
                    throw new Exception("Access denied.");

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string check = @"
                            SELECT COUNT(*)
                            FROM dbo.Admins
                            WHERE AdminID = @ID
                            AND Role = 'SuperAdmin'
                            AND IsActive = 1";

                        int targetIsSuperAdmin;

                        using (SqlCommand cmd =
                            new SqlCommand(check, con, transaction))
                        {
                            cmd.Parameters.Add("@ID",
                                SqlDbType.Int).Value = targetAdminID;

                            targetIsSuperAdmin =
                                Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        if (targetIsSuperAdmin == 1)
                        {
                            string countQuery = @"
                                SELECT COUNT(*)
                                FROM dbo.Admins
                                WHERE Role = 'SuperAdmin'
                                AND IsActive = 1";

                            using (SqlCommand cmd =
                                new SqlCommand(countQuery, con, transaction))
                            {
                                if (Convert.ToInt32(cmd.ExecuteScalar()) <= 1)
                                    throw new Exception(
                                        "Cannot deactivate the last active SuperAdmin.");
                            }
                        }

                        string update = @"
                            UPDATE dbo.Admins
                            SET IsActive = 0
                            WHERE AdminID = @ID";

                        using (SqlCommand cmd =
                            new SqlCommand(update, con, transaction))
                        {
                            cmd.Parameters.Add("@ID",
                                SqlDbType.Int).Value = targetAdminID;

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("Admin not found.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
