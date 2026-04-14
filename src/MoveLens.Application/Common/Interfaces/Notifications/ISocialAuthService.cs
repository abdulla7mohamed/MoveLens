using MoveLens.Application.Common.Models;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Common.Interfaces.Notifications
{
    public interface ISocialAuthService
    {
        Task<Result<SocialUserInfo>> VerifyTokenAsync(
            string idToken,
            SocialProvider provider,
            CancellationToken ct = default);
    }
}
