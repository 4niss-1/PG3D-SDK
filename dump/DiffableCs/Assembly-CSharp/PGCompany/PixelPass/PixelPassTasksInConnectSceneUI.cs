namespace PGCompany.PixelPass;

internal sealed class PixelPassTasksInConnectSceneUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丌世丝且丙上丂东东, bool> <>9__12_0; //Field offset: 0x8
		public static Predicate<丌世丝且丙上丂东东> <>9__12_1; //Field offset: 0x10
		public static Func<丌世丝且丙上丂东东, bool> <>9__12_2; //Field offset: 0x18
		public static Func<丌世丝且丙上丂东东, bool> <>9__12_3; //Field offset: 0x20
		public static Func<丌世丝且丙上丂东东, bool> <>9__12_4; //Field offset: 0x28
		public static Func<丌世丝且丙上丂东东, bool> <>9__12_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 一专丕丐且丑丕三丘(丌世丝且丙上丂东东 task) { }

		internal bool 丁丛丝丄与丏丙且不(丌世丝且丙上丂东东 task) { }

		internal bool 丂东丈丛丈丁不丁丐(丌世丝且丙上丂东东 task) { }

		internal bool 丆丈丗丏七一下丁丟(丌世丝且丙上丂东东 task) { }

		internal bool 丐丞丄上万世丑且丆(丌世丝且丙上丂东东 task) { }

		internal bool 丕上丗丄丈丁与世丌(丌世丝且丙上丂东东 task) { }

	}

	[CompilerGenerated]
	private sealed class 丂业且业与丟一丕丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PixelPassTasksInConnectSceneUI <>4__this; //Field offset: 0x20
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
		public 丂业且业与丟一丕丐(int <>1__state) { }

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
	private GameObject _buyPremiumGO; //Field offset: 0x50
	[SerializeField]
	private GameObject _lockGO; //Field offset: 0x58
	[SerializeField]
	private UILabel _lockLabel; //Field offset: 0x60
	[SerializeField]
	private PixelPassTaskView _taskView; //Field offset: 0x68
	[SerializeField]
	private float _seconds; //Field offset: 0x70
	[SerializeField]
	private GuiApplyersGroup _guiApplyersGroup; //Field offset: 0x78
	private 东丒丗三丒丈下一专 不丁丌丝上与丅世一; //Field offset: 0x80
	private Coroutine 丘不世丙万专丆丂丗; //Field offset: 0x88
	private List<丌世丝且丙上丂东东> 丛丛业不丟下且世丙; //Field offset: 0x90
	private 丌世丝且丙上丂东东 丟万丆三丈丂与丄丟; //Field offset: 0x98
	private int 专丞与丂丌丝丕专丏; //Field offset: 0xA0

	public PixelPassTasksInConnectSceneUI() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToBuyPremium() { }

	public void U_GoToTask() { }

	private void 丁一万东丗与丕业且(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丆一专丝丒丗丄世一() { }

	[IteratorStateMachine(typeof(丂业且业与丟一丕丐))]
	private IEnumerator 丆世丘丅丅丂不丏丗() { }

	private void 丌丒丆七丅丘丙丈丗() { }

	private void 丞专丐丝丆专丈丈下() { }

}
