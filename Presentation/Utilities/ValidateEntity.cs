using Errorhandling_console.Presentation.Exceptions;
using Errorhandling_console.Presentation.Exceptions.ExceptionStore;

namespace Errorhandling_console.Presentation.Utilities;

public class ValidateEntity
{
    private ValidationConfiguration _config;
    public ValidateEntity(Action<ValidationConfiguration> config)
    {
        _config = new ValidationConfiguration(config);
    }
    public ValidationResult<IEntity> Validator(IEntity entity)
    {
        var valid = GlobalExceptionMiddleware.GlobalExceptionMiddlewareExceptionController(() => Validate(entity));
        return valid;
    }
    private ValidationResult<IEntity> Validate(IEntity entity)
    {
        var errorHandle = new ValidationResult<IEntity>();
        if (entity is null)
            throw new NullReferenceExceptionHandle();

        var controller = string.IsNullOrWhiteSpace(entity.UserName)
            && string.IsNullOrWhiteSpace(entity.UserLastName);
            
            if (controller)
            throw new NullReferenceExceptionHandle();

            var response = entity.UserName.Length <= _config.MaximumLenght &&
                entity.UserLastName.Length >= _config.MinimumLenght;
                
                if (!response)
            throw new LenghtExceptionHandle();
                if (entity.Age <= 18 || entity.Age >= 99)
            throw new AgeBetweenExceptionHandle();
                if (entity.WalletTotal < 0)
            throw new NegativeValuesExceptionHandle();
            
                    errorHandle.isValid = true;
                    errorHandle.Values = entity;
        errorHandle.Fullfilled = $"Name and Surname : {errorHandle.Values.FullName} | Age : {errorHandle.Values.Age} " +
        $"| Total money : {errorHandle.Values.WalletTotal}";
        return errorHandle;
    }
}