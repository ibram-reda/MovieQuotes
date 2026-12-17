namespace MovieQuotes.Domain.Models;



public class StudyCard
{
    private StudyCard()
    {
    }

    public int Id { get; private set; }

    public int StudyMaterialId { get; private set; }

    public virtual StudyMaterial StudyMaterial { get; private set; } = null!;

 

    public bool IsActive { get; private set; }

    public ICollection<CardProgress> Progresses { get; private set; } = [];

    public DateTime CreatedAt { get; private set; } = DateTime.Now;

    public DateTime ModifiedAt { get; private set; } = DateTime.Now;

    public static StudyCard Create(int studyMaterialId)
    {
        var card = new StudyCard
        {
            StudyMaterialId = studyMaterialId,
            IsActive = true, 
        };

        return card;
    }

    public void Deactivate()
    {
        IsActive = false; 
    }

    public void Activate()
    {
        IsActive = true; 
    }
}