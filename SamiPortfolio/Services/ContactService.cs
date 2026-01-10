using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using SamiPortfolio.Configuration;
using SamiPortfolio.Models;
using SamiPortfolio.Services.Interfaces;

namespace SamiPortfolio.Services;

public class ContactService : IContactService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<ContactService> _logger;

    public ContactService(IOptions<EmailSettings> settings, ILogger<ContactService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<(bool Success, string Message)> SendMessageAsync(ContactMessage message)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(message.Website))
            {
                _logger.LogWarning("Spam detected from {Email}", message.Email);
                return (false, "Spam detected.");
            }

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.FromEmail, _settings.AppPassword),
                EnableSsl = _settings.EnableSsl
            };

            // Send notification to you
            var notificationEmail = BuildNotificationEmail(message);
            await client.SendMailAsync(notificationEmail);
            _logger.LogInformation("Contact notification sent for {Subject}", message.Subject);

            // Auto-reply to visitor
            if (!string.IsNullOrEmpty(message.Email))
            {
                var autoReplyEmail = BuildAutoReplyEmail(message);
                await client.SendMailAsync(autoReplyEmail);
                _logger.LogInformation("Auto-reply sent to {Email}", message.Email);
            }

            return (true, "Message sent successfully!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact email from {Email}", message.Email);
            return (false, "Failed to send message. Please try again later.");
        }
    }

    private MailMessage BuildNotificationEmail(ContactMessage message)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, "Portfolio Contact Form"),
            Subject = $"📩 New Contact Form Submission: {message.Subject}",
            IsBodyHtml = true
        };

        mailMessage.Body = $@"<html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <h2 style='color: #4CAF50;'>New Contact Form Submission</h2>
                <p><strong>Name:</strong> {message.Name}</p>
                <p><strong>Email:</strong> {message.Email}</p>
                <p><strong>Subject:</strong> {message.Subject}</p>
                <hr style='border:1px solid #eee;' />
                <p><strong>Message:</strong></p>
                <p style='padding:10px; background-color:#f9f9f9; border-left:4px solid #4CAF50;'>{message.Message}</p>
                <footer style='margin-top:20px; font-size:0.9em; color:#777;'>
                    Sent from your Portfolio Website
                </footer>
            </body>
        </html>";

        mailMessage.To.Add(_settings.ToEmail);

        if (!string.IsNullOrEmpty(message.Email))
        {
            mailMessage.ReplyToList.Add(new MailAddress(message.Email, message.Name));
        }

        return mailMessage;
    }

    private MailMessage BuildAutoReplyEmail(ContactMessage message)
    {
        var autoReply = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, "Sami Ur Rehman - Full Stack .NET Developer"),
            Subject = "✅ Thanks for contacting me!",
            IsBodyHtml = true
        };

        autoReply.Body = $@"<html>
            <body style='font-family: Arial, sans-serif; color: #333; line-height:1.6;'>
                <h2 style='color:#6a11cb;'>👋 Hello {message.Name},</h2>

                <p>Thank you for reaching out! I've received your message and will get back to you as soon as possible.</p>

                <p>⚡ <b>About Me:</b></p>
                <ul style='list-style-type:none; padding-left:0;'>
                    <li>🎓 Computer Science Student | 💻 Full Stack .NET Developer with 1 year experience</li>
                    <li>🌱 Passionate about learning, building scalable projects, and solving real-world problems</li>
                    <li>🛠️ Experienced in Web & Desktop Applications, API Development, Database Integration</li>
                    <li>🚀 Projects: Management Systems, Learning Platforms, Event Apps, and more</li>
                    <li>💡 Always writing clean, user-focused, maintainable code</li>
                </ul>

                <p>⏳ I usually respond quickly, but if your request is urgent, feel free to connect with me directly on 
                    <a href='https://www.linkedin.com/in/samiurrehman065/' target='_blank' style='color:#0077b5; text-decoration:none;'>LinkedIn</a>.
                </p>

                <p>Best regards,<br/>
                   <b>Sami Ur Rehman</b></p>

                <hr style='border:1px solid #eee;' />
                <p style='font-size:12px; color:gray;'>(This is an automated reply, please don't respond to this email.)</p>
            </body>
        </html>";

        autoReply.To.Add(message.Email);

        return autoReply;
    }
}