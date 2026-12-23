using System.Data;
using Microsoft.Data.Sqlite;
using System;
using System.IO;


namespace Clinic
{
    static class Database
    {
        static SqliteConnection Open()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClinicMini");
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, "journal.db");
            var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = file }.ToString());
            connection.Open();
            return connection;
        }

        public static void Create()
        {
            using (var db = Open())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Visits (
                    Id INTEGER PRIMARY KEY,
                    Patient TEXT NOT NULL,
                    Doctor TEXT NOT NULL,
                    VisitDate TEXT NOT NULL,
                    VisitTime TEXT NOT NULL)";
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetVisits()
        {
            using (var db = Open())
            using (var cmd = new SqliteCommand(
                @"SELECT Id, Patient AS Пациент, Doctor AS Врач,
                  strftime('%d.%m.%Y', VisitDate) AS Дата, VisitTime AS Время
                  FROM Visits ORDER BY VisitDate, VisitTime, Id", db))
            {
                var table = new DataTable();
                table.Columns.Add("Id", typeof(long));
                table.Columns.Add("Пациент");
                table.Columns.Add("Врач");
                table.Columns.Add("Дата");
                table.Columns.Add("Время");
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        table.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4]);
                }
                return table;
            }
        }

        public static void Add(string patient, string doctor, string date, string time)
        {
            using (var db = Open())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Visits (Patient, Doctor, VisitDate, VisitTime) VALUES (@p, @d, @date, @time)";
                cmd.Parameters.AddWithValue("@p", patient);
                cmd.Parameters.AddWithValue("@d", doctor);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(int id)
        {
            using (var db = Open())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Visits WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
