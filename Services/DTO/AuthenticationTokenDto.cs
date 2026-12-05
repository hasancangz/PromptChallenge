using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record AuthenticationTokenDto
    {
        public string? AuthenticationToken { get; init; }
        public string? RefreshToken { get; init; }
        public Guid? SessionId { get; init; }
    }
}
