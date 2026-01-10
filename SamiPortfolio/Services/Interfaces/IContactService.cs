using SamiPortfolio.Models;

namespace SamiPortfolio.Services.Interfaces;

public interface IContactService
{
    Task<(bool Success, string Message)> SendMessageAsync(ContactMessage message);
}