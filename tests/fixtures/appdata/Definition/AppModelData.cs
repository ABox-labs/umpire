using ABox.Umpire.Architectures;

namespace AppData.Definition;

public static class AppModelData
{
    extension(AppModel appModel)
    {
        public UsingLines UsingLines => appModel.Get(model => new UsingLines(model));
    }
}
