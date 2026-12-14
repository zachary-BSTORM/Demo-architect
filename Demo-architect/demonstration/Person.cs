using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    public abstract class Person
    {
        private int Pv;

        public virtual void combat()
        {
            this.Pv -= 1;
        }
    }
}
