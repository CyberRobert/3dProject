public static class SecretEndingProgress
{
    public const string PhoneNumber = "5550138";

    public static int SearchCount = 0;
    public static bool NumberDiscovered = false;
    public static bool SecretEndingUnlocked = false;
    public static int NoteClosedFrame = -1;

    public static void ResetProgress()
    {
        SearchCount = 0;
        NumberDiscovered = false;
        SecretEndingUnlocked = false;
        NoteClosedFrame = -1;
    }
}
