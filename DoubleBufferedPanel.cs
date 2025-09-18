using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ameise
{
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            // Setzt die DoubleBuffered-Eigenschaft auf true, um das Flackern zu reduzieren.
            this.DoubleBuffered = true;
        }
    }
}
