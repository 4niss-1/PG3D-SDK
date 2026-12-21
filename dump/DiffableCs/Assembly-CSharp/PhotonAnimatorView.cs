//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Animator View")]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PhotonView))]
public class PhotonAnimatorView : MonoBehaviour, 世且丁丂丝丑丏丐丝
{
	internal class SynchronizedLayer
	{
		public 与丑下丞丟丞不丌丏 SynchronizeType; //Field offset: 0x10
		public int LayerIndex; //Field offset: 0x14

		public SynchronizedLayer() { }

	}

	internal class SynchronizedParameter
	{
		public 丆丅丗丌丏三世丆且 Type; //Field offset: 0x10
		public 与丑下丞丟丞不丌丏 SynchronizeType; //Field offset: 0x14
		public string Name; //Field offset: 0x18

		public SynchronizedParameter() { }

	}

	internal enum 丆丅丗丌丏三世丆且 : int
	{
		Float = 1,
		Int = 3,
		Bool = 4,
		Trigger = 9,
	}

	[CompilerGenerated]
	private sealed class 丈三不丌丂不不丛不
	{
		public int layerIndex; //Field offset: 0x10

		public 丈三不丌丂不不丛不() { }

		internal bool 丗丄业专世与丗丒七(SynchronizedLayer item) { }

	}

	[CompilerGenerated]
	private sealed class 丈丏丏丐东丝七丄丄
	{
		public string name; //Field offset: 0x10

		public 丈丏丏丐东丝七丄丄() { }

		internal bool 世业丗丈一业丒丝丆(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 丈丘丆丕丌世丘丝东
	{
		public int layerIndex; //Field offset: 0x10

		public 丈丘丆丕丌世丘丝东() { }

		internal bool 丛丆万上丄万东丑丄(SynchronizedLayer item) { }

	}

	internal enum 与丑下丞丟丞不丌丏 : int
	{
		Disabled = 0,
		Discrete = 1,
		Continuous = 2,
	}

	[CompilerGenerated]
	private sealed class 丐不业丗七丐且丛上
	{
		public int layerIndex; //Field offset: 0x10

		public 丐不业丗七丐且丛上() { }

		internal bool 丄丅上丒丕万丏丅丏(SynchronizedLayer item) { }

	}

	[CompilerGenerated]
	private sealed class 丒丐世东专丆业丘丛
	{
		public string name; //Field offset: 0x10

		public 丒丐世东专丆业丘丛() { }

		internal bool 丂世丑专丗上丙丏不(SynchronizedParameter item) { }

	}

	[CompilerGenerated]
	private sealed class 丙丗丌东丟丒且专且
	{
		public string name; //Field offset: 0x10

		public 丙丗丌东丟丒且专且() { }

		internal bool 丅一七与一丙丞东丕(SynchronizedParameter item) { }

	}

	private Animator 不丄不与丘丙东万丙; //Field offset: 0x20
	private 东与丘专上专丞业万 业三与丈丈一丙专丅; //Field offset: 0x28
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
	private Vector3 丈不丛且丝不丛丐丏; //Field offset: 0x48
	private float 且世世丁且专专丐丛; //Field offset: 0x54
	private bool 丆丘下且下丄万业丞; //Field offset: 0x58
	private PhotonView 东上丂丏下丘下业丏; //Field offset: 0x60
	private List<String> 丗丝丞丈不丞丛丆万; //Field offset: 0x68

	public PhotonAnimatorView() { }

	private void Awake() { }

	public void CacheDiscreteTriggers() { }

	public bool DoesLayerSynchronizeTypeExist(int 专与世与丝丈丕丅七) { }

	public bool DoesParameterSynchronizeTypeExist(string 丆万丘丑七专丆七且) { }

	public 与丑下丞丟丞不丌丏 GetLayerSynchronizeType(int 专与世与丝丈丕丅七) { }

	public 与丑下丞丟丞不丌丏 GetParameterSynchronizeType(string 丆万丘丑七专丆七且) { }

	public List<SynchronizedLayer> GetSynchronizedLayers() { }

	public List<SynchronizedParameter> GetSynchronizedParameters() { }

	public override void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public void SetLayerSynchronized(int 专与世与丝丈丕丅七, 与丑下丞丟丞不丌丏 不丝东丌丐丅丑一丐) { }

	public void SetParameterSynchronized(string 丆万丘丑七专丆七且, 丆丅丗丌丏三世丆且 丟丆丆丐丝丙万丑且, 与丑下丞丟丞不丌丏 不丝东丌丐丅丑一丐) { }

	private void Update() { }

	private void 丄下丕丈丆上七下上(丛不丞丟丙丗且丗下 三丟世丛世万丒下业) { }

	private void 丌丑三丅专一丝丑丘() { }

	private void 不三东与世七三与丌(丛不丞丟丙丗且丗下 三丟世丛世万丒下业) { }

	private void 与丞专丅不丆丝七丗(丛不丞丟丙丗且丗下 三丟世丛世万丒下业) { }

	private void 丒七一丁东丐东上丐() { }

	private void 丙东丆业丁丄不丌七(丛不丞丟丙丗且丗下 三丟世丛世万丒下业) { }

}
