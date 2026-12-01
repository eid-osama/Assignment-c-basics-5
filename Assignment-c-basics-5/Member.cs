using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Assignment_c_basics_5
{
    internal class Member
    {
        public int Id;
        public string Name ;
        public int Age;
        public Gender Gender;
        public MembershipType Membership;

        public decimal Price => Membership switch
        {
            MembershipType.Standard => 500,
            MembershipType.Premium => 1000,
            _ => 0
        };
    }
}
