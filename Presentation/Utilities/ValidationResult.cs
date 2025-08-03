
namespace Errorhandling_console.Presentation.Utilities;

public class ValidationResult<IEntity>
{
    public IEntity Values { get; set; }
    public bool isValid { get; set; }
    public string Fullfilled { get; set; }
}