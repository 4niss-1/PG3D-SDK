namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class SynchronizedRandomValuesFactory : RandomValuesFactory
{
	private static readonly AsyncLocal<Random> LocalRandom; //Field offset: 0x0

	private static Random Random
	{
		 get { } //Length: 206
	}

	private static SynchronizedRandomValuesFactory() { }

	public SynchronizedRandomValuesFactory() { }

	private static Random get_Random() { }

	public override void NextBytes(byte[] bytes) { }

	public override double NextDouble() { }

	public override int NextInt(int minValue, int maxValue) { }

}
