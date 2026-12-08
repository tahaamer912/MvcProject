using AutoMapper;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Sessions;

namespace MVCProject.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(
            ISessionRepository sessionRepository,
            ITrainerRepository trainerRepository,
            IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.Capacity is < 1 or > 25)
            {
                return false;
            }

            if (!await IsValidScheduleAsync(model, excludeSessionId: null, ct))
            {
                return false;
            }

            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: false, ct);
            // Only upcoming sessions can be edited
            if (session is null || session.StartDate <= DateTime.Now)
            {
                return null;
            }

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct);
            if (session is null || session.StartDate <= DateTime.Now)
            {
                return false;
            }

            if (!await IsValidScheduleAsync(model, excludeSessionId: id, ct))
            {
                return false;
            }

            _mapper.Map(model, session);
            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct);
            if (session is null)
            {
                return false;
            }

            var now = DateTime.Now;
            var isOngoing = session.StartDate <= now && session.EndDate > now;
            // Only sessions that are not ongoing can be deleted
            if (isOngoing)
            {
                return false;
            }

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        private async Task<bool> IsValidScheduleAsync(SessionFormViewModel model, int? excludeSessionId, CancellationToken ct)
        {
            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
            {
                return false;
            }

            if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct))
            {
                return false;
            }

            if (await _sessionRepository.HasTrainerOverlapAsync(model.TrainerId, model.StartDate, model.EndDate, excludeSessionId, ct))
            {
                return false;
            }

            return true;
        }
    }
}
