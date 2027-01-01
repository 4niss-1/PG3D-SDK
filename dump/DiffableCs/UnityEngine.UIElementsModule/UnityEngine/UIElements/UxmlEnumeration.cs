namespace UnityEngine.UIElements;

public class UxmlEnumeration : UxmlTypeRestriction
{
	private List<string> m_Values; //Field offset: 0x10

	public IEnumerable<string> values
	{
		 get { } //Length: 7
		 set { } //Length: 85
	}

	public UxmlEnumeration() { }

	public override bool Equals(UxmlTypeRestriction other) { }

	public IEnumerable<string> get_values() { }

	public void set_values(IEnumerable<string> value) { }

}
