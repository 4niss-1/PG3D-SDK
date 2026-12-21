namespace PGCompany;

public class LoopCustomUiSetter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丗七丁丏三丂丏丕
	{
		public LoopCustomUiSetter <>4__this; //Field offset: 0x10
		public string itemId; //Field offset: 0x18
		public int itemIndex; //Field offset: 0x20
		public CategoryNames category; //Field offset: 0x24
		public GameplayLoopType loopType; //Field offset: 0x28
		public bool showTimer; //Field offset: 0x2C
		public Action callbackByEnd; //Field offset: 0x30

		public 丅丗七丁丏三丂丏丕() { }

		internal void 丛丅东丟丙丕丅且丄(GameObject prefab) { }

		internal void 丟专业业丏不三丙七(GameObject prefab) { }

	}

	public enum 丌丛丂丈丟世丗东丗 : int
	{
		Now = 0,
		Start = 1,
		Wait = 2,
	}

	[CompilerGenerated]
	private sealed class 丘万专与东与丐丟东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string path; //Field offset: 0x20
		public string defaultPath; //Field offset: 0x28
		public LoopCustomUiSetter <>4__this; //Field offset: 0x30
		public string prefabName; //Field offset: 0x38
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__2; //Field offset: 0x40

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
		public 丘万专与东与丐丟东(int <>1__state) { }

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
	private string _prefabsPrefix; //Field offset: 0x20
	[SerializeField]
	private string _lkeyTimer; //Field offset: 0x28
	private GameObject 万丝一丝丐七丄上丛; //Field offset: 0x30
	private string 丗丙丏上丐丙丟丏丕; //Field offset: 0x38
	private Action<GameObject> 上丄丘丄丈三丏丟专; //Field offset: 0x40

	public LoopCustomUiSetter() { }

	private void 万丞下丑世丄丕丌七(string 丅丅丈东三丈且东世, int 丟与万万一且丆丒丒, CategoryNames 丌丌下一丒不丒丌业, GameplayLoopType 丟丅三丅一丈七丐丞, bool 一丆丅业丅下丕万丂, Action 丑业丁不丟与丆丕不) { }

	[IteratorStateMachine(typeof(丘万专与东与丐丟东))]
	private IEnumerator 丐丟丞丑丝上丄下丐(string 丐业三三丛丙丗丁丟, string 与丐丒丒与专上丕东, string 丐丅丁丅丒丆东下且) { }

	private void 且丛丟一丗丛丗业与(GameObject 丆丅丐丌丄世丁丟且, string 丅丅丈东三丈且东世, int 丟与万万一且丆丒丒, CategoryNames 丌丌下一丒不丒丌业, GameplayLoopType 丟丅三丅一丈七丐丞, bool 一丆丅业丅下丕万丂, Action 丑业丁不丟与丆丕不) { }

	internal static 丌丛丂丈丟世丗东丗 丕业丝丅丟上丌丒丑(bool 丑丈丌东丄丟丁万丞, string 丑三三丗七丙丈七不, string 丐业三三丛丙丗丁丟) { }

	internal void 丘丅业丅不丑丟丗丟(string 丅丅丈东三丈且东世, int 丟与万万一且丆丒丒, CategoryNames 丌丌下一丒不丒丌业, GameplayLoopType 丟丅三丅一丈七丐丞, bool 一丆丅业丅下丕万丂, Action 丑业丁不丟与丆丕不 = null) { }

	private void 业丄丕东丟三丞丆丞(GameObject 丆丅丐丌丄世丁丟且) { }

}
