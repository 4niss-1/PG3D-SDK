namespace PGCompany;

[RequireComponent(typeof(UISprite))]
[RequireComponent(typeof(UILabel))]
public class AddBlinkIndication : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 东丅七丞上与丘丒丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AddBlinkIndication <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 东丅七丞上与丘丒丅(int <>1__state) { }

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

	public Color normalColor; //Field offset: 0x50
	public Color blinkColor; //Field offset: 0x60
	public bool stopBlinkingOnEnable; //Field offset: 0x70
	private string 专丑丆丙丞丄七丁丈; //Field offset: 0x78
	private UISprite 业丗专丌丟一丄丘丁; //Field offset: 0x80

	private UISprite 东且下丆丌专七上丒
	{
		 get { } //Length: 153
	}

	public AddBlinkIndication() { }

	public void Indicate() { }

	private UISprite 丝丂丈丛上丂与丗丒() { }

	[IteratorStateMachine(typeof(东丅七丞上与丘丒丅))]
	private IEnumerator 丟丙与丈丅丞东专丗() { }

}
