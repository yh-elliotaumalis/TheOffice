
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;
using TheOffice.Application.Interfaces.Services;
using TheOffice.Domain.Entities;

namespace TheOffice.Web.Components.Pages;

public class EditProjectModel
{
    [Required, MinLength(3), MaxLength(255)]
    public string Name { get; set; } = "";
    [Required, MinLength(3), MaxLength(1000)]
    public string Description { get; set; } = "";
}

public partial class ClientProjectDetails
{
    [Parameter]
    public int Id { get; set; }

    private readonly IProjectService _projectService;
    private readonly NavigationManager _navigationManager;
    private Project? project;
    private bool isLoading = true;
    private bool isEditing = false;
    private bool editSuccess = false;
    private string? editError = null;
    private string? deleteError = null;
    private bool showDeleteModal = false;
    private EditProjectModel editProject = new EditProjectModel();
    public ClientProjectDetails(IProjectService projectService, NavigationManager navigationManager)
    {
        _projectService = projectService;
        _navigationManager = navigationManager;
    }

    protected override async Task OnInitializedAsync()
    {
        project = await _projectService.GetByIdAsync(Id);
        isLoading = false;

        await base.OnInitializedAsync();
    }

    public async Task ToggleEditProject()
    {
        isEditing = !isEditing;
        editError = null;
        editProject.Name = project?.Name ?? "";
        editProject.Description = project?.Description ?? "";
    }

    public async Task OpenDeleteConfirmation()
    {
        showDeleteModal = true;
        deleteError = null;
    }

    public async Task DeleteProject()
    {
        if (project == null)
        {
            deleteError = "Project not found.";
            return;
        }
        try
        {
            await _projectService.DeleteAsync(project.Id);
            _navigationManager.NavigateTo("/client-project");
        }
        catch (Exception ex)
        {
            deleteError = $"Error deleting project: {ex.Message}";
            showDeleteModal = false;
        }
    }

    public async Task CloseDeleteConfirmation()
    {
        showDeleteModal = false;
    }

    public async Task ToggleProjectCompletion()
    {
        if (project is null)
        {
            return;
        }
        project.IsCompleted = !project.IsCompleted;
        try
        {
            await _projectService.UpdateAsync(project);
            editSuccess = true;
            editError = null;
        }
        catch (Exception ex)
        {
            editError = $"Error updating project: {ex.Message}";
            editSuccess = false;
        }
    }

    private async Task UpdateProject()
    {
        if (project == null)
        {
            editError = "Project not found.";
            return;
        }
        var projectName = editProject.Name.Trim();
        project.Name = projectName;

        var projectDescription = editProject.Description.Trim();
        project.Description = projectDescription;
        try
        {
            await _projectService.UpdateAsync(project);
            isEditing = false;
            editError = null;
            editSuccess = true;
        }
        catch (Exception ex)
        {
            editError = $"Error updating project: {ex.Message}";
            isEditing = true;
            editSuccess = false;
        }
    }
}
