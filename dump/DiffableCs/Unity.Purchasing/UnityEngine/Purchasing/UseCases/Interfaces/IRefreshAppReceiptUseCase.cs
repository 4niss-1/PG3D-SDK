namespace UnityEngine.Purchasing.UseCases.Interfaces;

internal interface IRefreshAppReceiptUseCase
{

	public void RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback) { }

}
