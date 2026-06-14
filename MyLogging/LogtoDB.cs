namespace College_App.MyLogging
{
    public class LogtoDB : IMyLogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("LogtoDb");
            //write your own logic to save the logs to file
        }
    }
}
