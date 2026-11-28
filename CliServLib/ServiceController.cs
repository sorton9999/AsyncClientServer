using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using TcpLib;

namespace CliServLib
{
    public class ServiceController<T> : IDisposable
    {
        bool disposed = false;

        private ThreadedReceiver receiver;
        private ThreadedSender sender;
        private ClientData<T> clientData;

        private bool receiverStarted = false;
        private bool senderStarted = false;

        public ServiceController(Socket clientSocket, int size)
        {
            clientData = new ClientData<T>(size);
            clientData.ClientSocket = clientSocket;
            if (clientSocket != null && clientSocket.Connected)
            {
                clientData.State = ClientData<T>.ClientState.CONNECTED;
            }
            else
            {
                clientData.State = ClientData<T>.ClientState.DISCONNECTED;
            }
            sender = new ThreadedSender();
            receiver = new ThreadedReceiver();
            //ThreadedReceiver.DataReceived += ClientStore.ClientReceiveThread;
        }

        public ServiceController(ClientData<T> client)
        {
            clientData = client;
        }

        public ClientData<T> ClientData()
        {
            return clientData;
        }

        public void Dispose()
        {
            Console.WriteLine("Disposing Controller for Client " + clientData.ClientSocket.Handle);
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
            {
                return;
            }

            if (disposing)
            {
                StopController();
            }
            //clientData.ClientSocket.Dispose();

            disposed = true;
        }

        public ThreadedReceiver Receiver
        {
            get { return receiver; }
            private set { receiver = value; }
        }

        public ThreadedSender Sender
        {
            get { return sender; }
            private set { sender = value; }
        }

        public bool ReceiverStarted
        {
            get { return receiverStarted; }
            set { receiverStarted = value; }
        }

        public bool SenderStarted
        {
            get { return senderStarted; }
            set { senderStarted = value; }
        }

        public ClientData<T> SetClient
        {
            get { return clientData; }
            set { clientData = value; }
        }

        public void StartController(object obj)
        {
            Console.WriteLine("Starting client {0}.", ClientHandle);
            receiverStarted = true;
            receiver.Run(obj);

            senderStarted = true;
            sender.Run(obj);
        }

        public void StartReceiverOnly(object obj)
        {
            Console.WriteLine("Starting receiver for client {0}.", ClientHandle);

            receiverStarted = true;
            receiver.Run(obj);
        }

        public bool StopController()
        {
            Console.WriteLine("Stopping services for Client {0}", ClientHandle);
            try
            {
                if (receiverStarted)
                {
                    receiver.StopLoopAction.Invoke();
                    receiverStarted = false;
                }

                if (senderStarted)
                {
                    sender.StopLoopAction.Invoke();
                    senderStarted = false;
                }

                clientData.ClearSocket();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Stopping Client Exception: {0}", e.Message);
                return false;
            }
        }

        public bool ClientDone()
        {
            return (!receiverStarted || Receiver.IsDone())
                && (!senderStarted || Sender.IsDone());
        }

        public long ClientHandle
        {
            get
            {
                if (clientData.ClientSocket != null)
                {
                    return (long)clientData.ClientSocket.Handle;
                }
                else
                {
                    return 0;
                }
            }
        }

        public Socket ClientSocket()
        {
            return clientData.ClientSocket;
        }

        public T ClientValue()
        {
            return clientData.DeserializeData();
        }

        public byte[] ClientBuffer()
        {
            return clientData.Data;
        }

    }
}
