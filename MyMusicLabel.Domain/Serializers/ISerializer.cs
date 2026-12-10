namespace MyMusicLabel.Domain;

public interface ISerializer<T>
{
    string Serialize(T obj);
    T? Deserialize(string value);
}