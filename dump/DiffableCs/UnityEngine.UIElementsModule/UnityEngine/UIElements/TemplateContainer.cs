namespace UnityEngine.UIElements;

[HideInInspector]
[UxmlElement("Instance")]
public class TemplateContainer : BindableElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public override string uxmlName
		{
			 get { } //Length: 44
		}

		public override string uxmlQualifiedName
		{
			 get { } //Length: 120
		}

		public UxmlFactory() { }

		public override string get_uxmlName() { }

		public override string get_uxmlQualifiedName() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits : UxmlTraits
	{
		private UxmlStringAttributeDescription m_Template; //Field offset: 0x90

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	internal static readonly BindingId templateIdProperty; //Field offset: 0x0
	internal const string k_ElementName; //Field offset: 0x0
	internal static readonly BindingId templateSourceProperty; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <templateId>k__BackingField; //Field offset: 0x2D8
	private VisualElement m_ContentContainer; //Field offset: 0x2E0
	private VisualTreeAsset m_TemplateSource; //Field offset: 0x2E8

	public override VisualElement contentContainer
	{
		 get { } //Length: 10
	}

	[CreateProperty(ReadOnly = True)]
	public string templateId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[CreateProperty(ReadOnly = True)]
	public VisualTreeAsset templateSource
	{
		 get { } //Length: 8
		internal set { } //Length: 19
	}

	private static TemplateContainer() { }

	public TemplateContainer() { }

	public TemplateContainer(string templateId) { }

	internal TemplateContainer(string templateId, VisualTreeAsset templateSource) { }

	public override VisualElement get_contentContainer() { }

	[CompilerGenerated]
	public string get_templateId() { }

	public VisualTreeAsset get_templateSource() { }

	[CompilerGenerated]
	private void set_templateId(string value) { }

	internal void set_templateSource(VisualTreeAsset value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetContentContainer(VisualElement content) { }

}
