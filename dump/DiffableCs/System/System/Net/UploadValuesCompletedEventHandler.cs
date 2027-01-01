namespace System.Net;

public delegate UploadValuesCompletedEventHandler
{

	public UploadValuesCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UploadValuesCompletedEventArgs e) { }

}
