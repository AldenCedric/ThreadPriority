using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThreadPriority
{
    public partial class frmTrackThread : Form
    {
        private Thread threadA;
        private Thread threadB;
        private Thread threadC;
        private Thread threadD;

        public frmTrackThread()
        {
            InitializeComponent();
            AllocConsole();
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        private void btnRun_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Threads are running...";

            threadA = new Thread(MyThreadClass.Thread1);
            threadB = new Thread(MyThreadClass.Thread2);
            threadC = new Thread(MyThreadClass.Thread1);
            threadD = new Thread(MyThreadClass.Thread2);

            threadA.Name = "Thread A";
            threadB.Name = "Thread B";
            threadC.Name = "Thread C";
            threadD.Name = "Thread D";

            threadA.Priority = System.Threading.ThreadPriority.Highest;
            threadB.Priority = System.Threading.ThreadPriority.Normal;
            threadC.Priority = System.Threading.ThreadPriority.AboveNormal;
            threadD.Priority = System.Threading.ThreadPriority.BelowNormal;

            Console.WriteLine("-Thread Starts-");
            threadA.Start();
            threadB.Start();
            threadC.Start();
            threadD.Start();

            Thread waitThread = new Thread(WaitForAllThreads);
            waitThread.IsBackground = true;
            waitThread.Start();
        }

        private void WaitForAllThreads()
        {
            threadA.Join();
            threadB.Join();
            threadC.Join();
            threadD.Join();

            this.Invoke(new Action(() =>
            {
                lblStatus.Text = "-End of Thread-";
                Console.WriteLine("\n-End of Thread-");
            }));
        }

        private void frmTrackThread_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Click Run to start threads";
        }
    }
}
