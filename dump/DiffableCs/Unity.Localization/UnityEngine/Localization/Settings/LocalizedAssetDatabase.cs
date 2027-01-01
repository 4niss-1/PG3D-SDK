namespace UnityEngine.Localization.Settings;

public class LocalizedAssetDatabase
{

	public LocalizedAssetDatabase() { }

	public TObject GetLocalizedAsset(TableEntryReference tableEntryReference, Locale locale = null) { }

	public virtual TObject GetLocalizedAsset(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale = null) { }

	public AsyncOperationHandle<TObject> GetLocalizedAssetAsync(TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	public virtual AsyncOperationHandle<TObject> GetLocalizedAssetAsync(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	protected virtual AsyncOperationHandle<TObject> GetLocalizedAssetAsyncInternal(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale, FallbackBehavior fallbackBehavior = 0) { }

	internal override void ReleaseTableContents(AssetTable table) { }

}
