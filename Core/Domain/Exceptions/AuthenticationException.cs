namespace Domain.Exceptions;

/// <summary>
/// استثناء تسجيل الدخول الفاشل
/// </summary>
public class AuthenticationException : DomainException
{
    public AuthenticationException() 
        : base("Invalid email or password.")
    {
    }
    
    public AuthenticationException(string message) : base(message)
    {
    }
}
