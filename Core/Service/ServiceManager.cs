using AutoMapper;
using DomainLayer.Contracts;
using ServiceAbstraction;
using System;

namespace Service
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IDoctorService> _lazyDoctorService;
        private readonly Lazy<IPatientService> _lazyPatientService;

        public ServiceManager(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _lazyDoctorService = new Lazy<IDoctorService>(() => new DoctorService(unitOfWork, mapper));
            _lazyPatientService = new Lazy<IPatientService>(() => new PatientService(unitOfWork, mapper));
        }

        public IDoctorService DoctorService => _lazyDoctorService.Value;
        public IPatientService PatientService => _lazyPatientService.Value;

        // Generic service getter
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(IDoctorService))
                return DoctorService;

            if (serviceType == typeof(IPatientService))
                return PatientService;

            return null;
        }
    }
}