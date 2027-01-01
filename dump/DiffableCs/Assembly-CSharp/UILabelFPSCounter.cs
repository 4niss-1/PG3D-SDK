//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Interaction/Label FPS Counter")]
[RequireComponent(typeof(UILabel))]
public class UILabelFPSCounter : MonoBehaviour
{
	public float updateInterval; //Field offset: 0x20
	private UILabel 东丄丗丕丆丅丟丌丑; //Field offset: 0x28
	private float 不丂七丈丆专丝丘七; //Field offset: 0x30
	private float 业丏丑丞上一专丑丂; //Field offset: 0x34
	private float 业万丂上七丛世丝丂; //Field offset: 0x38
	private float 丏丌丈不丄丅丁下丌; //Field offset: 0x3C
	private double 丛丂万与丐丂丅专一; //Field offset: 0x40
	private float 丌不丂业丈下丈丘丁; //Field offset: 0x48

	public UILabelFPSCounter() { }

	public float GetFPS() { }

	public bool HasFPS() { }

	private void Start() { }

	private void Update() { }

}
