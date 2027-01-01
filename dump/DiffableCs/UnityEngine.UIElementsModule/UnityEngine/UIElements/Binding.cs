namespace UnityEngine.UIElements;

[UxmlObject]
public abstract class Binding
{
	[ExcludeFromDocs]
	public abstract class UxmlSerializedData : UxmlSerializedData
	{
		[HideInInspector]
		[SerializeField]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal string property; //Field offset: 0x18
		[HideInInspector]
		[SerializeField]
		[Tooltip("This informs the binding system of whether the binding object should be updated on every frame, when a change occurs in the source or on every frame if change detection is impossible, and when explicitly marked as dirty.")]
		private BindingUpdateTrigger updateTrigger; //Field offset: 0x20
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags property_UxmlAttributeFlags; //Field offset: 0x24
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags updateTrigger_UxmlAttributeFlags; //Field offset: 0x25

		protected UxmlSerializedData() { }

		public override void Deserialize(object obj) { }

	}

	internal const string k_UpdateTriggerTooltip; //Field offset: 0x0
	private bool m_Dirty; //Field offset: 0x10
	private BindingUpdateTrigger m_UpdateTrigger; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <property>k__BackingField; //Field offset: 0x18

	public bool isDirty
	{
		 get { } //Length: 5
	}

	internal string property
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CreateProperty]
	public BindingUpdateTrigger updateTrigger
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal Binding() { }

	internal void ClearDirty() { }

	public bool get_isDirty() { }

	public BindingUpdateTrigger get_updateTrigger() { }

	public static BindingLogLevel GetGlobalLogLevel() { }

	public static BindingLogLevel GetPanelLogLevel(IPanel panel) { }

	public void MarkDirty() { }

	protected internal virtual void OnActivated(in BindingActivationContext context) { }

	protected internal virtual void OnDataSourceChanged(in DataSourceContextChanged context) { }

	protected internal virtual void OnDeactivated(in BindingActivationContext context) { }

	public static void ResetPanelLogLevel(IPanel panel) { }

	[CompilerGenerated]
	internal void set_property(string value) { }

	public void set_updateTrigger(BindingUpdateTrigger value) { }

	public static void SetGlobalLogLevel(BindingLogLevel logLevel) { }

	public static void SetPanelLogLevel(IPanel panel, BindingLogLevel logLevel) { }

}
