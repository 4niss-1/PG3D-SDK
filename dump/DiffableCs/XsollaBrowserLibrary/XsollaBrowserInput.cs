//Type is in global namespace

public class XsollaBrowserInput : XsollaBrowserBaseModule, IXsollaBrowserInput
{
	private class KeyboardClass : IXsollaBrowserKeyboardInput
	{
		private readonly IBrowserDriver driver; //Field offset: 0x10

		public KeyboardClass(IBrowserDriver driver) { }

		private void IXsollaBrowserKeyboardInput.KeyDown(string key, Action<string> callback) { }

		private void IXsollaBrowserKeyboardInput.KeyUp(string key, Action<string> callback) { }

		private void IXsollaBrowserKeyboardInput.PressKey(string key, Action<string> callback) { }

	}

	private class MouseClass : IXsollaBrowserMouseInput
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public Action<Vector2> callback; //Field offset: 0x10

			public <>c__DisplayClass2_0() { }

			internal void <IXsollaBrowserMouseInput.Click>b__0(decimal _x, decimal _y) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public Action<Vector2> callback; //Field offset: 0x10

			public <>c__DisplayClass3_0() { }

			internal void <IXsollaBrowserMouseInput.MoveTo>b__0(decimal _x, decimal _y) { }

		}

		private readonly IBrowserDriver driver; //Field offset: 0x10

		public MouseClass(IBrowserDriver driver) { }

		private void IXsollaBrowserMouseInput.Click(Vector2 coordinates, Action<Vector2> callback) { }

		private void IXsollaBrowserMouseInput.MoveTo(Vector2 coordinates, Action<Vector2> callback) { }

	}

	private IXsollaBrowserMouseInput mouse; //Field offset: 0x40
	private IXsollaBrowserKeyboardInput keyboard; //Field offset: 0x48

	private IXsollaBrowserKeyboardInput IXsollaBrowserInput.Keyboard
	{
		 get { } //Length: 136
	}

	private IXsollaBrowserMouseInput IXsollaBrowserInput.Mouse
	{
		 get { } //Length: 136
	}

	public XsollaBrowserInput() { }

	private IXsollaBrowserKeyboardInput IXsollaBrowserInput.get_Keyboard() { }

	private IXsollaBrowserMouseInput IXsollaBrowserInput.get_Mouse() { }

}
