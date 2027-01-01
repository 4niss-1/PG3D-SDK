//Type is in global namespace

internal abstract class MoveMobToTarget : MonoBehaviour
{
	protected Transform 丏丌丑丞专且万下丒; //Field offset: 0x20
	protected BotAiController 丈丙丈丘丟东万且丐; //Field offset: 0x28
	protected float 东三丄丗丛丗丂丑业; //Field offset: 0x30

	protected MoveMobToTarget() { }

	public abstract void MoveToTarget() { }

	public virtual void SetBot(BotAiController 七丂不丙不三丁丌丑) { }

	public virtual void SetTarget(Transform 世丐不世不东万丘丈, object[] 丕丅丛七下丙三万三) { }

}
