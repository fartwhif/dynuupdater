namespace DynuUpdaterTest
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            DynuUpdater.DynuUpdater svc = new DynuUpdater.DynuUpdater();
            svc.StartMainLoop();
        }
    }
}
