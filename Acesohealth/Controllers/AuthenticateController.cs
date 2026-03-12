using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Acesohealth.Core.ApiModels;
using Acesohealth.Core.Features.Commands.User;

namespace Acesohealth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IMediator _mediator;

        public AuthenticateController(IConfiguration configuration, IMediator mediator)
        {
            _configuration = configuration;
            _mediator = mediator;
        }

        /// <summary>
        /// method is use for user login.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>JWT Token</returns>
        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAsync([FromBody] LoginViewModel model)
        {
            var result = await _mediator.Send(new UserLoginCommand
            {
                LoginModel = model.Adapt<LoginViewModel>()
            });
            return Ok(result);
        }

        /// <summary>
        /// method is use for user activation.
        /// </summary>
        /// <param name="userId"></param>
        /// [HttpPost]
        //[Route("activate/account")]
        //public async Task<IActionResult> ActivateAccountAsync(int userId)
        //{
        //    var result = await _mediator.Send(new ActivateUserCommand
        //    {
        //        UserId = userId
        //    });
        //    return Ok(result);
        //}
    }
}
