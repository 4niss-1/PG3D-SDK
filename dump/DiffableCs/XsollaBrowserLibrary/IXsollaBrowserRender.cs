//Type is in global namespace

public interface IXsollaBrowserRender
{

	public void SetResolution(int Width, int Height, Action<int, int> callback = null) { }

	public void To(Texture2D texture, Action<Texture2D> callback = null) { }

	public void To(Action<Texture2D> callback = null) { }

	public void To(Action<Sprite> callback = null) { }

	public void To(SpriteRenderer spriteRenderer, Action<SpriteRenderer> callback = null) { }

}
