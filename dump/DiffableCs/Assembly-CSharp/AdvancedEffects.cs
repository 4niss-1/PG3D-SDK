//Type is in global namespace

internal sealed class AdvancedEffects : MonoBehaviour, 丂丘东丈三丏专丈专
{
	internal enum 七丑丘丟丐丘丆丄丂 : int
	{
		none = 0,
		burning = 1,
		charm = 2,
	}

	internal struct 丟东丅丞且丄业丒丟
	{
		public 七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏; //Field offset: 0x0
		public float 东丒丟丙上丞丌三上; //Field offset: 0x4
		internal Player_move_c 丈丌与东不丁丌丏东; //Field offset: 0x8

		public 丟东丅丞且丄业丒丟(七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏, float 丄且丙丐上丞丅且丅) { }

		public 丟东丅丞且丄业丒丟(七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏, float 丄且丙丐上丞丅且丅, int 丈丌与东不丁丌丏东) { }

		public 丟东丅丞且丄业丒丟 丆业且且三世丏丒丝(float 丄且丙丐上丞丅且丅) { }

		public 丟东丅丞且丄业丒丟 丆业且且三世丏丒丝(float 丄且丙丐上丞丅且丅, int 丈丌与东不丁丌丏东) { }

	}

	public bool syncInLocal; //Field offset: 0x20
	public bool dontSync; //Field offset: 0x21
	private PhotonView 丁且丄丐上专上丒丒; //Field offset: 0x28
	private List<丟东丅丞且丄业丒丟> 丝丏万丄丏丕丑丛丅; //Field offset: 0x30
	private GameObject 丕七且丟且丕七上丁; //Field offset: 0x38
	private GameObject 丘丗下丆丛一不丁丂; //Field offset: 0x40
	private string 丄一丌万丛丌丏丏丝; //Field offset: 0x48

	public AdvancedEffects() { }

	public bool IsEffectActive(七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void SendAdvancedEffect(int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕, int 丐且且丘丐丐与丕丌 = -1) { }

	public void SendAdvancedEffect(万不丝丐丝丘丈且丌 丌且三不不丒且丒万, int 丄三东丂丘丅丅丄一, float 丄且丙丐上丞丅且丅, int 丐且且丘丐丐与丕丌 = -1) { }

	private void Start() { }

	private void Update() { }

	private void 丁丘丐下与与万丕丌(七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏) { }

	internal void 七丄三万不业丄下万(int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕, int 丐且且丘丐丐与丕丌) { }

	internal void 万丁丐丕东丑丁不丙(int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕) { }

	internal bool 专三丄丝丕万且丆丅(七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏, Player_move_c 丈丌与东不丁丌丏东) { }

	private void 丘一丂七丂丄丛专丅(七丑丘丟丐丘丆丄丂 丛丕丏上丄丙丙三丏, Player_move_c 丈丌与东不丁丌丏东 = null) { }

	private float 丝丏上业丕东丛丛丟() { }

}
