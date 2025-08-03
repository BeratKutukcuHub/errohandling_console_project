namespace Errorhandling_console.Presentation.Utilities;

public class ValidationConfiguration
{
    public int MaximumLenght { get; set; }
    public int MinimumLenght { get; set; }
    public ValidationConfiguration(Action<ValidationConfiguration> _config)
    {
        _config(this);
    }
    public ValidationConfiguration()
    {
        MaximumLenght = ValidationDefaultSchema.MaximumLenght;
        MinimumLenght = ValidationDefaultSchema.MinimumLenght;
    }
}