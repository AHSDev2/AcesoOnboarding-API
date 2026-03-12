using Acesohealth.Core.Common.Models;
using Acesohealth.Core.Features.Commands.User;
using Acesohealth.Core.Features.Queries.User;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Acesohealth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : BaseController
    {
        //private readonly IHubContext<NotificationHub> _notificationHub;
        private JsonModel response = new JsonModel();
        private readonly IConfiguration _configuration;
        private readonly IMediator _mediator;
        //private readonly IUploadImages _uploadImages;

        public UserProfileController(IConfiguration configuration, IMediator mediator)
        {
            _configuration = configuration;
            _mediator = mediator;
            //_uploadImages = uploadImages;
            //_notificationHub = notificationHub;
        }
        /// <summary>
        /// method is use for user registration.
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] CreateUserCommand request)
        {
            var result = await _mediator.Send(request);
            // await _notificationHub.Clients.All.SendAsync("NewNotificationRecieved", result);
            return Ok(result);
        }



        /// <summary>
        /// method is use for usertype list.
        /// </summary>
        [HttpGet]
        [Route("get/usertype")]
        public async Task<IActionResult> GetUserTypeAsync()
        {
            var result = await _mediator.Send(new GetUserTypeQuery { });
            return Ok(result);
        }
    }
}
