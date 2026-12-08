
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DigitalNoticeBoard.Database
{
    public class Announcement
    {
        public int AnnouncementID { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public int PostedByAdminID { get; set; }
        public DateTime? PostedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class AnnouncementRepository
    {
        private readonly DatabaseConnection db =
            new DatabaseConnection();

        private void ValidateAnnouncement(
            string title, string message)
        {
            if (!InputValidator.IsValidTitle(title))
                throw new ArgumentException(
                    "Title is required and cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message is required.");
        }

        // CREATE
        public int AddAnnouncement(
            string title,
            string message,
            int adminID,
            DateTime? expiryDate)
        {
            ValidateAnnouncement(title, message);

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                string query = @"
                    INSERT INTO dbo.Announcements
                    (Title, Message, PostedByAdminID, PostedAt, ExpiryDate)
                    VALUES
                    (@Title, @Message, @AdminID, GETDATE(), @ExpiryDate);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Title",
                        SqlDbType.NVarChar, 100).Value = title;

                    cmd.Parameters.Add("@Message",
                        SqlDbType.NVarChar, -1).Value = message;

                    cmd.Parameters.Add("@AdminID",
                        SqlDbType.Int).Value = adminID;

                    cmd.Parameters.Add("@ExpiryDate",
                        SqlDbType.DateTime).Value =
                        (object)expiryDate ?? DBNull.Value;

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        // READ ALL
        public DataTable GetAllAnnouncements()
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
                    SELECT A.AnnouncementID, A.Title, A.Message,
                           A.PostedByAdminID, D.FullName AS PostedBy,
                           A.PostedAt, A.ExpiryDate
                    FROM dbo.Announcements A
                    INNER JOIN dbo.Admins D
                    ON A.PostedByAdminID = D.AdminID
                    ORDER BY A.PostedAt DESC";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }

        // READ ONE
        public Announcement GetAnnouncementByID(int id)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM dbo.Announcements
                    WHERE AnnouncementID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID",
                        SqlDbType.Int).Value = id;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new Announcement
                        {
                            AnnouncementID = (int)reader["AnnouncementID"],
                            Title = reader["Title"].ToString(),
                            Message = reader["Message"].ToString(),
                            PostedByAdminID = (int)reader["PostedByAdminID"],

                            PostedAt = reader["PostedAt"] == DBNull.Value
                                ? (DateTime?)null
                                : (DateTime)reader["PostedAt"],

                            ExpiryDate = reader["ExpiryDate"] == DBNull.Value
                                ? (DateTime?)null
                                : (DateTime)reader["ExpiryDate"]
                        };
                    }
                }
            }
        }

        // UPDATE
        public void UpdateAnnouncement(
            int id,
            string title,
            string message,
            DateTime? expiryDate)
        {
            ValidateAnnouncement(title, message);

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                string query = @"
                    UPDATE dbo.Announcements
                    SET Title = @Title,
                        Message = @Message,
                        ExpiryDate = @ExpiryDate
                    WHERE AnnouncementID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Title",
                        SqlDbType.NVarChar, 100).Value = title;

                    cmd.Parameters.Add("@Message",
                        SqlDbType.NVarChar, -1).Value = message;

                    cmd.Parameters.Add("@ExpiryDate",
                        SqlDbType.DateTime).Value =
                        (object)expiryDate ?? DBNull.Value;

                    cmd.Parameters.Add("@ID",
                        SqlDbType.Int).Value = id;

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new Exception("Announcement not found.");
                }
            }
        }

        // DELETE
        public void DeleteAnnouncement(int id)
        {
            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                string query = @"
                    DELETE FROM dbo.Announcements
                    WHERE AnnouncementID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID",
                        SqlDbType.Int).Value = id;

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new Exception("Announcement not found.");
                }
            }
        }

        // COLLECTIONS + LINQ
        public List<Announcement> SearchByTitle(string keyword)
        {
            DataTable table = GetAllAnnouncements();

            List<Announcement> announcements = table.AsEnumerable()
                .Select(row => new Announcement
                {
                    AnnouncementID = row.Field<int>("AnnouncementID"),
                    Title = row.Field<string>("Title"),
                    Message = row.Field<string>("Message"),
                    PostedByAdminID = row.Field<int>("PostedByAdminID"),
                    PostedAt = row.Field<DateTime?>("PostedAt"),
                    ExpiryDate = row.Field<DateTime?>("ExpiryDate")
                })
                .Where(a => a.Title.IndexOf(
                    keyword ?? "",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            return announcements;
        }
    }
}
