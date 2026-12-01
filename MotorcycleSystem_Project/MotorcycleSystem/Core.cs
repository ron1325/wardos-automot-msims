using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace MotorcycleSystem;

public class AppSettings
{
    public string ConnectionString { get; set; } =
        "Server=.\\SQLEXPRESS;Database=MotorcycleDB;Trusted_Connection=True;TrustServerCertificate=True;";
}

public static class AppConfig
{
    private static readonly string FilePath = System.IO.Path.Combine(AppContext.BaseDirectory, "appsettings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath));
                if (s != null && !string.IsNullOrWhiteSpace(s.ConnectionString)) return s;
            }
        }
        catch { }
        return new AppSettings();
    }

    public static void Save(AppSettings s)
    {
        File.WriteAllText(FilePath, JsonSerializer.Serialize(s, new JsonSerializerOptions { WriteIndented = true }));
    }
}

public static class Session
{
    public static int UserID;
    public static string Username;
    public static string FullName;
    public static string Role;
    public static bool IsAdmin { get { return string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase); } }
}

public static class Security
{
    public static string Hash(string text)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(text ?? ""));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class ListItem
{
    public int Id;
    public string Name;
    public ListItem(int id, string name) { Id = id; Name = name; }
    public override string ToString() { return Name; }
}

public interface IPage
{
    void Reload();
}

public static class Db
{
    public static string ConnectionString { get; set; }

    public static SqlConnection Open()
    {
        var con = new SqlConnection(ConnectionString);
        con.Open();
        return con;
    }

    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using (var con = Open())
        using (var cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddRange(ps);
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

    public static int Exec(string sql, params SqlParameter[] ps)
    {
        using (var con = Open())
        using (var cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddRange(ps);
            return cmd.ExecuteNonQuery();
        }
    }

    public static object Scalar(string sql, params SqlParameter[] ps)
    {
        using (var con = Open())
        using (var cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddRange(ps);
            return cmd.ExecuteScalar();
        }
    }

    public static bool IsForeignKeyError(SqlException ex) { return ex.Number == 547; }
    public static bool IsDuplicateError(SqlException ex) { return ex.Number == 2627 || ex.Number == 2601; }

    /// <summary>
    /// Connects to the server and, if MotorcycleDB (or its tables) does not exist yet,
    /// runs the embedded MotorcycleDB_Setup.sql script. Throws if the server cannot be reached.
    /// </summary>
    public static void EnsureDatabase()
    {
        var b = new SqlConnectionStringBuilder(ConnectionString);
        string dbName = string.IsNullOrWhiteSpace(b.InitialCatalog) ? "MotorcycleDB" : b.InitialCatalog;
        b.InitialCatalog = "master";
        b.ConnectTimeout = 8;

        using (var con = new SqlConnection(b.ConnectionString))
        {
            con.Open();

            bool ready = false;
            using (var cmd = new SqlCommand("SELECT DB_ID(@n)", con))
            {
                cmd.Parameters.AddWithValue("@n", dbName);
                object id = cmd.ExecuteScalar();
                if (id != null && id != DBNull.Value)
                {
                    con.ChangeDatabase(dbName);
                    using (var chk = new SqlCommand("SELECT OBJECT_ID('dbo.ORDER_DETAILS', 'U')", con))
                    {
                        object t = chk.ExecuteScalar();
                        ready = t != null && t != DBNull.Value;
                    }
                }
            }
            if (ready) return;

            if (!dbName.Equals("MotorcycleDB", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Database '" + dbName + "' is missing its tables. Run Database\\MotorcycleDB_Setup.sql in SSMS first.");

            string script;
            using (var stream = typeof(Db).Assembly.GetManifestResourceStream("setup.sql"))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                script = reader.ReadToEnd();
            }

            foreach (string batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                using (var run = new SqlCommand(batch, con))
                {
                    run.CommandTimeout = 120;
                    run.ExecuteNonQuery();
                }
            }
        }
    }
}
