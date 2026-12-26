namespace XssAndCsp.Web;

public class Guestbook
{
    // 1- What an attacker typed into the comment field. The browser cannot load the image and runs "onerror".
    public List<string> Comments { get; } =
    [
        "Great shop!",
        """<img src="none" onerror="document.getElementById('status').textContent = 'HACKED'">"""
    ];
}
