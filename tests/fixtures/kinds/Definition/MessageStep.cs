using ABox.Umpire.Architectures.Relations.Steps;

namespace Kinds.Definition;

public static class MessageStep
{
    public static void AreHandledOnce(this TypeSubject typeSubject)
    {
        typeSubject.Then(new HandledOnceEvaluator());
    }
}
