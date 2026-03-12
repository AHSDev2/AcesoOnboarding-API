using Acesohealth.Core.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Acesohealth.Controllers
{
    public class BaseController : Controller
    {
        private ISender? _mediator;
        protected ISender? Mediator => _mediator ??= HttpContext.RequestServices.GetService<ISender>();

        [NonAction]
        public TokenModel GetToken(HttpContext httpContext)
        {
            TokenModel auditLogTokenModel = new TokenModel();
            auditLogTokenModel = CommonMethods.GetTokenDataModel(httpContext);
            return auditLogTokenModel;
        }
    }
}
