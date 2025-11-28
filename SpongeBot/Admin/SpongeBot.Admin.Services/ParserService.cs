using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IParserService"/>
public class ParserService : IParserService, IAdminServicesAnchor
{
    private readonly static char[] separators = ['\r', '\n'];

    ICollection<LearnerCreateModel> IParserService.ParseLearners(string input)
    {
        var learners = new List<LearnerCreateModel>();
        if (string.IsNullOrWhiteSpace(input))
        {
            return learners;
        }

        var lines = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            var words = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            switch (words.Length)
            {
                case 2:
                    learners.Add(new LearnerCreateModel
                    {
                        LastName = words[0],
                        FirstName = words[1]
                    });
                    break;
                case 3:
                    learners.Add(new LearnerCreateModel
                    {
                        LastName = words[0],
                        FirstName = words[1],
                        Patronymic = words[2]
                    });
                    break;
            }
        }

        return learners;
    }
}
