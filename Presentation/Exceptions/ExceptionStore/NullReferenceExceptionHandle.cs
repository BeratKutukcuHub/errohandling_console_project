using Errorhandling_console.Presentation.Exceptions.Concrete;

namespace Errorhandling_console.Presentation.Exceptions.ExceptionStore;

public class NullReferenceExceptionHandle : GlobalExceptionHandle
{
    public const int StatusCode = 400;
    public NullReferenceExceptionHandle() : base(StatusCode,
        "You got null object so you dont without anything null reference object, please.")
    {
    }
}