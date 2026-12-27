namespace HireFlow.Domain.Exceptions;

public sealed class FabricatedContentException : Exception
{
    public FabricatedContentException(string message)
        : base(message)
    {
    }
}