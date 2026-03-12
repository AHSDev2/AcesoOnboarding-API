using Acesohealth.Core.Common.Constants;
using Acesohealth.Core.Common.Models;
using Acesohealth.Core.Features.DTO;
using Acesohealth.Core.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using static Acesohealth.Core.Common.Enums.CommonEnums;

namespace Acesohealth.Core.Features.Commands.User
{
    public class CreateUserCommand : RegisterViewModel, IRequest<SQLResponse>
    {
    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, SQLResponse>
    {
        private readonly IMailRepository _mailService;
        private readonly IUserRepository _userRepository;
        private IHostingEnvironment _environment;
        public CreateUserCommandHandler(IMailRepository mailService, IUserRepository userRepository, IHostingEnvironment environment)
        {
            _mailService = mailService;
            _userRepository = userRepository;
            _environment = environment;
        }

        /// <summary>
        /// method is use for create new user.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        public async Task<SQLResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var PasswordHash = PasswordSHA512CryptoProvider.CreateHash(request.Password);

            var result = await _userRepository.CreateUserAsync(request, PasswordHash);
            var sQLResponseDto = new SQLResponse();
            if (result == ((int)DataEnum.EmailAlreadyExist))
            {
                sQLResponseDto.Message = StatusMessage.EmailAlreadyExist;
                sQLResponseDto.StatusCode = (int)HttpStatusCodes.OK;
            }
            else if (result == ((int)DataEnum.UserAlreadyExist))
            {
                sQLResponseDto.Message = StatusMessage.UserNameAlreadyExist;
                sQLResponseDto.StatusCode = (int)HttpStatusCodes.OK;
            }
            else if (result.ToString() == "")
            {
                sQLResponseDto.Message = StatusMessage.ServerError;
                sQLResponseDto.StatusCode = (int)HttpStatusCodes.OK;
            }
            else
            {
                var accountVerifyURL = AppSettingsConstants.AccountActivationLink + result.ToString();
                var webRoot = _environment.WebRootPath;
                var filepath = webRoot + AppSettingsConstants.AccountActivationTemplate;
                StreamReader streamReader = new StreamReader(filepath);
                string MailText = streamReader.ReadToEnd();
                MailText = MailText.Replace("[Name]", request.FirstName + " " + request.LastName);
                MailText = MailText.Replace("[UserName]", request.UserName);
                MailText = MailText.Replace("[Password]", request.Password);
                MailText = MailText.Replace("[Url]", accountVerifyURL);
                var mailRequest = new MailRequest()
                {
                    Body = MailText.ToString(),
                    ToEmail = request.Email,
                    Subject = AppSettingsConstants.AccountActivationSubject
                };
                await _mailService.SendEmailAsync(mailRequest, 0);
                sQLResponseDto.Message = "";
                sQLResponseDto.StatusCode = (int)HttpStatusCodes.OK;

            }
            return sQLResponseDto;
        }

    }
}
