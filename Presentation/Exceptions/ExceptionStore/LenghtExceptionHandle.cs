using Errorhandling_console.Presentation.Exceptions.Concrete;

namespace Errorhandling_console.Presentation.Exceptions.ExceptionStore;

public class LenghtExceptionHandle : GlobalExceptionHandle
{
    public const int StatusCode = 401; 
    public LenghtExceptionHandle() : base(StatusCode,
        "You should be careful max and min values, you didnt get right values"
    )
    {
    }
}
