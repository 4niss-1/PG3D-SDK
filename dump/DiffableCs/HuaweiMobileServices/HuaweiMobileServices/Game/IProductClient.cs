namespace HuaweiMobileServices.Game;

public interface IProductClient
{

	public ITask<IList<ProductOrderInfo>> GetMissProductOrder() { }

}
