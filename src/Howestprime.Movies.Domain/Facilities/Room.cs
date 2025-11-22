using Domaincrafters.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Domain.Facilities
{
    public sealed class RoomId(string? id = "") : UuidEntityId(id);
    public class Room : Entity<RoomId>
    {
        public new RoomId Id { get; private set; }
        public string Name { get; private set; }
        public int Capacity { get; private set; }

        public static Room Create(
            RoomId id,
            string Name,
            int Capacity
            )
        {
            id ??= new RoomId();
            Room room = new Room(
                id,
                Name,
                Capacity
            );
            room.ValidateState();
            return room;
        }

        private Room(
            RoomId id,
            string Name,
            int Capacity
            ) : base(id)
        {
            Id = id;
            this.Name = Name;
            this.Capacity = Capacity;
        }

        public static void EnsureValidId(RoomId id)
        {
            if (id == null || string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Room ID cannot be empty.");
            }
        }

        public static void EnsureValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Room name cannot be empty.");
            }
        }
        public static void EnsureValidCapacity(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException("Room capacity must be greater than zero.");
            }
        }

        public override void ValidateState()
        {
            EnsureValidId(Id);
            EnsureValidName(Name);
            EnsureValidCapacity(Capacity);
        }
    }
}
