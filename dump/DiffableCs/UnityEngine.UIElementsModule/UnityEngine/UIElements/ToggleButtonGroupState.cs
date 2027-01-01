namespace UnityEngine.UIElements;

[DefaultMember("Item")]
public struct ToggleButtonGroupState : IEquatable<ToggleButtonGroupState>, IComparable<ToggleButtonGroupState>
{
	[SerializeField]
	private ulong m_Data; //Field offset: 0x0
	[SerializeField]
	private int m_Length; //Field offset: 0x8

	internal ulong data
	{
		 get { } //Length: 4
	}

	public bool Item
	{
		 get { } //Length: 229
		 set { } //Length: 247
	}

	public int length
	{
		 get { } //Length: 4
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 4
	}

	public ToggleButtonGroupState(ulong optionsBitMask, int length) { }

	public int CompareTo(ToggleButtonGroupState other) { }

	public bool Equals(ToggleButtonGroupState other) { }

	public override bool Equals(object obj) { }

	internal ulong get_data() { }

	public bool get_Item(int index) { }

	public int get_length() { }

	public Span<int> GetActiveOptions(Span<int> activeOptionsIndices) { }

	public override int GetHashCode() { }

	public static bool op_Equality(ToggleButtonGroupState lhs, ToggleButtonGroupState rhs) { }

	public static bool op_Inequality(ToggleButtonGroupState lhs, ToggleButtonGroupState rhs) { }

	public void ResetAllOptions() { }

	private void ResetOptions(int startingIndex) { }

	public void set_Item(int index, bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_length(int value) { }

	public override string ToString() { }

}
