namespace Rilisoft;

[RequireComponent(typeof(UIWidget))]
public class DirectionPointer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丘世丒丟与世丐丙东 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DirectionPointer <>4__this; //Field offset: 0x20
		private float <elapsed>5__2; //Field offset: 0x28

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
		public 丘世丒丟与世丐丙东(int <>1__state) { }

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

	[SerializeField]
	private 丂丟丒丑东上万专丌 _forPointerType; //Field offset: 0x20
	[Range(0, 3)]
	[SerializeField]
	private float _hideTime; //Field offset: 0x24
	private UIWidget 丒与丟世丛丁三与丒; //Field offset: 0x28
	public bool OutOfRange; //Field offset: 0x30
	[CompilerGenerated]
	private DirectionViewerTarget <且丌丗丌丘与丆丑丟>k__BackingField; //Field offset: 0x38

	public DirectionViewerTarget 一上丛丆丅丈业丁丐
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public 丂丟丒丑东上万专丌 上丌不业丌丐丏丅丅
	{
		 get { } //Length: 4
	}

	public bool 丑三与下且与且丒丂
	{
		 get { } //Length: 80
	}

	private UIWidget 丕上丅丞业东丟东丌
	{
		 get { } //Length: 141
	}

	public DirectionPointer() { }

	public 丂丟丒丑东上万专丌 get_ForPointerType() { }

	public bool get_IsInited() { }

	[CompilerGenerated]
	public DirectionViewerTarget get_Target() { }

	public void Hide() { }

	public void TurnOff() { }

	public void TurnOn(DirectionViewerTarget 世丁万丄上丗万业丘) { }

	[CompilerGenerated]
	private void 与丗丞丝下丆三一丄(DirectionViewerTarget 丁丗世下七丒丑丏丒) { }

	private UIWidget 专一丕丂丈丐丈丒丘() { }

	[IteratorStateMachine(typeof(丘世丒丟与世丐丙东))]
	private IEnumerator 丛与丆丝丆万且丝丘() { }

}
