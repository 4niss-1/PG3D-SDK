namespace BestHTTP.WebSocket.Extensions;

public interface IExtension
{

	public void AddNegotiation(HTTPRequest request) { }

	public byte[] Decode(byte header, byte[] data) { }

	public byte[] Encode(WebSocketFrame writer) { }

	public byte GetFrameHeader(WebSocketFrame writer, byte inFlag) { }

	public bool ParseNegotiation(WebSocketResponse resp) { }

}
