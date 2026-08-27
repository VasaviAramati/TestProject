namespace MaterialDefinitionService.UnitTests.Basic;

/// <summary>
/// Simple test to verify test project setup
/// </summary>
public class SimpleTest
{
    [Fact]
    public void Simple_Test_Should_Pass()
    {
        // Arrange
        var expected = 2;

        // Act
        var actual = 1 + 1;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(2, 2, 4)]
    [InlineData(3, 3, 6)]
    public void Theory_Test_Should_Pass(int a, int b, int expected)
    {
        // Act
        var actual = a + b;

        // Assert
        Assert.Equal(expected, actual);
    }
}
