namespace System.Net;

public abstract class WebResponse : MarshalByRefObject, ISerializable, IDisposable
{
	private bool m_IsFromCache; //Field offset: 0x18

	public virtual long ContentLength
	{
		 get { } //Length: 39
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 39
	}

	public virtual bool IsFromCache
	{
		 get { } //Length: 5
	}

	public virtual Uri ResponseUri
	{
		 get { } //Length: 39
	}

	protected WebResponse() { }

	protected WebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual void Close() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual long get_ContentLength() { }

	public virtual WebHeaderCollection get_Headers() { }

	public virtual bool get_IsFromCache() { }

	public virtual Uri get_ResponseUri() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual Stream GetResponseStream() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}
