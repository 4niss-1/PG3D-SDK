namespace PGCompany;

public class LoopCustomUiSetter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丈且业不丌丈专丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string path; //Field offset: 0x20
		public string defaultPath; //Field offset: 0x28
		public LoopCustomUiSetter <>4__this; //Field offset: 0x30
		public string prefabName; //Field offset: 0x38
		private IEnumerator<七丒下丕丟丌下丗不> <request>5__2; //Field offset: 0x40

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
		public 丄丈且业不丌丈专丆(int <>1__state) { }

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

	internal enum 业专世丁丗不丌业且
	{
		Now = 0,
		Start = 1,
		Wait = 2,
	}

	[CompilerGenerated]
	private sealed class 丞且上丒丐丒丄丗下
	{
		public LoopCustomUiSetter <>4__this; //Field offset: 0x10
		public string itemId; //Field offset: 0x18
		public int itemIndex; //Field offset: 0x20
		public CategoryNames category; //Field offset: 0x24
		public GameplayLoopType loopType; //Field offset: 0x28
		public bool showTimer; //Field offset: 0x2C
		public Action callbackByEnd; //Field offset: 0x30

		public 丞且上丒丐丒丄丗下() { }

		internal void 丙丅丌丆世世丘七业(GameObject prefab) { }

		internal void 丝专丞东丛专丘丕七(GameObject prefab) { }

	}

	[SerializeField]
	private string _prefabsPrefix; //Field offset: 0x20
	[SerializeField]
	private string _lkeyTimer; //Field offset: 0x28
	private GameObject 三上丅丝丌东丑丁丄; //Field offset: 0x30
	private string 丒丅丅万丐丂丂丐丛; //Field offset: 0x38
	private Action<GameObject> 万丏丐一丞七丞七丂; //Field offset: 0x40

	public LoopCustomUiSetter() { }

	private void 七丅世丈业三丌万专(string 丘专丙丟丌下丝丈丂, int 丒丑丙丒一丁丄世不, CategoryNames 万下专三丟丗与丒丗, GameplayLoopType 丝且丕丛丄下丝东上, bool 七不丛丁一世下下下, Action 且与专与三丞业万丐) { }

	internal void 丅丞与业世七丂万丂(string 丘专丙丟丌下丝丈丂, int 丒丑丙丒一丁丄世不, CategoryNames 万下专三丟丗与丒丗, GameplayLoopType 丝且丕丛丄下丝东上, bool 七不丛丁一世下下下, Action 且与专与三丞业万丐 = null) { }

	internal static 业专世丁丗不丌业且 与丄万丁丌丙丌世世(bool 东丄且丐一三上不三, string 丝丆丟下业世丘丕丞, string 一丆下三万丒世世且) { }

	[IteratorStateMachine(typeof(丄丈且业不丌丈专丆))]
	private IEnumerator 丏东丏丂丙与丞业丙(string 一丆下三万丒世世且, string 丟丞万且万丁丏不不, string 丒丐丙丅专三下不与) { }

	private void 丑与丝业丞丘上丞丟(GameObject 丒业丕七三一世三一, string 丘专丙丟丌下丝丈丂, int 丒丑丙丒一丁丄世不, CategoryNames 万下专三丟丗与丒丗, GameplayLoopType 丝且丕丛丄下丝东上, bool 七不丛丁一世下下下, Action 且与专与三丞业万丐) { }

	private void 且丏下丈丙丙丕丌丏(GameObject 丒业丕七三一世三一) { }

}
