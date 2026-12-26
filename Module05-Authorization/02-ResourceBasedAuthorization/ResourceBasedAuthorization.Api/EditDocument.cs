using Microsoft.AspNetCore.Authorization;

namespace ResourceBasedAuthorization.Api;

public class Document(int id, string owner, string title)
{
    public int Id { get; } = id;
    public string Owner { get; } = owner;
    public string Title { get; set; } = title;
}

public record EditDocumentRequirement : IAuthorizationRequirement;

// 3- This handler also gets the document, so it can compare the owner with the user.
public class DocumentOwnerHandler : AuthorizationHandler<EditDocumentRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, EditDocumentRequirement requirement, Document document)
    {
        if (document.Owner == context.User.Identity?.Name)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// 4- A second handler for the same requirement. One success is enough: owner OR editor.
public class DocumentEditorHandler : AuthorizationHandler<EditDocumentRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, EditDocumentRequirement requirement, Document document)
    {
        if (context.User.IsInRole("editor"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
