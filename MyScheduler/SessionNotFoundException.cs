using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal class SessionNotFoundException : Exception
    {
        public SessionNotFoundException(string foutMelding)
            : base(foutMelding)
        {
        }
    }
}
