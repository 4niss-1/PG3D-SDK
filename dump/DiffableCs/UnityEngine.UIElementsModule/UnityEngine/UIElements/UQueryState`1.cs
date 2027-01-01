namespace UnityEngine.UIElements;

public struct UQueryState`1 : IEnumerable<T>, IEnumerable, IEquatable<UQueryState<T>>
{
	private class ActionQueryMatcher : UQueryMatcher
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private Action<T> <callBack>k__BackingField; //Field offset: 0x0

		internal Action<T> callBack
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ActionQueryMatcher() { }

		[CompilerGenerated]
		internal Action<T> get_callBack() { }

		protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

		[CompilerGenerated]
		internal void set_callBack(Action<T> value) { }

	}

	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private List<VisualElement> iterationList; //Field offset: 0x0
		private int currentIndex; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 185
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 54
		}

		internal Enumerator(UQueryState<T> queryState) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private class ListQueryMatcher`1 : UQueryMatcher
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private List<TElement> <matches>k__BackingField; //Field offset: 0x0

		public List<TElement> matches
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ListQueryMatcher`1() { }

		[CompilerGenerated]
		public List<TElement> get_matches() { }

		protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

		public void Reset() { }

		[CompilerGenerated]
		public void set_matches(List<TElement> value) { }

	}

	private static ActionQueryMatcher<T> s_Action; //Field offset: 0x0
	private static readonly ListQueryMatcher<T, T> s_List; //Field offset: 0x0
	private static readonly ListQueryMatcher<T, VisualElement> s_EnumerationList; //Field offset: 0x0
	private readonly VisualElement m_Element; //Field offset: 0x0
	internal readonly List<RuleMatcher> m_Matchers; //Field offset: 0x0

	private static UQueryState`1() { }

	internal UQueryState`1(VisualElement element, List<RuleMatcher> matchers) { }

	public bool Equals(UQueryState<T> other) { }

	public override bool Equals(object obj) { }

	public T First() { }

	public void ForEach(Action<T> funcCall) { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public UQueryState<T> RebuildOn(VisualElement element) { }

	private T Single(SingleQueryMatcher matcher) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void ToList(List<T> results) { }

	public List<T> ToList() { }

}
