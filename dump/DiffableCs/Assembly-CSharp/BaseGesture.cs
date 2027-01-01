//Type is in global namespace

internal class BaseGesture : PGBehaviour
{
	[CompilerGenerated]
	private Action 不丞下三丅丛不下丒; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丞丒丁三业七上一丐; //Field offset: 0x58
	public UIRect uiRect; //Field offset: 0x60
	protected List<int> 上丟上丘丘丂丂上业; //Field offset: 0x68
	protected bool 下丑下丏丘下万业七; //Field offset: 0x70
	private bool 丛且丞丈丟与丁丛丙; //Field offset: 0x71

	public event Action 不丞下三丅丛不下丒
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丞丒丁三业七上一丐
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public virtual bool 丒下丞丙丁丙上世丘
	{
		 get { } //Length: 5
	}

	public BaseGesture() { }

	[CompilerGenerated]
	public void add_onEnd(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onStart(Action 丁丗世下七丒丑丏丒) { }

	public virtual void CancelGesture() { }

	public virtual bool get_Occurring() { }

	public Nullable<Touch> GetTouch(int 丒丐丑万丝丗七丕丑) { }

	protected virtual void LateUpdate() { }

	protected virtual void OnApplicationFocus(bool 丙且丐与丏丕业丂三) { }

	protected virtual void OnApplicationPause(bool 上丙丁三丄丈丘丞丞) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_onEnd(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onStart(Action 丁丗世下七丒丑丏丒) { }

	private void 三世丗丘丆丁丞丏不(Touch 丒丂丏丒丘专下专丈) { }

	protected virtual void 三丟丄上三丁丐丄丌(Touch 丒丂丏丒丘专下专丈) { }

	protected virtual void 丏业丌丗专万丄丛世(Touch 丒丂丏丒丘专下专丈) { }

	protected virtual void 丑丑丗不一丙丞丒丂() { }

	protected virtual void 丘万一与丁与丐丐丗() { }

	private void 丘丌一丞一丁丑专东(Touch 丒丂丏丒丘专下专丈) { }

	protected virtual void 丙丒三丄七业丟专丘() { }

}
