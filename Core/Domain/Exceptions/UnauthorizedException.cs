namespace Domain.Exceptions;

/// <summary>
/// استثناء عدم السماح بالوصول
/// </summary>
public class UnauthorizedException : DomainException
{
    public UnauthorizedException() 
        : base("You are not authorized to access this resource.")
    {
    }
    
    public UnauthorizedException(string message) : base(message)
    {
    }
}
