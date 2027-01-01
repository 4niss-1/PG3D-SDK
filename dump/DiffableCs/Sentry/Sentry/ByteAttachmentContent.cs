namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class ByteAttachmentContent : IAttachmentContent
{
	[CompilerGenerated]
	private readonly byte[] <Bytes>k__BackingField; //Field offset: 0x10

	internal byte[] Bytes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ByteAttachmentContent(byte[] bytes) { }

	[CompilerGenerated]
	internal byte[] get_Bytes() { }

	public Stream GetStream() { }

}
