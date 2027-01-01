namespace UnityEngine.UIElements;

public struct CreationContext : IEquatable<CreationContext>
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal struct AttributeOverrideRange
	{
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		internal readonly List<AttributeOverride> attributeOverrides; //Field offset: 0x8

		public AttributeOverrideRange(VisualTreeAsset sourceAsset, List<AttributeOverride> attributeOverrides) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal struct SerializedDataOverrideRange
	{
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		internal readonly int templateId; //Field offset: 0x8
		internal readonly List<UxmlSerializedDataOverride> attributeOverrides; //Field offset: 0x10

	}

	public static readonly CreationContext Default; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private VisualElement <target>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private List<int> <veaIdsPath>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TemplateAsset <templateAsset>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private VisualTreeAsset <visualTreeAsset>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Dictionary<string, VisualElement> <slotInsertionPoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private List<AttributeOverrideRange> <attributeOverrides>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private List<SerializedDataOverrideRange> <serializedDataOverrides>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private List<string> <namesPath>k__BackingField; //Field offset: 0x38

	internal List<AttributeOverrideRange> attributeOverrides
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool hasOverrides
	{
		 get { } //Length: 152
	}

	internal List<string> namesPath
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal List<SerializedDataOverrideRange> serializedDataOverrides
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Dictionary<string, VisualElement> slotInsertionPoints
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VisualElement target
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal TemplateAsset templateAsset
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<int> veaIdsPath
	{
		[CompilerGenerated]
		[IsReadOnly]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VisualTreeAsset visualTreeAsset
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static CreationContext() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, List<SerializedDataOverrideRange> serializedDataOverrides, VisualTreeAsset vta, VisualElement target, List<int> veaIdsPath, List<string> namesPath, TemplateAsset ta) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, VisualTreeAsset vta, VisualElement target) { }

	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, VisualTreeAsset vta, VisualElement target) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(VisualTreeAsset vta) { }

	public bool Equals(CreationContext other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	internal List<AttributeOverrideRange> get_attributeOverrides() { }

	internal bool get_hasOverrides() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal List<string> get_namesPath() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal List<SerializedDataOverrideRange> get_serializedDataOverrides() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Dictionary<string, VisualElement> get_slotInsertionPoints() { }

	[CompilerGenerated]
	[IsReadOnly]
	public VisualElement get_target() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal TemplateAsset get_templateAsset() { }

	[CompilerGenerated]
	[IsReadOnly]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<int> get_veaIdsPath() { }

	[CompilerGenerated]
	[IsReadOnly]
	public VisualTreeAsset get_visualTreeAsset() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_attributeOverrides(List<AttributeOverrideRange> value) { }

	[CompilerGenerated]
	private void set_namesPath(List<string> value) { }

	[CompilerGenerated]
	private void set_serializedDataOverrides(List<SerializedDataOverrideRange> value) { }

	[CompilerGenerated]
	private void set_slotInsertionPoints(Dictionary<string, VisualElement> value) { }

	[CompilerGenerated]
	private void set_target(VisualElement value) { }

	[CompilerGenerated]
	private void set_templateAsset(TemplateAsset value) { }

	[CompilerGenerated]
	private void set_veaIdsPath(List<int> value) { }

	[CompilerGenerated]
	private void set_visualTreeAsset(VisualTreeAsset value) { }

}
