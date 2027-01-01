//Type is in global namespace

public class AlmanachTutorialStep : MonoBehaviour
{
	protected AlmanachTutorialManager 丂丁万与专丑东专丛; //Field offset: 0x20
	public string id; //Field offset: 0x28
	public string localKey; //Field offset: 0x30
	public bool setPositionOnUpdate; //Field offset: 0x38
	public int index; //Field offset: 0x3C
	[SerializeField]
	private UILabel label; //Field offset: 0x40
	public Transform arrowPoint; //Field offset: 0x48

	public AlmanachTutorialStep() { }

	public virtual void CompleteStep() { }

	public virtual void Init(AlmanachTutorialManager 丂丁万与专丑东专丛) { }

	public virtual bool IsComplete() { }

	public virtual void SetPosition() { }

	public virtual void StartStep() { }

	public virtual void Update() { }

}
