namespace System.Net.Http.Headers;

internal abstract class HeaderInfo
{
	private class CollectionHeaderTypeInfo`2
	{
		private readonly int minimalCount; //Field offset: 0x0
		private readonly string separator; //Field offset: 0x0
		private readonly TryParseListDelegate<T> parser; //Field offset: 0x0

		public override string Separator
		{
			 get { } //Length: 5
		}

		public CollectionHeaderTypeInfo`2(string name, TryParseListDelegate<T> parser, HttpHeaderKind headerKind, int minimalCount, string separator) { }

		public override string get_Separator() { }

		public override bool TryParse(string value, out object result) { }

	}

	private class HeaderTypeInfo`2 : HeaderInfo
	{
		private readonly TryParseDelegate<T> parser; //Field offset: 0x0

		public HeaderTypeInfo`2(string name, TryParseDelegate<T> parser, HttpHeaderKind headerKind) { }

		public override void AddToCollection(object collection, object value) { }

		protected override object CreateCollection(HttpHeaders headers, HeaderInfo headerInfo) { }

		public override List<string> ToStringCollection(object collection) { }

		public override bool TryParse(string value, out object result) { }

	}

	public bool AllowsMany; //Field offset: 0x10
	public readonly HttpHeaderKind HeaderKind; //Field offset: 0x14
	public readonly string Name; //Field offset: 0x18
	[CompilerGenerated]
	private Func<object, string> <CustomToString>k__BackingField; //Field offset: 0x20

	public Func<object, string> CustomToString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual string Separator
	{
		 get { } //Length: 62
	}

	protected HeaderInfo(string name, HttpHeaderKind headerKind) { }

	public abstract void AddToCollection(object collection, object value) { }

	public object CreateCollection(HttpHeaders headers) { }

	protected abstract object CreateCollection(HttpHeaders headers, HeaderInfo headerInfo) { }

	public static HeaderInfo CreateMulti(string name, TryParseListDelegate<T> elementParser, HttpHeaderKind headerKind, int minimalCount = 1, string separator = ", ") { }

	public static HeaderInfo CreateSingle(string name, TryParseDelegate<T> parser, HttpHeaderKind headerKind, Func<object, string> toString = null) { }

	[CompilerGenerated]
	public Func<object, string> get_CustomToString() { }

	public virtual string get_Separator() { }

	[CompilerGenerated]
	private void set_CustomToString(Func<object, string> value) { }

	public abstract List<string> ToStringCollection(object collection) { }

	public abstract bool TryParse(string value, out object result) { }

}
