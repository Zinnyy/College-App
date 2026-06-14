namespace College_App.MyLogging
{
    public class LogtoServerMemory : IMyLogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Logto Server Memory");
            //write your own logic to save the logs to file
        }
    }
}
