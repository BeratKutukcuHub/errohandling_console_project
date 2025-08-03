namespace Errorhandling_console.Presentation.Exceptions.Contract;

public interface IGlobalExceptionHandle
{
    int StatusCode { get; set; }
    string? ErrorMessage { get; set; }
}