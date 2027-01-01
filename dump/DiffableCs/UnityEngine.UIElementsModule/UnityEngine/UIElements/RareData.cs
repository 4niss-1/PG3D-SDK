namespace UnityEngine.UIElements;

internal struct RareData : IStyleDataGroup<RareData>, IEquatable<RareData>
{
	public Cursor cursor; //Field offset: 0x0
	public TextOverflow textOverflow; //Field offset: 0x18
	public Color unityBackgroundImageTintColor; //Field offset: 0x1C
	public OverflowClipBox unityOverflowClipBox; //Field offset: 0x2C
	public int unitySliceBottom; //Field offset: 0x30
	public int unitySliceLeft; //Field offset: 0x34
	public int unitySliceRight; //Field offset: 0x38
	public float unitySliceScale; //Field offset: 0x3C
	public int unitySliceTop; //Field offset: 0x40
	public SliceType unitySliceType; //Field offset: 0x44
	public TextOverflowPosition unityTextOverflowPosition; //Field offset: 0x48

	public RareData Copy() { }

	public void CopyFrom(ref RareData other) { }

	public bool Equals(RareData other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(RareData lhs, RareData rhs) { }

}
