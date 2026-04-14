using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Common.Models
{
    public sealed record SocialUserInfo(
        string ProviderUserId,
        string Email,
        string FullName,
        string Provider          
    );
}
