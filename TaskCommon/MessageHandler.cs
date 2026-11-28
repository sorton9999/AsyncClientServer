using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CliServLib;
using TcpLib;

namespace TaskCommon
{
    /// <summary>
    /// Default message handler implementation.
    /// 
    /// Extends MessageHandlerBase and provides default message handling behavior.
    /// Uses CliServLib.IMessageImpl (the authoritative interface).
    /// 
    /// Architecture Note:
    /// This class serves as a bridge between the infrastructure layer (CliServLib)
    /// and domain layer (TaskCommon), properly implementing the interface from
    /// the infrastructure layer while adding domain-specific behavior.
    /// </summary>
    public class MessageHandler : MessageHandlerBase
    {

        public MessageHandler()
        {
        }

        public override bool HandleMessage(Client client, MessageData messageData, CliServLib.IMessageImpl action)
        {
            return (action.PerformAction(client, messageData));
        }

        public override void SetHandlerData(object data, CliServLib.IMessageImpl action)
        {
            action.SetActionData(data);
        }
    }
}
