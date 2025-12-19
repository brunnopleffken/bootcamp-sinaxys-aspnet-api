using Forum.API.Database;
using Forum.API.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Forum.API.Controllers;

public class QuestionsController(ApplicationDbContext context) : ApplicationController
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuestionResponse>> GetById(int id)
    {
        var question = await context.Questions
            .Where(q => q.Id == id)
            .Select(q => new QuestionResponse(
                Id: q.Id,
                Title: q.Title,
                Content: q.Content,
                Category: new CategoryQuestionResponse(
                    Id: q.Category.Id,
                    Name: q.Category.Name)
                ))
            .FirstOrDefaultAsync();

        if (question is null)
            return NotFound();

        return Ok(question);
    }
}
