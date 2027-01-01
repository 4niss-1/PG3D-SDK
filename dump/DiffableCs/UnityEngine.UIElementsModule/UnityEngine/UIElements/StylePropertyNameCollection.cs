namespace UnityEngine.UIElements;

public struct StylePropertyNameCollection : IEnumerable<StylePropertyName>, IEnumerable
{
	public struct Enumerator : IEnumerator<StylePropertyName>, IEnumerator, IDisposable
	{
		private Enumerator<StylePropertyName> m_Enumerator; //Field offset: 0x0

		public StylePropertyName Current
		{
			 get { } //Length: 65
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 97
		}

		internal Enumerator(Enumerator<StylePropertyName> enumerator) { }

		public void Dispose() { }

		public StylePropertyName get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal List<StylePropertyName> propertiesList; //Field offset: 0x0

	internal StylePropertyNameCollection(List<StylePropertyName> list) { }

	public Enumerator GetEnumerator() { }

	private IEnumerator<StylePropertyName> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.StylePropertyName>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
