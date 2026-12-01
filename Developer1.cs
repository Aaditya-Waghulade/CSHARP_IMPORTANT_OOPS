using System;
using System.Collections.Generic;
using System.Text;

namespace Class_Programmes
{
    public class Developer1

    {
        public virtual string Developer_work()
        {
            return "Senior Developer is working";
        }

    }

        public class Developer2 : Developer1 {
        public override string Developer_work()
        {
            return "This is the Junior Developer working";
        }
        
        }

}
