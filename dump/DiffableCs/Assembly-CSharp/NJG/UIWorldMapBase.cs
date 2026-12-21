namespace NJG;

public abstract class UIWorldMapBase : UIMapBase
{
	private static UIWorldMapBase 丘丒丌丒专万丒不七; //Field offset: 0x0
	public MapTextManager mapTextManager; //Field offset: 0x338
	protected bool 丗丐三与丕丒丟万丞; //Field offset: 0x340
	public NJGMapItem destinationPoint; //Field offset: 0x348

	public static UIWorldMapBase 丗且三丗三与业七丅
	{
		 get { } //Length: 454
	}

	protected UIWorldMapBase() { }

	protected virtual void Awake() { }

	public static UIWorldMapBase get_inst() { }

	public void InitInst() { }

	protected virtual void 丁丕不与丕一丅上丒(NJGMapItem 丂丛且丒且丈上不东) { }

	protected virtual void 丙丑丅且丈世丑丗三() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

}
