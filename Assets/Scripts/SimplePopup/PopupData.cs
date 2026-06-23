using System;
using System.Collections.Generic;

namespace VM.SimplePopup
{
    public sealed class PopupData
    {
        public string Title { get; }
        public string Message { get; }
        
        public int ActionCount => _actions?.Count ?? 0;

        private List<ActionInfo> _actions;

        public PopupData(string title, string message)
        {
            Title = title;
            Message = message;
        }

        public PopupData AddAction(string text, Action callback)
        {
            if (_actions == null)
                _actions = new List<ActionInfo>();

            _actions.Add(new ActionInfo(text, callback));

            return this;
        }

        public string GetActionText(int index)
        {
            return _actions[index].Text;
        }
        
        public Action GetCallback(int index)
        {
            return _actions[index].Callback;
        }

        private class ActionInfo
        {
            public string Text { get; }
            public Action Callback { get; }

            public ActionInfo(string text, Action callback)
            {
                Text = text;
                Callback = callback;
            }
        }
    }
}