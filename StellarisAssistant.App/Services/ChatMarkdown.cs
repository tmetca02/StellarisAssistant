using Markdig;
using Microsoft.AspNetCore.Components;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Renders the AI's replies (Markdown) as HTML: tables, lists, emphasis, code. Raw HTML in a reply is
/// shown as text, never run: the model's output is untrusted. Links open in the default browser
/// (BlazorWebView sends links to other sites there).
/// </summary>
public static class ChatMarkdown
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .DisableHtml()
        .Build();

    public static MarkupString ToHtml(string markdown) => new(Markdown.ToHtml(markdown, Pipeline));
}
