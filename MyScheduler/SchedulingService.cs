using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal class SchedulingService
    {
        private List<ScheduledSession> Sessions;
        private Dictionary<int, ScheduledSession> SessionsById;
        private Log log;

        public SchedulingService(List<ScheduledSession> sessions, Dictionary<int, ScheduledSession> sessionsById, Log logs)
        {
            Sessions = sessions;
            SessionsById = sessionsById;
            log = logs;
        }

        public void AddSession(ScheduledSession session)
        {
            try
            {
                if (!HasOverlapingSessions(session))
                {
                    Sessions.Add(session);
                    SessionsById.Add(session.Id, session);
                    Console.WriteLine($"Session {session.Id} added");
                    log.Succues($"Session {session.Id} added");
                }
                else
                {
                    throw new OverLappingSessionExceptioncs($"Session {session.Id} overlaps existing session(s)");

                }
            }
            catch (OverLappingSessionExceptioncs ex)
            {
                Console.WriteLine($"Could not add session {session.Id}:{ex.Message}");
                log.Error($"Could not add session {session.Id}:{ex.Message}");
            }


        }

        
        private List<ScheduledSession> GetScheduledsByGroep(string groupName)
        {
            List<ScheduledSession> sessions = [];

            foreach (ScheduledSession session in Sessions)
            {
                if (session.GroupName == groupName)
                {
                    sessions.Add(session);
                }
            }
            return sessions;

        }
        private bool HasOverlapingSessions(ScheduledSession session)
        {
            List<ScheduledSession> sessions = GetScheduledsByGroep(session.GroupName);
            foreach (ScheduledSession ses in sessions)
            {
                if (ses.OverlapsWith(session))
                { return true; }
            }
            return false;
        }

        public void RescheduleSession(int id, DateTime start)
        {
            try
            {
                if (SessionsById.ContainsKey(id))
                {
                    SessionsById[id].Reschedule(start);
                    Console.WriteLine($"Schedule {id} rescheduled");
                    log.Succues($"Schedule {id} rescheduled");
                }
                else
                {
                    throw (new SessionNotFoundException($"no session {id} to reschedule"));

                }
            }
            catch (SessionNotFoundException ex)
            {
                Console.WriteLine($"Could not reschedule session {id}: {ex.Message}");
                log.Error($"Could not reschedule session {id}: {ex.Message}");
            }
        }
    }
}

