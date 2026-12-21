//Type is in global namespace

internal class BonusesParticlePool : MonoBehaviour
{
	private class BonusesParticlePoolItem
	{
		[SerializeField]
		internal 三三丈丄专丁丌丅丐 typeBonus; //Field offset: 0x10
		[SerializeField]
		internal ParticleBonuse[] particles; //Field offset: 0x18

		public BonusesParticlePoolItem() { }

	}

	private static BonusesParticlePool 丏世丑丌且丂业丒世; //Field offset: 0x0
	[SerializeField]
	private BonusesParticlePoolItem[] pool; //Field offset: 0x20
	[SerializeField]
	[Tooltip("0 - Ammo, 1 - Health, 2 - Armor")]
	private ParticleBonuse[] prefabs; //Field offset: 0x28
	private Int32[] 丄三东丂丘丅丅丄一; //Field offset: 0x30

	internal static BonusesParticlePool 下专专丆丞下东丂万
	{
		internal get { } //Length: 286
	}

	private static BonusesParticlePool() { }

	public BonusesParticlePool() { }

	private void Awake() { }

	internal static BonusesParticlePool 专丅丈丅丗七一丕丛() { }

	internal void 丕丆与丗下且下且丅(int 丟丆丆丐丝丙万丑且, Player_move_c 且丈丂下万专丆丅丅) { }

	private void 丙丆丝东丂丌丑且世(int 丟丆丆丐丝丙万丑且, out ParticleBonuse 且丑上一三丐丌丏七) { }

}
