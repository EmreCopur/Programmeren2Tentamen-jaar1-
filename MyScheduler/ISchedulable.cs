using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal interface ISchedulable
    {
        void Reschedule(DateTime start);
    }
}
