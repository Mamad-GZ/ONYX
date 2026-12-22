namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed record SimPawnCall(string Kind, string Function, byte[] Input, int OutBytes, int Status, byte[] Output)
{
	public string Label
	{
		get
		{
			if (Function.Length <= 0)
			{
				return Kind;
			}
			return Kind + " " + Function;
		}
	}
}
