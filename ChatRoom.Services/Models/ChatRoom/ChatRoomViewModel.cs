using System;
using System.Collections.Generic;
using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomViewModel
    {
        public int Id { get; init; }
        public string CurrentUser { get; init; } = string.Empty;
        public string OwnerId { get; init; } = string.Empty;
        public IReadOnlyList<MessageViewModel> Messages { get; init; } = Array.Empty<MessageViewModel>();
        public IReadOnlyList<string> Members { get; init; } = Array.Empty<string>();
    }
}
