using System;

namespace ServiceAbstraction
{
    public interface IServiceManager
    {
        IDoctorService DoctorService { get; }
        IPatientService PatientService { get; }
        IForgotPasswordService ForgotPasswordService { get; } // لازم يكون موجود هنا
    }
}