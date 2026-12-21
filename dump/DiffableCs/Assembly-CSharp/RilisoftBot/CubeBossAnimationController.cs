namespace RilisoftBot;

internal class CubeBossAnimationController : MonoBehaviour
{
	internal class CubeBossSide
	{
		public 丗丂东丒丝丂丆丏丆 cubeColor; //Field offset: 0x10
		public BaseBot botLogic; //Field offset: 0x18

		public CubeBossSide() { }

	}

	[CompilerGenerated]
	private sealed class 丏七丈丗七一下丕且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CubeBossAnimationController <>4__this; //Field offset: 0x20
		public 丗丂东丒丝丂丆丏丆 chooseColor; //Field offset: 0x28
		private bool <speedAnimate>5__2; //Field offset: 0x2C
		private string <chooseColorString>5__3; //Field offset: 0x30
		private string <colorString>5__4; //Field offset: 0x38
		private string <animString>5__5; //Field offset: 0x40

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
		public 丏七丈丗七一下丕且(int <>1__state) { }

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

	public enum 丗丂东丒丝丂丆丏丆 : int
	{
		none = 0,
		red = 1,
		blue = 2,
		green = 3,
		yellow = 4,
	}

	private 丗丂东丒丝丂丆丏丆 丅丌丑下丈丒丐万丑; //Field offset: 0x20
	public BotAiController controller; //Field offset: 0x28
	public SwitchLogicBaseBot baseLogic; //Field offset: 0x30
	public Animation animation; //Field offset: 0x38
	private 丗丂东丒丝丂丆丏丆 丑丐丈丁丒丑丝专七; //Field offset: 0x40
	private float 丄且丙丐上丞丅且丅; //Field offset: 0x44
	public List<CubeBossSide> listBossSide; //Field offset: 0x48

	public CubeBossAnimationController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void 丌丕东丁且下丌丛万(BaseBot 东专丄万与丗丌且丄) { }

	internal void 丌丕东丁且下丌丛万(丗丂东丒丝丂丆丏丆 丞与丞丄丟丏三丞丞) { }

	private void 专丝丛丁不丏万丑万() { }

	[IteratorStateMachine(typeof(丏七丈丗七一下丕且))]
	internal IEnumerator 专丝丛丁不丏万丑万(丗丂东丒丝丂丆丏丆 丑丐丈丁丒丑丝专七) { }

	internal void 丛丏丂且七丒丕业业() { }

}
