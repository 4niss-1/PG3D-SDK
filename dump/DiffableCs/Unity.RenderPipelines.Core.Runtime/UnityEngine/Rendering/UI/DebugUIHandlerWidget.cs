namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerWidget : MonoBehaviour
{
	[HideInInspector]
	public Color colorDefault; //Field offset: 0x20
	[HideInInspector]
	public Color colorSelected; //Field offset: 0x30
	[CompilerGenerated]
	private DebugUIHandlerWidget <parentUIHandler>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DebugUIHandlerWidget <previousUIHandler>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private DebugUIHandlerWidget <nextUIHandler>k__BackingField; //Field offset: 0x50
	protected Widget m_Widget; //Field offset: 0x58

	public DebugUIHandlerWidget nextUIHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DebugUIHandlerWidget parentUIHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DebugUIHandlerWidget previousUIHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DebugUIHandlerWidget() { }

	protected T CastWidget() { }

	[CompilerGenerated]
	public DebugUIHandlerWidget get_nextUIHandler() { }

	[CompilerGenerated]
	public DebugUIHandlerWidget get_parentUIHandler() { }

	[CompilerGenerated]
	public DebugUIHandlerWidget get_previousUIHandler() { }

	internal Widget GetWidget() { }

	public virtual DebugUIHandlerWidget Next() { }

	public virtual void OnAction() { }

	public virtual void OnDecrement(bool fast) { }

	public virtual void OnDeselection() { }

	protected virtual void OnEnable() { }

	public virtual void OnIncrement(bool fast) { }

	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	public virtual DebugUIHandlerWidget Previous() { }

	[CompilerGenerated]
	public void set_nextUIHandler(DebugUIHandlerWidget value) { }

	[CompilerGenerated]
	public void set_parentUIHandler(DebugUIHandlerWidget value) { }

	[CompilerGenerated]
	public void set_previousUIHandler(DebugUIHandlerWidget value) { }

	internal virtual void SetWidget(Widget widget) { }

}
