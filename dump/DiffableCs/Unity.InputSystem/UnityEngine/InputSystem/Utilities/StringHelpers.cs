namespace UnityEngine.InputSystem.Utilities;

[Extension]
internal static class StringHelpers
{
	[CompilerGenerated]
	private sealed class <Split>d__9 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string str; //Field offset: 0x28
		public string <>3__str; //Field offset: 0x30
		private Func<char, bool> predicate; //Field offset: 0x38
		public Func<char, bool> <>3__predicate; //Field offset: 0x40
		private int <length>5__2; //Field offset: 0x48
		private int <position>5__3; //Field offset: 0x4C

		private string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <Split>d__9(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <Tokenize>d__8 : IEnumerable<Substring>, IEnumerable, IEnumerator<Substring>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Substring <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private string str; //Field offset: 0x30
		public string <>3__str; //Field offset: 0x38
		private int <length>5__2; //Field offset: 0x40
		private int <endPos>5__3; //Field offset: 0x44

		private Substring System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.Utilities.Substring>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 69
		}

		[DebuggerHidden]
		public <Tokenize>d__8(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<Substring> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.Utilities.Substring>.GetEnumerator() { }

		[DebuggerHidden]
		private Substring System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.Utilities.Substring>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}


	public static bool CharacterSeparatedListsHaveAtLeastOneCommonElement(string firstList, string secondList, char separator) { }

	[Extension]
	public static bool Contains(string str, char ch) { }

	[Extension]
	public static bool Contains(string str, string text, StringComparison comparison) { }

	[Extension]
	public static int CountOccurrences(string str, char ch) { }

	[Extension]
	public static string Escape(string str, string chars = "

\"", string replacements = "ntr\"") { }

	public static string ExpandTemplateString(string template, Func<string, string> mapFunc) { }

	public static bool FromNicifiedMemorySize(string text, out long result, long defaultMultiplier = 1) { }

	[Extension]
	public static string GetPlural(string str) { }

	[Extension]
	public static bool InvariantEqualsIgnoreCase(string left, string right) { }

	[Extension]
	public static bool IsPrintable(char ch) { }

	public static string Join(IEnumerable<TValue> values, string separator) { }

	public static string Join(string separator, TValue[] values) { }

	public static string MakeUniqueName(string baseName, IEnumerable<TExisting> existingSet, Func<TExisting, string> getNameFunc) { }

	public static string NicifyMemorySize(long numBytes) { }

	public static int ParseInt(string str, int pos) { }

	public static string ReadStringFromBuffer(nint buffer, int bufferSize) { }

	public static string ReadStringFromBuffer(nint buffer, int bufferSize, ref uint offset) { }

	[Extension]
	[IteratorStateMachine(typeof(<Split>d__9))]
	public static IEnumerable<string> Split(string str, Func<char, bool> predicate) { }

	[Extension]
	[IteratorStateMachine(typeof(<Tokenize>d__8))]
	public static IEnumerable<Substring> Tokenize(string str) { }

	[Extension]
	public static string Unescape(string str, string chars = "ntr\"", string replacements = "

\"") { }

	[Extension]
	public static string WithAllWhitespaceStripped(string str) { }

	public static bool WriteStringToBuffer(string text, nint buffer, int bufferSizeInCharacters) { }

	public static bool WriteStringToBuffer(string text, nint buffer, int bufferSizeInCharacters, ref uint offset) { }

}
