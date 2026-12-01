using System;
using System.Collections.Generic;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class UserFormModel
    {
        public int Id { get; init; }
        public string RoomName { get; init; } = string.Empty;
        public IReadOnlyList<MemberCandidate> Users { get; init; } = Array.Empty<MemberCandidate>();
    }

    public class MemberCandidate
    {
        public string Id { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
    }
}
