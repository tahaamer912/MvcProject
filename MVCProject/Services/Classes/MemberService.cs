using AutoMapper;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Members;

namespace MVCProject.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        public MemberService(IMemberRepository memberRepository,IMapper mapper , IMembershipRepository membershipRepository,IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
        }
         
        private const string PhotosFolder = "MembersPictures";
        public async Task<bool> CreateMemberAsync(CreatMemberViewModel model, CancellationToken ct = default)
        {
             var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
             if(!isOldEnough)
                     return false;
             if(await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                     return false;
             if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                    return false;
            await using var PhotoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadFileAsync(PhotoStream, model.PhotoFile.FileName, PhotosFolder, ct);
            if(string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.Photo = photo;
            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result) 
            
                _attachmentService.Delete(photo, PhotosFolder);
                return result;
        }

        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct);
            if (member is null)
                return false;

            var now = DateTime.Now;
            if(await _membershipRepository.AnyAsync(ms => ms.MemberId == memberId && ms.EndDate > now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct)>0;
            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, PhotosFolder);
            }
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return viewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberByIdAsync(id,now, ct);
            if (member is null)
            {
                return null;
            }
            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
                viewModel.MembershipStatus = membership.Status;
            return viewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct);
            if (member is null)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != model.Id, ct) ||
                await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != model.Id, ct))
                return false;

            _mapper.Map<UpdateMemberViewModel, Member>(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _memberRepository.GetMemberPhotoAsync(memberId, ct);
        }
    }

        
       


    }

