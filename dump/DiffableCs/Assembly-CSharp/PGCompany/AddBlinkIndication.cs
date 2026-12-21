namespace PGCompany;

[RequireComponent(typeof(UILabel))]
[RequireComponent(typeof(UISprite))]
public class AddBlinkIndication : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 上丌丆不丞丗丗丘且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AddBlinkIndication <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 上丌丆不丞丗丗丘且(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public Color normalColor; //Field offset: 0x50
	public Color blinkColor; //Field offset: 0x60
	public bool stopBlinkingOnEnable; //Field offset: 0x70
	private string 与丆丈丆世专丏东万; //Field offset: 0x78
	private UISprite 丏丏下一丝丈一三业; //Field offset: 0x80

	private UISprite 业丐丘丂丘丞东丘下
	{
		private get { } //Length: 153
	}

	public AddBlinkIndication() { }

	public void Indicate() { }

	[IteratorStateMachine(typeof(上丌丆不丞丗丗丘且))]
	private IEnumerator 万专丘丝且丝丙东丟() { }

	private UISprite 丝丟丅一丞业丆丒丆() { }

}
