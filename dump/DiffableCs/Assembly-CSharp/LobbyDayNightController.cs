//Type is in global namespace

public class LobbyDayNightController : MonoBehaviour
{
	internal class MaterialToChange
	{
		public string description; //Field offset: 0x10
		public Color[] cicleColors; //Field offset: 0x18
		public Material[] materials; //Field offset: 0x20
		public Single[] cicleLerp; //Field offset: 0x28
		public bool changecolor; //Field offset: 0x30
		public bool changeLM; //Field offset: 0x31
		[HideInInspector]
		public Color currentColor; //Field offset: 0x34
		[HideInInspector]
		public float currentLerp; //Field offset: 0x44
		public GameObject[] objectsToOnAtNight; //Field offset: 0x48
		[HideInInspector]
		public bool objectsIsActive; //Field offset: 0x50

		public MaterialToChange() { }

	}

	[CompilerGenerated]
	private sealed class 世丗专七丟丟与万丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyDayNightController <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 世丗专七丟丟与万丂(int <>1__state) { }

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

	public MaterialToChange[] matToChange; //Field offset: 0x20
	private float 与专丂丘丆丐丗东七; //Field offset: 0x28
	private float 且不万东丆丒丝下丛; //Field offset: 0x2C
	private float 丆丘丈丆东丞丑丛丌; //Field offset: 0x30

	public LobbyDayNightController() { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(世丗专七丟丟与万丂))]
	private IEnumerator 三业丆且丆上丙上丒() { }

	private void 专丂丁丄七丘东且丁(GameObject[] 东丂东下丂与下丂与, bool 丟丁丈世丒丌上世丄) { }

}
