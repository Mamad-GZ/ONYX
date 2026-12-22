namespace ONYX.App.Models;

public sealed class ApiResult<T> where T : class
{
	public bool TransportOk { get; init; }

	public T? Data { get; init; }

	public ApiFailKind FailKind { get; init; }

	public string? FailDetail { get; init; }

	public int? HttpStatusCode { get; init; }

	public string? ResponseIssue { get; init; }

	public static ApiResult<T> Fail()
	{
		return new ApiResult<T>
		{
			TransportOk = false,
			Data = null
		};
	}

	public static ApiResult<T> Fail(ApiFailKind kind, string? detail = null, int? httpStatusCode = null, string? responseIssue = null)
	{
		return new ApiResult<T>
		{
			TransportOk = false,
			Data = null,
			FailKind = kind,
			FailDetail = detail,
			HttpStatusCode = httpStatusCode,
			ResponseIssue = responseIssue
		};
	}

	public static ApiResult<T> Success(T data, int? httpStatusCode = null, string? responseIssue = null)
	{
		return new ApiResult<T>
		{
			TransportOk = true,
			Data = data,
			HttpStatusCode = httpStatusCode,
			ResponseIssue = responseIssue
		};
	}
}
