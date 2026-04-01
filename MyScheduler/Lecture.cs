using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal class Lecture : ScheduledSession
    {
        public Lecture(int id,string subject, string groupName, DateTime start, DateTime end, string room, int maxStudents)
            : base(id ,subject, groupName,start , end)
        {
            Room = room;
            MaxStudents = maxStudents;
        }

        public string Room { get; private set; }
        public int MaxStudents { get; private set; }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Lecture] Id: {Id}, Subject: {Subject}, Group: {GroupName}, Room: {Room}, Max students: {MaxStudents}");
        }
    }
}
 