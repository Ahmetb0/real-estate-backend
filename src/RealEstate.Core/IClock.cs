namespace RealEstate.Core;

public interface IClock
{
    DateTime UtcNow { get; }
}