namespace ShopApp.Core.Exceptions;

public class InvalidInputException : AppException
{
    public InvalidInputException(string message) : base(message)
    {
    }
}