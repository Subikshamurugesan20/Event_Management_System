using System;

namespace EMS.Shared.Common;

public class GoBackException : Exception
{
    public GoBackException() : base("Go back to the previous screen.") { }
}
