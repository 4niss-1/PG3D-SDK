namespace TMPro;

public struct LigatureSubstitutionRecord
{
	[SerializeField]
	private uint[] m_ComponentGlyphIDs; //Field offset: 0x0
	[SerializeField]
	private uint m_LigatureGlyphID; //Field offset: 0x8

	public uint[] componentGlyphIDs
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public uint ligatureGlyphID
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public uint[] get_componentGlyphIDs() { }

	public uint get_ligatureGlyphID() { }

	public static bool op_Equality(LigatureSubstitutionRecord lhs, LigatureSubstitutionRecord rhs) { }

	public static bool op_Inequality(LigatureSubstitutionRecord lhs, LigatureSubstitutionRecord rhs) { }

	public void set_componentGlyphIDs(uint[] value) { }

	public void set_ligatureGlyphID(uint value) { }

}
