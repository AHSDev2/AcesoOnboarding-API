using Acesohealth.Core.ApiModels;
using Acesohealth.Core.Common.Constants;
using Acesohealth.Core.Common.Models;
using Acesohealth.Core.Features.DTO;
using Acesohealth.Core.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static Acesohealth.Core.Common.Enums.CommonEnums;

namespace Acesohealth.Core.Features.Commands.User
{
    public class UserLoginCommand : IRequest<JsonModel>
    {
        public LoginViewModel? LoginModel { get; set; }
    }
    public class UserLoginCommandHandler : IRequestHandler<UserLoginCommand, JsonModel>
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private JsonModel response = new JsonModel();
        public UserLoginCommandHandler(IMapper mapper, IConfiguration configuration, IUserRepository userRepository)
        {

            _mapper = mapper;
            _configuration = configuration;
            _userRepository = userRepository;
        }

        /// <summary>
        /// method is use for check login credentials
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        public async Task<JsonModel> Handle(UserLoginCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var PasswordHash = PasswordSHA512CryptoProvider.CreateHash(request.LoginModel.Password);
                var user = await _userRepository.CheckUserLoginCredentialAsync(request.LoginModel.UserName, request.LoginModel.Password);

                var userList = _mapper.Map<Users>(user);

                var validatetoken = new TokenModel();
                if (userList != null)
                {
                    var authClaims = new List<Claim>
                    {
                       new Claim(ClaimTypes.Name, userList.UserName),
                       new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    };
                    var token = GetToken(authClaims);
                    validatetoken.AccessToken = new JwtSecurityTokenHandler().WriteToken(token);
                    validatetoken.Timezone = token.ValidTo.ToString();
                    if (validatetoken.AccessToken != null)
                    {
                        response.access_token = validatetoken.AccessToken;
                        response.data = userList;
                        response.Message = StatusMessage.FetchMessage;
                        response.StatusCode = (int)HttpStatusCodes.OK;
                    }
                    else
                    {
                        response.data = new object();
                        response.Message = StatusMessage.NotFound;
                        response.StatusCode = (int)HttpStatusCodes.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response.data = new object();
                response.Message = StatusMessage.ServerError;
                response.StatusCode = (int)HttpStatusCodes.InternalServerError;
                response.AppError = e.Message;
            }
            return response;
        }

        private JwtSecurityToken GetToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWTSettings:Key"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWTSettings:Authority"],
                audience: _configuration["JWTSettings:Audience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );
            return token;
        }
    }
}
