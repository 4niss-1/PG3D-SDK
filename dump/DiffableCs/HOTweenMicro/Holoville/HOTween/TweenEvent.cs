namespace Holoville.HOTween;

public class TweenEvent
{
	private readonly IHOTweenComponent _tween; //Field offset: 0x10
	private readonly object[] _parms; //Field offset: 0x18
	private readonly ABSTweenPlugin _plugin; //Field offset: 0x20

	public object[] parms
	{
		 get { } //Length: 5
	}

	internal TweenEvent(IHOTweenComponent p_tween, object[] p_parms) { }

	internal TweenEvent(IHOTweenComponent p_tween, object[] p_parms, ABSTweenPlugin p_plugin) { }

	public object[] get_parms() { }

}
