namespace RilisoftBot;

internal class CubeBossAnimationController : MonoBehaviour
{
	public class CubeBossSide
	{
		public 丏丈丒丌不专世丌与 cubeColor; //Field offset: 0x10
		public BaseBot botLogic; //Field offset: 0x18

		public CubeBossSide() { }

	}

	internal enum 丏丈丒丌不专世丌与
	{
		none = 0,
		red = 1,
		blue = 2,
		green = 3,
		yellow = 4,
	}

	[CompilerGenerated]
	private sealed class 丘三丙丆丟丄万丁三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CubeBossAnimationController <>4__this; //Field offset: 0x20
		public 丏丈丒丌不专世丌与 chooseColor; //Field offset: 0x28
		private bool <speedAnimate>5__2; //Field offset: 0x2C
		private string <chooseColorString>5__3; //Field offset: 0x30
		private string <colorString>5__4; //Field offset: 0x38
		private string <animString>5__5; //Field offset: 0x40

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
		public 丘三丙丆丟丄万丁三(int <>1__state) { }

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

	private 丏丈丒丌不专世丌与 丘丙下丆丌丁东丌丟; //Field offset: 0x20
	public BotAiController controller; //Field offset: 0x28
	public SwitchLogicBaseBot baseLogic; //Field offset: 0x30
	public Animation animation; //Field offset: 0x38
	private 丏丈丒丌不专世丌与 丝丘丟下世上不丏丘; //Field offset: 0x40
	private float 丐业丁丞不丕且与七; //Field offset: 0x44
	public List<CubeBossSide> listBossSide; //Field offset: 0x48

	public CubeBossAnimationController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void 丄业丒丒三下三丒丗() { }

	internal void 三丞丕丏丅三业三世(BaseBot 七丁万世丂业丒丌丗) { }

	internal void 三丞丕丏丅三业三世(丏丈丒丌不专世丌与 上七丏丝丕丞上丐三) { }

	private void 丘业三丙与丘不丂七() { }

	[IteratorStateMachine(typeof(丘三丙丆丟丄万丁三))]
	internal IEnumerator 丘业三丙与丘不丂七(丏丈丒丌不专世丌与 丝丘丟下世上不丏丘) { }

}
