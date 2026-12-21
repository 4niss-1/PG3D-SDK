namespace RilisoftBot;

public class ShockerBotEffect : MonoBehaviour
{
	public float damageInRadius; //Field offset: 0x20
	public float damageValue; //Field offset: 0x24
	private BaseBot 万丘丄丟不丝丝丂丘; //Field offset: 0x28
	private float 丛丐万丂丕丗丅世一; //Field offset: 0x30
	[Header("Shocker damage settings")]
	public float timeToRadiusDamage; //Field offset: 0x34
	[CompilerGenerated]
	private Action<专东与丐丛丈丌丏丙> 丕东东业不丘丑丗丘; //Field offset: 0x38

	internal event Action<专东与丐丛丈丌丏丙> 丕东东业不丘丑丗丘
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public ShockerBotEffect() { }

	private void Awake() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 丂丆上不丐业上丐丏(Action<专东与丐丛丈丌丏丙> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 下丂七业丗万丐丛丗(Action<专东与丐丛丈丌丏丙> 丒丂丐丘丂三丅丐丕) { }

	private void 业丝三丁世丌丄丘下(Transform 丗丛与丝丂丟业上丗) { }

	private void 业丝三丁世丌丄丘下(Player_move_c 丗丛与丝丂丟业上丗) { }

}
