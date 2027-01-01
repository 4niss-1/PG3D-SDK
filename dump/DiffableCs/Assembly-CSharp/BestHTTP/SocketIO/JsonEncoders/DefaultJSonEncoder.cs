namespace BestHTTP.SocketIO.JsonEncoders;

public sealed class DefaultJSonEncoder : IJsonEncoder
{

	public DefaultJSonEncoder() { }

	public List<object> Decode(string json) { }

	public string Encode(List<object> obj) { }

	public string EncodeNoSquareBraces(List<object> obj) { }

}
