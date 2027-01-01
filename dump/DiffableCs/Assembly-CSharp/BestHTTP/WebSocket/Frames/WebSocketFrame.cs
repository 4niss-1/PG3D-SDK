namespace BestHTTP.WebSocket.Frames;

public sealed class WebSocketFrame
{
	public static readonly byte[] NoData; //Field offset: 0x0
	[CompilerGenerated]
	private WebSocketFrameTypes <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsFinal>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private byte <Header>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private byte[] <Data>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <UseExtensions>k__BackingField; //Field offset: 0x20

	public byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public byte Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsFinal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public WebSocketFrameTypes Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool UseExtensions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static WebSocketFrame() { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, byte[] data, ulong pos, ulong length, bool isFinal, bool useExtensions) { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, byte[] data, bool isFinal, bool useExtensions) { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, byte[] data, bool useExtensions) { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, byte[] data) { }

	public WebSocketFrame[] Fragment(ushort maxFragmentSize) { }

	public byte[] Get() { }

	[CompilerGenerated]
	public byte[] get_Data() { }

	[CompilerGenerated]
	public byte get_Header() { }

	[CompilerGenerated]
	public bool get_IsFinal() { }

	[CompilerGenerated]
	public WebSocketFrameTypes get_Type() { }

	[CompilerGenerated]
	public bool get_UseExtensions() { }

	[CompilerGenerated]
	private void set_Data(byte[] value) { }

	[CompilerGenerated]
	private void set_Header(byte value) { }

	[CompilerGenerated]
	private void set_IsFinal(bool value) { }

	[CompilerGenerated]
	private void set_Type(WebSocketFrameTypes value) { }

	[CompilerGenerated]
	private void set_UseExtensions(bool value) { }

}
