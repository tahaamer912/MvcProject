using AutoMapper;
using MVCProject.Entities;
using MVCProject.Entities.Enums;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Trainers;

namespace MVCProject.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Session> _sessionRepository;

        public TrainerService(
            ITrainerRepository trainerRepository,
            IMapper mapper,
            IGenericRepository<Session> sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerByIdAsync(id, ct);
            if (trainer is null)
            {
                return null;
            }

            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!Enum.IsDefined(typeof(Specialties), model.Specialties) ||
                !Enum.IsDefined(typeof(Gender), model.Gender))
            {
                return false;
            }

            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!isOldEnough)
            {
                return false;
            }

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
            {
                return false;
            }

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
            {
                return false;
            }

            var trainer = _mapper.Map<Trainer>(model);
            var result = await _trainerRepository.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: false, ct);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            if (!Enum.IsDefined(typeof(Specialties), model.Specialties))
            {
                return false;
            }

            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct);
            if (trainer is null)
            {
                return false;
            }

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct) ||
                await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
            {
                return false;
            }

            _mapper.Map(model, trainer);

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct);
            if (trainer is null)
            {
                return false;
            }

            var now = DateTime.Now;
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == id && (s.EndDate > now || s.StartDate > now), ct) ||
                await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct))
            {
                return false;
            }

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
