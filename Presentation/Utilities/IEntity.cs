namespace Errorhandling_console.Presentation.Utilities;

public interface IEntity
{
    public string UserName { get; set; }
    public string UserLastName { get; set; }
    public int Age { get; set; }
    public int WalletTotal { get; set; }
    public string FullName { get => $"{UserName} {UserLastName}"; }
}