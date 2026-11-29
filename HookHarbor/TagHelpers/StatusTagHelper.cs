using Microsoft.AspNetCore.Razor.TagHelpers;

namespace HookHarbor.TagHelpers
{
    [HtmlTargetElement("hh-status")]
    public class StatusTagHelper : TagHelper
    {
        public bool Enabled { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            string css = Enabled ? "ok" : "warn";
            string text = Enabled ? "Enabled" : "Disabled";

            output.Content.SetHtmlContent(
                $"<span class=\"led {css}\"></span><span class=\"toggle-text\">{text}</span>");
        }
    }
}