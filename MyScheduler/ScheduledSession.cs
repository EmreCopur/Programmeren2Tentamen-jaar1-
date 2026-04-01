using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal abstract class ScheduledSession : ISchedulable
    {
        protected ScheduledSession(int id, string subject, string groupName, DateTime startSession, DateTime endSession)
        {
            Id = id;
            Subject = subject;
            GroupName = groupName;
            StartSession = startSession;
            EndSession = endSession;
        }

        public int Id { get; }
        public string Subject { get; }
        public string GroupName { get; }
        public DateTime StartSession { get; private set; } 
        public DateTime EndSession { get;  private set; } 

        public void Reschedule(DateTime start)
        {
            TimeSpan duration = (EndSession - StartSession);
            StartSession = start;
            EndSession = start + duration;
        }

        public bool OverlapsWith(ScheduledSession otherSession)
        {
            if (otherSession != null)
            {
                if (StartSession <= otherSession.EndSession)
                {
                    return true;
                }
                else if (otherSession.StartSession <= EndSession)
                {
                    return true;
                }

            }
            return false;
        }

        public abstract void DisplayDetails();
    }


}
