using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace LootHub.Client.Mvc.Filters;

public class AntiforgeryFailureFilter(ITempDataDictionaryFactory tempDataFactory) : IAlwaysRunResultFilter
{
    private readonly ITempDataDictionaryFactory _tempDataFactory = tempDataFactory;
    public void OnResultExecuted(ResultExecutedContext context)
    {
    }

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not IAntiforgeryValidationFailedResult)
            return;

        var tempData = _tempDataFactory.GetTempData(context.HttpContext);
        tempData["Error"] = "Oturumun değişti. Lütfen tekrar dene.";
        tempData.Save();

        context.Result = context.HttpContext.User.Identity?.IsAuthenticated == true
             ? new RedirectToActionResult("Index", "Home", null)
             : new RedirectToActionResult("Login", "Account", null);
    }

}
