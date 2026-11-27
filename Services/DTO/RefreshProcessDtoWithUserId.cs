using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record RefreshProcessDtoWithUserId
    {

        public string? UserId { get; init; }
        public string? RefreshToken { get; init; }
        public Guid? SessionId { get; init; }
    }
}
