using Forum.API.Database;
using Forum.API.Dtos;
using Forum.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Forum.API.Controllers;

public class CategoriesController(ApplicationDbContext context) : ApplicationController
{
    [HttpGet]
    public async Task<ActionResult<List<Category>>> Index()
    {
        var categories = await context.Categories
            .AsNoTracking()
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    [EndpointDescription("Lista uma categoria de ID específico.")]
    public async Task<ActionResult<CategoryResponse>> GetById(int id,[FromQuery] int page = 1)
    {
        int itemsPerPage = 5;

        var category = await context.Categories
            .Where(c => c.Id == id && c.IsActive)
            .Select(c => new CategoryResponse(
                Id: c.Id,
                Name: c.Name,
                Description: c.Description,
                Questions: c.Questions
                    .Skip((page - 1) * itemsPerPage)
                    .Take(itemsPerPage)
                    .Select(q => new QuestionCategoryResponse(
                        Id: q.Id,
                        Title: q.Title))
                    .ToList()
                ))
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (category is null)
            return NotFound();

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Category categoryRequest)
    {
        var category = new Category()
        {
            Name = categoryRequest.Name,
            Description = categoryRequest.Description,
            IsActive = true
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteById(int id)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound();

        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, Category categoryRequest)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound();

        category.Name = categoryRequest.Name;
        category.Description = categoryRequest.Description;
        category.IsActive = categoryRequest.IsActive;

        await context.SaveChangesAsync();

        return Ok();
    }
}
