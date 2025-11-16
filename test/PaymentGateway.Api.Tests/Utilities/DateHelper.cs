namespace PaymentGateway.Api.Tests.Utilities;

internal static class DateHelper
{
    internal static (int month, int year) GetValidDateInPast(int yearOffset, int monthOffset)
    {
        var now = DateTime.UtcNow;
        var year = now.Year + yearOffset;
        var month = now.Month + monthOffset;

        while (month < 1)
        {
            month += 12;
            year -= 1;
        }

        while (month > 12)
        {
            month -= 12;
            year += 1;
        }

        return (month, year);
    }
}
