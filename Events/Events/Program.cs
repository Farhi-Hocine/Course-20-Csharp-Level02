using _Fire_Alarm_System;
using System;
using System.Collections.Generic;
namespace Events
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
            // At this point the system work without problems 

            // Look at these hidden problems

            // If outside code can access this field, it can:

            Console.WriteLine("\nFirst Problme :");
            fireAlarmSystem.FireAlarm = null;       // remove every subscriber , both Building and Security manager are out when the fire start
            fireAlarmSystem.FireExist(true);
            Console.WriteLine("fire Alarm Exist but none knows");

            Console.WriteLine("\nSecond Problem :");
            fireAlarmSystem.FireAlarm = ()=> Console.WriteLine("Hello world");   // changing the action
            fireAlarmSystem.FireExist(true);
            Console.WriteLine("fire Alarm Exist but the action was changed.");

            Console.WriteLine("\nThird Problem :");
            fireAlarmSystem.FireExist(false);
            fireAlarmSystem.FireAlarm();            // raise it itself
            Console.WriteLine("fire Alarm does not Exist but the alarm start");

            //This means any code with access can silence/ replace the notification list or trigger it at the wrong time.

        }
    }

}

// we create a simple alarm systme without event , just with delegate
namespace _Fire_Alarm_System
{

    internal class FireAlarmSystem
    {
        // create the delegate that allows others classes to subscribe and get notification when the fire is detected.
        public delegate void FireAlarmHandler();
        public FireAlarmHandler FireAlarm;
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
