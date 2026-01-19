using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FODWA.api.Converters;

/// <summary>
/// JsonConverter لـ DateOnly
/// يدعم صيغ: yyyy-MM-dd, d-M-yyyy, dd-MM-yyyy, dd/MM/yyyy
/// </summary>
public class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private readonly string[] _formats = new[]
    {
        "yyyy-MM-dd",
        "d-M-yyyy",
        "dd-MM-yyyy",
        "dd/MM/yyyy",
        "d/M/yyyy",
        "yyyy/MM/dd"
    };

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        
        if (string.IsNullOrEmpty(value))
        {
            return default;
        }

        // محاولة تحليل التاريخ بعدة صيغ
        if (DateOnly.TryParseExact(value, _formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        // محاولة تحليل كـ DateTime ثم تحويله
        if (DateTime.TryParse(value, out var dateTime))
        {
            return DateOnly.FromDateTime(dateTime);
        }

        throw new JsonException($"Unable to convert \"{value}\" to DateOnly.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("yyyy-MM-dd"));
    }
}

/// <summary>
/// JsonConverter لـ DateOnly? (Nullable)
/// </summary>
public class NullableDateOnlyJsonConverter : JsonConverter<DateOnly?>
{
    private readonly DateOnlyJsonConverter _converter = new();

    public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        return _converter.Read(ref reader, typeof(DateOnly), options);
    }

    public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            _converter.Write(writer, value.Value, options);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
