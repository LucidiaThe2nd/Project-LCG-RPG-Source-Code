using System;

public class InvalidLoadingPageException : Exception
{
    public InvalidLoadingPageException(UIPageSO uIPageSO) :
        base(ExceptionMessage(uIPageSO)) { }

    static string ExceptionMessage(UIPageSO uIPageSO)
    {
        string baseMessage = $"{uIPageSO.PageID} is not a loading page.";

        return
        $"{baseMessage}\n\n" +
        $"UI Page Info:\n" +
        $"UI Page ID: {uIPageSO.PageID}\n" +
        $"UI Page Type: {uIPageSO.UIPageType}\n" +
        $"UI Open Page Type: {uIPageSO.OpenPageType}";
    }
}