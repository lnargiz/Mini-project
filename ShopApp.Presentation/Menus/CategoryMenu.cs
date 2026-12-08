using ShopApp.Core.Constants;
using ShopApp.Presentation.Extensions;
using ShopApp.Service.Interfaces;

namespace ShopApp.Presentation.Menus;

public class CategoryMenu
{
    private readonly ICategoryService _service;

    public CategoryMenu(ICategoryService service)
    {
        _service = service;
    }

    public void Create()
    {
        var name = InputReader.ReadText(Texts.EnterCategoryName);
        var category = _service.Create(name);
        string.Format(Messages.CategoryCreated, category.Id).PrintSuccess();
    }

    public void Update()
    {
        var id = InputReader.ReadId(Texts.EnterCategoryId);
        var current = _service.GetById(id);

        ("Cari kateqoriya: " + current.ToDisplayString()).PrintInfo();
        Texts.UpdateHint.PrintInfo();

        var newName = InputReader.ReadText(Texts.EnterNewCategoryName);

        if (_service.Update(id, newName))
        {
            Messages.CategoryUpdated.PrintSuccess();
        }
        else
        {
            Messages.NoChanges.PrintInfo();
        }
    }

    public void Delete()
    {
        var id = InputReader.ReadId(Texts.EnterCategoryId);
        var category = _service.GetDeletable(id);

        var confirmed = InputReader.Confirm(string.Format(Messages.DeleteConfirm, category.Name, category.Id));
        if (!confirmed)
        {
            Messages.DeleteCancelled.PrintInfo();
            return;
        }

        _service.Delete(id);
        Messages.CategoryDeleted.PrintSuccess();
    }

    public void GetById()
    {
        var id = InputReader.ReadId(Texts.EnterCategoryId);
        Console.WriteLine(_service.GetById(id).ToDisplayString());
    }

    public void SortByName()
    {
        var categories = _service.SortByName();

        if (categories.Count == 0)
        {
            Messages.NoCategories.PrintInfo();
            return;
        }

        categories.PrintList();
    }

    public void Search()
    {
        var text = InputReader.ReadText(Texts.EnterSearchText);
        var categories = _service.SearchByName(text);

        if (categories.Count == 0)
        {
            string.Format(Messages.SearchNoResults, text).PrintInfo();
            return;
        }

        categories.PrintList();
    }

    public void GetAll()
    {
        var categories = _service.GetAll();

        if (categories.Count == 0)
        {
            Messages.NoCategories.PrintInfo();
            return;
        }

        categories.PrintList();
    }
}