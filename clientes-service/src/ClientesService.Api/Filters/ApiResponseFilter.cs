using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClientesService.Api.Filters;

public class ApiResponseFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult obj && obj.StatusCode < 400)
        {
            obj.Value = new { status = obj.StatusCode ?? 200, data = obj.Value };
            return;
        }

        if (context.Result is NotFoundResult)
        {
            context.Result = new ObjectResult(new
            {
                status = 404,
                error = "Not found",
                message = "Resource not found"
            })
            { StatusCode = 404 };
        }
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
