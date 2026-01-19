using AutoMapper;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;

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
        CreateMap<GroupCreateViewModel, GroupViewModel>(MemberList.Destination).ReverseMap();

        CreateMap<AddGroupRequestServiceTableModel, AddGroupRequestTableViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestModel, AddGroupRequestTableViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestViewModel, AddGroupRequestModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestCreateViewModel, CreateAddGroupRequestModel>(MemberList.Destination).ReverseMap();
        CreateMap<AddGroupRequestViewModel, AddGroupRequestModelForAccept>(MemberList.Destination)
            .ForMember(dest => dest.Learners, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<AssignmentTableModel, AssignmentTableViewModel>(MemberList.Destination).ReverseMap();
        CreateMap<AssignmentCreateViewModel, AssignmentCreateModel>(MemberList.Destination).ReverseMap();
        CreateMap<AssignmentViewModel, AssignmentModel>(MemberList.Destination).ReverseMap();
        CreateMap<AssignmentServiceTableModel, AssignmentTableViewModel>(MemberList.Destination).ReverseMap();
    }
}
