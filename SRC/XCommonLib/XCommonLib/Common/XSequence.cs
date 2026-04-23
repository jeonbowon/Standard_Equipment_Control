using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Systems.Bwon;

namespace XCommonLib.Common
{
    /// <summary>
	/// Ver 1.0
	/// Sequence를 작성하기 위한 기본을 제공하는 class
	/// Sequence를 작성하려면 XSequence를 상속받고 Sequence()를 override후에 Start()를 호출한다.
	/// </summary>
    public class XSequence
    {
        protected Form m_parentForm = null;

        public const int RESULT_OK = 0;

        /// <summary>
        /// 실제 Thread를 생성하기 위한 내부 변수
        /// </summary>
        private Thread seqThread = null;
        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        private CancellationToken cancellationToken;
        
        /// <summary>
        /// 객체가 생성되면 Thread를 생성하고 Start가 호출되기를 기다린다.
        /// </summary>
        public XSequence(bool bLoop = true)
        {
            cancellationToken = cancellationTokenSource.Token;            
            Rck.TryOpenOnce();

            if (bLoop)
                seqThread = new Thread(new ThreadStart(ThreadPool));
            else
                seqThread = new Thread(new ThreadStart(ThreadOnePool));
        }

        /// <summary>
        /// 생성된 Thread 객체의 Thread를 실행 시킨다.
        /// </summary>
        /// <returns>성공하면 1 return한다, 0이면 이미 Start되었다.</returns>
        public int Start()
        {
            if (seqThread != null)
            {
                seqThread.Start();
                return 1;
            }
            return 0;
        }

        public void Exit()
        {
            cancellationTokenSource.Cancel();
            if (!seqThread.Join(2000))
            {
                // 스레드가 2초 내에 종료되지 않으면 추가 처리 수행
                seqThread.Abort();
                seqThread.Join(2000);
            }
        }

        protected virtual int Initialize()
        {
            return 1;
        }


        /// <summary>
        /// Sequence()를 계속 실행 시킨다.
        /// </summary>
        private void ThreadPool()
        {
            Initialize();

            while (!cancellationToken.IsCancellationRequested)
            {
                Rck.CheckNow();
                Sequence();
                Thread.Sleep(1);
            }
        }

        /// <summary>
        /// Sequence()를 한번 실행 한다.
        /// </summary>
        private void ThreadOnePool()
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                Sequence();
            }
        }

        public void SetParentForm(Form parentForm)
        {
            m_parentForm = parentForm;
        }



        /// <summary>
        /// 실제로 Sequence가 실행된다.
        /// </summary>
        /// <returns></returns>
        protected virtual int Sequence()
        {
            //MessageBox.Show("Sequence()");
            return 1;
        }
    }
}
