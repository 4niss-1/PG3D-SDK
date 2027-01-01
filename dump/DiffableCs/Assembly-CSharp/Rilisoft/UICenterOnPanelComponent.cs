namespace Rilisoft;

public class UICenterOnPanelComponent : MonoBehaviour
{
	[SerializeField]
	[三且丅丄专丈且丂丂]
	protected bool _centered; //Field offset: 0x20
	[SerializeField]
	[三且丅丄专丈且丂丂]
	protected UIPanel _panel; //Field offset: 0x28
	[SerializeField]
	public 丌丅丒七丏丙丁下丒 Direction; //Field offset: 0x30
	protected Vector2 丙丁丆上上丒丛丛且; //Field offset: 0x34
	[SerializeField]
	public UnityEvent OnCentered; //Field offset: 0x40
	[SerializeField]
	public UnityEvent OnCenteredLoss; //Field offset: 0x48
	[SerializeField]
	public float Slack; //Field offset: 0x50

	public Vector3 世丝三丘丏上丐丘丘
	{
		 get { } //Length: 140
	}

	public 东三不丁业丝丙丁丞 东三不丁业丝丙丁丞
	{
		 get { } //Length: 173
	}

	public bool 东丙上丞丛且丁丙丞
	{
		 get { } //Length: 5
	}

	public UICenterOnPanelComponent() { }

	private void Awake() { }

	public Vector3 get_Center() { }

	public 东三不丁业丝丙丁丞 get_CenterDirection() { }

	public bool get_IsCentered() { }

	private void OnEnable() { }

	protected virtual void Update() { }

}
