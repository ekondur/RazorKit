using Newtonsoft.Json;
using System;

namespace RazorKit.ChartJs.Converters
{
    internal class NoQuotesStringConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(string);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            // Callbacks are trusted JavaScript expressions, never ordinary chart data.
            var expression = (string)value;
            if (expression.IndexOf("</script", StringComparison.OrdinalIgnoreCase) >= 0)
                throw new JsonSerializationException("Chart callbacks cannot contain a closing script tag.");
            writer.WriteRawValue(expression);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // Read the string value as usual
            return reader.Value?.ToString();
        }
    }
}
