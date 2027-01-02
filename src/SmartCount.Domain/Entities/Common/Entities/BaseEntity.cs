namespace SmartCount.Domain.Common.Entities;

public abstract class BaseEntity
{
    public int Id { get; private set; }
    public bool IsDeleted { get; private set; } = false;
    public byte[] RowVersion { get; private set; } = new byte[0];

    public void Delete()
    {
        IsDeleted = true;
    }
}
