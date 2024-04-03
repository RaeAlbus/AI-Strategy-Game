// a class reference container used to pass in variables "by reference"
public class ReferenceContainer<T>
{
    public T Value;

    public static implicit operator T(ReferenceContainer<T> container) => container.Value;
    public static implicit operator ReferenceContainer<T>(T value) => new() { Value = value };
}
