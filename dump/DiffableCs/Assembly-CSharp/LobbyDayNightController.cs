//Type is in global namespace

public class LobbyDayNightController : MonoBehaviour
{
	public class MaterialToChange
	{
		public string description; //Field offset: 0x10
		public Color[] cicleColors; //Field offset: 0x18
		public Material[] materials; //Field offset: 0x20
		public float[] cicleLerp; //Field offset: 0x28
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
	private sealed class 世丈丈丝丗丒业丏世 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyDayNightController <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 世丈丈丝丗丒业丏世(int <>1__state) { }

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

	public MaterialToChange[] matToChange; //Field offset: 0x20
	private float 东丐丏丏丘丈丁丐丕; //Field offset: 0x28
	private float 丟与丒丝丌世且下万; //Field offset: 0x2C
	private float 世业与丏下下不丆与; //Field offset: 0x30

	public LobbyDayNightController() { }

	private void Start() { }

	private void Update() { }

	private void 丏不丄七丆下丅世丟(GameObject[] 七丙丛丕丘七且丒不, bool 业专丅专丂丙丘丁丐) { }

	[IteratorStateMachine(typeof(世丈丈丝丗丒业丏世))]
	private IEnumerator 丐丆专丑万丟专世丏() { }

}
