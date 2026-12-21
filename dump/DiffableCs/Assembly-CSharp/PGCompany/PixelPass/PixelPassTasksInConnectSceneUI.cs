namespace PGCompany.PixelPass;

internal sealed class PixelPassTasksInConnectSceneUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丘丒三丁丑丞丗丁丂, Boolean> <>9__12_0; //Field offset: 0x8
		public static Predicate<丘丒三丁丑丞丗丁丂> <>9__12_1; //Field offset: 0x10
		public static Func<丘丒三丁丑丞丗丁丂, Boolean> <>9__12_2; //Field offset: 0x18
		public static Func<丘丒三丁丑丞丗丁丂, Boolean> <>9__12_3; //Field offset: 0x20
		public static Func<丘丒三丁丑丞丗丁丂, Boolean> <>9__12_4; //Field offset: 0x28
		public static Func<丘丒三丁丑丞丗丁丂, Boolean> <>9__12_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 丄一丟不东丝丟三一(丘丒三丁丑丞丗丁丂 task) { }

		internal bool 万一丌丛丝丒世万丆(丘丒三丁丑丞丗丁丂 task) { }

		internal bool 三丘世万丛万丘丐丁(丘丒三丁丑丞丗丁丂 task) { }

		internal bool 丘丑一且一丐一不下(丘丒三丁丑丞丗丁丂 task) { }

		internal bool 业丘丆丛丂万下东三(丘丒三丁丑丞丗丁丂 task) { }

		internal bool 东丒丁不丟丐丗上丟(丘丒三丁丑丞丗丁丂 task) { }

	}

	[CompilerGenerated]
	private sealed class 丌丑东三丗专上丌丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PixelPassTasksInConnectSceneUI <>4__this; //Field offset: 0x20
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
		public 丌丑东三丗专上丌丏(int <>1__state) { }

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
	private 三丝七专业七七丛丆 丟万丘业下下丂丑丘; //Field offset: 0x80
	private Coroutine 世丌丙丙七上丒丈丙; //Field offset: 0x88
	private List<丘丒三丁丑丞丗丁丂> 丆专丟三丌专与七丏; //Field offset: 0x90
	private 丘丒三丁丑丞丗丁丂 丅专与丕七丘丙丄上; //Field offset: 0x98
	private int 丘与丐丆一丌丘上丒; //Field offset: 0xA0

	public PixelPassTasksInConnectSceneUI() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToBuyPremium() { }

	public void U_GoToTask() { }

	private void 一丈丌丁一世丐丞丝() { }

	private void 丁丟且三专东丆丗世() { }

	[IteratorStateMachine(typeof(丌丑东三丗专上丌丏))]
	private IEnumerator 七丟丒丙一丐丂七七() { }

	private void 丒丝专下专丐丛丛专() { }

	private void 世不丛丑一丈丂丛丕(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

}
