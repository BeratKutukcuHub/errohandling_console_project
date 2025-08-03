using Errorhandling_console.Presentation.Exceptions.Contract;

namespace Errorhandling_console.Presentation.Exceptions.Concrete;

public class GlobalExceptionHandle : Exception, IGlobalExceptionHandle
{
    public int StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public GlobalExceptionHandle(int statusCode, string? errorMessage) : base(message: errorMessage)
    {
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
    }
    public GlobalExceptionHandle():this(500,"Something done mistake")
    {}
}