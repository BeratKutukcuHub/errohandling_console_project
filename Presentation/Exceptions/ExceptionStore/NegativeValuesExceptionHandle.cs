using Errorhandling_console.Presentation.Exceptions.Concrete;

namespace Errorhandling_console.Presentation.Exceptions.ExceptionStore;

public class NegativeValuesExceptionHandle : GlobalExceptionHandle
{
    public NegativeValuesExceptionHandle():base(402,
    "You shouldnt give negative values")
    {
        
    }
}