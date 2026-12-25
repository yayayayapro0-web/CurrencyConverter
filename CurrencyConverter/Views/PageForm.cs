using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter.Views
{
    public class PageForm : Form
    {
        public PageForm()
        {
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
        }

        public virtual string GetTitle()
        {
            return string.Empty;
        }
    }
}