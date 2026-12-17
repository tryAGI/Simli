#nullable enable

namespace Simli.JsonConverters
{
    /// <inheritdoc />
    public sealed class StartAnimateSessionRequestInputModeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Simli.StartAnimateSessionRequestInputMode?>
    {
        /// <inheritdoc />
        public override global::Simli.StartAnimateSessionRequestInputMode? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Simli.StartAnimateSessionRequestInputModeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Simli.StartAnimateSessionRequestInputMode)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Simli.StartAnimateSessionRequestInputMode?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Simli.StartAnimateSessionRequestInputMode? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Simli.StartAnimateSessionRequestInputModeExtensions.ToValueString(value.Value));
            }
        }
    }
}
