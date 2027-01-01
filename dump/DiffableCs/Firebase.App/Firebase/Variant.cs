namespace Firebase;

internal class Variant : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal Variant(nint cPtr, bool cMemoryOwn) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	public static Variant EmptyMap() { }

	public static Variant EmptyMutableBlob(uint sizeBytes) { }

	public static Variant EmptyVector() { }

	protected override void Finalize() { }

	public static Variant FromBlob(byte[] blob) { }

	public static Variant FromBool(bool value) { }

	public static Variant FromDouble(double value) { }

	public static Variant FromInt64(long value) { }

	public static Variant FromObject(object o) { }

	public static Variant FromString(string value) { }

	internal static HandleRef getCPtr(Variant obj) { }

	public VariantVariantMap map() { }

	public static Variant Null() { }

	public nint untyped_mutable_blob_data() { }

	public VariantList vector() { }

}
