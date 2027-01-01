namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public abstract class TextValueField`1 : IValueField<TValueType>
{
	protected abstract class TextValueInput
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private string <formatString>k__BackingField; //Field offset: 0x0

		protected abstract string allowedCharacters
		{
			 get { } //Length: 0
		}

		public string formatString
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 19
		}

		private TextValueField<TValueType> textValueFieldParent
		{
			 get { } //Length: 146
		}

		protected TextValueInput() { }

		internal override bool AcceptCharacter(char c) { }

		public abstract void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue) { }

		protected abstract string get_allowedCharacters() { }

		[CompilerGenerated]
		public string get_formatString() { }

		private TextValueField<TValueType> get_textValueFieldParent() { }

		[CompilerGenerated]
		public void set_formatString(string value) { }

		public void StartDragging() { }

		public void StopDragging() { }

		protected override TValueType StringToValue(string str) { }

		protected abstract string ValueToString(TValueType value) { }

	}

	internal static readonly BindingId formatStringProperty; //Field offset: 0x0
	internal static readonly BindingId supportExpressionsProperty; //Field offset: 0x0
	private BaseFieldMouseDragger m_Dragger; //Field offset: 0x0
	private bool m_ForceUpdateDisplay; //Field offset: 0x0
	private bool m_SupportExpressions; //Field offset: 0x0

	[CreateProperty]
	public string formatString
	{
		 get { } //Length: 136
		 set { } //Length: 583
	}

	[CreateProperty]
	public bool supportExpressions
	{
		 get { } //Length: 8
		 set { } //Length: 147
	}

	private TextValueInput<TValueType> textValueInput
	{
		 get { } //Length: 137
	}

	private static TextValueField`1() { }

	protected TextValueField`1(string label, int maxLength, TextValueInput<TValueType> textValueInput) { }

	protected void AddLabelDragger() { }

	public abstract void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue) { }

	internal virtual bool CanTryParse(string textString) { }

	private void EnableLabelDragger(bool enable) { }

	public string get_formatString() { }

	public bool get_supportExpressions() { }

	private TextValueInput<TValueType> get_textValueInput() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(BlurEvent), typeof(FocusEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	private void OnIsReadOnlyChanged(bool newValue) { }

	internal override void OnViewDataReady() { }

	internal override void RegisterEditingCallbacks() { }

	public void set_formatString(string value) { }

	public void set_supportExpressions(bool value) { }

	public override void SetValueWithoutNotify(TValueType newValue) { }

	public void StartDragging() { }

	public void StopDragging() { }

	internal override void UnregisterEditingCallbacks() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal override void UpdateTextFromValue() { }

	internal override void UpdateValueFromText() { }

}
