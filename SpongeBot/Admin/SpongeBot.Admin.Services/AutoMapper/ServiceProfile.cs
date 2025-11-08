using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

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
        CreateMap<GroupModel, GroupCreateModel>(MemberList.Destination)
            .ForMember(dest => dest.LearnersIds,
                opt => opt.MapFrom(src => src.Learners.Select(l => l.Id)))
            .ReverseMap();

    }
}
