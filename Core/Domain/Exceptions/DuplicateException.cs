namespace Domain.Exceptions;

/// <summary>
/// استثناء البيانات المكررة
/// </summary>
public class DuplicateException : DomainException
{
    public DuplicateException(string entityName, string propertyName, object value) 
        : base($"Entity \"{entityName}\" with {propertyName} \"{value}\" already exists.")
    {
    }
    
    public DuplicateException(string message) : base(message)
    {
    }
}
