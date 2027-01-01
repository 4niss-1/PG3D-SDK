namespace Rilisoft;

[RequireComponent(typeof(Renderer))]
public class MaterialColorSwitcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 三下丏丕丌上丕专丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MaterialColorSwitcher <>4__this; //Field offset: 0x20
		public int toIdx; //Field offset: 0x28
		public float time; //Field offset: 0x2C
		private Color <startColor>5__2; //Field offset: 0x30
		private Color <color>5__3; //Field offset: 0x40
		private float <elapsed>5__4; //Field offset: 0x50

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
		public 三下丏丕丌上丕专丁(int <>1__state) { }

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

	private bool 万丆丛丕万丗专丏下; //Field offset: 0x20
	private int 丞且丙东万且丆丏丄; //Field offset: 0x24
	private Material 世丐丂丝丄丗丘丐世; //Field offset: 0x28
	public List<Color> Colors; //Field offset: 0x30
	public float ToColorTime; //Field offset: 0x38

	public MaterialColorSwitcher() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Update() { }

	[IteratorStateMachine(typeof(三下丏丕丌上丕专丁))]
	private IEnumerator 丏专丈不三丛丕丏丑(int 且丒世七丐下东丛三, float 丐业丁丞不丕且与七) { }

}
