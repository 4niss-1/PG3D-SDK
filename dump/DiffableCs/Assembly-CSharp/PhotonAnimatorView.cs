//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Animator View")]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PhotonView))]
public class PhotonAnimatorView : MonoBehaviour, 丘丁不丒丕丙上丁业
{
	public class SynchronizedLayer
	{
		public 丌丌丙丐丏与丞丑丁 SynchronizeType; //Field offset: 0x10
		public int LayerIndex; //Field offset: 0x14

		public SynchronizedLayer() { }

	}

	public class SynchronizedParameter
	{
		public 丙丙一与一丄专丄丆 Type; //Field offset: 0x10
		public 丌丌丙丐丏与丞丑丁 SynchronizeType; //Field offset: 0x14
		public string Name; //Field offset: 0x18

		public SynchronizedParameter() { }

	}

	[CompilerGenerated]
	private sealed class 丄万丛丛丄丟丟丕丆
	{
		public int layerIndex; //Field offset: 0x10

		public 丄万丛丛丄丟丟丕丆() { }

		internal bool 且丗丙丛丐一丒下专(SynchronizedLayer item) { }

	}

	[CompilerGenerated]
	private sealed class 丅丈上丒丕丞丐丕且
	{
		public string name; //Field offset: 0x10

		public 丅丈上丒丕丞丐丕且() { }

		internal bool 丝丌一丑丝世不下上(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 下丏丗丂丟丘万丅丁
	{
		public int layerIndex; //Field offset: 0x10

		public 下丏丗丂丟丘万丅丁() { }

		internal bool 万丄丁丆下三丟七丁(SynchronizedLayer item) { }

	}

	public enum 丌丌丙丐丏与丞丑丁
	{
		Disabled = 0,
		Discrete = 1,
		Continuous = 2,
	}

	[CompilerGenerated]
	private sealed class 丘丕万丟丞丁三丁下
	{
		public string name; //Field offset: 0x10

		public 丘丕万丟丞丁三丁下() { }

		internal bool 丞丅丐丘不丂且丈丘(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 丙丈业丒不丕丌丂丆
	{
		public int layerIndex; //Field offset: 0x10

		public 丙丈业丒不丕丌丂丆() { }

		internal bool 丞丌世与世丄不下丒(SynchronizedLayer item) { }

	}

	public enum 丙丙一与一丄专丄丆
	{
		Float = 1,
		Int = 3,
		Bool = 4,
		Trigger = 9,
	}

	[CompilerGenerated]
	private sealed class 丝丒丗丆一东丄万丁
	{
		public string name; //Field offset: 0x10

		public 丝丒丗丆一东丄万丁() { }

		internal bool 丌丙丁且万与一万一(SynchronizedParameter item) { }

	}

	private Animator 万七丞七丟丘专丂丒; //Field offset: 0x20
	private 丒下丐业丝专丛丛丕 丒丝丄下丘与世丗业; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private bool ShowLayerWeightsInspector; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private bool ShowParameterInspector; //Field offset: 0x31
	[HideInInspector]
	[SerializeField]
	private List<SynchronizedParameter> m_SynchronizeParameters; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private List<SynchronizedLayer> m_SynchronizeLayers; //Field offset: 0x40
	private Vector3 万丟丞丅丌丄丛丄丞; //Field offset: 0x48
	private float 丌丌且丛丟丈丞丄与; //Field offset: 0x54
	private bool 丄丙上丈丒世丕七丞; //Field offset: 0x58
	private PhotonView 专丌丐丟丄丁丘不与; //Field offset: 0x60
	private List<string> 上万下丕不三与上丞; //Field offset: 0x68

	public PhotonAnimatorView() { }

	private void Awake() { }

	public void CacheDiscreteTriggers() { }

	public bool DoesLayerSynchronizeTypeExist(int 专业丛下丁丕丞万丘) { }

	public bool DoesParameterSynchronizeTypeExist(string 丐丆不丞丕东丂不一) { }

	public 丌丌丙丐丏与丞丑丁 GetLayerSynchronizeType(int 专业丛下丁丕丞万丘) { }

	public 丌丌丙丐丏与丞丑丁 GetParameterSynchronizeType(string 丐丆不丞丕东丂不一) { }

	public List<SynchronizedLayer> GetSynchronizedLayers() { }

	public List<SynchronizedParameter> GetSynchronizedParameters() { }

	public void OnPhotonSerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	public void SetLayerSynchronized(int 专业丛下丁丕丞万丘, 丌丌丙丐丏与丞丑丁 丁丁丗丞丐丂下东丂) { }

	public void SetParameterSynchronized(string 丐丆不丞丕东丂不一, 丙丙一与一丄专丄丆 丝下专丂下与丛东丏, 丌丌丙丐丏与丞丑丁 丁丁丗丞丐丂下东丂) { }

	private void Update() { }

	private void 丁丂丟丗丛丁丈上丆(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞) { }

	private void 万丏下不丆丙丅丒丂() { }

	private void 不丐三专丑丄下下且(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞) { }

	private void 业丒丐七丈丒丈丑丛(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞) { }

	private void 丛丗业丞万丆丗且丐(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞) { }

	private void 丞且丒丂丄丟丞不丑() { }

}
