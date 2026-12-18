
#nullable enable

namespace Ollama
{
    internal sealed class ResponseStream : global::System.IO.Stream
    {
        private readonly global::System.Net.Http.HttpResponseMessage _response;
        private readonly global::System.IO.Stream _stream;
        private int _disposed;

        public ResponseStream(
            global::System.Net.Http.HttpResponseMessage response,
            global::System.IO.Stream stream)
        {
            _response = response ?? throw new global::System.ArgumentNullException(nameof(response));
            _stream = stream ?? throw new global::System.ArgumentNullException(nameof(stream));
        }

        public override bool CanRead => _stream.CanRead;
        public override bool CanSeek => _stream.CanSeek;
        public override bool CanWrite => _stream.CanWrite;
        public override bool CanTimeout => _stream.CanTimeout;
        public override long Length => _stream.Length;

        public override long Position
        {
            get => _stream.Position;
            set => _stream.Position = value;
        }

        public override int ReadTimeout
        {
            get => _stream.ReadTimeout;
            set => _stream.ReadTimeout = value;
        }

        public override int WriteTimeout
        {
            get => _stream.WriteTimeout;
            set => _stream.WriteTimeout = value;
        }

        public override void Flush() => _stream.Flush();

        public override global::System.Threading.Tasks.Task FlushAsync(
            global::System.Threading.CancellationToken cancellationToken) =>
            _stream.FlushAsync(cancellationToken);

        public override int Read(byte[] buffer, int offset, int count)
        {
            try
            {
                return _stream.Read(buffer, offset, count);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public override async global::System.Threading.Tasks.Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            global::System.Threading.CancellationToken cancellationToken)
        {
            try
            {
                return await _stream.ReadAsync(buffer, offset, count, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER || NET5_0_OR_GREATER
        public override async global::System.Threading.Tasks.ValueTask<int> ReadAsync(
            global::System.Memory<byte> buffer,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            try
            {
                return await _stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                Dispose();
                throw;
            }
        }
#endif

        public override long Seek(long offset, global::System.IO.SeekOrigin origin) =>
            _stream.Seek(offset, origin);

        public override void SetLength(long value) =>
            _stream.SetLength(value);

        public override void Write(byte[] buffer, int offset, int count) =>
            _stream.Write(buffer, offset, count);

        public override global::System.Threading.Tasks.Task WriteAsync(
            byte[] buffer,
            int offset,
            int count,
            global::System.Threading.CancellationToken cancellationToken) =>
            _stream.WriteAsync(buffer, offset, count, cancellationToken);

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER || NET5_0_OR_GREATER
        public override global::System.Threading.Tasks.ValueTask WriteAsync(
            global::System.ReadOnlyMemory<byte> buffer,
            global::System.Threading.CancellationToken cancellationToken = default) =>
            _stream.WriteAsync(buffer, cancellationToken);
#endif

        protected override void Dispose(bool disposing)
        {
            if (disposing && global::System.Threading.Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                // The response content owns the underlying stream; disposing both would close it twice.
                _response.Dispose();
            }

            base.Dispose(disposing);
        }

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER || NET5_0_OR_GREATER
        public override global::System.Threading.Tasks.ValueTask DisposeAsync()
        {
            Dispose();
            return default;
        }
#endif
    }
}