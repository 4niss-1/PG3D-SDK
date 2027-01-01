namespace UnityEngine.Localization.Components;

[ExecuteAlways]
public abstract class LocalizedAssetBehaviour`2 : LocalizedMonoBehaviour
{
	[SerializeField]
	private TReference m_LocalizedAssetReference; //Field offset: 0x0
	private ChangeHandler<TObject> m_ChangeHandler; //Field offset: 0x0

	public TReference AssetReference
	{
		 get { } //Length: 5
		 set { } //Length: 98
	}

	protected LocalizedAssetBehaviour`2() { }

	internal virtual void ClearChangeHandler() { }

	public TReference get_AssetReference() { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	internal virtual void RegisterChangeHandler() { }

	public void set_AssetReference(TReference value) { }

	protected abstract void UpdateAsset(TObject localizedAsset) { }

}
