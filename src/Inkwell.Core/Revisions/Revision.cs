namespace Inkwell.Core.Revisions;

public abstract record Revision(Guid Id, DateTimeOffset Timestamp, string Author)
{
    public abstract RevisionKind Kind { get; }
}

public enum RevisionKind
{
    Insert,
    Delete,
    Format
}

public sealed record InsertRevision(Guid Id, DateTimeOffset Timestamp, string Author)
    : Revision(Id, Timestamp, Author)
{
    public override RevisionKind Kind => RevisionKind.Insert;
}

public sealed record DeleteRevision(Guid Id, DateTimeOffset Timestamp, string Author)
    : Revision(Id, Timestamp, Author)
{
    public override RevisionKind Kind => RevisionKind.Delete;
}

public sealed record FormatRevision(Guid Id, DateTimeOffset Timestamp, string Author)
    : Revision(Id, Timestamp, Author)
{
    public override RevisionKind Kind => RevisionKind.Format;
}
