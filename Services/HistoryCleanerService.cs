using Microsoft.Data.Sqlite;

namespace ChromeHistoryCleaner.Services;

public class HistoryCleanerService
{
    // Chrome timestamps are microseconds since 1601-01-01 00:00:00 UTC
    private static long ToChromeMicroseconds(DateTime dt)
    {
        var epoch = new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (long)(dt.ToUniversalTime() - epoch).TotalMicroseconds;
    }

    public CleanResult Clean(string profilePath, int keepDays = 2)
    {
        var historyPath = System.IO.Path.Combine(profilePath, "History");
        if (!File.Exists(historyPath))
            return new CleanResult(0, 0);

        var cutoff = ToChromeMicroseconds(DateTime.UtcNow.AddDays(-keepDays));
        var connectionString = $"Data Source={historyPath}";

        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        int visitsDeleted;
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM visits WHERE visit_time < @cutoff";
            cmd.Parameters.AddWithValue("@cutoff", cutoff);
            visitsDeleted = cmd.ExecuteNonQuery();
        }

        int urlsDeleted;
        using (var cmd = conn.CreateCommand())
        {
            // Remove URLs older than cutoff that have no remaining visits
            cmd.CommandText = @"
                DELETE FROM urls
                WHERE last_visit_time < @cutoff
                  AND id NOT IN (SELECT DISTINCT url FROM visits)";
            cmd.Parameters.AddWithValue("@cutoff", cutoff);
            urlsDeleted = cmd.ExecuteNonQuery();
        }

        return new CleanResult(urlsDeleted, visitsDeleted);
    }
}

public record CleanResult(int UrlsDeleted, int VisitsDeleted);
