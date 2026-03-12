using Acesohealth.Core.Common.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;

namespace Acesohealth.Core.Common.Models
{
    public class CommonMethods//: ICommonMethods
    {
        public static TokenModel GetTokenDataModel(HttpContext request)
        {
            TokenModel token = new TokenModel();

            token = new TokenModel() { UserID = 1, Timezone = "India Standard Time", IPAddress = "172.24.0.58", LocationID = 1, RoleID = 1, DomainName = ConnectionEnum.Host, Request = request, OffSet = 330 };

            return token;
        }

        public static string GetHashValue(string plainText)
        {
            byte[] HashValue;
            byte[] salt = Encoding.UTF8.GetBytes("#_@hc@_!product!@SDM!");
            byte[] MessageBytes = Encoding.UTF8.GetBytes(plainText);
            MessageBytes = MessageBytes.Concat(salt).ToArray();
            HashValue = SHA256.Create().ComputeHash(MessageBytes);
            return Convert.ToBase64String(HashValue);
        }

        /// <summary>
        /// get user data from token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static dynamic GetDataFromToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                return handler.ReadToken(token);
            }
            catch (Exception)
            {
                return null;
            }

        }

        public static string GetRefreshToken(dynamic encryptData)
        {
            JwtIssuerOptions _jwtOptions = new JwtIssuerOptions();
            //create claim for login user
            var claims = encryptData.Claims;

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("@#$jwtsigningkey123DER"));

            // Create the JWT security token and encode it.
            var jwt = new JwtSecurityToken(
                issuer: "https://localhost:7237",
                audience: "https://localhost:7237",
                claims: claims,
                notBefore: _jwtOptions.NotBefore,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)


                );

            //add login user's role in token
            //jwt.Payload["roles"] = encryptData.Claims[15].Value; //array of user roles

            //token.LocationID = defaultLocation;
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

            return encodedJwt;
        }
    }
}
