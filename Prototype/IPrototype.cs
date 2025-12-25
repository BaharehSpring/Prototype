namespace JsonPrototype
{
    public interface IPrototype<T>
    {
        T Clone();
        T DeepCopy();
    }
}
