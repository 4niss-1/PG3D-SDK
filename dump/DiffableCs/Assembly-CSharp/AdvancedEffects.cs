//Type is in global namespace

internal sealed class AdvancedEffects : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	public enum 丐上一万丂万丕世丕
	{
		none = 0,
		burning = 1,
		charm = 2,
	}

	public struct 业丞丑世丕丌丟丁业
	{
		public 丐上一万丂万丕世丕 丛丂七东且丏丐世丞; //Field offset: 0x0
		public float 丑世上万七七丐世丐; //Field offset: 0x4
		internal Player_move_c 丄世下七丄丏丟下丗; //Field offset: 0x8

		public 业丞丑世丕丌丟丁业(丐上一万丂万丕世丕 丛丂七东且丏丐世丞, float 丐业丁丞不丕且与七) { }

		public 业丞丑世丕丌丟丁业(丐上一万丂万丕世丕 丛丂七东且丏丐世丞, float 丐业丁丞不丕且与七, int 丄世下七丄丏丟下丗) { }

		public 业丞丑世丕丌丟丁业 不丕丗丝丝丄下丅丆(float 丐业丁丞不丕且与七) { }

		public 业丞丑世丕丌丟丁业 不丕丗丝丝丄下丅丆(float 丐业丁丞不丕且与七, int 丄世下七丄丏丟下丗) { }

	}

	public bool syncInLocal; //Field offset: 0x20
	public bool dontSync; //Field offset: 0x21
	private PhotonView 世丙丈丕丑丙下上丙; //Field offset: 0x28
	private List<业丞丑世丕丌丟丁业> 丝东丏且丁专丗丏丛; //Field offset: 0x30
	private GameObject 万丗三丌万一上丁丌; //Field offset: 0x38
	private GameObject 丘丂业一上丝东万业; //Field offset: 0x40
	private string 不东与东丂专业三丂; //Field offset: 0x48

	public AdvancedEffects() { }

	public bool IsEffectActive(丐上一万丂万丕世丕 丛丂七东且丏丐世丞) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void SendAdvancedEffect(int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛, int 不上丐丂东丕丑丕丕 = -1) { }

	public void SendAdvancedEffect(东丌不丁万万万丒七 七与东七下上丑丝丁, int 丒丐丑万丝丗七丕丑, float 丐业丁丞不丕且与七, int 不上丐丂东丕丑丕丕 = -1) { }

	private void Start() { }

	private void Update() { }

	private void 丗丝丏与丌万万丐且(丐上一万丂万丕世丕 丛丂七东且丏丐世丞, Player_move_c 丄世下七丄丏丟下丗 = null) { }

	private float 丕丐丕丗丐七业丄且() { }

	internal void 业丅丄万丐世丆三与(int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛) { }

	internal bool 丛丅丙丈万丅丅丅丟(丐上一万丂万丕世丕 丛丂七东且丏丐世丞, Player_move_c 丄世下七丄丏丟下丗) { }

	internal void 丛丕丆一丏丄丒与丞(int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛, int 不上丐丂东丕丑丕丕) { }

	private void 东七业不七丆东丌专(丐上一万丂万丕世丕 丛丂七东且丏丐世丞) { }

}
