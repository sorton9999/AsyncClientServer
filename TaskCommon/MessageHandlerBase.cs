using CliServLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TcpLib;

namespace TaskCommon
{
    /// <summary>
    /// Abstract base class for message handlers.
    /// 
    /// Implements CliServLib.IMessageHandler (the authoritative interface)
    /// and provides common message handling logic.
    /// 
    /// Architecture Note:
    /// - CliServLib.IMessageHandler is the primary interface (infrastructure layer)
    /// - This class extends it with TaskCommon-specific behavior (domain layer)
    /// - TaskCommon depends on CliServLib (one-way dependency)
    /// - CliServLib does NOT depend on TaskCommon (avoiding circular refs)
    /// </summary>
    public abstract class MessageHandlerBase : CliServLib.IMessageHandler
    {
        //private object lockObj = new object();

        protected MessageHandlerBase()
        {
        }

        public bool Handle(Client client, MessageData message, CliServLib.IMessageImpl action, object handlerArgs)
        {
            if (client == null || message == null)
            {
                return false;
            }
            bool retVal = false;
            //lock (lockObj)
            //{
                //IMessageHandler handler = GetMessageHandler();
                //if (handler != default(IMessageHandler))
                //{
                    SetHandlerData(handlerArgs, action);
                    retVal = HandleMessage(client, message, action);
                //}
            //}
            return retVal;
        }

        abstract public bool HandleMessage(Client client, MessageData messageData, CliServLib.IMessageImpl action);

        abstract public void SetHandlerData(object data, CliServLib.IMessageImpl action);


        private CliServLib.IMessageHandler GetMessageHandler()
        {
            return new CliServLib.MessageHandler();
        }
    }
}
