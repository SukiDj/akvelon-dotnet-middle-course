using System;
using System.IO;

namespace WeekOne;

public class FileHandler : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public FileHandler(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or whitespace.", nameof(filePath));
        
        _writer = new StreamWriter(filePath, append: true);
    }

    public void WriteLine(string text)
    {
        ThrowIfDisposed();
        _writer.WriteLine(text);
    }

    public void Flush()
    {
        ThrowIfDisposed();
        _writer.Flush();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
            _writer.Dispose();

        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(FileHandler));
    }
}