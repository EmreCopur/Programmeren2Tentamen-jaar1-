using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal class Practicum : ScheduledSession
    {
        public Practicum(int id, string subject, string groupName, DateTime start, DateTime end,string labName, bool requiresEquipment)
            : base(id , subject,groupName,start,end)
        {
            LabName = labName;
            RequiresEquipment = requiresEquipment;
        }

        public string LabName { get; private set; }
        public bool RequiresEquipment { get; private set; }
        public override void DisplayDetails()
        {
            Console.WriteLine($"[Practicum] Id: {Id}, Subject: {Subject}, Group: {GroupName},Lab: {LabName}, Equipment required: {RequiresEquipment}");
        }
    }
}
