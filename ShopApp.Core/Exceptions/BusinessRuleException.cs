namespace ShopApp.Core.Exceptions;

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}