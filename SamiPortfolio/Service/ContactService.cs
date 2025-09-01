using SamiPortfolio.Models;
using System.Net;
using System.Net.Mail;

namespace SamiPortfolio.Service
{
    public class ContactService : IContactService
    {
        private readonly string _toEmail = "samiurrehman065@gmail.com";
        private readonly string _fromEmail = "samiurrehman065@gmail.com";
        private readonly string _password = "pedu aguz irdk itih"; // Gmail app password

        public bool SendMessage(ContactMessage message, out string error)
        {

            error = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(message.Website))
                {
                    error = "Spam detected.";
                    return false;
                }

                var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(_fromEmail, _password),
                    EnableSsl = true
                };

                // 1️⃣ Email to YOU
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail, "Portfolio Contact Form"),
                    Subject = $"📩 New Contact Form Submission: {message.Subject}",
                    IsBodyHtml = true, // Switch to HTML for better formatting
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

                mailMessage.To.Add(_toEmail);

                if (!string.IsNullOrEmpty(message.Email))
                {
                    mailMessage.ReplyToList.Add(new MailAddress(message.Email, message.Name));
                }

                client.Send(mailMessage);

                // 2️⃣ Auto-reply to the visitor
                if (!string.IsNullOrEmpty(message.Email))
                {
                    var autoReply = new MailMessage
                    {
                        From = new MailAddress(_fromEmail, "Sami Ur Rehman - Full Stack .NET Developer"),
                        Subject = "✅ Thanks for contacting me!",
                        Body = $@"<html>
                                <body style='font-family: Arial, sans-serif; color: #333; line-height:1.6;'>

                                    <h2 style='color:#6a11cb;'>👋 Hello {message.Name},</h2>

                                    <p>Thank you for reaching out! I’ve received your message and will get back to you as soon as possible.</p>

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
                                    <p style='font-size:12px; color:gray;'>(This is an automated reply, please don’t respond to this email.)</p>

                                </body>
                                </html>",
                        IsBodyHtml = true
                    };

                    autoReply.To.Add(message.Email);


                    client.Send(autoReply);
                }


                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
