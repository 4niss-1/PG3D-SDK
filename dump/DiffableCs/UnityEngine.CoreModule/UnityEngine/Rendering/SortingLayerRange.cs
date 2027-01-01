namespace UnityEngine.Rendering;

public struct SortingLayerRange : IEquatable<SortingLayerRange>
{
	private short m_LowerBound; //Field offset: 0x0
	private short m_UpperBound; //Field offset: 0x2

	public static SortingLayerRange all
	{
		 get { } //Length: 13
	}

	public bool Equals(SortingLayerRange other) { }

	public override bool Equals(object obj) { }

	public static SortingLayerRange get_all() { }

	public override int GetHashCode() { }

}
