namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure.ZeroAllocationText;

public ref struct BufferedLineReader
{
    private readonly TextReader _reader;
    private readonly Span<char> _buffer;

    public BufferedLineReader(TextReader reader, Span<char> buffer)
    {
        _reader = reader;
        _buffer = buffer;
    }

    private int _bufferPosition = 0;
    private int _bufferInternalLength = 0;
    private bool _isFileEnded = false;
    private bool _skipNextLf = false;

    private readonly bool IsEndOfFile => _isFileEnded && _bufferPosition >= _bufferInternalLength;

    public bool TryReadLine(out ReadOnlySpan<char> result)
    {
        int startPosition = _bufferPosition;
        while (true)
        {
            if (IsEndOfFile)
            {
                int len = _bufferPosition - startPosition;
                result = _buffer.Slice(startPosition, len);
                return len > 0;
            }

            if (_bufferPosition >= _bufferInternalLength)
            {
                if (_isFileEnded)
                {
                    int len = _bufferPosition - startPosition;
                    result = _buffer.Slice(startPosition, len);
                    return len > 0;
                }

                int leftover = _bufferInternalLength - startPosition;
                if (leftover > 0 && startPosition > 0)
                {
                    _buffer.Slice(startPosition, leftover).CopyTo(_buffer);
                }
                else if (leftover == _buffer.Length)
                {
                    throw new InvalidOperationException("Line is longer than buffer capacity.");
                }

                startPosition = 0;
                _bufferPosition = leftover;

                int read = _reader.Read(_buffer[leftover..]);
                _bufferInternalLength = leftover + read;

                if (read == 0)
                {
                    _isFileEnded = true;
                    continue;
                }
            }

            if (_skipNextLf)
            {
                _skipNextLf = false;
                if (_buffer[_bufferPosition] == '\n')
                {
                    _bufferPosition++;
                    startPosition = _bufferPosition;
                    continue;
                }
            }

            int relativeIndex = _buffer[startPosition.._bufferInternalLength]
                .IndexOfAny('\r', '\n');

            if(relativeIndex == -1)
            {
                _bufferPosition = _bufferInternalLength;
                continue;
            }

            int absoluteIndex = startPosition + relativeIndex;

            char ch = _buffer[absoluteIndex];

            _bufferPosition = absoluteIndex;

            result = _buffer.Slice(startPosition, relativeIndex);
            _bufferPosition = absoluteIndex + 1;

            if (ch == '\r')
            {
                if (_bufferPosition < _bufferInternalLength && _buffer[_bufferPosition] == '\n')
                    _bufferPosition++;
                else if (_bufferPosition == _bufferInternalLength)
                    _skipNextLf = true;
            }

            return true;
        }
    }
}
