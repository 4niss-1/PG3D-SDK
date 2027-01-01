namespace System.IO.Enumeration;

public class FileSystemEnumerable`1 : IEnumerable<TResult>, IEnumerable
{
	private sealed class DelegateEnumerator
	{
		private readonly FileSystemEnumerable<TResult> _enumerable; //Field offset: 0x0

		public DelegateEnumerator(FileSystemEnumerable<TResult> enumerable) { }

		protected override bool ShouldIncludeEntry(ref FileSystemEntry entry) { }

		protected override bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }

		protected override TResult TransformEntry(ref FileSystemEntry entry) { }

	}

	public delegate FindPredicate
	{

		public FindPredicate(object object, nint method) { }

		public virtual bool Invoke(ref FileSystemEntry entry) { }

	}

	public delegate FindTransform
	{

		public FindTransform(object object, nint method) { }

		public virtual TResult Invoke(ref FileSystemEntry entry) { }

	}

	private DelegateEnumerator<TResult> _enumerator; //Field offset: 0x0
	private readonly FindTransform<TResult> _transform; //Field offset: 0x0
	private readonly EnumerationOptions _options; //Field offset: 0x0
	private readonly string _directory; //Field offset: 0x0
	[CompilerGenerated]
	private FindPredicate<TResult> <ShouldIncludePredicate>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private FindPredicate<TResult> <ShouldRecursePredicate>k__BackingField; //Field offset: 0x0

	public FindPredicate<TResult> ShouldIncludePredicate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public FindPredicate<TResult> ShouldRecursePredicate
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FileSystemEnumerable`1(string directory, FindTransform<TResult> transform, EnumerationOptions options = null) { }

	[CompilerGenerated]
	public FindPredicate<TResult> get_ShouldIncludePredicate() { }

	[CompilerGenerated]
	public FindPredicate<TResult> get_ShouldRecursePredicate() { }

	public IEnumerator<TResult> GetEnumerator() { }

	[CompilerGenerated]
	public void set_ShouldIncludePredicate(FindPredicate<TResult> value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
