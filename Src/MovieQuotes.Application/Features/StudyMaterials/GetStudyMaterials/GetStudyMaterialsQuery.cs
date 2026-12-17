namespace MovieQuotes.Application.Features.StudyMaterials.GetStudyMaterials;
using MovieQuotes.Application.Common.Models;

public enum StudyMaterialSortOrder
{
    ModifiedDate,
    CreatedDate,
    Alphabetical
}

public enum StudyMaterialDraftFilter
{
    All,
    Draft,
    NotDraft
}

public enum StudyMaterialLearningFilter
{
    All,
    Learning,
    NotInLearning,
    StoppedLearning
}

public enum StudyMaterialVulgarFilter
{
    All,
    Vulgar,
    NotVulgar
}

public class GetStudyMaterialsQuery
{
    public int MovieId { get; init; }
    public string? Level { get; init; }
    public string? PartOfSpeech { get; init; }
    public string? SearchText { get; init; }
    public StudyMaterialDraftFilter DraftFilter { get; init; }
    public StudyMaterialLearningFilter LearningFilter { get; init; }
    public StudyMaterialVulgarFilter VulgarFilter { get; init; }
    public uint ResultPerPage { get; init; } = 10;
    public uint PageNumber { get; init; }
    public StudyMaterialSortOrder SortOrder { get; init; } = StudyMaterialSortOrder.ModifiedDate;
}
