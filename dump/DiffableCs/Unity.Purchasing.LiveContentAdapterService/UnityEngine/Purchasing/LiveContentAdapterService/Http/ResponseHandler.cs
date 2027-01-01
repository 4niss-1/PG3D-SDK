namespace UnityEngine.Purchasing.LiveContentAdapterService.Http;

internal static class ResponseHandler
{

	private static HttpException CreateHttpException(HttpClientResponse response, Type responseType) { }

	private static HttpException CreateOneOfException(HttpClientResponse response, Type responseType) { }

	private static string GetDeserializedJson(byte[] data) { }

	public static void HandleAsyncResponse(HttpClientResponse response, Dictionary<string, Type> statusCodeToTypeMap) { }

	public static T HandleAsyncResponse(HttpClientResponse response, Dictionary<string, Type> statusCodeToTypeMap) { }

	public static T TryDeserializeResponse(HttpClientResponse response) { }

	public static object TryDeserializeResponse(HttpClientResponse response, Type type) { }

}
