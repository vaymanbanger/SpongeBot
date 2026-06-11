using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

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

        CreateMap<Learner, LearnerCreateModel>(MemberList.Destination);
        CreateMap<LearnerCreateModel, Learner>(MemberList.Source);
        CreateMap<Learner, GroupMember>(MemberList.Destination)
            .ForMember(x => x.IsDeleted, opt => opt.MapFrom(x => x.DeletedAt != null));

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

        CreateMap<GroupAssignment, AssignmentGradeModel>(MemberList.Destination)
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AssignmentId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Assignment!.Name))
            .ForMember(dest => dest.GroupAssignmentId, opt => opt.MapFrom(src => src.Id))
            .ReverseMap();

        CreateMap<LearnerWithResultsData, LearnerGradeModel>(MemberList.Destination)
            .ForMember(dest => dest.AssignmentResults,
                opt => opt.MapFrom(src => src.Results.ToDictionary(r => r.GroupAssignmentId, r => r.Rate)))
            .ForMember(dest => dest.VerifierRates,
                opt => opt.MapFrom(src => src.Results.ToDictionary(r => r.GroupAssignmentId, r => r.VerifierRate)));

        // GroupAssignment mappings

        // Entity -> Repository DTO
        CreateMap<GroupAssignment, AvailableAssignmentData>(MemberList.Destination)
            .ForMember(dest => dest.GroupAssignmentId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AssignmentId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Assignment!.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Assignment!.Description))
            .ForMember(dest => dest.WorkDays, opt => opt.MapFrom(src => src.Assignment!.WorkDays))
            .ForMember(dest => dest.TelegramPresenter, opt => opt.MapFrom(src => src.Assignment!.TelegramPresenter))
            .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.Assignment!.Picture))
            .ForMember(dest => dest.VerifierIds, opt => opt.MapFrom(src => src.Assignment!.VerifierIds));


        CreateMap<AvailableAssignmentData, AvailableAssignmentModel>(MemberList.Destination)
            .ForMember(dest => dest.Picture, opt => opt.MapFrom(src =>
                src.Picture != null ? Convert.ToBase64String(src.Picture) : null))
            .ReverseMap()
            .ForMember(dest => dest.Picture, opt => opt.MapFrom(src =>
                src.Picture != null ? Convert.FromBase64String(src.Picture) : null));

        CreateMap<Services.Contracts.Models.GroupAssignment.GroupAssignmentCreateModel, NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment.GroupAssignmentCreateModel>(MemberList.Destination).ReverseMap();
        CreateMap<Services.Contracts.Models.GroupAssignment.GroupAssignmentEditModel, NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment.GroupAssignmentEditModel>(MemberList.Destination).ReverseMap();
        CreateMap<Services.Contracts.Models.GroupAssignment.GroupAssignmentMoveModel, NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment.GroupAssignmentMoveModel>(MemberList.Destination).ReverseMap();

        // Entity <-> Service Model
        CreateMap<GroupAssignment, Services.Contracts.Models.GroupAssignment.GroupAssignmentCreateModel>(MemberList.Source);
        CreateMap<Services.Contracts.Models.GroupAssignment.GroupAssignmentCreateModel, GroupAssignment>(MemberList.Source);
        CreateMap<GroupAssignment, Services.Contracts.Models.GroupAssignment.GroupAssignmentEditModel>(MemberList.Destination)
            .ForMember(dest => dest.AssignmentName, opt => opt.MapFrom(src => src.Assignment!.Name))
            .ReverseMap();
    }
}
