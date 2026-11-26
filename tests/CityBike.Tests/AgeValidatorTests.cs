using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class AgeValidatorTests
{
    private readonly AgeValidator _validator = new();
    private readonly DateOnly _today = new DateOnly(2026, 3, 19);

    [Fact]
    public void IsAdult_Turns18Tomorrow_ReturnsFalse()
    {
        // Arrange
        DateOnly birthDate = new DateOnly(2008, 3, 20);

        // Act
        bool isAdult = _validator.IsAdult(birthDate, _today);

        // Assert
        Assert.False(isAdult);
    }

    [Fact]
    public void IsAdult_Turns18Today_ReturnsTrue()
    {
        // Arrange
        DateOnly birthDate = new DateOnly(2008, 3, 19);

        // Act
        bool isAdult = _validator.IsAdult(birthDate, _today);

        // Assert
        Assert.True(isAdult);
    }

    [Fact]
    public void IsAdult_Turned18Yesterday_ReturnsTrue()
    {
        // Arrange
        DateOnly birthDate = new DateOnly(2008, 3, 18);

        // Act
        bool isAdult = _validator.IsAdult(birthDate, _today);

        // Assert
        Assert.True(isAdult);
    }
}