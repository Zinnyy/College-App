namespace College_App.MyLogging
{
    public class LogtoFile : IMyLogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("LogtoFile");
            //write your own logic to save the logs to file
        }
    }
}
