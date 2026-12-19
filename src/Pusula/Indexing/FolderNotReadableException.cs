namespace Pusula.Indexing;

/// <summary>
/// The folder a scan starts from cannot be listed (no permission to read it). It is an
/// <see cref="UnauthorizedAccessException"/>, so a source of a sources file is shown as not readable; for a folder on the
/// command line the message is shown as it is, on the error line, after the folder.
/// </summary>
internal sealed class FolderNotReadableException : UnauthorizedAccessException
{
    /// <summary>Creates the exception for <paramref name="folder"/>.</summary>
    /// <param name="folder">Full path of the folder.</param>
    /// <param name="innerException">What listing the folder threw.</param>
    public FolderNotReadableException(string folder, Exception innerException)
        : base("The folder cannot be read (permission denied).", innerException)
    {
        Folder = folder;
    }

    /// <summary>Full path of the folder.</summary>
    public string Folder { get; }
}
