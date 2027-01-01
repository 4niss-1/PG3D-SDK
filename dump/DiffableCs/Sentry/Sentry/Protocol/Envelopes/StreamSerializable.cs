namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
internal sealed class StreamSerializable : ISerializable, IDisposable
{
	[CompilerGenerated]
	private readonly Stream <Source>k__BackingField; //Field offset: 0x10

	public Stream Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StreamSerializable(Stream source) { }

	public void Dispose() { }

	[CompilerGenerated]
	public Stream get_Source() { }

	public void Serialize(Stream stream, IDiagnosticLogger logger) { }

	public Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

}
