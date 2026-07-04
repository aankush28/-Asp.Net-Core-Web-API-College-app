namespace DemoNeoGovTest.MyLogging
{
    public class LogToServerMemory: IMyLogger
    {         
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Logged to Server Memory");
        }
    }
} 