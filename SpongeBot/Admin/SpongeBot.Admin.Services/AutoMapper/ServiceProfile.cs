using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.AutoMapper;

/// <summary>
/// Маппер моделей сервиса
/// </summary>
public class ServiceProfile : Profile
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ServiceProfile"/>
    /// </summary>
    public ServiceProfile()
    {
        CreateMap<Group, GroupWithLearnersCount>(MemberList.Destination)
            .ForMember(dest => dest.LearnerCount,
                opt => opt.MapFrom(src => src.Learners.Count))
            .ReverseMap();
        CreateMap<Group, GroupWithLearners>(MemberList.Destination).ReverseMap();
        CreateMap<Group, GroupModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupCreateModel, Group>(MemberList.Destination).ReverseMap();

        CreateMap<GroupWithLearners, GroupModel>(MemberList.Destination).ReverseMap();
        CreateMap<GroupWithLearnersCount, GroupModelWithLearnersCount>(MemberList.Destination).ReverseMap();
        CreateMap<GroupModel, GroupCreateModel>(MemberList.Destination).ReverseMap();

        CreateMap<GroupLearnerCreateModel, Learner>(MemberList.Destination);
        CreateMap<Learner, LearnerServiceTableModel>(MemberList.Destination);
        CreateMap<Learner, LearnerModelWithId>(MemberList.Destination).ReverseMap();
        CreateMap<LearnerModelFilter, LearnerFilter>(MemberList.Destination);
        CreateMap<Learner, LearnerCreateModel>(MemberList.Destination).ReverseMap();

        CreateMap<AddGroupRequestTableModel, AddGroupRequestServiceTableModel>(MemberList.Destination);
        CreateMap<AddGroupRequestModelFilter, AddGroupRequestFilter>();
        CreateMap<AddGroupRequest, AddGroupRequestModel>(MemberList.Destination).ReverseMap();
        CreateMap<CreateAddGroupRequestModel, AddGroupRequest>(MemberList.Source);

        CreateMap<AssignmentTableModel, AssignmentServiceTableModel>(MemberList.Destination)
            .ForMember(dest => dest.VerifierIds,
                opt => opt.MapFrom(src => src.VerifierIds));
        CreateMap<Assignment, AssignmentModel>(MemberList.Destination)
            .ForMember(dest => dest.Picture,
                opt => opt.MapFrom(src => src.Picture))
            .ForMember(dest => dest.VerifierIds,
                opt => opt.MapFrom(src => src.VerifierIds))
            .ReverseMap();
        CreateMap<AssignmentModelFilter, AssignmentFilter>();
        CreateMap<AssignmentCreateModel, Assignment>(MemberList.Source)
            .ForMember(dest => dest.Picture,
                opt => opt.MapFrom(src => src.Picture))
            .ForMember(dest => dest.VerifierIds,
                opt => opt.MapFrom(src => src.VerifierIds));
    }
}
