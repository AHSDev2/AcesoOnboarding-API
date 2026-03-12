using Microsoft.Extensions.Configuration;

namespace Acesohealth.Core.Common.Constants
{
    public static class AppSettingsConstants
    {
        private static IConfiguration _configuration;

        static AppSettingsConstants() { }
        public static void SetConfiguration(IConfiguration configuration) => _configuration = configuration;
        // public static string DefaultConnection => _configuration["ConnectionStrings:AppConnectionString"];
        public static string CrytoSecretKey => _configuration["CrytoSecretKey"];
        public static string CrytoInitializationVector => _configuration["CrytoInitializationVector"];
        public static string Mail => _configuration["MailSettings:Mail"];
        public static string Host => _configuration["MailSettings:Host"];
        public static string Port => _configuration["MailSettings:Port"];
        public static string Password => _configuration["MailSettings:Password"];
        public static string AccountActivationLink => _configuration["UrlLink:AccountActivationLink"];
        public static string AccountActivationSubject => _configuration["MailSettings:SubjectAccountActivation"];
        public static string AccountResetPasswordLink => _configuration["UrlLink:ResetPasswordLink"];
        public static string AccountResetPasswordSubject => _configuration["MailSettings:SubjectRestPassword"];
        public static string AccountActivationTemplate => _configuration["UrlLink:AccountActivationTemplatePath"];
        public static string PasswordResetTemplatePath => _configuration["UrlLink:PasswordResetTemplatePath"];
        public static string PaymentConfirmationSubject => _configuration["MailSettings:SubjectConfirmPayment"];
        public static string PaymentConfirmationTemplate => _configuration["UrlLink:PaymentConfirmationTemplatePath"];
        public static string LogoPath => _configuration["UrlLink:LogoPath"];
        public static string TickPath => _configuration["UrlLink:TickPath"];
        public static string StripeSecretKey => _configuration["Stripe:SecretKey"];
        public static string StripePublishableKey => _configuration["Stripe:PublishableKey"];
        public static string AccountInviteLink => _configuration["UrlLink:AccountActivationLink"];
        public static string AccountInviteTemplate => _configuration["UrlLink:AccountInviteTemplate"];
        public static string AccountInviteSubject => _configuration["MailSettings:SubjectInviteActivation"];
        public static string ShiftInviteTemplate => _configuration["UrlLink:ShiftInviteTemplate"];
        public static string ShiftInviteSubject => _configuration["MailSettings:SubjectShiftInvite"];
    }
}
