using Acesohealth.Core.Common.Constants;
using Acesohealth.Core.Common.Models;
using Acesohealth.Core.Interfaces;
using Acesohealth.Infrastructure.Extensions.Attributes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net.Mime;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
using MailKit.Security;

namespace Acesohealth.Infrastructure.Implementation.Services
{
    [ScopedService]
    public class MailService : IMailRepository
    {
        private readonly MailSettings _mailSettings;
        private readonly IConfiguration _configuration;
        private IHostingEnvironment _environment;
        public MailService(IOptions<MailSettings> mailSettings, IConfiguration configuration, IHostingEnvironment environment)
        {
            _configuration = configuration;
            _mailSettings = mailSettings.Value;
            _environment = environment;
        }

        public async Task SendEmailAsync(MailRequest mailRequest, int RequiredImage2)
        {
            try
            {
                var email = new MailMessage();

                email.Sender = (MailAddress?)MailboxAddress.Parse(_mailSettings.Mail);

                email.To.Add((MailAddress)MailboxAddress.Parse(mailRequest.ToEmail));

                email.Subject = mailRequest.Subject;

                email.Body = mailRequest.Body;

                email.IsBodyHtml = true;

                //--Added Logo in Html Page--------
                AlternateView alternativeView = AlternateView.CreateAlternateViewFromString(email.Body.ToString(), null, MediaTypeNames.Text.Html);
                var path = _environment.WebRootPath + AppSettingsConstants.LogoPath;
                LinkedResource iconResource = new LinkedResource(path, MediaTypeNames.Image.Jpeg);
                var path1 = _environment.WebRootPath + AppSettingsConstants.TickPath;
                LinkedResource iconResource1 = new LinkedResource(path1, MediaTypeNames.Image.Jpeg);
                iconResource.ContentId = "Logo";
                alternativeView.LinkedResources.Add(iconResource);
                if (RequiredImage2 > 0)
                {
                    iconResource1.ContentId = "Tick";
                    alternativeView.LinkedResources.Add(iconResource1);
                }

                email.AlternateViews.Add(alternativeView);

                using (var smtp = new SmtpClient())
                {
                    smtp.CheckCertificateRevocation = false;
                    smtp.Connect(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
                    smtp.Authenticate(_mailSettings.Mail, _mailSettings.Password);
                    await smtp.SendAsync((MimeMessage)email);
                    smtp.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                var str = ex.Message;
            }
        }
    }
}
