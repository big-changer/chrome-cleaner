using System.Diagnostics;

namespace ChromeHistoryCleaner.Services;

public class ChromeProfileService
{
    public string GetUserDataPath(string username) =>
        $@"C:\Users\{username}\AppData\Local\Google\Chrome\User Data";

    public List<ChromeProfile> GetProfiles(string username)
    {
        var userDataPath = GetUserDataPath(username);
        var profiles = new List<ChromeProfile>();

        if (!Directory.Exists(userDataPath))
            return profiles;

        foreach (var dir in Directory.GetDirectories(userDataPath))
        {
            var name = Path.GetFileName(dir);
            if ((name == "Default" || name.StartsWith("Profile"))
                && File.Exists(Path.Combine(dir, "History")))
            {
                profiles.Add(new ChromeProfile(name, dir));
            }
        }

        return profiles;
    }

    public bool IsChromeRunning() =>
        Process.GetProcessesByName("chrome").Length > 0;
}

public record ChromeProfile(string Name, string Path);
