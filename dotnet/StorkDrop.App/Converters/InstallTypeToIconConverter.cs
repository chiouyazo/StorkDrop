using System.Globalization;
using System.Windows.Data;
using StorkDrop.Contracts.Models;

namespace StorkDrop.App.Converters;

public sealed class InstallTypeToIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is InstallType type)
        {
            if (type.IsSuite)
                return "\uE8F9";
            if (type.IsBundle)
                return "\uE8B7";
            if (type.IsExecutable)
                return "\uE945";
        }

        return "\uE8F1";
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    ) => throw new NotSupportedException();
}
