//Type is in global namespace

public class HitBox : MonoBehaviour
{
	public enum 丂丐丌丏专丁一丂丅
	{
		None = 0,
		Body = 1,
		Head = 2,
		Arm = 3,
		Leg = 4,
	}

	[SerializeField]
	internal 丂丐丌丏专丁一丂丅 bodyPart; //Field offset: 0x20
	[SerializeField]
	internal MonoBehaviour owner; //Field offset: 0x28
	[SerializeField]
	private bool isTargetingCollider; //Field offset: 0x30
	[CompilerGenerated]
	private 丙丁丒丆万丕丝丕丞 <下丟丐丑丞丄丂不不>k__BackingField; //Field offset: 0x38

	internal 丙丁丒丆万丕丝丕丞 丈丁丘七丐一丑且丂
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HitBox() { }

	private void Awake() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	internal 丙丁丒丆万丕丝丕丞 不丅世丝一丞丂与丝() { }

	[CompilerGenerated]
	private void 专东业丐专业丗上丂(丙丁丒丆万丕丝丕丞 丁丗世下七丒丑丏丒) { }

	internal static 丂丐丌丏专丁一丂丅 丘下与东下丛丝丐不(Collider 丈丒丘丒且且东一业) { }

	internal static 丙丁丒丆万丕丝丕丞 丘且丕丆丒上丁丟下(Collider 丈丒丘丒且且东一业) { }

}
