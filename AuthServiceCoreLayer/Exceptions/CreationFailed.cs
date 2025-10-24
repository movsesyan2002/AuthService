namespace CoreLayer.Exceptions;

public class CreationFailed : Exception
{
    public CreationFailed(string message) : base(message) {}
}