using System;
using System.Diagnostics;
using NAudio.CoreAudioApi;

namespace AudioRouterApp
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return;
            }

            string command = args[0].ToLower();

            if (command == "list-devices")
            {
                ListDevices();
            }
            else if (command == "list-apps")
            {
                ListApps();
            }
            else if (command == "route" && args.Length == 3)
            {
                if (uint.TryParse(args[1], out uint pid))
                {
                    string deviceId = args[2];
                    AudioRouter.SetApplicationAudioEndpoint(pid, deviceId);
                }
                else
                {
                    Console.WriteLine("Invalid Process ID.");
                }
            }
            else
            {
                PrintHelp();
            }
        }

        static void PrintHelp()
        {
            Console.WriteLine("Audio Router Console");
            Console.WriteLine("Commands:");
            Console.WriteLine("  list-devices          - Lists all available audio output devices and their IDs");
            Console.WriteLine("  list-apps             - Lists running applications with active audio sessions");
            Console.WriteLine("  route <PID> <DevID>   - Routes the specified application to the specified device");
        }

        static void ListDevices()
        {
            var enumerator = new MMDeviceEnumerator();
            var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

            Console.WriteLine("Active Audio Output Devices:");
            foreach (var device in devices)
            {
                Console.WriteLine($"Name: {device.FriendlyName}");
                Console.WriteLine($"ID:   {device.ID}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        static void ListApps()
        {
            var enumerator = new MMDeviceEnumerator();
            var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);
            
            Console.WriteLine("Applications with Active Audio:");

            foreach (var device in devices)
            {
                try 
                {
                    var sessionManager = device.AudioSessionManager;
                    var sessions = sessionManager.Sessions;

                    for (int i = 0; i < sessions.Count; i++)
                    {
                        var session = sessions[i];
                        if (session.GetProcessID != 0)
                        {
                            uint pid = session.GetProcessID;
                            string processName = "Unknown";
                            try 
                            {
                                var proc = Process.GetProcessById((int)pid);
                                processName = proc.ProcessName;
                            } 
                            catch { }

                            Console.WriteLine($"Process Name: {processName}");
                            Console.WriteLine($"Process ID:   {pid}");
                            Console.WriteLine($"Current Dev:  {device.FriendlyName}");
                            Console.WriteLine("--------------------------------------------------");
                        }
                    }
                }
                catch 
                {
                }
            }
        }
    }
}
