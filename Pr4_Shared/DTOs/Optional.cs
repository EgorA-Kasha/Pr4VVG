using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pr4.Common.DTOs
{ 
internal interface IOptional
{
    bool IsSpecified { get; }
    object? UntypedValue { get; }
}

/// <summary>
/// Представляет поле JSON, которое может отсутствовать в запросе (отличается от null).
/// </summary>
[JsonConverter(typeof(OptionalJsonConverterFactory))]
public readonly struct Optional<T> : IOptional
{
    public bool IsSpecified { get; }
    private readonly T _value;

    public Optional(T value)
    {
        IsSpecified = true;
        _value = value;
    }

    public T Value => IsSpecified
        ? _value
        : throw new InvalidOperationException("Поле не было указано в запросе.");

    object? IOptional.UntypedValue => _value;

    public T GetValueOrDefault(T defaultValue = default!) => IsSpecified ? _value : defaultValue;

    public static implicit operator Optional<T>(T value) => new(value);
}

public sealed class OptionalJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var valueType = typeToConvert.GetGenericArguments()[0];
        var converterType = typeof(OptionalJsonConverter<>).MakeGenericType(valueType);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private sealed class OptionalJsonConverter<T> : JsonConverter<Optional<T>>
    {
        public override bool HandleNull => true;

        public override Optional<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                if (typeof(T).IsValueType && Nullable.GetUnderlyingType(typeof(T)) == null)
                    throw new JsonException($"Нельзя присвоить null не-nullable типу {typeof(T).Name}.");

                return new Optional<T>(default!);
            }

            var value = JsonSerializer.Deserialize<T>(ref reader, options);
            return new Optional<T>(value!);
        }

        public override void Write(Utf8JsonWriter writer, Optional<T> value, JsonSerializerOptions options)
        {
            if (!value.IsSpecified)
            {
                writer.WriteNullValue();
                return;
            }

            JsonSerializer.Serialize(writer, value.Value, options);
        }
    }
}

/// <summary>
/// Проверяет, что если поле <see cref="Optional{T}"/> указано в JSON, его значение не равно null.
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class NotNullIfSpecifiedAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IOptional { IsSpecified: true, UntypedValue: null })
        {
            var memberName = validationContext.MemberName ?? validationContext.DisplayName;
            return new ValidationResult(ErrorMessage ?? $"Поле {memberName} не может быть null.", [memberName]);
        }

        return ValidationResult.Success;
    }
}
}