//Type is in global namespace

internal static class Interop
{
	internal static class Brotli
	{

		internal static SafeBrotliDecoderHandle BrotliDecoderCreateInstance(nint allocFunc, nint freeFunc, nint opaque) { }

		internal static bool BrotliDecoderDecompress(nint availableInput, byte* inBytes, ref nint availableOutput, byte* outBytes) { }

		internal static int BrotliDecoderDecompressStream(SafeBrotliDecoderHandle state, ref nint availableIn, byte** nextIn, ref nint availableOut, byte** nextOut, out nint totalOut) { }

		internal static void BrotliDecoderDestroyInstance(nint state) { }

		internal static bool BrotliDecoderIsFinished(SafeBrotliDecoderHandle state) { }

		internal static bool BrotliEncoderCompress(int quality, int window, int v, nint availableInput, byte* inBytes, ref nint availableOutput, byte* outBytes) { }

		internal static bool BrotliEncoderCompressStream(SafeBrotliEncoderHandle state, BrotliEncoderOperation op, ref nint availableIn, byte** nextIn, ref nint availableOut, byte** nextOut, out nint totalOut) { }

		internal static SafeBrotliEncoderHandle BrotliEncoderCreateInstance(nint allocFunc, nint freeFunc, nint opaque) { }

		internal static void BrotliEncoderDestroyInstance(nint state) { }

		internal static bool BrotliEncoderHasMoreOutput(SafeBrotliEncoderHandle state) { }

		internal static bool BrotliEncoderSetParameter(SafeBrotliEncoderHandle state, BrotliEncoderParameter parameter, uint value) { }

	}

	internal static class Libraries
	{
		internal const string CompressionNative; //Field offset: 0x0

	}


}
