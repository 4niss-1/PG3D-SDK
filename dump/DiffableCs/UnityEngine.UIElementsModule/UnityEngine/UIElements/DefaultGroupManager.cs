namespace UnityEngine.UIElements;

internal class DefaultGroupManager : IGroupManager
{
	private List<IGroupBoxOption> m_GroupOptions; //Field offset: 0x10
	private IGroupBoxOption m_SelectedOption; //Field offset: 0x18
	private IGroupBox m_GroupBox; //Field offset: 0x20

	public DefaultGroupManager() { }

	public void Init(IGroupBox groupBox) { }

	public void OnOptionSelectionChanged(IGroupBoxOption selectedOption) { }

	public void RegisterOption(IGroupBoxOption option) { }

	public void UnregisterOption(IGroupBoxOption option) { }

}
