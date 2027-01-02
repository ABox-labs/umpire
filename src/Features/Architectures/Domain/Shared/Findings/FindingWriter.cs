namespace ABox.Umpire.Architectures.Findings;

public abstract class FindingWriter
{
    public virtual int Order => 100;

    public abstract void Write(Finding finding);
}
