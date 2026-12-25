namespace Koda.Services;

public class ResetFlow
{
    public string Email { get; set; } = "";
    public bool CodeSent { get; set; }
    public bool Verified { get; set; }
    public int PinTries { get; set; }

    public void Clear()
    {
        Email = "";
        CodeSent = false;
        Verified = false;
        PinTries = 0;
    }
}