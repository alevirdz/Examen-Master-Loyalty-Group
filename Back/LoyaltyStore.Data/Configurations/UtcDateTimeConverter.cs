using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LoyaltyStore.Data.Configurations;

public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(dateTime => dateTime, dateTime => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc))
    {
    }
}
