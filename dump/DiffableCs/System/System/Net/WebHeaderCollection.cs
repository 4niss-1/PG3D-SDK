namespace System.Net;

[ComVisible(True)]
[DefaultMember("Item")]
public class WebHeaderCollection : NameValueCollection, ISerializable
{
	private enum RfcChar
	{
		High = 0,
		Reg = 1,
		Ctl = 2,
		CR = 3,
		LF = 4,
		WS = 5,
		Colon = 6,
		Delim = 7,
	}

	private static readonly HeaderInfoTable HInfo; //Field offset: 0x0
	private static readonly string[] s_CommonHeaderNames; //Field offset: 0x8
	private static readonly sbyte[] s_CommonHeaderHints; //Field offset: 0x10
	private static readonly char[] HttpTrimCharacters; //Field offset: 0x18
	private static RfcChar[] RfcCharMap; //Field offset: 0x20
	private string[] m_CommonHeaders; //Field offset: 0x60
	private int m_NumCommonHeaders; //Field offset: 0x68
	private NameValueCollection m_InnerCollection; //Field offset: 0x70
	private WebHeaderCollectionType m_Type; //Field offset: 0x78

	public override string[] AllKeys
	{
		 get { } //Length: 64
	}

	private bool AllowHttpRequestHeader
	{
		 get { } //Length: 39
	}

	public override int Count
	{
		 get { } //Length: 59
	}

	private NameValueCollection InnerCollection
	{
		 get { } //Length: 177
	}

	private static WebHeaderCollection() { }

	internal WebHeaderCollection(WebHeaderCollectionType type) { }

	public WebHeaderCollection() { }

	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public void Add(string header) { }

	public override void Add(string name, string value) { }

	internal void AddInternal(string name, string value) { }

	internal static bool AllowMultiValues(string name) { }

	internal void ChangeInternal(string name, string value) { }

	internal static string CheckBadChars(string name, bool isHeaderValue) { }

	internal void CheckUpdate(string name, string value) { }

	internal static bool ContainsNonAsciiChars(string token) { }

	public override string Get(string name) { }

	public override string Get(int index) { }

	public override string[] get_AllKeys() { }

	private bool get_AllowHttpRequestHeader() { }

	public override int get_Count() { }

	private NameValueCollection get_InnerCollection() { }

	internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace) { }

	public override IEnumerator GetEnumerator() { }

	public override string GetKey(int index) { }

	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override string[] GetValues(string header) { }

	public override string[] GetValues(int index) { }

	private void NormalizeCommonHeaders() { }

	public override void OnDeserialization(object sender) { }

	public void Remove(HttpRequestHeader header) { }

	public override void Remove(string name) { }

	internal void RemoveInternal(string name) { }

	public override void Set(string name, string value) { }

	internal void SetInternal(string name, string value) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal void ThrowOnRestrictedHeader(string headerName) { }

	public override string ToString() { }

}
