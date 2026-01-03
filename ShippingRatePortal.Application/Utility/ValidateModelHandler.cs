using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ShippingRatePortal.Application.Utility
{
    public class ValidateModelHandler : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            {
                if (!context.ModelState.IsValid)
                {
                    var errors = context.ModelState
                        .Where(entry => entry.Value.Errors.Any())
                        .Select(
                            kvp => kvp.Key + ": " + string.Join(",", kvp.Value.Errors.Select(e => e.ErrorMessage))
                        );

                    //var response = new
                    //{
                    //    Message = "Validation failed",
                    //    Errors = errors
                    //};

                    context.Result = new BadRequestObjectResult(string.Join('\n', errors));
                }

                //base.OnActionExecuting(context);
            }

        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
           
        }
    }
}
