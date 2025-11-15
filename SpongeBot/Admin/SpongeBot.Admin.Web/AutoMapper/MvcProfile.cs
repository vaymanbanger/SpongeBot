using AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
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

        CreateMap<GroupCreateModel, GroupCreateViewModel>(MemberList.Destination).ReverseMap();
    }
}
