namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct SequencePointCollection : IEnumerable<SequencePoint>, IEnumerable
{
	public struct Enumerator : IEnumerator<SequencePoint>, IEnumerator, IDisposable
	{
		private BlobReader _reader; //Field offset: 0x0
		private SequencePoint _current; //Field offset: 0x20
		private int _previousNonHiddenStartLine; //Field offset: 0x38
		private ushort _previousNonHiddenStartColumn; //Field offset: 0x3C

		public SequencePoint Current
		{
			 get { } //Length: 21
		}

		[Nullable(1)]
		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 80
		}

		internal Enumerator(MemoryBlock block, DocumentHandle document) { }

		private ushort AddColumns(ushort value, int delta) { }

		private int AddLines(int value, int delta) { }

		private int AddOffsets(int value, int delta) { }

		public SequencePoint get_Current() { }

		public bool MoveNext() { }

		private ushort ReadColumn() { }

		private void ReadDeltaLinesAndColumns(out int deltaLines, out int deltaColumns) { }

		private DocumentHandle ReadDocumentHandle() { }

		private int ReadLine() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.IDisposable.Dispose() { }

	}

	private readonly MemoryBlock _block; //Field offset: 0x0
	private readonly DocumentHandle _document; //Field offset: 0x10

	internal SequencePointCollection(MemoryBlock block, DocumentHandle document) { }

	public Enumerator GetEnumerator() { }

	private IEnumerator<SequencePoint> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.SequencePoint>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
