namespace Rilisoft;

public class GameEventProgressBar : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丒丛丐世丐业丞丄丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventProgressBar <>4__this; //Field offset: 0x20
		private Vector3 <fillScale>5__2; //Field offset: 0x28
		private float <totalDifference>5__3; //Field offset: 0x34
		private float <newScaleDirectionX>5__4; //Field offset: 0x38
		private bool <canContinue>5__5; //Field offset: 0x3C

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
		public 丒丛丐世丐业丞丄丝(int <>1__state) { }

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

	private Action 三上一丞专一丆与丛; //Field offset: 0x20
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <万丞丑丞下三丒丄丐>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private UIWidget _backgroundWidget; //Field offset: 0x30
	[SerializeField]
	private UIWidget _fillWidget; //Field offset: 0x38
	[SerializeField]
	private UIWidget _fillBackWidget; //Field offset: 0x40
	[SerializeField]
	private GameObject _delimerObject; //Field offset: 0x48
	[SerializeField]
	private UILabel _progressLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel _headerLabel; //Field offset: 0x58
	[SerializeField]
	private string _headerLocalizationKey; //Field offset: 0x60
	[SerializeField]
	private bool _showHeader; //Field offset: 0x68
	[SerializeField]
	private float _fillSpeed; //Field offset: 0x6C

	public 丁不一丒丂丗丆东丂 丁不一丒丂丗丆东丂
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private int 丈丁三世丐不丄丒丂
	{
		 get { } //Length: 63
	}

	private int 丝丌东丑丗丑丞丞上
	{
		 get { } //Length: 29
	}

	public GameEventProgressBar() { }

	[CompilerGenerated]
	public 丁不一丒丂丗丆东丂 get_GameEvent() { }

	public void SetPossibleProgress(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, bool 丆专丒丑世七专丆丛 = true) { }

	public void UpdateFill(Action 东丆丞丞丌东世上丂) { }

	public void UpdateView(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, bool 三丌丛丙业万丁不丒 = false) { }

	private void 丅专丂丁丒丄丛丛丌() { }

	[IteratorStateMachine(typeof(丒丛丐世丐业丞丄丝))]
	private IEnumerator 上且丒丌丘丛丁且丗() { }

	[CompilerGenerated]
	private void 丌丂下丛万丈世丟丑(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

	private void 丒且丐不丛业上丈下(Vector3 一丑丛丒丁丗丛丝丏) { }

	private Vector3 丒业三丕丏丈且丑七(int 丈丌丛丘业丕专三丛 = 0, bool 不丈丌丁丞丙丛丟丂 = false) { }

	internal static bool 丗丛七世东丅丅不丒(不专丗丞丅丒丝丆丈 丏丁丁上丕丘丟丁丂, bool 丏丌业丞下丂不七七, int 业丝七丙丈丙丟上不) { }

	internal static bool 丗丛七世东丅丅不丒(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东) { }

	private int 丙且丟丂丐丝七丟一() { }

	private int 丛丂万三不丞世世一() { }

}
