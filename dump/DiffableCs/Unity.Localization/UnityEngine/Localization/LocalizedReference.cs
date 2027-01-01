namespace UnityEngine.Localization;

[UxmlObject]
public abstract class LocalizedReference : CustomBinding, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	public abstract class UxmlSerializedData : UxmlSerializedData
	{
		[SerializeField]
		[UxmlAttribute("table")]
		private TableReference TableReferenceUXML; //Field offset: 0x28
		[SerializeField]
		[UxmlAttribute("entry")]
		private TableEntryReference TableEntryReferenceUXML; //Field offset: 0x48
		[SerializeField]
		[UxmlAttribute("fallback")]
		private FallbackBehavior FallbackStateUXML; //Field offset: 0x60
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags TableReferenceUXML_UxmlAttributeFlags; //Field offset: 0x64
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags TableEntryReferenceUXML_UxmlAttributeFlags; //Field offset: 0x65
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags FallbackStateUXML_UxmlAttributeFlags; //Field offset: 0x66

		protected UxmlSerializedData() { }

		public override void Deserialize(object obj) { }

		[Conditional("UNITY_EDITOR")]
		[RegisterUxmlCache]
		public static void Register() { }

	}

	[SerializeField]
	private TableReference m_TableReference; //Field offset: 0x20
	[SerializeField]
	private TableEntryReference m_TableEntryReference; //Field offset: 0x40
	[SerializeField]
	private FallbackBehavior m_FallbackState; //Field offset: 0x58
	[SerializeField]
	private bool m_WaitForCompletion; //Field offset: 0x5C
	internal Locale m_LocaleOverride; //Field offset: 0x60
	private int m_ActivatedCount; //Field offset: 0x68

	public FallbackBehavior FallbackState
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[UxmlAttribute("fallback")]
	internal FallbackBehavior FallbackStateUXML
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal abstract bool ForceSynchronous
	{
		 get { } //Length: 0
	}

	public bool IsEmpty
	{
		 get { } //Length: 122
	}

	public Locale LocaleOverride
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public TableEntryReference TableEntryReference
	{
		 get { } //Length: 21
		 set { } //Length: 157
	}

	[UxmlAttribute("entry")]
	internal TableEntryReference TableEntryReferenceUXML
	{
		 get { } //Length: 21
		 set { } //Length: 203
	}

	public TableReference TableReference
	{
		 get { } //Length: 19
		 set { } //Length: 182
	}

	[UxmlAttribute("table")]
	internal TableReference TableReferenceUXML
	{
		 get { } //Length: 19
		 set { } //Length: 39
	}

	public virtual bool WaitForCompletion
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public LocalizedReference() { }

	protected abstract void Cleanup() { }

	internal BindingResult CreateErrorResult(in BindingContext context, VisitReturnCode errorCode, Type sourceType) { }

	protected internal abstract void ForceUpdate() { }

	public FallbackBehavior get_FallbackState() { }

	internal FallbackBehavior get_FallbackStateUXML() { }

	internal abstract bool get_ForceSynchronous() { }

	public bool get_IsEmpty() { }

	public Locale get_LocaleOverride() { }

	public TableEntryReference get_TableEntryReference() { }

	internal TableEntryReference get_TableEntryReferenceUXML() { }

	public TableReference get_TableReference() { }

	internal TableReference get_TableReferenceUXML() { }

	public virtual bool get_WaitForCompletion() { }

	protected abstract void Initialize() { }

	protected override void OnActivated(in BindingActivationContext context) { }

	public virtual void OnAfterDeserialize() { }

	public virtual void OnBeforeSerialize() { }

	protected override void OnDeactivated(in BindingActivationContext context) { }

	protected abstract void Reset() { }

	public void set_FallbackState(FallbackBehavior value) { }

	internal void set_FallbackStateUXML(FallbackBehavior value) { }

	public void set_LocaleOverride(Locale value) { }

	public void set_TableEntryReference(TableEntryReference value) { }

	internal void set_TableEntryReferenceUXML(TableEntryReference value) { }

	public void set_TableReference(TableReference value) { }

	internal void set_TableReferenceUXML(TableReference value) { }

	public virtual void set_WaitForCompletion(bool value) { }

	public void SetReference(TableReference table, TableEntryReference entry) { }

	public override string ToString() { }

}
