using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace Offside.AspNetCore;

/// <summary>
/// An <see cref="OkObjectResult"/>, so MVC result filters keep seeing one, that writes the success
/// envelope when the host or the endpoint enables it.
/// </summary>
internal sealed class OffsideOkObjectResult(
    object? value,
    Notice? notice,
    IErrorMessageResolver resolver,
    CultureInfo? culture,
    OffsideAspNetCoreOptions options) : OkObjectResult(value)
{
    public override Task ExecuteResultAsync(ActionContext context) =>
        OffsideSuccessResult.IsEnabled(context.HttpContext, options)
            ? new OffsideSuccessResult(Value, true, notice, resolver, culture, options).ExecuteResultAsync(context)
            : base.ExecuteResultAsync(context);
}
