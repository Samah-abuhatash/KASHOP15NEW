using KaSHop.BLL.Commmon;
using Microsoft.AspNetCore.Mvc;

namespace KaSHop.pl.Extensions1
{
    public static class ResultExtensions
    {
        public static IActionResult ToErrorResponse<T>(this Result<T> result)
        {
            var body = new { errors = result.Errors };

            if (result.ErrorType == ErrorType.UnAuthorized)
            {
                return new UnauthorizedObjectResult(body); // 401
            }

            if (result.ErrorType == ErrorType.Forbidden)
            {
                return new ObjectResult(body) { StatusCode = 403 };
            }

            if (result.ErrorType == ErrorType.NotFound) // 404
            {
                return new NotFoundObjectResult(body);
            }

            if (result.ErrorType == ErrorType.Conflict)
            {
                return new ConflictObjectResult(body); // 409
            }

            return new BadRequestObjectResult(body); // 400
        }

    }
}
