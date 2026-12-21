namespace Rilisoft;

[RequireComponent(typeof(UIWidget))]
public class DirectionPointer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丐三丝丗上丄丂丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DirectionPointer <>4__this; //Field offset: 0x20
		private float <elapsed>5__2; //Field offset: 0x28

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
		public 不丐三丝丗上丄丂丈(int <>1__state) { }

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

	[SerializeField]
	private 上丝丝一东丙丐丆与 _forPointerType; //Field offset: 0x20
	[Range(0, 3)]
	[SerializeField]
	private float _hideTime; //Field offset: 0x24
	private UIWidget 一三丏丕丕世万丏丙; //Field offset: 0x28
	public bool OutOfRange; //Field offset: 0x30
	[CompilerGenerated]
	private DirectionViewerTarget <上丑丝丟不七丈丆丞>k__BackingField; //Field offset: 0x38

	public bool 七丙业下丐丛与丈业
	{
		 get { } //Length: 80
	}

	private UIWidget 丆世丂丐一上丌丛丐
	{
		private get { } //Length: 141
	}

	public 上丝丝一东丙丐丆与 下丙丑丟且七丈丆丝
	{
		 get { } //Length: 4
	}

	public private DirectionViewerTarget 业丅丌丝东丕丈丗丙
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DirectionPointer() { }

	public 上丝丝一东丙丐丆与 get_ForPointerType() { }

	public bool get_IsInited() { }

	[CompilerGenerated]
	public DirectionViewerTarget get_Target() { }

	public void Hide() { }

	public void TurnOff() { }

	public void TurnOn(DirectionViewerTarget 万丒丂丑丟万七一业) { }

	private UIWidget 与丗丘丐丘且丆丐丕() { }

	[CompilerGenerated]
	private void 丒业丌专丐不丁丅三(DirectionViewerTarget 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(不丐三丝丗上丄丂丈))]
	private IEnumerator 丙丘东丝世万且丂万() { }

}
