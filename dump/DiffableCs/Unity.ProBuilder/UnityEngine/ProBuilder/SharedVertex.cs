namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
public sealed class SharedVertex : ICollection<int>, IEnumerable<int>, IEnumerable
{
	[FormerlySerializedAs("array")]
	[FormerlySerializedAs("m_Vertexes")]
	[SerializeField]
	private int[] m_Vertices; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 26
	}

	public bool IsReadOnly
	{
		 get { } //Length: 29
	}

	public int Item
	{
		 get { } //Length: 43
	}

	public SharedVertex(IEnumerable<int> indexes) { }

	public SharedVertex(SharedVertex sharedVertex) { }

	public void Add(int item) { }

	public void Clear() { }

	public bool Contains(int item) { }

	public void CopyTo(int[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public int get_Item(int i) { }

	public IEnumerator<int> GetEnumerator() { }

	public static void GetSharedVertexLookup(IList<SharedVertex> sharedVertices, Dictionary<int, int> lookup) { }

	public static SharedVertex[] GetSharedVerticesWithPositions(IList<Vector3> positions) { }

	public bool Remove(int item) { }

	internal static void SetCoincident(ref Dictionary<int, int> lookup, IEnumerable<int> vertices) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	internal static SharedVertex[] ToSharedVertices(IEnumerable<KeyValuePair<int, int>> lookup) { }

	private static SharedVertex[] ToSharedVertices(List<List<int>> list) { }

	public override string ToString() { }

}
