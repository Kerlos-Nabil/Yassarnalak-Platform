using System;
using System.Collections.Generic;
using System.Text;

namespace Yassarnalak.Application.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }

        string? Role { get; }

        bool IsVerified { get; }
    }
}
