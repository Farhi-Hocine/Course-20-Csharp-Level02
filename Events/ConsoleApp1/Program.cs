using System;
using _Fire_Alarm_System;


namespace Main
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FireAlarmSystem fireAlarmSystem = new FireAlarmSystem();
            BuildingManager buildingManager = new BuildingManager();
            SecurityManager securityManager = new SecurityManager();

            // allow the buildingmanager and securitymanager to get alarm when fire exists .
            buildingManager.ManageFireSystem(fireAlarmSystem);
            securityManager.ManageFireSystem(fireAlarmSystem);

            // 
            fireAlarmSystem.FireExist(true);
           

        }
    }
}

// we create a simple alarm systme With Event
namespace _Fire_Alarm_System
{

    internal class FireAlarmSystem
    {
        // create the delegate that allows others classes to subscribe and get notification when the fire is detected.
        public delegate void FireAlarmHandler();
        public event FireAlarmHandler FireAlarm;
        // the FireAlarmSystem is the only one component which is able to detect the fire (raise the delect)
        public void FireExist(bool DoesFireExist)
        {
            if (DoesFireExist)
            {
                // the fire exists so we must notify all the subscribers .
                FireAlarm?.Invoke();
            }
        }



    }

    // Building Manager is the person who is responsible for the building
    internal class BuildingManager
    {

        public void ManageFireSystem(FireAlarmSystem fireAlarmSystem)
        {
            fireAlarmSystem.FireAlarm += StartEvacuation;
        }
        public void StartEvacuation()
        {
            Console.WriteLine("Start Evacuation");
        }
    }


    internal class SecurityManager
    {

        public void ManageFireSystem(FireAlarmSystem fireAlarmSystem)
        {
            fireAlarmSystem.FireAlarm += CallFireService;
        }
        public void CallFireService()
        {
            Console.WriteLine("Call Fire Service");
        }
    }


}

