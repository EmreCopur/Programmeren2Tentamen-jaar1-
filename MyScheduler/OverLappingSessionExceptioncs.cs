using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal class OverLappingSessionExceptioncs : Exception
    {
        public OverLappingSessionExceptioncs(string foutMelding)
            :base(foutMelding)
        {
        }
    }
}
