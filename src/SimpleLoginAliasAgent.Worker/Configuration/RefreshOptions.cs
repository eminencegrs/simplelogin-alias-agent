namespace SimpleLoginAliasAgent.Worker.Configuration;

public sealed class RefreshOptions
{
    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(1);
}
