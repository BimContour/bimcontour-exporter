using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using IdentityModel.Internal;
using Newtonsoft.Json.Linq;

namespace IdentityModel.Client;

public class ProtocolResponse
{
	public HttpResponseMessage HttpResponse { get; protected set; }

	public string Raw { get; protected set; }

	public JObject Json { get; protected set; }

	public Exception Exception { get; protected set; }

	public bool IsError => Error.IsPresent();

	public ResponseErrorType ErrorType { get; protected set; }

	protected string ErrorMessage { get; set; }

	public HttpStatusCode HttpStatusCode => HttpResponse.StatusCode;

	public string HttpErrorReason => HttpResponse.ReasonPhrase;

	public string Error
	{
		get
		{
			if (ErrorMessage.IsPresent())
			{
				return ErrorMessage;
			}
			if (ErrorType == ResponseErrorType.Http)
			{
				return HttpErrorReason;
			}
			if (ErrorType == ResponseErrorType.Exception)
			{
				return Exception.Message;
			}
			return TryGet("error");
		}
	}

	public static async Task<T> FromHttpResponseAsync<T>(HttpResponseMessage httpResponse, object initializationData = null) where T : ProtocolResponse, new()
	{
		T response = new T
		{
			HttpResponse = httpResponse
		};
		string content = null;
		try
		{
			content = (response.Raw = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait());
		}
		catch
		{
		}
		if (!httpResponse.IsSuccessStatusCode && httpResponse.StatusCode != HttpStatusCode.BadRequest)
		{
			response.ErrorType = ResponseErrorType.Http;
			if (content.IsPresent())
			{
				try
				{
					response.Json = JObject.Parse(content);
				}
				catch
				{
				}
			}
			await response.InitializeAsync(initializationData).ConfigureAwait();
			return response;
		}
		if (httpResponse.StatusCode == HttpStatusCode.BadRequest)
		{
			response.ErrorType = ResponseErrorType.Protocol;
		}
		try
		{
			if (content.IsPresent())
			{
				response.Json = JObject.Parse(content);
			}
		}
		catch (Exception exception)
		{
			response.ErrorType = ResponseErrorType.Exception;
			response.Exception = exception;
		}
		await response.InitializeAsync(initializationData).ConfigureAwait();
		return response;
	}

	public static T FromException<T>(Exception ex, string errorMessage = null) where T : ProtocolResponse, new()
	{
		return new T
		{
			Exception = ex,
			ErrorType = ResponseErrorType.Exception,
			ErrorMessage = errorMessage
		};
	}

	protected virtual Task InitializeAsync(object initializationData = null)
	{
		return Task.CompletedTask;
	}

	public string TryGet(string name)
	{
		return Json.TryGetString(name);
	}
}
