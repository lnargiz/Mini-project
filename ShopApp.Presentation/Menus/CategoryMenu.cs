using ShopApp.Core.Constants;
using ShopApp.Core.Extensions;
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
        var category = InputReader.Ask(Texts.EnterCategoryName, text => _service.Create(text));
        string.Format(Messages.CategoryCreated, category.Id).PrintSuccess();
    }

    public void Update()
    {
        var current = InputReader.Ask(Texts.EnterCategoryId,
            text => _service.GetById(InputReader.ParseId(text)));

        ("Cari kateqoriya: " + current.ToDisplayString()).PrintInfo();
        Texts.UpdateHint.PrintInfo();

        var changed = InputReader.Ask(Texts.EnterNewCategoryName,
            text => _service.Update(current.Id, text));

        if (changed)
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
        var category = InputReader.Ask(Texts.EnterCategoryId,
            text => _service.GetDeletable(InputReader.ParseId(text)));

        var confirmed = InputReader.Confirm(string.Format(Messages.DeleteConfirm, category.Name, category.Id));
        if (!confirmed)
        {
            Messages.DeleteCancelled.PrintInfo();
            return;
        }

        _service.Delete(category.Id);
        Messages.CategoryDeleted.PrintSuccess();
    }

    public void GetById()
    {
        var category = InputReader.Ask(Texts.EnterCategoryId,
            text => _service.GetById(InputReader.ParseId(text)));

        Console.WriteLine(category.ToDisplayString());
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
        var searchText = string.Empty;

        var categories = InputReader.Ask(Texts.EnterSearchText, text =>
        {
            searchText = text.NormalizeName();
            return _service.SearchByName(text);
        }, InputReader.WordExit);

        if (categories.Count == 0)
        {
            string.Format(Messages.SearchNoResults, searchText).PrintInfo();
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