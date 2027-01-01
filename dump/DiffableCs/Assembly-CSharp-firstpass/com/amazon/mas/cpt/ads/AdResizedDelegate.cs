namespace com.amazon.mas.cpt.ads;

public delegate AdResizedDelegate
{

	public AdResizedDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(AdPosition adPosition, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(AdPosition adPosition) { }

}
