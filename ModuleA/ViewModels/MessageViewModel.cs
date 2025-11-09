using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

namespace ModuleA.ViewModels
{
    public class MessageViewModel : BindableBase
    {
        private string _message = "Message to Send";

        public string Message
        {
            get { return _message; }
            set { SetProperty(ref _message, value); }
        }

        public DelegateCommand SendMessageCommand { get; private set; }

        public MessageViewModel()
        {
            SendMessageCommand = new DelegateCommand(SendMessage);
        }

        private void SendMessage()
        {

        }
    }
}
