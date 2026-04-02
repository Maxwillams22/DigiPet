public static class DigimonSelectionState
{
    public static DigimonDefinition SelectedDigimon { get; private set; }

    public static bool HasSelection => SelectedDigimon != null;

    public static void SetSelection(DigimonDefinition definition)
    {
        SelectedDigimon = definition;
    }

    public static void Clear()
    {
        SelectedDigimon = null;
    }
}
