namespace Domain.Exceptions;

/// <summary>
/// استثناء عدم العثور على الكيان
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key) 
        : base($"Entity \"{entityName}\" ({key}) was not found.")
    {
    }
    
    public NotFoundException(string message) : base(message)
    {
    }
}
