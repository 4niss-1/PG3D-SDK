namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Button", 30)]
public class Button : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	[CompilerGenerated]
	private sealed class <OnFinishSubmit>d__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Button <>4__this; //Field offset: 0x20
		private float <fadeTime>5__2; //Field offset: 0x28
		private float <elapsedTime>5__3; //Field offset: 0x2C

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <OnFinishSubmit>d__9(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public class ButtonClickedEvent : UnityEvent
	{

		public ButtonClickedEvent() { }

	}

	[FormerlySerializedAs("onClick")]
	[SerializeField]
	private ButtonClickedEvent m_OnClick; //Field offset: 0x100

	public ButtonClickedEvent onClick
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	protected Button() { }

	public ButtonClickedEvent get_onClick() { }

	[IteratorStateMachine(typeof(<OnFinishSubmit>d__9))]
	private IEnumerator OnFinishSubmit() { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public virtual void OnSubmit(BaseEventData eventData) { }

	private void Press() { }

	public void set_onClick(ButtonClickedEvent value) { }

}
