using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface IServiceManager
    {
        public IDoctorService DoctorService { get; }
    }
}
