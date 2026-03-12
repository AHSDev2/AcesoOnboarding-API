using Acesohealth.Core.Common.Models;
using Acesohealth.Core.Interfaces;
using MediatR;

namespace Acesohealth.Core.Features.Queries.User
{
    public class GetUserTypeQuery : IRequest<JsonModel>
    {
    }
    public class GetUserTypeQueryHandler : IRequestHandler<GetUserTypeQuery, JsonModel>
    {
        private readonly IUserRepository _userRepository;
        private JsonModel response = new JsonModel();
        public GetUserTypeQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// method is use to get user type.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        public async Task<JsonModel> Handle(GetUserTypeQuery request, CancellationToken cancellationToken)
        {
            response.data = await _userRepository.GetUserTypeAsync();
            return response;
        }
    }
}
