namespace CVSite.Service;

// משמש רק את ה-Cache: לבדוק אם הייתה פעילות חדשה ב-GitHub
public interface IGitHubActivityService
{
    Task<DateTimeOffset?> GetLastActivityDate();
}
