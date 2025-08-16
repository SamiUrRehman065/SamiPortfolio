using SamiPortfolio.Models;

namespace SamiPortfolio.Service
{
    public interface IContactService
    {
        bool SendMessage(ContactMessage message, out string error);
    }
}
