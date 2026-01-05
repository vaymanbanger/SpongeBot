using AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;
using NgSoftware.SpongeBot.Admin.Web.Models.Learner;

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
    }
}
