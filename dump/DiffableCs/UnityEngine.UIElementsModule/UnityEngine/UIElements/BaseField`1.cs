namespace UnityEngine.UIElements;

public abstract class BaseField`1 : BindableElement, INotifyValueChanged<TValueType>, IEditableElement
{
	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits : UxmlTraits
	{
		private UxmlStringAttributeDescription m_Label; //Field offset: 0x0

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static readonly BindingId valueProperty; //Field offset: 0x0
	private static CustomStyleProperty<float> s_LabelBaseMinWidthProperty; //Field offset: 0x0
	private static CustomStyleProperty<float> s_LabelExtraPaddingProperty; //Field offset: 0x0
	private static CustomStyleProperty<float> s_LabelWidthRatioProperty; //Field offset: 0x0
	protected internal static readonly PropertyName serializedPropertyCopyName; //Field offset: 0x0
	private static readonly string inspectorFieldUssClassName; //Field offset: 0x0
	public static readonly string alignedFieldUssClassName; //Field offset: 0x0
	public static readonly string mixedValueLabelUssClassName; //Field offset: 0x0
	protected internal static readonly string mixedValueString; //Field offset: 0x0
	public static readonly string noLabelVariantUssClassName; //Field offset: 0x0
	public static readonly string inputUssClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x0
	internal static readonly BindingId showMixedValueProperty; //Field offset: 0x0
	internal static readonly BindingId labelProperty; //Field offset: 0x0
	public static readonly string labelDraggerVariantUssClassName; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Label <labelElement>k__BackingField; //Field offset: 0x0
	private VisualElement m_CachedInspectorElement; //Field offset: 0x0
	private VisualElement m_CachedContextWidthElement; //Field offset: 0x0
	private bool m_SkipValidation; //Field offset: 0x0
	private Label m_MixedValueLabel; //Field offset: 0x0
	private bool m_ShowMixedValue; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DispatchMode <dispatchMode>k__BackingField; //Field offset: 0x0
	private float m_LabelWidthRatio; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private TValueType m_Value; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action viewDataRestored; //Field offset: 0x0
	internal Action<Expression> expressionEvaluated; //Field offset: 0x0
	private VisualElement m_VisualInput; //Field offset: 0x0
	private float m_LabelBaseMinWidth; //Field offset: 0x0
	private float m_LabelExtraPadding; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action <UnityEngine.UIElements.IEditableElement.editingStarted>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Func<TValueType, TValueType> onValidateValue; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action <UnityEngine.UIElements.IEditableElement.editingEnded>k__BackingField; //Field offset: 0x0

	internal event Func<TValueType, TValueType> onValidateValue
	{
		[CompilerGenerated]
		 add { } //Length: 194
		[CompilerGenerated]
		 remove { } //Length: 194
	}

	internal event Action viewDataRestored
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private protected virtual bool canSwitchToMixedValue
	{
		 get { } //Length: 3
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal DispatchMode dispatchMode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[CreateProperty]
	public string label
	{
		 get { } //Length: 45
		 set { } //Length: 608
	}

	public Label labelElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	protected Label mixedValueLabel
	{
		 get { } //Length: 435
	}

	protected TValueType rawValue
	{
		 get { } //Length: 10
		 set { } //Length: 7
	}

	[CreateProperty]
	public bool showMixedValue
	{
		 get { } //Length: 8
		 set { } //Length: 218
	}

	private Action UnityEngine.UIElements.IEditableElement.editingEnded
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private Action UnityEngine.UIElements.IEditableElement.editingStarted
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CreateProperty]
	public virtual TValueType value
	{
		 get { } //Length: 10
		 set { } //Length: 699
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement visualInput
	{
		 get { } //Length: 10
		 set { } //Length: 402
	}

	private static BaseField`1() { }

	protected BaseField`1(string label, VisualElement visualInput) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal BaseField`1(string label) { }

	[CompilerGenerated]
	internal void add_onValidateValue(Func<TValueType, TValueType> value) { }

	[CompilerGenerated]
	internal void add_viewDataRestored(Action value) { }

	private void AlignLabel() { }

	private Rect ComputeTooltipRect() { }

	internal void EndEditing(EventBase e) { }

	internal virtual bool EqualsCurrentValue(TValueType value) { }

	private protected virtual bool get_canSwitchToMixedValue() { }

	[CompilerGenerated]
	internal DispatchMode get_dispatchMode() { }

	public string get_label() { }

	[CompilerGenerated]
	public Label get_labelElement() { }

	protected Label get_mixedValueLabel() { }

	protected TValueType get_rawValue() { }

	public bool get_showMixedValue() { }

	public virtual TValueType get_value() { }

	internal VisualElement get_visualInput() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(TooltipEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	private void OnAttachToPanel(AttachToPanelEvent e) { }

	private void OnCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	private void OnDetachFromPanel(DetachFromPanelEvent e) { }

	private void OnInspectorFieldGeometryChanged(GeometryChangedEvent e) { }

	internal override void OnViewDataReady() { }

	internal virtual void RegisterEditingCallbacks() { }

	[CompilerGenerated]
	internal void remove_onValidateValue(Func<TValueType, TValueType> value) { }

	[CompilerGenerated]
	internal void remove_viewDataRestored(Action value) { }

	[CompilerGenerated]
	internal void set_dispatchMode(DispatchMode value) { }

	public void set_label(string value) { }

	[CompilerGenerated]
	private void set_labelElement(Label value) { }

	protected void set_rawValue(TValueType value) { }

	public void set_showMixedValue(bool value) { }

	public virtual void set_value(TValueType value) { }

	internal void set_visualInput(VisualElement value) { }

	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	internal void StartEditing(EventBase e) { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.IEditableElement.get_editingEnded() { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.IEditableElement.get_editingStarted() { }

	internal virtual void UnregisterEditingCallbacks() { }

	protected virtual void UpdateMixedValueContent() { }

	internal TValueType ValidatedValue(TValueType value) { }

}
