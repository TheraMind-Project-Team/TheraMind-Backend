using AutoMapper;
using DomainLayer.Contracts;
using Service;
using ServiceAbstraction;
using System;
using Microsoft.AspNetCore.Hosting; // ضروري عشان IWebHostEnvironment

namespace Service
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IDoctorService> _lazyDoctorService;
        private readonly Lazy<IPatientService> _lazyPatientService;
        private readonly Lazy<IForgotPasswordService> _lazyForgotPasswordService;

        // بنضيف الـ emailService والـ env في الـ Constructor
        public ServiceManager(IUnitOfWork unitOfWork, IMapper mapper, IEmailService emailService, IWebHostEnvironment env)
        {
            _lazyDoctorService = new Lazy<IDoctorService>(() => new DoctorService(unitOfWork, mapper));
            _lazyPatientService = new Lazy<IPatientService>(() => new PatientService(unitOfWork, mapper));

            // بنمرر الـ emailService للـ ForgotPasswordService
            // الـ ForgotPasswordService مش محتاجة الـ env مباشرة، هي بتبعت الـ HTML بس
            // الـ EmailService هي اللي محتاجة الـ env ومحقونة جواها بالفعل في الـ DI
            _lazyForgotPasswordService = new Lazy<IForgotPasswordService>(() =>
                new ForgotPasswordService(unitOfWork, emailService));
        }

        public IDoctorService DoctorService => _lazyDoctorService.Value;
        public IPatientService PatientService => _lazyPatientService.Value;
        public IForgotPasswordService ForgotPasswordService => _lazyForgotPasswordService.Value;
    }
}