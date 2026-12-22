using Microsoft.AspNetCore.Html;

namespace AdimAkil.Services
{
    public static class Branding
    {
        public static readonly IHtmlContent Logo = new HtmlString(
            "<span class=\"logo-mark\" aria-hidden=\"true\"><svg viewBox=\"0 0 64 64\"><circle cx=\"32\" cy=\"32\" r=\"17\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"5\" />" +
            "<circle cx=\"32\" cy=\"32\" r=\"5\" fill=\"currentColor\" /><path d=\"M15 32h12M37 32h12M32 37v12\" stroke=\"currentColor\" stroke-width=\"5\" stroke-linecap=\"round\" /></svg></span>" +
            "<span class=\"logo-text\">Adım<span>Akıl</span></span>");
    }
}
