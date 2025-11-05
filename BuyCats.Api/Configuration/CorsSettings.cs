namespace BuyCats.Api.Configuration;

public class CorsSettings
{
    public string AllowedOrigins { get; set; } = string.Empty;
    
    public string[] GetAllowedOriginsArray()
    {
        return AllowedOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries)
                           .Select(origin => origin.Trim())
                           .ToArray();
    }
}