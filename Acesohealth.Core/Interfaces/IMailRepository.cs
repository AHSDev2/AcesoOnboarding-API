using Acesohealth.Core.Common.Models;

namespace Acesohealth.Core.Interfaces
{
    public interface IMailRepository
    {
        Task SendEmailAsync(MailRequest mailRequest, int Image2);
    }
}
