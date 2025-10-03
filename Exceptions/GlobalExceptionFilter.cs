using MediasAPI.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var path = context.HttpContext.Request.Path;
        StandardError error;

        if (context.Exception is NotFoundArgumentException nfEx)
        {
            error = new StandardError(404, nfEx.Message, path);
            context.Result = new ObjectResult(error) { StatusCode = 404 };
        }
        else if (context.Exception is DataIntegrityException diEx)
        {
            error = new StandardError(400, diEx.Message, path);
            context.Result = new ObjectResult(error) { StatusCode = 400 };
        }
        else if (context.Exception is ArgumentException argEx)
        {
            error = new StandardError(400, argEx.Message, path);
            context.Result = new ObjectResult(error) { StatusCode = 400 };
        }
        else if (context.Exception is DivideByZeroException)
        {
            error = new StandardError(500, "Possible division by zero detected", path);
            context.Result = new ObjectResult(error) { StatusCode = 500 };
        }
        else
        {
            error = new StandardError(500, "An unexpected error occurred", path);
            context.Result = new ObjectResult(error) { StatusCode = 500 };
        }

        context.ExceptionHandled = true;
    }
}
