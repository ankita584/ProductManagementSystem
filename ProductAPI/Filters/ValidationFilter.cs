using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProductAPI.Filters
{
    public class ValidationFilter : IActionFilter
    {
        public void OnActionExecuting(
            ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                context.Result = new BadRequestObjectResult(
                    new
                    {
                        Success = false,
                        Message = "Validation Failed",
                        Errors = context.ModelState
                    });
            }
        }

        public void OnActionExecuted(
            ActionExecutedContext context)
        {
        }
    }
}
