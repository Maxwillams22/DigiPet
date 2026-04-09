public static class CurrentDigimonSession
{
    public static DigimonDefinition SelectedDefinition { get; private set; }
    public static DigimonProgressData SelectedProgress { get; private set; }

    public static bool HasSelection => SelectedDefinition != null;
    public static bool HasProgress => SelectedProgress != null;

    public static void Set(DigimonDefinition definition, DigimonProgressData progress)
    {
        SelectedDefinition = definition;
        SelectedProgress = progress;
    }

    public static void Clear()
    {
        SelectedDefinition = null;
        SelectedProgress = null;
    }
}
