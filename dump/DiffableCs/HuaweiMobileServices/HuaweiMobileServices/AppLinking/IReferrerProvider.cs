namespace HuaweiMobileServices.AppLinking;

public interface IReferrerProvider
{

	public ITask<string> GetCustomReferrer() { }

}
