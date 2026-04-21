using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Automatas
{
    public class SyncTextBox : TextBox
    {
        public event EventHandler? Scroll;

        private const int WM_VSCROLL = 0x115;
        private const int WM_MOUSEWHEEL = 0x20A;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_VSCROLL || m.Msg == WM_MOUSEWHEEL)
            {
                Scroll?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
