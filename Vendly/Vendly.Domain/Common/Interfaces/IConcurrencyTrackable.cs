namespace Vendly.Domain.Common.Interfaces;

public interface IConcurrencyTrackable
{
    byte[] RowVersion { get; set; }
}
