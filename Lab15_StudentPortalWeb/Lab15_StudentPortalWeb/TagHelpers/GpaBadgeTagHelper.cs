using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Globalization;

namespace Lab15_StudentPortalWeb.TagHelpers
{
    [HtmlTargetElement(
        "gpa-badge",
        TagStructure = TagStructure.WithoutEndTag)]
    public class GpaBadgeTagHelper : TagHelper
    {
        public double For { get; set; }

        public override void Process(
            TagHelperContext context,
            TagHelperOutput output)
        {
            string cssClass;
            string label;

            if (For >= 3.5)
            {
                cssClass = "bg-success";
                label = "First";
            }
            else if (For >= 3.0)
            {
                cssClass = "bg-primary";
                label = "Second";
            }
            else
            {
                cssClass = "bg-secondary";
                label = "Pass";
            }

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            output.Attributes.SetAttribute(
                "class",
                $"badge {cssClass}");

            output.Content.SetContent(
                $"{For.ToString("F2", CultureInfo.InvariantCulture)} - {label}");
        }
    }
}