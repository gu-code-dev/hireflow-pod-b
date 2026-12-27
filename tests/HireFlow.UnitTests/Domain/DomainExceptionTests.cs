
using HireFlow.Domain.Exceptions;

namespace HireFlow.UnitTests.Domain;

public class DomainExceptionTests
{
    [Fact]
    public void InvalidStatusTransitionException_StoresMessage()
    {
        var exception = new InvalidStatusTransitionException(
            "Invalid application status transition.");

        Assert.Equal(
            "Invalid application status transition.",
            exception.Message);
    }

    [Fact]
    public void FabricatedContentException_StoresMessage()
    {
        var exception = new FabricatedContentException(
            "Content could not be verified.");

        Assert.Equal(
            "Content could not be verified.",
            exception.Message);
    }
}
