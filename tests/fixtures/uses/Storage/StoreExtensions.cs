namespace Uses.Storage;

public static class StoreExtensions
{
    extension(string text)
    {
        public int Size()
        {
            return text.Length;
        }
    }
}
