//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	internal sealed class 一万不丛丌业丐丝丙 : MulticastDelegate
	{

		public 一万不丛丌业丐丝丙(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, bool 且专丆丑与丂丟不与, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与, bool 且专丆丑与丂丟不与) { }

	}

	internal sealed class 三下丂三上七丅丈丗 : MulticastDelegate
	{

		public 三下丂三上七丅丈丗(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与) { }

	}

	internal sealed class 丒丅丆丈一一丙丒专 : MulticastDelegate
	{

		public 丒丅丆丈一一丙丒专(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, Vector2 世丙丅丙业丛七丆上, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与, Vector2 世丙丅丙业丛七丆上) { }

	}

	internal sealed class 专丁与丏丄丝且上世 : MulticastDelegate
	{

		public 专丁与丏丄丝且上世(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, float 世丙丅丙业丛七丆上, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与, float 世丙丅丙业丛七丆上) { }

	}

	internal sealed class 丗且丑丏世丕七丄丕 : MulticastDelegate
	{

		public 丗且丑丏世丕七丄丕(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, GameObject 丅丆丏丄七丂丑世七, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与, GameObject 丅丆丏丄七丂丑世七) { }

	}

	internal sealed class 丝丛丗丙上七东丂世 : MulticastDelegate
	{

		public 丝丛丗丙上七东丂世(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, KeyCode 一且丂业丕万且丆与, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与, KeyCode 一且丂业丕万且丆与) { }

	}

	public object parameter; //Field offset: 0x20
	public 三下丂三上七丅丈丗 onSubmit; //Field offset: 0x28
	public 三下丂三上七丅丈丗 onClick; //Field offset: 0x30
	public 三下丂三上七丅丈丗 onDoubleClick; //Field offset: 0x38
	public 一万不丛丌业丐丝丙 onHover; //Field offset: 0x40
	public 一万不丛丌业丐丝丙 onPress; //Field offset: 0x48
	public 一万不丛丌业丐丝丙 onSelect; //Field offset: 0x50
	public 专丁与丏丄丝且上世 onScroll; //Field offset: 0x58
	public 三下丂三上七丅丈丗 onDragStart; //Field offset: 0x60
	public 丒丅丆丈一一丙丒专 onDrag; //Field offset: 0x68
	public 丒丅丆丈一一丙丒专 onMovedThumb; //Field offset: 0x70
	public 三下丂三上七丅丈丗 onDragOver; //Field offset: 0x78
	public 三下丂三上七丅丈丗 onDragOut; //Field offset: 0x80
	public 三下丂三上七丅丈丗 onDragEnd; //Field offset: 0x88
	public 丗且丑丏世丕七丄丕 onDrop; //Field offset: 0x90
	public 丝丛丗丙上七东丂世 onKey; //Field offset: 0x98
	public 一万不丛丌业丐丝丙 onTooltip; //Field offset: 0xA0

	private bool 丗丙丒不丄丐丁丙下
	{
		private get { } //Length: 243
	}

	public UIEventListener() { }

	public static UIEventListener Get(GameObject 东丂东下丂与下丂与) { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnDrag(Vector2 delta) { }

	private void OnDragEnd() { }

	private void OnDragOut() { }

	private void OnDragOver() { }

	private void OnDragStart() { }

	private void OnDrop(GameObject go) { }

	private void OnHover(bool isOver) { }

	private void OnKey(KeyCode key) { }

	private void OnMovedThumb(Vector2 delta) { }

	private void OnPress(bool isPressed) { }

	private void OnScroll(float delta) { }

	private void OnSelect(bool selected) { }

	private void OnSubmit() { }

	private void OnTooltip(bool show) { }

	private bool 丏上丐七丂丏丂丑丅() { }

}
