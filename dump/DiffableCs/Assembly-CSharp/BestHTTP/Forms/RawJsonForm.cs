namespace BestHTTP.Forms;

public sealed class RawJsonForm : HTTPFormBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HTTPFieldData, string> <>9__2_0; //Field offset: 0x8
		public static Func<HTTPFieldData, string> <>9__2_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <GetData>b__2_0(HTTPFieldData x) { }

		internal string <GetData>b__2_1(HTTPFieldData x) { }

	}

	private byte[] CachedData; //Field offset: 0x20

	public RawJsonForm() { }

	public override byte[] GetData() { }

	public override void PrepareRequest(HTTPRequest request) { }

}
