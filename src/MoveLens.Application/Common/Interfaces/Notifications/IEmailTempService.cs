using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Common.Interfaces.Notifications
{
    public interface IEmailTempService
    {
        string GetOtpTemplate(string otp);
    }
}