namespace BestHTTP.SocketIO.JsonEncoders;

public interface IJsonEncoder
{

	public List<object> Decode(string json) { }

	public string Encode(List<object> obj) { }

	public string EncodeNoSquareBraces(List<object> obj) { }

}
