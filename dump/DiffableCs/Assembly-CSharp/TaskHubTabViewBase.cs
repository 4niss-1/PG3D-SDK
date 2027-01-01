//Type is in global namespace

internal class TaskHubTabViewBase : MonoBehaviour
{
	[SerializeField]
	protected UILabel titleLabel; //Field offset: 0x20
	[SerializeField]
	protected UITexture iconTexture; //Field offset: 0x28
	[SerializeField]
	internal SelectableButton selectableButton; //Field offset: 0x30
	[SerializeField]
	protected GuiApplyersGroup guiApplyersGroup; //Field offset: 0x38
	[SerializeField]
	protected GameObject state_Unlocked; //Field offset: 0x40
	[SerializeField]
	protected GameObject state_Locked; //Field offset: 0x48
	[SerializeField]
	protected GameObject substate_LockedByXP; //Field offset: 0x50
	[SerializeField]
	protected GameObject substate_LockedByBundles; //Field offset: 0x58
	[SerializeField]
	protected GameObject substate_LockedDefault; //Field offset: 0x60
	[SerializeField]
	protected lockedOnProgressUI lockedOnProgressView; //Field offset: 0x68
	[SerializeField]
	protected AssetBundlesStateMonitorView bundlesMonitorView; //Field offset: 0x70
	[SerializeField]
	protected List<GameObject> _notifications; //Field offset: 0x78
	private List<TaskHubTabViewComponentBase> 丘丁丘且且丛三丂上; //Field offset: 0x80
	private 七丂丕下三丈业丑丌 丆一三丌丌丟业七丐; //Field offset: 0x88
	protected 丒丐丞世三业丅丙丛 丌且丑丞与丂丝丄三; //Field offset: 0x90
	private 丏丗东三丛且丗丒与 不丂丈丝丘丏丗万丂; //Field offset: 0x98

	internal List<TaskHubTabViewComponentBase> 一丕丄东上丛丁丁下
	{
		 get { } //Length: 8
	}

	internal 丒丐丞世三业丅丙丛 丂专丙东万丏东丂业
	{
		 get { } //Length: 8
	}

	public TaskHubTabViewBase() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	internal virtual void 丅丞与业世七丂万丂(丒丐丞世三业丅丙丛 三丝丛丛业万丅丐丁) { }

	internal virtual void 丆一专丝丒丗丄世一() { }

	private void 上丌丐专专专业丗丟() { }

	private void 丌丟丌丆不业七不专() { }

	private void 专丌七且业与丘丄丐() { }

	internal List<TaskHubTabViewComponentBase> 丗丈与丁世专丟丈丑() { }

	private void 丕丐丈丗世丏下丘丄() { }

	private void 世丆丆丟且不东丙丏() { }

	internal 丒丐丞世三业丅丙丛 丘一世世丐丁且丛丑() { }

}
