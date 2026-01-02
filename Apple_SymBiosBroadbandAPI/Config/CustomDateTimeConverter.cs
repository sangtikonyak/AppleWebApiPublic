using Microsoft.Data.SqlClient.Server;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SymBiosBroadbandAPI2.Config
{
    public class CustomDateTimeConverter : JsonConverter<DateTime>
    {

        private readonly string _format = "yyyy-MM-dd HH:mm:ss";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateTime.Parse(reader.GetString());
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(_format));
        }
    }
}
