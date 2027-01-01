//Type is in global namespace

internal class BonusesParticlePool : MonoBehaviour
{
	private class BonusesParticlePoolItem
	{
		[SerializeField]
		internal 东丂丁丏丌专七专丟 typeBonus; //Field offset: 0x10
		[SerializeField]
		internal ParticleBonuse[] particles; //Field offset: 0x18

		public BonusesParticlePoolItem() { }

	}

	private static BonusesParticlePool 丙丞三东丐丈下丛丝; //Field offset: 0x0
	[SerializeField]
	private BonusesParticlePoolItem[] pool; //Field offset: 0x20
	[SerializeField]
	[Tooltip("0 - Ammo, 1 - Health, 2 - Armor")]
	private ParticleBonuse[] prefabs; //Field offset: 0x28
	private int[] 丒丐丑万丝丗七丕丑; //Field offset: 0x30

	internal static BonusesParticlePool 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 286
	}

	private static BonusesParticlePool() { }

	public BonusesParticlePool() { }

	private void Awake() { }

	internal void 上丆一东丐丂丌万下(int 丝下专丂下与丛东丏, Player_move_c 丘丂三丕与丛东一业) { }

	private void 下丏丙下丌丆丞丘丕(int 丝下专丂下与丛东丏, out ParticleBonuse 丕专一丐丒丙丝业丅) { }

	internal static BonusesParticlePool 与丟丏丏丌丛丟专丝() { }

}
