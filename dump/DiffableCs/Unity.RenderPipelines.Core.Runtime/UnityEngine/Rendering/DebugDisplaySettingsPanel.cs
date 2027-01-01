namespace UnityEngine.Rendering;

public abstract class DebugDisplaySettingsPanel : IDebugDisplaySettingsPanelDisposable, IDebugDisplaySettingsPanel, IDisposable
{
	private readonly List<Widget> m_Widgets; //Field offset: 0x10
	private readonly DisplayInfoAttribute m_DisplayInfo; //Field offset: 0x18

	public virtual Flags Flags
	{
		 get { } //Length: 3
	}

	public virtual int Order
	{
		 get { } //Length: 14
	}

	public virtual string PanelName
	{
		 get { } //Length: 36
	}

	public Widget[] Widgets
	{
		 get { } //Length: 68
	}

	protected DebugDisplaySettingsPanel() { }

	protected void AddWidget(Widget widget) { }

	protected void Clear() { }

	public virtual void Dispose() { }

	public virtual Flags get_Flags() { }

	public virtual int get_Order() { }

	public virtual string get_PanelName() { }

	public Widget[] get_Widgets() { }

}
