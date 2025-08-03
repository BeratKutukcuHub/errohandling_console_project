using Errorhandling_console.Presentation.Exceptions.Concrete;

namespace Errorhandling_console.Presentation.Exceptions;

public static class GlobalExceptionMiddleware
{
    public static T GlobalExceptionMiddlewareExceptionController<T>(Func<T> method)
    {
        try
        {
            return method();
        }
        catch (Exception ex)
        {
            if (ex is GlobalExceptionHandle globalEx)
            {
                Console.WriteLine($"{DateTime.Now} | {globalEx.ErrorMessage} | Status Code : {globalEx.StatusCode}");
            }
            else
                Console.WriteLine($"{DateTime.Now} | {ex.Message} | Status Code : {500}");

            return default;
        }
    }
}