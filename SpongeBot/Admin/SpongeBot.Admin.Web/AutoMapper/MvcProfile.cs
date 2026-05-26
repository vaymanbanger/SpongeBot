using AutoMapper;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;
using NgSoftware.SpongeBot.Admin.Web.Models.Learner;
using NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

namespace NgSoftware.SpongeBot.Admin.Web.AutoMapper;

/// <summary>
/// Маппер для MVC
/// </summary>
public class MvcProfile : Profile
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="MvcProfile"/>
    /// </summary>
    public MvcProfile()
    {
        CreateMap<GroupModelWithLearnersCount, GroupViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupModel, GroupViewModel>(MemberList.Destination).ReverseMap();

        CreateMap<GroupCreateViewModel, GroupCreateModel>(MemberList.Destination)
            .ForMember(dest => dest.Description,
                opt => opt.MapFrom(src => src.Description ?? string.Empty))
            .ForMember(dest => dest.Learners, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<GroupIndexViewModel, GroupCreateModel>(MemberList.Destination)
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.GroupCreateViewModel.Description ?? string.Empty))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.GroupCreateViewModel.Name))
            .ForMember(dest => dest.TelegramChatId, opt => opt.MapFrom(src => src.GroupCreateViewModel.TelegramChatId))
            .ForMember(dest => dest.Learners, opt => opt.Ignore());

        CreateMap<GroupMember, GroupMemberViewModel>(MemberList.Destination);
        CreateMap<GroupMember, LearnerEditViewModel>(MemberList.Destination);
        CreateMap<GroupCreateViewModel, GroupViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<LearnerEditViewModel, LearnerEditModel>(MemberList.Destination);
        CreateMap<LearnerEditViewModel, LearnerCreateModel>(MemberList.Destination)
            .ForMember(dest => dest.GroupId, opt => opt.Ignore());

        CreateMap<AddGroupRequestServiceTableModel, AddGroupRequestTableViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestModel, AddGroupRequestTableViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestViewModel, AddGroupRequestModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestCreateViewModel, CreateAddGroupRequestModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestViewModel, AddGroupRequestModelForAccept>(MemberList.Destination)
            .ForMember(dest => dest.Learners, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<AssignmentTableModel, AssignmentTableViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<AssignmentCreateViewModel, AssignmentCreateModel>(MemberList.Destination)
            .ForMember(dest => dest.Picture, opt =>
                opt.MapFrom((src, _) =>
                {
                    if (src.PictureFile == null || src.PictureFile.Length == 0)
                    {
                        return null;
                    }

                    using var memoryStream = new MemoryStream();
                    src.PictureFile.CopyTo(memoryStream);
                    return memoryStream.ToArray();
                }));
        CreateMap<AssignmentModel, AssignmentViewModel>(MemberList.Destination)
            .ForMember(dest => dest.Picture, opt =>
                opt.MapFrom(src => src.Picture))
            .ForMember(dest => dest.PictureFile, opt =>
                opt.Ignore())
            .ForMember(dest => dest.SelectedVerifierIds, opt =>
                opt.MapFrom(src => src.VerifierIds));
        CreateMap<AssignmentViewModel, AssignmentModel>(MemberList.Destination)
            .ForMember(dest => dest.Picture, opt =>
                opt.MapFrom(src => src.Picture))
            .ForMember(dest => dest.VerifierIds, opt =>
                opt.MapFrom(src => src.SelectedVerifierIds));
        CreateMap<AssignmentServiceTableModel, AssignmentTableViewModel>(MemberList.Destination).ReverseMap();

        CreateMap<AssignmentGradeModel, AssignmentGradeViewModel>(MemberList.Destination);
        CreateMap<LearnerGradeModel, LearnerGradeViewModel>(MemberList.Destination)
            .ForMember(dest => dest.AssignmentResults, opt => opt.MapFrom(src => src.AssignmentResults));
        CreateMap<GradeSheetModel, GradeSheetViewModel>(MemberList.Destination);

        CreateMap<LearnerPerformanceModel, LearnerPerformanceViewModel>(MemberList.Destination);
        CreateMap<AssignmentPerformanceModel, AssignmentPerformanceCardViewModel>(MemberList.Destination);
        CreateMap<VerifierWithStateModel, VerifierWithStateViewModel>(MemberList.Destination)
            .ForMember(dest => dest.VerificationState, opt => opt.MapFrom(src => src.VerificationState.ToString()));

        // GroupAssignment mappings
        CreateMap<AvailableAssignmentModel, AvailableAssignmentViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupAssignmentCreateViewModel, GroupAssignmentCreateModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupAssignmentEditViewModel, GroupAssignmentEditModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupAssignmentMoveViewModel, GroupAssignmentMoveModel>(MemberList.Destination).ReverseMap();
        CreateMap<NotStartedGroupAssignmentModel, NotStartedGroupAssignmentViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupAssignmentStartViewModel, GroupAssignmentStartModel>(MemberList.Destination).ReverseMap();
    }
}
