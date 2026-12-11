namespace ChapterApi.Settings;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "ChapterApi";
    public string Audience { get; set; } = "ChapterApp";
    public int ExpiraEmMinutos { get; set; } = 60;
}
