using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JobAutopilot.Infrastructure.Persistence;

internal sealed class DateTimeOffsetToUtcTicksConverter() : ValueConverter<DateTimeOffset, long>(
    v => v.UtcTicks,
    v => new DateTimeOffset(v, TimeSpan.Zero));
