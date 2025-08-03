using Errorhandling_console.Presentation.Utilities;

namespace Errorhandling_console.Presentation.Entities;

public class User : IEntity
{
    public string UserName { get; set; }
    public string UserLastName { get; set; }
    public int Age { get; set; }
    public int WalletTotal { get; set; }
}
