namespace System.Net.Http;

public class MultipartContent : HttpContent, IEnumerable<HttpContent>, IEnumerable
{
	[CompilerGenerated]
	private struct <SerializeToStreamAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MultipartContent <>4__this; //Field offset: 0x20
		public Stream stream; //Field offset: 0x28
		public TransportContext context; //Field offset: 0x30
		private StringBuilder <sb>5__2; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x40
		private HttpContent <c>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private List<HttpContent> nested_content; //Field offset: 0x30
	private readonly string boundary; //Field offset: 0x38

	public MultipartContent(string subtype) { }

	public MultipartContent(string subtype, string boundary) { }

	public virtual void Add(HttpContent content) { }

	protected override void Dispose(bool disposing) { }

	public IEnumerator<HttpContent> GetEnumerator() { }

	private static bool IsValidRFC2049(string s) { }

	[AsyncStateMachine(typeof(<SerializeToStreamAsync>d__8))]
	protected override Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	protected internal override bool TryComputeLength(out long length) { }

}
