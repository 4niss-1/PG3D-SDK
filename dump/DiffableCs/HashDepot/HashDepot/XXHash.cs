namespace HashDepot;

public static class XXHash
{

	private static ulong avalanche64(ulong acc) { }

	public static ulong Hash64(Stream stream, ulong seed = 0) { }

	private static ValueTuple<ulong, ulong, ulong, ulong> initAccumulators64(ulong seed) { }

	private static void mergeAccumulator64(ref ulong acc, ulong accn) { }

	private static void processLane64(ref ulong accn, ref byte* pInput) { }

	private static void processLaneBigEndian64(ref ulong accn, ref byte* pInput) { }

	private static ulong processRemaining64(byte* pInput, ulong acc, int remainingLen, bool bigEndian) { }

	private static ulong processStripe64(ref byte* pInput, ref ulong acc1, ref ulong acc2, ref ulong acc3, ref ulong acc4, bool bigEndian) { }

	private static ulong round64(ulong accn, ulong lane) { }

}
