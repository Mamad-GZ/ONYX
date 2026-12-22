using System.IO;
using System.Text.Json;

namespace ONYX.HydroShift2LcdLab;

internal sealed class JsonSerializerAdapter
{
	public int MaxJsonLength { get; set; } = 4194304;

	public int RecursionLimit { get; set; } = 64;

	public string Serialize(object value)
	{
		string text = JsonSerializer.Serialize(value, new JsonSerializerOptions
		{
			MaxDepth = RecursionLimit
		});
		if (text.Length > MaxJsonLength)
		{
			throw new InvalidDataException("json_too_large");
		}
		return text;
	}

	public T? Deserialize<T>(string text)
	{
		if (text.Length > MaxJsonLength)
		{
			throw new InvalidDataException("json_too_large");
		}
		return JsonSerializer.Deserialize<T>(text, new JsonSerializerOptions
		{
			MaxDepth = RecursionLimit
		});
	}
}
