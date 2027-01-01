//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	public delegate 一丈下丅丟丂丁世丟
	{

		public 一丈下丅丟丂丁世丟(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世) { }

	}

	public delegate 一三丙丈丐丗东丝丏
	{

		public 一三丙丈丐丗东丝丏(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, GameObject 丛且丈丕丅上下世不, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, GameObject 丛且丈丕丅上下世不) { }

	}

	public delegate 七三七丁丌丛下丒且
	{

		public 七三七丁丌丛下丒且(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, float 丝丛丑七丝丁丌三世, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, float 丝丛丑七丝丁丌三世) { }

	}

	public delegate 下世丟丗东丅不且专
	{

		public 下世丟丗东丅不且专(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, bool 下上丞丐专三丁三丕, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, bool 下上丞丐专三丁三丕) { }

	}

	public delegate 丘丝且丑万丟丗丁丙
	{

		public 丘丝且丑万丟丗丁丙(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不) { }

	}

	public delegate 丞一万一丄上丘丁万
	{

		public 丞一万一丄上丘丁万(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, KeyCode 丈丟丐与三丕丈万七, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, KeyCode 丈丟丐与三丕丈万七) { }

	}

	public object parameter; //Field offset: 0x20
	public 丘丝且丑万丟丗丁丙 onSubmit; //Field offset: 0x28
	public 丘丝且丑万丟丗丁丙 onClick; //Field offset: 0x30
	public 丘丝且丑万丟丗丁丙 onDoubleClick; //Field offset: 0x38
	public 下世丟丗东丅不且专 onHover; //Field offset: 0x40
	public 下世丟丗东丅不且专 onPress; //Field offset: 0x48
	public 下世丟丗东丅不且专 onSelect; //Field offset: 0x50
	public 七三七丁丌丛下丒且 onScroll; //Field offset: 0x58
	public 丘丝且丑万丟丗丁丙 onDragStart; //Field offset: 0x60
	public 一丈下丅丟丂丁世丟 onDrag; //Field offset: 0x68
	public 一丈下丅丟丂丁世丟 onMovedThumb; //Field offset: 0x70
	public 丘丝且丑万丟丗丁丙 onDragOver; //Field offset: 0x78
	public 丘丝且丑万丟丗丁丙 onDragOut; //Field offset: 0x80
	public 丘丝且丑万丟丗丁丙 onDragEnd; //Field offset: 0x88
	public 一三丙丈丐丗东丝丏 onDrop; //Field offset: 0x90
	public 丞一万一丄上丘丁万 onKey; //Field offset: 0x98
	public 下世丟丗东丅不且专 onTooltip; //Field offset: 0xA0

	private bool 丅丐丟丙丞下七丅丗
	{
		 get { } //Length: 243
	}

	public UIEventListener() { }

	public static UIEventListener Get(GameObject 七丙丛丕丘七且丒不) { }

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

	private bool 丆丝三丏万下丑且不() { }

}
