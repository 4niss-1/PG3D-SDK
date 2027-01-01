namespace RilisoftBot;

public class ShockerBotEffect : MonoBehaviour
{
	public float damageInRadius; //Field offset: 0x20
	public float damageValue; //Field offset: 0x24
	private BaseBot 世丝七七专丘丈上丄; //Field offset: 0x28
	private float 丟不丛丟丆丒丞上丝; //Field offset: 0x30
	[Header("Shocker damage settings")]
	public float timeToRadiusDamage; //Field offset: 0x34
	[CompilerGenerated]
	private Action<丙丁丒丆万丕丝丕丞> 东与东万丞丂丗丈丗; //Field offset: 0x38

	internal event Action<丙丁丒丆万丕丝丕丞> 东与东万丞丂丗丈丗
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ShockerBotEffect() { }

	private void Awake() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 丂丗丙丛不丆东丄不(Action<丙丁丒丆万丕丝丕丞> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丆世丙且丟与一丕东(Action<丙丁丒丆万丕丝丕丞> 丁丗世下七丒丑丏丒) { }

	private void 丐丛与不丘丒万丈上(Transform 世丐不世不东万丘丈) { }

	private void 丐丛与不丘丒万丈上(Player_move_c 世丐不世不东万丘丈) { }

}
