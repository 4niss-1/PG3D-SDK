namespace Rilisoft;

[RequireComponent(typeof(Renderer))]
public class MaterialColorSwitcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丐丘丑上丂丞丑七丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MaterialColorSwitcher <>4__this; //Field offset: 0x20
		public int toIdx; //Field offset: 0x28
		public float time; //Field offset: 0x2C
		private Color <startColor>5__2; //Field offset: 0x30
		private Color <color>5__3; //Field offset: 0x40
		private float <elapsed>5__4; //Field offset: 0x50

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
		public 丐丘丑上丂丞丑七丝(int <>1__state) { }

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

	private bool 一万丟丅丌丆丐万丌; //Field offset: 0x20
	private int 一丏专丛专七丂丅三; //Field offset: 0x24
	private Material 万且丈丅丈丒专业一; //Field offset: 0x28
	public List<Color> Colors; //Field offset: 0x30
	public float ToColorTime; //Field offset: 0x38

	public MaterialColorSwitcher() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丐丘丑上丂丞丑七丝))]
	private IEnumerator 丗万业丏丒丄丙一万(int 丏丄不丟丆一丙不万, float 丄且丙丐上丞丅且丅) { }

}
