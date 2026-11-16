using System.Threading;

namespace Philosophen
{
    public class Fork
    {
        private bool taken = false;
        private object lockObj = new object();

        // blockiert, bis die Gabel frei ist - danach gehört sie dem Aufrufer
        public void Take()
        {
            lock (lockObj)
            {
                while (taken)
                {
                    Monitor.Wait(lockObj);   // gibt das lock frei und schläft bis zum Pulse
                }
                taken = true;
            }
        }

        public void PutBack()
        {
            lock (lockObj)
            {
                taken = false;
                Monitor.PulseAll(lockObj);   // wartende Philosophen aufwecken
            }
        }
    }
}
