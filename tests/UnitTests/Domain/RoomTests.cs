using Howestprime.Movies.Domain.Facilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Domain;

public class RoomTests
{
    [Fact]
    public void Create_ValidParameters_ReturnsRoom()
    {
        // Arrange
        RoomId id = new RoomId("123e4567-e89b-12d3-a456-426614174000");
        string name = "Room A";
        int capacity = 50;

        // Act
        Room room = Room.Create(id, name, capacity);

        // Assert
        Assert.NotNull(room);
        Assert.Equal(id, room.Id);
        Assert.Equal(name, room.Name);
        Assert.Equal(capacity, room.Capacity);
    }

    [Fact]
    public void EnsureValidId_ValidId_DoesNotThrow()
    {
        // Arrange
        RoomId id = new RoomId("123e4567-e89b-12d3-a456-426614174000");

        // Act & Assert
        Exception exception = Record.Exception(() => Room.EnsureValidId(id));
        Assert.Null(exception);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EnsureValidName_InvalidName_ThrowsArgumentException(string invalidName)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Room.EnsureValidName(invalidName));
    }

    [Fact]
    public void EnsureValidName_ValidName_DoesNotThrow()
    {
        // Arrange
        string name = "Room C";

        // Act & Assert
        Exception exception = Record.Exception(() => Room.EnsureValidName(name));
        Assert.Null(exception);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void EnsureValidCapacity_InvalidCapacity_ThrowsArgumentException(int invalidCapacity)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Room.EnsureValidCapacity(invalidCapacity));
    }

    [Fact]
    public void EnsureValidCapacity_ValidCapacity_DoesNotThrow()
    {
        // Arrange
        int capacity = 25;

        // Act & Assert
        Exception exception = Record.Exception(() => Room.EnsureValidCapacity(capacity));
        Assert.Null(exception);
    }
}
