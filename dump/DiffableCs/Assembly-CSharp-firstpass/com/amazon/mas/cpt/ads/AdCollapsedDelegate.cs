namespace com.amazon.mas.cpt.ads;

public delegate AdCollapsedDelegate
{

	public AdCollapsedDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(Ad adObject, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(Ad adObject) { }

}
