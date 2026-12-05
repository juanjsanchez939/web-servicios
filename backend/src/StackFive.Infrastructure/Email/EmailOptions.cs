namespace StackFive.Infrastructure.Email;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public bool Enabled { get; init; } = true;
    public string SmtpHost { get; init; } = "localhost";
    public int SmtpPort { get; init; } = 1025;
    public bool UseSsl { get; init; }
    public string? Username { get; init; }
    public string? Password { get; init; }
    public string FromAddress { get; init; } = "no-reply@stack-five.dev";
    public string FromName { get; init; } = "Stack-Five Web";
    public string NotificationRecipient { get; init; } = "hola@stack-five.dev";
}
