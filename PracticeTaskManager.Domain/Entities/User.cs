using PracticeTaskManager.Domain.Common;
using PracticeTaskManager.Domain.Validation;

namespace PracticeTaskManager.Domain.Entities;

public sealed class User : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;

    private User() { } // для EF

    public User(string name)
    {
        SetName(name);
    }

    public void SetName(string name)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length < 3 || name.Length > 50)
            throw new DomainValidationException("User.Name должен быть от 3 до 50 символов.");

        Name = name;
    }
}