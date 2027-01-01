//Type is in global namespace

internal sealed class HFMMatchEndAvatar : PGBehaviour
{
	internal enum 专丂丙丛丄下丁下专
	{
		Pose1 = 0,
		Pose2 = 1,
		Pose3 = 2,
		Pose4 = 3,
		Pose5 = 4,
		Pose6 = 5,
		Monster = 6,
	}

	[SerializeField]
	private RoyaleAvatar royaleAvatarCrew; //Field offset: 0x50
	[SerializeField]
	private RoyaleAvatar royaleAvatarMonster; //Field offset: 0x58
	[SerializeField]
	private TransformPair[] pairs; //Field offset: 0x60
	[SerializeField]
	private Renderer[] weaponRenderers; //Field offset: 0x68
	[SerializeField]
	private Material basePlayerMaterial; //Field offset: 0x70
	private Animation 七且下东丝丕丒不丌; //Field offset: 0x78
	private RoyaleAvatar 三一丐且丑丕丕丏世; //Field offset: 0x80
	private bool 丅丈丏不丁与丝丈专; //Field offset: 0x88
	private ValueTuple<专丂丙丛丄下丁下专, string>[] 万东下世丐丞丗与不; //Field offset: 0x90

	public HFMMatchEndAvatar() { }

	internal void 丈三丟丄丒且丗专下(专丂丙丛丄下丁下专 丘丂丝丐一不丐丕丐) { }

	internal void 三丟且丗丙与丐与丗(bool 丁下丂丕丙丅丈丐丗) { }

	internal void 下世丞下且上丟上下(三丘丙世与丗丒丙三 一丁专丄丑专丄七丐, bool 丁专且专丗下丛丞上 = false, bool 东丞丌与丞丒东世丗 = false) { }

	private void 丐上丟世不且东丒丅() { }

}
