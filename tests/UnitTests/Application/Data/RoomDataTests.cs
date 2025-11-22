using Howestprime.Movies.Application.Contracts.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UnitTests.Application.Data;

public class RoomDataTests
{
    [Fact]
    public void RoomData_ShouldSerializeAndDeserializeCorrectly()
    {
        // Arrange
        var roomData = new RoomData
        {
            Id = Guid.NewGuid(),
            Name = "Room A",
            Capacity = 100
        };

        // Act
        var json = JsonSerializer.Serialize(roomData);
        var deserialized = JsonSerializer.Deserialize<RoomData>(json);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Equal(roomData.Id, deserialized.Id);
        Assert.Equal(roomData.Name, deserialized.Name);
        Assert.Equal(roomData.Capacity, deserialized.Capacity);
    }
}
