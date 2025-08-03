using Errorhandling_console.Presentation.Exceptions.Concrete;

namespace Errorhandling_console.Presentation.Exceptions.ExceptionStore;

public class AgeBetweenExceptionHandle : GlobalExceptionHandle
{
    public AgeBetweenExceptionHandle() : base(
        404,"You should give positive and 18 to 99 values"
    )
    {
        
    }
}