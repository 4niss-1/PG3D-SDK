namespace System.Net;

public abstract class WebRequest : MarshalByRefObject, ISerializable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		public WindowsIdentity currentUser; //Field offset: 0x10
		public WebRequest <>4__this; //Field offset: 0x18

		public <>c__DisplayClass78_0() { }

		internal Task<Stream> <GetRequestStreamAsync>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		public WindowsIdentity currentUser; //Field offset: 0x10
		public WebRequest <>4__this; //Field offset: 0x18

		public <>c__DisplayClass79_0() { }

		internal Task<WebResponse> <GetResponseAsync>b__1() { }

	}

	internal class DesignerWebRequestCreate : IWebRequestCreate
	{

		public DesignerWebRequestCreate() { }

		public WebRequest Create(Uri uri) { }

	}

	private static ArrayList s_PrefixList; //Field offset: 0x0
	private static object s_InternalSyncObject; //Field offset: 0x8
	private static Queue s_DefaultTimerQueue; //Field offset: 0x10
	private static DesignerWebRequestCreate webRequestCreate; //Field offset: 0x18
	private static IWebProxy s_DefaultWebProxy; //Field offset: 0x20
	private static bool s_DefaultWebProxyInitialized; //Field offset: 0x28
	private AuthenticationLevel m_AuthenticationLevel; //Field offset: 0x18
	private TokenImpersonationLevel m_ImpersonationLevel; //Field offset: 0x1C
	private RequestCachePolicy m_CachePolicy; //Field offset: 0x20
	private RequestCacheProtocol m_CacheProtocol; //Field offset: 0x28
	private RequestCacheBinding m_CacheBinding; //Field offset: 0x30

	public virtual RequestCachePolicy CachePolicy
	{
		 set { } //Length: 216
	}

	internal RequestCacheProtocol CacheProtocol
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual string ConnectionGroupName
	{
		 set { } //Length: 39
	}

	public virtual long ContentLength
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public virtual string ContentType
	{
		 set { } //Length: 39
	}

	public virtual ICredentials Credentials
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public static RequestCachePolicy DefaultCachePolicy
	{
		 get { } //Length: 102
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	internal static IWebProxy InternalDefaultWebProxy
	{
		 get { } //Length: 484
	}

	private static object InternalSyncObject
	{
		 get { } //Length: 234
	}

	public virtual string Method
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public virtual bool PreAuthenticate
	{
		 set { } //Length: 39
	}

	internal static ArrayList PrefixList
	{
		 get { } //Length: 423
	}

	public virtual IWebProxy Proxy
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public virtual Uri RequestUri
	{
		 get { } //Length: 39
	}

	public virtual int Timeout
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public virtual bool UseDefaultCredentials
	{
		 get { } //Length: 39
	}

	private static WebRequest() { }

	protected WebRequest() { }

	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[CompilerGenerated]
	private Task<Stream> <GetRequestStreamAsync>b__78_0() { }

	[CompilerGenerated]
	private Task<WebResponse> <GetResponseAsync>b__79_0() { }

	public virtual void Abort() { }

	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	private static WebRequest Create(Uri requestUri, bool useUriBase) { }

	public static WebRequest Create(string requestUriString) { }

	public static WebRequest Create(Uri requestUri) { }

	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	internal RequestCacheProtocol get_CacheProtocol() { }

	public virtual long get_ContentLength() { }

	public virtual ICredentials get_Credentials() { }

	public static RequestCachePolicy get_DefaultCachePolicy() { }

	public virtual WebHeaderCollection get_Headers() { }

	internal static IWebProxy get_InternalDefaultWebProxy() { }

	private static object get_InternalSyncObject() { }

	public virtual string get_Method() { }

	internal static ArrayList get_PrefixList() { }

	public virtual IWebProxy get_Proxy() { }

	public virtual Uri get_RequestUri() { }

	public virtual int get_Timeout() { }

	public virtual bool get_UseDefaultCredentials() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual Task<Stream> GetRequestStreamAsync() { }

	public virtual WebResponse GetResponse() { }

	public virtual Task<WebResponse> GetResponseAsync() { }

	private void InternalSetCachePolicy(RequestCachePolicy policy) { }

	private static ArrayList PopulatePrefixList() { }

	private WindowsIdentity SafeCaptureIdenity() { }

	public virtual void set_CachePolicy(RequestCachePolicy value) { }

	internal void set_CacheProtocol(RequestCacheProtocol value) { }

	public virtual void set_ConnectionGroupName(string value) { }

	public virtual void set_ContentLength(long value) { }

	public virtual void set_ContentType(string value) { }

	public virtual void set_Credentials(ICredentials value) { }

	public virtual void set_Headers(WebHeaderCollection value) { }

	public virtual void set_Method(string value) { }

	public virtual void set_PreAuthenticate(bool value) { }

	public virtual void set_Proxy(IWebProxy value) { }

	public virtual void set_Timeout(int value) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}
