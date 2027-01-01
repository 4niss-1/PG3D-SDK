namespace HuaweiMobileServices.Game;

public class ProductClientWrapper : JavaObjectWrapper, IProductClient
{

	public ProductClientWrapper(AndroidJavaObject javaObject) { }

	public virtual ITask<IList<ProductOrderInfo>> GetMissProductOrder() { }

}
