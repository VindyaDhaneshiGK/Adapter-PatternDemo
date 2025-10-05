using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter_PatternDemo
{
    public class Adapter: ITarget
    {
        private Adaptee adaptee;

        public Adapter(Adaptee adaptee)
        {
            this.adaptee = adaptee;
        }

        public void Request()
        {
            // Convert the interface of Adaptee to the Target interface
            adaptee.SpecificRequest();
        }

    }
}
