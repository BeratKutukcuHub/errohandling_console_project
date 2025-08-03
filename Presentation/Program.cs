
using Errorhandling_console.Presentation.Entities;
using Errorhandling_console.Presentation.Utilities;

var config = new ValidateEntity(opt =>
{
    opt.MaximumLenght = 20;
    opt.MinimumLenght = 5;
}).Validator(new User
{
    UserName = "Berat",
    UserLastName = "Kutukcu",
    Age = 24,
    WalletTotal = 20000
});

if (config.isValid)
    Console.WriteLine(config.Fullfilled);
    